Imports System.IO
Imports System.Collections.Generic

Partial Class FPSUserEntry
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

      If Request.QueryString("t") Is Nothing Then
        GeneralManager.RedirectToErrorPage()

      End If
      If Request.QueryString("id") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
          Try
            frmUser.DefaultMode = FormViewMode.Edit
            frmUser.DataBind()
          Catch ex As Exception
            GeneralManager.RedirectToErrorPage()
          End Try
        Else
          GeneralManager.RedirectToErrorPage()
        End If
        If Request.QueryString("sourceTable") Is Nothing Then
          GeneralManager.RedirectToErrorPage()
        End If
        Dim pnlApproval As Panel = CType(frmUser.FindControl("pnlApproval"), Panel)
        Dim pnlRequestID As Panel = CType(frmUser.FindControl("pnlRequestID"), Panel)
        If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
          pnlApproval.Visible = True
          pnlRequestID.Visible = True
          SetHiddenButton(True)
        Else
          pnlApproval.Visible = False
          pnlRequestID.Visible = False
          SetHiddenButton(False)
        End If
        If Request.QueryString("sb") IsNot Nothing Then
          HideAllButton()
        End If
        If Request.QueryString("type") Is Nothing Then
          Dim blnLimitedAdmin As Boolean = False
          Dim blnAllModules As Boolean = False
          Dim objMessage As MessageObject = New MessageObject
          If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Then
            blnLimitedAdmin = True
          End If
          If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Then
            blnAllModules = True
          End If
          If blnLimitedAdmin = False And blnAllModules = False Then
            SetApproverView()
          End If
          If Request.QueryString("sourceTable") <> GeneralManager.GetTemporaryTable Then
            Dim pnlStatus As Panel = CType(frmUser.FindControl("pnlStatus"), Panel)
            pnlStatus.Visible = False
          End If
        ElseIf Request.QueryString("type") = "" Then
          Dim pnlStatus As Panel = CType(frmUser.FindControl("pnlStatus"), Panel)
          pnlStatus.Visible = False
        End If
        Dim txtApprovalStatus As HiddenField = CType(frmUser.FindControl("txtApprovalStatus"), HiddenField)
        Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
        If txtApprovalStatus.Value = GeneralManager.GetRequestStatusNew Or txtApprovalStatus.Value = GeneralManager.GetRequestStatusRejected Or txtApprovalStatus.Value = "" Then
          If Not Page.IsPostBack Then
            If (btnLockModeUser.CommandArgument = "Edit") Then
              'btnLockModeUser_Click()
            End If
            If Request.QueryString("req") IsNot Nothing Then
              If Request.QueryString("req") = "R" Then
                btnReactivateUser_Click()
              End If
            End If
          End If
        End If

      Else
        frmUser.DefaultMode = FormViewMode.Insert
        If Request.QueryString("type") IsNot Nothing Then
          Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
          dtsCopyUserList.SelectParameters("rStrRequesterID").DefaultValue = GeneralManager.GetCurrentUserID
          'dtsCopyUserList.DataBind()
          lstCopyUser.DataBind()
        End If
        LockingManager.SetEnableDisableMenu(Me.Master, False)
      End If
      If (frmUser.DefaultMode = FormViewMode.Edit) And (frmUser.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()
    If (frmUser.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If
  End Sub

  Protected Sub frmUser_DataBound() Handles frmUser.DataBound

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
      Dim lblPageTitle As Label = CType(frmUser.FindControl("lblPageTitle"), Label)
      Dim lblSystemCompanyName As Label = CType(frmUser.FindControl("lblSystemCompanyName"), Label)
      Dim lblUserID As Label = CType(frmUser.FindControl("lblUserID"), Label)
      Dim lblUserName As Label = CType(frmUser.FindControl("lblUserName"), Label)
      Dim lblEmail As Label = CType(frmUser.FindControl("lblEmail"), Label)
      Dim lblEmployeeID As Label = CType(frmUser.FindControl("lblEmployeeID"), Label)
      Dim lblDepartment As Label = CType(frmUser.FindControl("lblDepartment"), Label)
      Dim lblStatus As Label = CType(frmUser.FindControl("lblStatus"), Label)

      Dim lblVessel As Label = CType(frmUser.FindControl("lblVessel"), Label)
      Dim lblOutstandingPayableReport As Label = CType(frmUser.FindControl("lblOutstandingPayableReport"), Label)
      Dim lblShipmentSupplier As Label = CType(frmUser.FindControl("lblShipmentSupplier"), Label)
      Dim lblICOFPositionReport As Label = CType(frmUser.FindControl("lblICOFPositionReport"), Label)
      Dim lblShipmentImportExport As Label = CType(frmUser.FindControl("lblShipmentImportExport"), Label)
      Dim lblLoanPositionReport As Label = CType(frmUser.FindControl("lblLoanPositionReport"), Label)
      Dim lblProvisionalInvoice As Label = CType(frmUser.FindControl("lblProvisionalInvoice"), Label)
      Dim lblMonthlyShipmentPL As Label = CType(frmUser.FindControl("lblMonthlyShipmentPL"), Label)
      Dim lblFinalInvoice As Label = CType(frmUser.FindControl("lblFinalInvoice"), Label)
      Dim lblDailyTransactionReport As Label = CType(frmUser.FindControl("lblDailyTransactionReport"), Label)
      Dim lblTRDetails As Label = CType(frmUser.FindControl("lblTRDetails"), Label)
      Dim lblPurchasesReport As Label = CType(frmUser.FindControl("lblPurchasesReport"), Label)
      Dim lblTRRedemption As Label = CType(frmUser.FindControl("lblTRRedemption"), Label)
      Dim lblMonthlyExportReport As Label = CType(frmUser.FindControl("lblMonthlyExportReport"), Label)
      Dim lblExportSettlement As Label = CType(frmUser.FindControl("lblExportSettlement"), Label)
      Dim lblLCNegoBankReport As Label = CType(frmUser.FindControl("lblLCNegoBankReport"), Label)
      Dim lblBrokerSettlement As Label = CType(frmUser.FindControl("lblBrokerSettlement"), Label)
      Dim lblExternal As Label = CType(frmUser.FindControl("lblExternal"), Label)
      Dim lblReverseTR As Label = CType(frmUser.FindControl("lblReverseTR"), Label)
      Dim lblClaimBillEdit As Label = CType(frmUser.FindControl("lblClaimBillEdit"), Label)
      Dim lblBankMaster As Label = CType(frmUser.FindControl("lblBankMaster"), Label)
      Dim lblClaimBillVerify As Label = CType(frmUser.FindControl("lblClaimBillVerify"), Label)
      Dim lblUserAccount As Label = CType(frmUser.FindControl("lblUserAccount"), Label)
      Dim lblBudgetedFreightReport As Label = CType(frmUser.FindControl("lblBudgetedFreightReport"), Label)
      Dim lblShipmentSchedule As Label = CType(frmUser.FindControl("lblShipmentSchedule"), Label)
      Dim lblInsuranceReport As Label = CType(frmUser.FindControl("lblInsuranceReport"), Label)
      Dim lblShipmentSchedule3Columns As Label = CType(frmUser.FindControl("lblShipmentSchedule3Columns"), Label)
      Dim lblShortWeightClaimReport As Label = CType(frmUser.FindControl("lblShortWeightClaimReport"), Label)
      Dim lblOutstandingReceivableReport As Label = CType(frmUser.FindControl("lblOutstandingReceivableReport"), Label)
      Dim lblImportSupplier As Label = CType(frmUser.FindControl("lblImportSupplier"), Label)
      Dim lblSIKOFReceipt As Label = CType(frmUser.FindControl("lblSIKOFReceipt"), Label)
      Dim lblMasterData As Label = CType(frmUser.FindControl("lblMasterData"), Label)
      Dim lblEffectiveDate As Label = CType(frmUser.FindControl("lblEffectiveDate"), Label)
      Dim lblRemarks As Label = CType(frmUser.FindControl("lblRemarks"), Label)

      Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
      Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
      Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)
      Dim btnCloseUser As Button = CType(frmUser.FindControl("btnCloseUser"), Button)
      Dim btnHelp As Button = CType(frmUser.FindControl("btnHelp"), Button)

      Dim rfvUserName As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserName"), RequiredFieldValidator)
      Dim rfvEmail As RequiredFieldValidator = CType(frmUser.FindControl("rfvEmail"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
      Dim rfvDepartment As RequiredFieldValidator = CType(frmUser.FindControl("rfvDepartment"), RequiredFieldValidator)
      Dim cvDepartment As CustomValidator = CType(frmUser.FindControl("cvDepartment"), CustomValidator)
      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
      Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

      '--- Set Language
      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = Resources.Caption.ScreenSystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry

      lblUserID.Text = Resources.Caption.UserID
      lblUserName.Text = Resources.Caption.UserName
      lblEmail.Text = Resources.Caption.Email
      lblEmployeeID.Text = Resources.Caption.EmployeeID
      lblStatus.Text = Resources.Caption.Status
      lblDepartment.Text = Resources.FPSCaption.Department

      lblVessel.Text = Resources.FPSCaption.Vessel
      lblOutstandingPayableReport.Text = Resources.FPSCaption.OutstandingPayableReport
      lblShipmentSupplier.Text = Resources.FPSCaption.ShipmentSupplier
      lblICOFPositionReport.Text = Resources.FPSCaption.ICOFPositionReport
      lblShipmentImportExport.Text = Resources.FPSCaption.ShipmentImportExport
      lblLoanPositionReport.Text = Resources.FPSCaption.LoanPositionReport
      lblProvisionalInvoice.Text = Resources.FPSCaption.ProvisionalInvoice
      lblMonthlyShipmentPL.Text = Resources.FPSCaption.MonthlyShipmentPL
      lblFinalInvoice.Text = Resources.FPSCaption.FinalInvoice
      lblDailyTransactionReport.Text = Resources.FPSCaption.DailyTransactionReport
      lblTRDetails.Text = Resources.FPSCaption.TRDetails
      lblPurchasesReport.Text = Resources.FPSCaption.PurchasesReport
      lblTRRedemption.Text = Resources.FPSCaption.TRRedemption
      lblMonthlyExportReport.Text = Resources.FPSCaption.MonthlyExportReport
      lblExportSettlement.Text = Resources.FPSCaption.ExportSettlement
      lblLCNegoBankReport.Text = Resources.FPSCaption.LCNegoBankReport
      lblBrokerSettlement.Text = Resources.FPSCaption.BrokerSettlement
      lblExternal.Text = Resources.FPSCaption.External
      lblReverseTR.Text = Resources.FPSCaption.ReverseTR
      lblClaimBillEdit.Text = Resources.FPSCaption.ClaimBillEdit
      lblBankMaster.Text = Resources.FPSCaption.BankMaster
      lblClaimBillVerify.Text = Resources.FPSCaption.ClaimBillVerify
      lblUserAccount.Text = Resources.FPSCaption.UserAccount
      lblBudgetedFreightReport.Text = Resources.FPSCaption.BudgetedFreightReport
      lblShipmentSchedule.Text = Resources.FPSCaption.ShipmentSchedule
      lblInsuranceReport.Text = Resources.FPSCaption.InsuranceReport
      lblShipmentSchedule3Columns.Text = Resources.FPSCaption.ShipmentSchedule3Columns
      lblShortWeightClaimReport.Text = Resources.FPSCaption.ShortWeightClaimReport
      lblOutstandingReceivableReport.Text = Resources.FPSCaption.OutstandingReceivableReport
      lblImportSupplier.Text = Resources.FPSCaption.ImportSupplier
      lblSIKOFReceipt.Text = Resources.FPSCaption.SIKOFReceipt
      lblMasterData.Text = Resources.FPSCaption.MasterData
      If lblEffectiveDate IsNot Nothing Then lblEffectiveDate.Text = Resources.Caption.RequestEffectiveDate
      If lblRemarks IsNot Nothing Then lblRemarks.Text = Resources.Caption.Remarks

      btnSaveUser.Text = Resources.Caption.ButtonSaveAsDraft
      btnSaveNewUser.Text = Resources.Caption.ButtonSaveNew
      btnCloseUser.Text = Resources.Caption.ButtonClose
      btnSubmit.Text = Resources.Caption.ButtonSubmit
      btnHelp.Text = Resources.Caption.ButtonHelp

      If btnSubmit IsNot Nothing Then btnSubmit.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSubmit, Nothing) + ";")

      If btnSaveUser IsNot Nothing Then btnSaveUser.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSaveUser, Nothing) + ";")

      rfvUserName.ErrorMessage = Resources.Message.UserNameRequired
      rfvEmail.ErrorMessage = Resources.Message.EmailRequired
      revEmail.ErrorMessage = Resources.Message.RegularExpressionValidatorEmail
      rfvDepartment.ErrorMessage = Resources.FPSMessage.DepartmentRequired
      cvDepartment.ErrorMessage = Resources.FPSMessage.DepartmentInvalid
      revRemarks.ErrorMessage = Resources.Message.InvalidRemarks

       txtCompanyCode.Value = GeneralManager.GetCurrentCompanyCode
      If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim lblRequestID As Label = CType(frmUser.FindControl("lblRequestID"), Label)
        Dim lblRequestDate As Label = CType(frmUser.FindControl("lblRequestDate"), Label)
        Dim lblApprovalRequesterBy As Label = CType(frmUser.FindControl("lblApprovalRequesterBy"), Label)
        Dim lblApprovalStatus As Label = CType(frmUser.FindControl("lblApprovalStatus"), Label)
        Dim lblApprover1ByName As Label = CType(frmUser.FindControl("lblApprover1ByName"), Label)
        Dim lblApprover1Remark As Label = CType(frmUser.FindControl("lblApprover1Remark"), Label)
        Dim lblApprover1Date As Label = CType(frmUser.FindControl("lblApprover1Date"), Label)
        Dim lblApprover2ByName As Label = CType(frmUser.FindControl("lblApprover2ByName"), Label)
        Dim lblApprover2Remark As Label = CType(frmUser.FindControl("lblApprover2Remark"), Label)
        Dim lblApprover2Date As Label = CType(frmUser.FindControl("lblApprover2Date"), Label)
        Dim lblHODApproverByName As Label = CType(frmUser.FindControl("lblHODApproverByName"), Label)
        Dim lblHODApproverRemark As Label = CType(frmUser.FindControl("lblHODApproverRemark"), Label)
        Dim lblHODApproverDate As Label = CType(frmUser.FindControl("lblHODApproverDate"), Label)
        Dim lblApprovalInformation As Label = CType(frmUser.FindControl("lblApprovalInformation"), Label)
        Dim lblMasterApprovalSettings As Label = CType(frmUser.FindControl("lblMasterApprovalSettings"), Label)
        Dim lblApprovalCondition As Label = CType(frmUser.FindControl("lblApprovalCondition"), Label)
        Dim lblApprover1ID As Label = CType(frmUser.FindControl("lblApprover1ID"), Label)
        Dim lblApprover2ID As Label = CType(frmUser.FindControl("lblApprover2ID"), Label)
        Dim lblHODApproverID As Label = CType(frmUser.FindControl("lblHODApproverID"), Label)

        Dim btnAcknowledge As Button = CType(frmUser.FindControl("btnAcknowledge"), Button)
        Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)
        Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
        Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)
        Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)
        Dim btnDeleteUserOK As Button = CType(frmUser.FindControl("btnDeleteUserOK"), Button)
        Dim btnDeleteUserCancel As Button = CType(frmUser.FindControl("btnDeleteUserCancel"), Button)
        Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)
        Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)
        Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
        Dim btnResetPasswordOK As Button = CType(frmUser.FindControl("btnResetPasswordOK"), Button)
        Dim btnResetPasswordCancel As Button = CType(frmUser.FindControl("btnResetPasswordCancel"), Button)
        Dim btnResetDoneOK As Button = CType(frmUser.FindControl("btnResetDoneOK"), Button)
        Dim btnReactivateUserOK As Button = CType(frmUser.FindControl("btnReactivateUserOK"), Button)
        Dim btnReactivateUserCancel As Button = CType(frmUser.FindControl("btnReactivateUserCancel"), Button)
        Dim lblDeleteUserTitle As Label = CType(frmUser.FindControl("lblDeleteUserTitle"), Label)
        Dim lblResetPasswordTitle As Label = CType(frmUser.FindControl("lblResetPasswordTitle"), Label)
        Dim lblResetPasswordDoneTitle As Label = CType(frmUser.FindControl("lblResetPasswordDoneTitle"), Label)
        Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)
        Dim lblReactivateUserTitle As Label = CType(frmUser.FindControl("lblReactivateUserTitle"), Label)
        Dim litDeleteUserConfirmation As Literal = CType(frmUser.FindControl("litDeleteUserConfirmation"), Literal)
        Dim litResetPasswordConfirmation As Literal = CType(frmUser.FindControl("litResetPasswordConfirmation"), Literal)
        Dim litResetPasswordDone As Literal = CType(frmUser.FindControl("litResetPasswordDone"), Literal)
        Dim litReactivateUserConfirmation As Literal = CType(frmUser.FindControl("litReactivateUserConfirmation"), Literal)

        If btnSubmit IsNot Nothing Then btnSubmit.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSubmit, Nothing) + ";")

        '--- Approval Info 
        Dim LblHODApprovalInfo As Label = CType(frmUser.FindControl("LblHODApprovalInfo"), Label)
        Dim lblAppOwnerInfo As Label = CType(frmUser.FindControl("lblAppOwnerInfo"), Label)
        LblHODApprovalInfo.Text = Resources.Caption.ApproverHODInfo
        lblAppOwnerInfo.Text = Resources.Caption.ApproverHODInfo

        '--- Set Language
        lblRequestID.Text = Resources.Caption.RequestID
        lblRequestDate.Text = Resources.Caption.RequestDate
        lblApprovalRequesterBy.Text = Resources.Caption.RequesterBy
        lblApprovalStatus.Text = Resources.Caption.ApprovalStatus
        lblHODApproverByName.Text = Resources.Caption.ApproverHODApproval
        lblHODApproverRemark.Text = Resources.Caption.ApproverHODRemark
        lblHODApproverDate.Text = Resources.Caption.ApproverHODDate
        lblApprover1ByName.Text = Resources.Caption.Approver1Approval
        lblApprover1Remark.Text = Resources.Caption.Approver1Remark
        lblApprover1Date.Text = Resources.Caption.Approver1Date
        lblApprover2ByName.Text = Resources.Caption.Approver2Approval
        lblApprover2Remark.Text = Resources.Caption.Approver2Remark
        lblApprover2Date.Text = Resources.Caption.Approver2Date
        lblApprovalInformation.Text = Resources.Caption.ApprovalInformation
        lblMasterApprovalSettings.Text = Resources.Caption.MasterApprovalSettings
        lblApprovalCondition.Text = Resources.Caption.ApprovalCondition
        lblApprover1ID.Text = Resources.Caption.Approver1
        lblApprover2ID.Text = Resources.Caption.Approver2
        lblHODApproverID.Text = Resources.Caption.HOD

        btnAcknowledge.Text = Resources.Caption.Acknowledge
        btnReactivateUser.Text = Resources.Caption.ButtonReactivateUser
        btnCopyProfile.Text = Resources.Caption.ScreenCopyProfile
        If Request.QueryString("sourceTable") = "" Then
          btnDeleteUser.Text = Resources.Caption.ButtonInactive
        Else
          btnDeleteUser.Text = Resources.Caption.ButtonDelete
        End If
        btnAddNewUser.Text = Resources.Caption.ButtonAddNew
        btnDeleteUserOK.Text = Resources.Caption.ButtonOK
        btnDeleteUserCancel.Text = Resources.Caption.ButtonCancel
        btnAuditUser.Text = Resources.Caption.ButtonAudit
        btnPrintUser.Text = Resources.Caption.ButtonPrint
        btnResetPassword.Text = Resources.Caption.ButtonResetPassword
        btnResetPasswordOK.Text = Resources.Caption.ButtonOK
        btnResetPasswordCancel.Text = Resources.Caption.ButtonCancel
        btnResetDoneOK.Text = Resources.Caption.ButtonOK
        btnReactivateUserOK.Text = Resources.Caption.ButtonOK
        btnReactivateUserCancel.Text = Resources.Caption.ButtonCancel
        lblDeleteUserTitle.Text = Resources.Caption.Confirmation
        lblResetPasswordTitle.Text = Resources.Caption.Confirmation
        lblResetPasswordDoneTitle.Text = Resources.Caption.Information
        lblReactivateUserTitle.Text = Resources.Caption.Confirmation


        'lblUserPassword.Text = Resources.Message.UserPassword
        If Request.QueryString("sourceTable") = "" Then
          litDeleteUserConfirmation.Text = Resources.Message.InactiveConfirmation
        Else
          litDeleteUserConfirmation.Text = Resources.Message.DeleteConfirmation
        End If
        litResetPasswordConfirmation.Text = Resources.Message.ResetPasswordConfirmation
        litResetPasswordDone.Text = Resources.Message.ResetPasswordCompletion
        litReactivateUserConfirmation.Text = Resources.Message.ReactivateUserConfirmation

      Else '--- NEW
        Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
        Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
        Dim lblSameAccess As Label = CType(frmUser.FindControl("lblSameAccess"), Label)

        rfvUserID.ErrorMessage = Resources.Message.UserIDRequired
        revUserID.ErrorMessage = Resources.Message.RegularExpressionValidatorURL
        lblSameAccess.Text = Resources.Caption.SameAccessAs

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

    If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(blnEditMode) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeUserButton()
      Call CheckRestriction_EditMode_AddNewUserButton()
      Call CheckRestriction_EditMode_AuditUserButton()
      Call CheckRestriction_EditMode_PrintUserButton()
      Call CheckRestriction_EditMode_ResetPasswordUserButton()
      Call CheckRestriction_EditMode_UserPasswordAccess()
      Call CheckRestriction_EditMode_ReactivateUserButton()
      Call CheckRestriction_EditMode_CopyProfileButton()
      Call CheckRestriction_EditMode_SubmitUserButton()

      If (blnEditMode) Then
        Call CheckLockedRecord()
      End If

    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()

    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim cexEffectiveDate As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexEffectiveDate"), AjaxControlToolkit.CalendarExtender)
    cexEffectiveDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
    If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)

      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

      '--- Set expression
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig

      Dim lblPageTitle As Label = CType(frmUser.FindControl("lblPageTitle"), Label)

      Dim pnlAdditionalField As Panel = CType(frmUser.FindControl("pnlAdditionalField"), Panel)
      If lblPageTitle.Text.Contains("Other") Then
        pnlAdditionalField.Visible = False
      Else
        pnlAdditionalField.Visible = True
      End If
      SetLimitedAdminAccess()
      If txtEffectiveDate.Text = "" Then
        txtEffectiveDate.Text = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
        txtEffectiveTime.Text = "09:00"
      End If

      Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
      Dim udcRequestStatus As controls_RequestStatus = CType(frmUser.FindControl("udcRequestStatus"), controls_RequestStatus)
      udcRequestStatus.Request_SysNo = txtRequestID.Text
      udcRequestStatus.Request_Category = "SYSTEM"

     
    Else '--- NEW

      '--- Control Declarations
      Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
      Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
      Dim revEmployeeID As RegularExpressionValidator = CType(frmUser.FindControl("revEmployeeID"), RegularExpressionValidator)
      Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
      Dim txtOrgStructDept As HiddenField = CType(frmUser.FindControl("txtOrgStructDept"), HiddenField)

      Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)

      '--- Set expression
      revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
      revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig


      Dim lblPageTitle As Label = CType(frmUser.FindControl("lblPageTitle"), Label)

      Dim pnlAdditionalField As Panel = CType(frmUser.FindControl("pnlAdditionalField"), Panel)
      If lblPageTitle.Text.Contains("Other") Then
        pnlAdditionalField.Visible = False
      Else
        pnlAdditionalField.Visible = True
      End If
      SetLimitedAdminAccess()

      If Not Page.IsPostBack Then

        gppUser.TargetControlID = txtSelectedUserID.ClientID
      End If

      If Request.QueryString("eid") IsNot Nothing Then
        If Request.QueryString("eid") <> "" Then
          txtSelectedUserID.Value = Request.QueryString("eid")
          Dim objMessage As MessageObject = New MessageObject
          Dim objEmployee As Employee = EmployeeManager.GetEmployee(Request.QueryString("eid"), objMessage)
          Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(Request.QueryString("eid"), objMessage, "")

          If objEmployee.Joined_Date <> "" Then
            Dim dtJoinedDate As Date = Date.Now
            If IsDate(objEmployee.Joined_Date) = True Then
              dtJoinedDate = CDate(objEmployee.Joined_Date)
            End If

            If DateDiff(DateInterval.Day, dtJoinedDate, Date.Today) < 0 Then
              txtEffectiveDate.Text = objEmployee.Joined_Date
            Else
              txtEffectiveDate.Text = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            End If
            txtEffectiveTime.Text = "09:00"
          End If

          gppUser.SelectedCode = objEmployee.Employee_ID
          gppUser.SelectedDescription = objEmployee.Employee_Name
          If lstEmployeeEmail.Count > 0 Then
            gppUser.SelectedEmail = lstEmployeeEmail.Item(0).Email
          End If
          txtOrgStructDept.Value = objEmployee.OrgStruct_Code & objEmployee.Department_Code
          txtSelectedUserID_OnValueChanged()
          gppUser.Button_Visible = False

        End If

      End If
    End If
    If GeneralManager.GetEditUserInfo = "FALSE" Then
      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
      Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
      Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
      txtUserID.ReadOnly = True
      txtUserID.CssClass = "cssTextBoxReadOnly"
      txtUserName.ReadOnly = True
      txtUserName.CssClass = "cssTextBoxReadOnly"
      txtEmail.ReadOnly = True
      txtEmail.CssClass = "cssTextBoxReadOnly"
    End If

    SaveInitialData()

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmUser_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUser.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Status_User") = lstStatusCode.SelectedValue
    e.Values("System_Code") = Request.QueryString("t")
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    ' If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
    e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable

    'Else
    'e.Values("Source_Table_Type") = ""
    'End If

  End Sub

  Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUser.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Status_User") = lstStatusCode.SelectedValue
    e.NewValues("System_Code") = Request.QueryString("t")
    e.NewValues("Company_Code") = GeneralManager.GetCurrentCompanyCode
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.NewValues("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.NewValues("Source_Table_Type") = ""
    End If

  End Sub

  Protected Sub frmUser_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmUser.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmUser.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("System_Code") = Request.QueryString("t")
    e.Keys("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Keys("User_ID") = txtUserID.Text
    e.Keys("Section_ID") = txtSectionID.Value
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.Keys("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.Keys("Source_Table_Type") = ""
    End If
  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmUser_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmUser.ItemInserted

    GeneralManager.PreservedInsertedData(frmUser, e)

  End Sub

  Protected Sub frmUser_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmUser.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmUser, e)

  End Sub

  Protected Sub dtsUser_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUser.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
      Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
      Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
      Dim dteEffective As Date = Date.Now

      Dim objMessage As MessageObject = Nothing
      Dim strTransType As String = String.Empty
      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUser_Click()
      Else
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
        If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
          'ApprovalManager.TransferEffectiveUser(True, objMessage)
          ApprovalManager.TransferFPSUsers(objSystemAccess, "", objMessage)
          ReloadPage("")
          'BackToRequestList()
        Else
          ReloadPage(GeneralManager.GetTemporaryTable)
          'BackToRequestList()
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

  Protected Sub dtsUser_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUser.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
      Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
      Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
      Dim dteEffective As Date = Date.Now
      Dim objMessage As MessageObject = Nothing
      Dim strTransType As String = String.Empty
      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUser_Click()
      Else
        btnLockModeUser_Click()
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
        If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
          'ApprovalManager.TransferEffectiveUser(True, objMessage)
          ApprovalManager.TransferFPSUsers(objSystemAccess, "", objMessage)
          ReloadPage("")
          'BackToRequestList()
        Else
          ReloadPage(GeneralManager.GetTemporaryTable)
          'BackToRequestList()
        End If
      End If
    Else
      'Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsUser_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUser.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToRequestList()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsUser_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUser.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseUser_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewUser_Click()
    Response.Redirect("FPSUserEntry.aspx?t=" & Request.QueryString("t"))
  End Sub



  Protected Sub btnLockModeUser_Click()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)

    If (btnLockModeUser.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewUserButton()
      Call CheckRestriction_EditMode_AuditUserButton()
      Call CheckRestriction_EditMode_PrintUserButton()
      frmUser.DataBind()
      Dim pnlApproval As Panel = CType(frmUser.FindControl("pnlApproval"), Panel)
      Dim pnlRequestID As Panel = CType(frmUser.FindControl("pnlRequestID"), Panel)
      If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
        pnlApproval.Visible = True
        pnlRequestID.Visible = True
        SetHiddenButton(True)
      Else
        pnlApproval.Visible = False
        pnlRequestID.Visible = False
        SetHiddenButton(False)
      End If
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveUserButton()
      Call CheckRestriction_EditMode_SaveNewUserButton()
      Call CheckRestriction_EditMode_DeleteUserButton()
    End If

  End Sub

  Protected Sub btnAuditUser_Click()

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    Response.Redirect("FPSUserAudit.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnCopyProfile_Click()

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    Response.Redirect("FPSUserCopyProfile.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnReactivateUser_Click()
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    Dim objFPS As FPS = New FPS()
    objFPS = FPSManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)
    objFPS.System_Code = Request.QueryString("t")
    objFPS.User_ID = txtUserID.Text
    objFPS.Status_User = lstStatusCode.SelectedValue
    objFPS.Company_Code = GeneralManager.GetCurrentCompanyCode
    If txtEffectiveDate.Text <> "" Then
      objFPS.Effective_Date = txtEffectiveDate.Text
      objFPS.Effective_Time = txtEffectiveTime.Text
    Else
      objFPS.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objFPS.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objFPS.Request_Remarks = txtRemarks.Text
    objMessage = FPSManager.ReactivateUser(objFPS)

    If (objMessage.MsgCode = "") Then '--- Check For Error      
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      Dim strTransType As String = String.Empty
      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If
      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferFPSUsers(objSystemAccess, "", objMessage)
        ReloadPage("")
      Else
        ReloadPage(GeneralManager.GetTemporaryTable)
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    End If

  End Sub

  Protected Sub btnDeleteUser_Click()
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim lstVessel As DropDownList = CType(frmUser.FindControl("lstVessel"), DropDownList)
    Dim lstOutstandingPayableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingPayableReport"), DropDownList)
    Dim lstShipmentSupplier As DropDownList = CType(frmUser.FindControl("lstShipmentSupplier"), DropDownList)
    Dim lstICOFPositionReport As DropDownList = CType(frmUser.FindControl("lstICOFPositionReport"), DropDownList)
    Dim lstShipmentImportExport As DropDownList = CType(frmUser.FindControl("lstShipmentImportExport"), DropDownList)
    Dim lstLoanPositionReport As DropDownList = CType(frmUser.FindControl("lstLoanPositionReport"), DropDownList)
    Dim lstProvisionalInvoice As DropDownList = CType(frmUser.FindControl("lstProvisionalInvoice"), DropDownList)
    Dim lstMonthlyShipmentPL As DropDownList = CType(frmUser.FindControl("lstMonthlyShipmentPL"), DropDownList)
    Dim lstFinalInvoice As DropDownList = CType(frmUser.FindControl("lstFinalInvoice"), DropDownList)
    Dim lstDailyTransactionReport As DropDownList = CType(frmUser.FindControl("lstDailyTransactionReport"), DropDownList)
    Dim lstTRDetails As DropDownList = CType(frmUser.FindControl("lstTRDetails"), DropDownList)
    Dim lstPurchasesReport As DropDownList = CType(frmUser.FindControl("lstPurchasesReport"), DropDownList)
    Dim lstTRRedemption As DropDownList = CType(frmUser.FindControl("lstTRRedemption"), DropDownList)
    Dim lstMonthlyExportReport As DropDownList = CType(frmUser.FindControl("lstMonthlyExportReport"), DropDownList)
    Dim lstExportSettlement As DropDownList = CType(frmUser.FindControl("lstExportSettlement"), DropDownList)
    Dim lstLCNegoBankReport As DropDownList = CType(frmUser.FindControl("lstLCNegoBankReport"), DropDownList)
    Dim lstBrokerSettlement As DropDownList = CType(frmUser.FindControl("lstBrokerSettlement"), DropDownList)
    Dim lstExternal As DropDownList = CType(frmUser.FindControl("lstExternal"), DropDownList)
    Dim lstReverseTR As DropDownList = CType(frmUser.FindControl("lstReverseTR"), DropDownList)
    Dim lstClaimBillEdit As DropDownList = CType(frmUser.FindControl("lstClaimBillEdit"), DropDownList)
    Dim lstBankMaster As DropDownList = CType(frmUser.FindControl("lstBankMaster"), DropDownList)
    Dim lstClaimBillVerify As DropDownList = CType(frmUser.FindControl("lstClaimBillVerify"), DropDownList)
    Dim lstUserAccount As DropDownList = CType(frmUser.FindControl("lstUserAccount"), DropDownList)
    Dim lstBudgetedFreightReport As DropDownList = CType(frmUser.FindControl("lstBudgetedFreightReport"), DropDownList)
    Dim lstShipmentSchedule As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule"), DropDownList)
    Dim lstInsuranceReport As DropDownList = CType(frmUser.FindControl("lstInsuranceReport"), DropDownList)
    Dim lstShipmentSchedule3Columns As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule3Columns"), DropDownList)
    Dim lstShortWeightClaimReport As DropDownList = CType(frmUser.FindControl("lstShortWeightClaimReport"), DropDownList)
    Dim lstOutstandingReceivableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingReceivableReport"), DropDownList)
    Dim lstImportSupplier As DropDownList = CType(frmUser.FindControl("lstImportSupplier"), DropDownList)
    Dim lstSIKOFReceipt As DropDownList = CType(frmUser.FindControl("lstSIKOFReceipt"), DropDownList)
    Dim lstMasterData As DropDownList = CType(frmUser.FindControl("lstMasterData"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    Dim objFPS As FPS = New FPS()
    If Request.QueryString("sourceTable") <> GeneralManager.GetTemporaryTable Then
      Dim objFPSTemp As FPS = New FPS()
      objFPSTemp = FPSManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
      If Not objFPSTemp Is Nothing Then
        If objFPSTemp.User_ID <> "" Then
          ShowPopupMessage(Resources.Message.DuplicationRecordTemp, "W")
          Exit Sub
        End If
      End If
    End If
    objFPS.System_Code = Request.QueryString("t")
    objFPS.User_ID = txtUserID.Text
    objFPS.User_Name = txtUserName.Text
    objFPS.Department = txtDepartment.Text
    objFPS.Email = txtEmail.Text
    objFPS.Employee_ID = txtEmployeeID.Text
    objFPS.Status_User = lstStatusCode.SelectedValue
    objFPS.Vessel = lstVessel.SelectedValue
    objFPS.Outstanding_Payable_Report = lstOutstandingPayableReport.SelectedValue
    objFPS.Shipment_Supplier = lstShipmentSupplier.SelectedValue
    objFPS.ICOF_Position_Report = lstICOFPositionReport.SelectedValue
    objFPS.Shipment_Import_Export = lstShipmentImportExport.SelectedValue
    objFPS.Loan_Position_Report = lstLoanPositionReport.SelectedValue
    objFPS.Provisional_Invoice = lstProvisionalInvoice.SelectedValue
    objFPS.Monthly_Shipment_PL = lstMonthlyShipmentPL.SelectedValue
    objFPS.Final_Invoice = lstFinalInvoice.SelectedValue
    objFPS.Daily_Transaction_Report = lstDailyTransactionReport.SelectedValue
    objFPS.TR_Details = lstTRDetails.SelectedValue
    objFPS.Purchases_Report = lstPurchasesReport.SelectedValue
    objFPS.TR_Redemption = lstTRRedemption.SelectedValue
    objFPS.Monthly_Export_Report = lstMonthlyExportReport.SelectedValue
    objFPS.Export_Settlement = lstExportSettlement.SelectedValue
    objFPS.LC_Nego_Bank_Report = lstLCNegoBankReport.SelectedValue
    objFPS.Broker_Settlement = lstBrokerSettlement.SelectedValue
    objFPS.Gold_Hill = lstExternal.SelectedValue
    objFPS.Reverse_TR = lstReverseTR.SelectedValue
    objFPS.Claim_Bill_Edit = lstClaimBillEdit.SelectedValue
    objFPS.Bank_Master = lstBankMaster.SelectedValue
    objFPS.Claim_Bill_Verify = lstClaimBillVerify.SelectedValue
    objFPS.User_Account = lstUserAccount.SelectedValue
    objFPS.Budgeted_Freight_Report = lstBudgetedFreightReport.SelectedValue
    objFPS.Shipment_Schedule = lstShipmentSchedule.SelectedValue
    objFPS.Insurance_Report = lstInsuranceReport.SelectedValue
    objFPS.Shipment_Schedule_3_Columns = lstShipmentSchedule3Columns.SelectedValue
    objFPS.Short_Weight_Claim_Report = lstShortWeightClaimReport.SelectedValue
    objFPS.Outstanding_Receivable_Report = lstOutstandingReceivableReport.SelectedValue
    objFPS.Import_Supplier = lstImportSupplier.SelectedValue
    objFPS.SIKOF_Receipt = lstImportSupplier.SelectedValue
    objFPS.Master_Data = lstMasterData.SelectedValue
    objFPS.Company_Code = GeneralManager.GetCurrentCompanyCode
    objFPS.Section_ID = UserManager.GetUserObjectProperty().Section_ID
    If txtEffectiveDate.Text <> "" Then
      objFPS.Effective_Date = txtEffectiveDate.Text
      objFPS.Effective_Time = txtEffectiveTime.Text
    Else
      objFPS.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objFPS.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
    objFPS.Request_Remarks = txtRemarks.Text
    objMessage = FPSManager.DeleteUser(objFPS, False)

    If (objMessage.MsgCode = "") Then '--- Check For Error      
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferFPSUsers(objSystemAccess, "", objMessage)
      End If
      If Request.QueryString("sourceTable") = "" Then
        'ReloadPage(GeneralManager.GetTemporaryTable)
        BackToRequestList()
      Else
        BackToRequestList()
      End If
    Else
      If (objMessage.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      End If
    End If


  End Sub

  Protected Sub btnResetPassword_Click()

    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim strPassword As String = FPSManager.ResetUserPassword(Request.QueryString("t"), "", txtUserID.Text, objMessage, True)

    If (objMessage.MsgCode <> "") Then
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

    '--- From the first modal popup button onclick event open the second modalPopup 
    'Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)
    'lblUserPassword.Text = Replace(Resources.Message.UserPassword, "<Password>", strPassword)

    Dim mpeResetDone As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("mpeResetDone"), AjaxControlToolkit.ModalPopupExtender)
    mpeResetDone.Show()

  End Sub

  Protected Sub btnAcknowledge_Click()
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim lstVessel As DropDownList = CType(frmUser.FindControl("lstVessel"), DropDownList)
    Dim lstOutstandingPayableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingPayableReport"), DropDownList)
    Dim lstShipmentSupplier As DropDownList = CType(frmUser.FindControl("lstShipmentSupplier"), DropDownList)
    Dim lstICOFPositionReport As DropDownList = CType(frmUser.FindControl("lstICOFPositionReport"), DropDownList)
    Dim lstShipmentImportExport As DropDownList = CType(frmUser.FindControl("lstShipmentImportExport"), DropDownList)
    Dim lstLoanPositionReport As DropDownList = CType(frmUser.FindControl("lstLoanPositionReport"), DropDownList)
    Dim lstProvisionalInvoice As DropDownList = CType(frmUser.FindControl("lstProvisionalInvoice"), DropDownList)
    Dim lstMonthlyShipmentPL As DropDownList = CType(frmUser.FindControl("lstMonthlyShipmentPL"), DropDownList)
    Dim lstFinalInvoice As DropDownList = CType(frmUser.FindControl("lstFinalInvoice"), DropDownList)
    Dim lstDailyTransactionReport As DropDownList = CType(frmUser.FindControl("lstDailyTransactionReport"), DropDownList)
    Dim lstTRDetails As DropDownList = CType(frmUser.FindControl("lstTRDetails"), DropDownList)
    Dim lstPurchasesReport As DropDownList = CType(frmUser.FindControl("lstPurchasesReport"), DropDownList)
    Dim lstTRRedemption As DropDownList = CType(frmUser.FindControl("lstTRRedemption"), DropDownList)
    Dim lstMonthlyExportReport As DropDownList = CType(frmUser.FindControl("lstMonthlyExportReport"), DropDownList)
    Dim lstExportSettlement As DropDownList = CType(frmUser.FindControl("lstExportSettlement"), DropDownList)
    Dim lstLCNegoBankReport As DropDownList = CType(frmUser.FindControl("lstLCNegoBankReport"), DropDownList)
    Dim lstBrokerSettlement As DropDownList = CType(frmUser.FindControl("lstBrokerSettlement"), DropDownList)
    Dim lstExternal As DropDownList = CType(frmUser.FindControl("lstExternal"), DropDownList)
    Dim lstReverseTR As DropDownList = CType(frmUser.FindControl("lstReverseTR"), DropDownList)
    Dim lstClaimBillEdit As DropDownList = CType(frmUser.FindControl("lstClaimBillEdit"), DropDownList)
    Dim lstBankMaster As DropDownList = CType(frmUser.FindControl("lstBankMaster"), DropDownList)
    Dim lstClaimBillVerify As DropDownList = CType(frmUser.FindControl("lstClaimBillVerify"), DropDownList)
    Dim lstUserAccount As DropDownList = CType(frmUser.FindControl("lstUserAccount"), DropDownList)
    Dim lstBudgetedFreightReport As DropDownList = CType(frmUser.FindControl("lstBudgetedFreightReport"), DropDownList)
    Dim lstShipmentSchedule As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule"), DropDownList)
    Dim lstInsuranceReport As DropDownList = CType(frmUser.FindControl("lstInsuranceReport"), DropDownList)
    Dim lstShipmentSchedule3Columns As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule3Columns"), DropDownList)
    Dim lstShortWeightClaimReport As DropDownList = CType(frmUser.FindControl("lstShortWeightClaimReport"), DropDownList)
    Dim lstOutstandingReceivableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingReceivableReport"), DropDownList)
    Dim lstImportSupplier As DropDownList = CType(frmUser.FindControl("lstImportSupplier"), DropDownList)
    Dim lstSIKOFReceipt As DropDownList = CType(frmUser.FindControl("lstSIKOFReceipt"), DropDownList)
    Dim lstMasterData As DropDownList = CType(frmUser.FindControl("lstMasterData"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim objFPS As FPS = New FPS
    objFPS.System_Code = Request.QueryString("t")
    objFPS.User_ID = txtUserID.Text
    objFPS.User_Name = txtUserName.Text
    objFPS.Department = txtDepartment.Text
    objFPS.Email = txtEmail.Text
    objFPS.Employee_ID = txtEmployeeID.Text
    objFPS.Status_User = lstStatusCode.SelectedValue
    objFPS.Vessel = lstVessel.SelectedValue
    objFPS.Outstanding_Payable_Report = lstOutstandingPayableReport.SelectedValue
    objFPS.Shipment_Supplier = lstShipmentSupplier.SelectedValue
    objFPS.ICOF_Position_Report = lstICOFPositionReport.SelectedValue
    objFPS.Shipment_Import_Export = lstShipmentImportExport.SelectedValue
    objFPS.Loan_Position_Report = lstLoanPositionReport.SelectedValue
    objFPS.Provisional_Invoice = lstProvisionalInvoice.SelectedValue
    objFPS.Monthly_Shipment_PL = lstMonthlyShipmentPL.SelectedValue
    objFPS.Final_Invoice = lstFinalInvoice.SelectedValue
    objFPS.Daily_Transaction_Report = lstDailyTransactionReport.SelectedValue
    objFPS.TR_Details = lstTRDetails.SelectedValue
    objFPS.Purchases_Report = lstPurchasesReport.SelectedValue
    objFPS.TR_Redemption = lstTRRedemption.SelectedValue
    objFPS.Monthly_Export_Report = lstMonthlyExportReport.SelectedValue
    objFPS.Export_Settlement = lstExportSettlement.SelectedValue
    objFPS.LC_Nego_Bank_Report = lstLCNegoBankReport.SelectedValue
    objFPS.Broker_Settlement = lstBrokerSettlement.SelectedValue
    objFPS.Gold_Hill = lstExternal.SelectedValue
    objFPS.Reverse_TR = lstReverseTR.SelectedValue
    objFPS.Claim_Bill_Edit = lstClaimBillEdit.SelectedValue
    objFPS.Bank_Master = lstBankMaster.SelectedValue
    objFPS.Claim_Bill_Verify = lstClaimBillVerify.SelectedValue
    objFPS.User_Account = lstUserAccount.SelectedValue
    objFPS.Budgeted_Freight_Report = lstBudgetedFreightReport.SelectedValue
    objFPS.Shipment_Schedule = lstShipmentSchedule.SelectedValue
    objFPS.Insurance_Report = lstInsuranceReport.SelectedValue
    objFPS.Shipment_Schedule_3_Columns = lstShipmentSchedule3Columns.SelectedValue
    objFPS.Short_Weight_Claim_Report = lstShortWeightClaimReport.SelectedValue
    objFPS.Outstanding_Receivable_Report = lstOutstandingReceivableReport.SelectedValue
    objFPS.Import_Supplier = lstImportSupplier.SelectedValue
    objFPS.SIKOF_Receipt = lstSIKOFReceipt.SelectedValue
    objFPS.Master_Data = lstMasterData.SelectedValue
    objFPS.Company_Code = GeneralManager.GetCurrentCompanyCode
    objFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
    If txtEffectiveDate.Text <> "" Then
      objFPS.Effective_Date = txtEffectiveDate.Text
      objFPS.Effective_Time = txtEffectiveTime.Text
    Else
      objFPS.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objFPS.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objFPS.Request_ID = txtRequestID.Text
    'objMessage = FPSManager.AcknowledgeUser(objFPS)
    
    If (objMessage.MsgCode = "") Then '--- Check For Error      
      ReloadPage(GeneralManager.GetTemporaryTable)
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    End If
  End Sub

  Protected Sub btnSubmit_Click()

    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim lstVessel As DropDownList = CType(frmUser.FindControl("lstVessel"), DropDownList)
    Dim lstOutstandingPayableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingPayableReport"), DropDownList)
    Dim lstShipmentSupplier As DropDownList = CType(frmUser.FindControl("lstShipmentSupplier"), DropDownList)
    Dim lstICOFPositionReport As DropDownList = CType(frmUser.FindControl("lstICOFPositionReport"), DropDownList)
    Dim lstShipmentImportExport As DropDownList = CType(frmUser.FindControl("lstShipmentImportExport"), DropDownList)
    Dim lstLoanPositionReport As DropDownList = CType(frmUser.FindControl("lstLoanPositionReport"), DropDownList)
    Dim lstProvisionalInvoice As DropDownList = CType(frmUser.FindControl("lstProvisionalInvoice"), DropDownList)
    Dim lstMonthlyShipmentPL As DropDownList = CType(frmUser.FindControl("lstMonthlyShipmentPL"), DropDownList)
    Dim lstFinalInvoice As DropDownList = CType(frmUser.FindControl("lstFinalInvoice"), DropDownList)
    Dim lstDailyTransactionReport As DropDownList = CType(frmUser.FindControl("lstDailyTransactionReport"), DropDownList)
    Dim lstTRDetails As DropDownList = CType(frmUser.FindControl("lstTRDetails"), DropDownList)
    Dim lstPurchasesReport As DropDownList = CType(frmUser.FindControl("lstPurchasesReport"), DropDownList)
    Dim lstTRRedemption As DropDownList = CType(frmUser.FindControl("lstTRRedemption"), DropDownList)
    Dim lstMonthlyExportReport As DropDownList = CType(frmUser.FindControl("lstMonthlyExportReport"), DropDownList)
    Dim lstExportSettlement As DropDownList = CType(frmUser.FindControl("lstExportSettlement"), DropDownList)
    Dim lstLCNegoBankReport As DropDownList = CType(frmUser.FindControl("lstLCNegoBankReport"), DropDownList)
    Dim lstBrokerSettlement As DropDownList = CType(frmUser.FindControl("lstBrokerSettlement"), DropDownList)
    Dim lstExternal As DropDownList = CType(frmUser.FindControl("lstExternal"), DropDownList)
    Dim lstReverseTR As DropDownList = CType(frmUser.FindControl("lstReverseTR"), DropDownList)
    Dim lstClaimBillEdit As DropDownList = CType(frmUser.FindControl("lstClaimBillEdit"), DropDownList)
    Dim lstBankMaster As DropDownList = CType(frmUser.FindControl("lstBankMaster"), DropDownList)
    Dim lstClaimBillVerify As DropDownList = CType(frmUser.FindControl("lstClaimBillVerify"), DropDownList)
    Dim lstUserAccount As DropDownList = CType(frmUser.FindControl("lstUserAccount"), DropDownList)
    Dim lstBudgetedFreightReport As DropDownList = CType(frmUser.FindControl("lstBudgetedFreightReport"), DropDownList)
    Dim lstShipmentSchedule As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule"), DropDownList)
    Dim lstInsuranceReport As DropDownList = CType(frmUser.FindControl("lstInsuranceReport"), DropDownList)
    Dim lstShipmentSchedule3Columns As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule3Columns"), DropDownList)
    Dim lstShortWeightClaimReport As DropDownList = CType(frmUser.FindControl("lstShortWeightClaimReport"), DropDownList)
    Dim lstOutstandingReceivableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingReceivableReport"), DropDownList)
    Dim lstImportSupplier As DropDownList = CType(frmUser.FindControl("lstImportSupplier"), DropDownList)
    Dim lstSIKOFReceipt As DropDownList = CType(frmUser.FindControl("lstSIKOFReceipt"), DropDownList)
    Dim lstMasterData As DropDownList = CType(frmUser.FindControl("lstMasterData"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim objFPS As FPS = New FPS()

    Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

    Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
    If cvEffectiveDate.IsValid = False Then
      Exit Sub
    End If

    If revRemarks.IsValid = False Then
      Exit Sub
    End If

    If CheckDataChanged(objMessage) Then
      objFPS.System_Code = Request.QueryString("t")
      objFPS.User_ID = txtUserID.Text
      objFPS.User_Name = txtUserName.Text
      objFPS.Department = txtDepartment.Text
      objFPS.Email = txtEmail.Text
      objFPS.Employee_ID = txtEmployeeID.Text
      objFPS.Status_User = lstStatusCode.SelectedValue
      objFPS.Vessel = lstVessel.SelectedValue
      objFPS.Outstanding_Payable_Report = lstOutstandingPayableReport.SelectedValue
      objFPS.Shipment_Supplier = lstShipmentSupplier.SelectedValue
      objFPS.ICOF_Position_Report = lstICOFPositionReport.SelectedValue
      objFPS.Shipment_Import_Export = lstShipmentImportExport.SelectedValue
      objFPS.Loan_Position_Report = lstLoanPositionReport.SelectedValue
      objFPS.Provisional_Invoice = lstProvisionalInvoice.SelectedValue
      objFPS.Monthly_Shipment_PL = lstMonthlyShipmentPL.SelectedValue
      objFPS.Final_Invoice = lstFinalInvoice.SelectedValue
      objFPS.Daily_Transaction_Report = lstDailyTransactionReport.SelectedValue
      objFPS.TR_Details = lstTRDetails.SelectedValue
      objFPS.Purchases_Report = lstPurchasesReport.SelectedValue
      objFPS.TR_Redemption = lstTRRedemption.SelectedValue
      objFPS.Monthly_Export_Report = lstMonthlyExportReport.SelectedValue
      objFPS.Export_Settlement = lstExportSettlement.SelectedValue
      objFPS.LC_Nego_Bank_Report = lstLCNegoBankReport.SelectedValue
      objFPS.Broker_Settlement = lstBrokerSettlement.SelectedValue
      objFPS.Gold_Hill = lstExternal.SelectedValue
      objFPS.Reverse_TR = lstReverseTR.SelectedValue
      objFPS.Claim_Bill_Edit = lstClaimBillEdit.SelectedValue
      objFPS.Bank_Master = lstBankMaster.SelectedValue
      objFPS.Claim_Bill_Verify = lstClaimBillVerify.SelectedValue
      objFPS.User_Account = lstUserAccount.SelectedValue
      objFPS.Budgeted_Freight_Report = lstBudgetedFreightReport.SelectedValue
      objFPS.Shipment_Schedule = lstShipmentSchedule.SelectedValue
      objFPS.Insurance_Report = lstInsuranceReport.SelectedValue
      objFPS.Shipment_Schedule_3_Columns = lstShipmentSchedule3Columns.SelectedValue
      objFPS.Short_Weight_Claim_Report = lstShortWeightClaimReport.SelectedValue
      objFPS.Outstanding_Receivable_Report = lstOutstandingReceivableReport.SelectedValue
      objFPS.Import_Supplier = lstImportSupplier.SelectedValue
      objFPS.SIKOF_Receipt = lstSIKOFReceipt.SelectedValue
      objFPS.Master_Data = lstMasterData.SelectedValue
      objFPS.Company_Code = GeneralManager.GetCurrentCompanyCode
      objFPS.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
        objFPS.Source_Table_Type = Request.QueryString("sourceTable")
      Else
        objFPS.Source_Table_Type = ""
      End If
      If txtEffectiveDate.Text <> "" Then
        objFPS.Effective_Date = txtEffectiveDate.Text
        objFPS.Effective_Time = txtEffectiveTime.Text
      Else
        objFPS.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
        objFPS.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
      End If
      If txtRequestID IsNot Nothing Then objFPS.Request_ID = txtRequestID.Text
      objFPS.Request_Remarks = txtRemarks.Text
      Dim txtRequestType As HiddenField = CType(frmUser.FindControl("txtRequestType"), HiddenField)
      If txtRequestType Is Nothing Then
        objFPS.Action = "INSERT"
      Else
        If txtRequestType.Value = GeneralManager.GetRequestNew Then
          objFPS.Action = "INSERT"
        Else
          objFPS.Action = "UPDATE"
        End If
      End If

      objMessage = FPSManager.SubmitUser(objFPS)
    End If

    If (objMessage.MsgCode = "") Then '--- Check For Error 
      ' ReloadPage(GeneralManager.GetTemporaryTable)
      BackToRequestList()
    Else
      If (objMessage.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      End If
    End If

  End Sub

  Protected Sub btnPrintUser_Click()

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim objMessage As MessageObject = New MessageObject
    Dim objPreviousRequest As SystemAccess = SystemAccessManager.GetPreviousRequest(Request.QueryString("t"), txtEmployeeID.Text, "", objMessage)
    Dim strPreviousRequestID As String = ""
    If objPreviousRequest IsNot Nothing Then strPreviousRequestID = objPreviousRequest.Request_ID
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=FPS_APPROVALFORM" & "&t=" & Request.QueryString("t") & "&para1=" & txtUserID.Text & "&para2=" & txtRequestID.Text & "&para3=" & strPreviousRequestID & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

  Protected Sub cvDepartment_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    If txtDepartment.Text.ToLower.Contains("admin") Then
      args.IsValid = False
    Else
      args.IsValid = True
    End If
  End Sub

  Protected Sub lstCopyUser_DropDownCode_DataBound()

    Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
    If lstCopyUser.Items.Count > 0 Then
      If (lstCopyUser.Items(0).Value <> "") Then
        lstCopyUser.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
      Else
        lstCopyUser.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
      End If
    Else
      lstCopyUser.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    End If


  End Sub

  Protected Sub lstCopyUser_SelectedIndexChanged()
    Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim lstVessel As DropDownList = CType(frmUser.FindControl("lstVessel"), DropDownList)
    Dim lstOutstandingPayableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingPayableReport"), DropDownList)
    Dim lstShipmentSupplier As DropDownList = CType(frmUser.FindControl("lstShipmentSupplier"), DropDownList)
    Dim lstICOFPositionReport As DropDownList = CType(frmUser.FindControl("lstICOFPositionReport"), DropDownList)
    Dim lstShipmentImportExport As DropDownList = CType(frmUser.FindControl("lstShipmentImportExport"), DropDownList)
    Dim lstLoanPositionReport As DropDownList = CType(frmUser.FindControl("lstLoanPositionReport"), DropDownList)
    Dim lstProvisionalInvoice As DropDownList = CType(frmUser.FindControl("lstProvisionalInvoice"), DropDownList)
    Dim lstMonthlyShipmentPL As DropDownList = CType(frmUser.FindControl("lstMonthlyShipmentPL"), DropDownList)
    Dim lstFinalInvoice As DropDownList = CType(frmUser.FindControl("lstFinalInvoice"), DropDownList)
    Dim lstDailyTransactionReport As DropDownList = CType(frmUser.FindControl("lstDailyTransactionReport"), DropDownList)
    Dim lstTRDetails As DropDownList = CType(frmUser.FindControl("lstTRDetails"), DropDownList)
    Dim lstPurchasesReport As DropDownList = CType(frmUser.FindControl("lstPurchasesReport"), DropDownList)
    Dim lstTRRedemption As DropDownList = CType(frmUser.FindControl("lstTRRedemption"), DropDownList)
    Dim lstMonthlyExportReport As DropDownList = CType(frmUser.FindControl("lstMonthlyExportReport"), DropDownList)
    Dim lstExportSettlement As DropDownList = CType(frmUser.FindControl("lstExportSettlement"), DropDownList)
    Dim lstLCNegoBankReport As DropDownList = CType(frmUser.FindControl("lstLCNegoBankReport"), DropDownList)
    Dim lstBrokerSettlement As DropDownList = CType(frmUser.FindControl("lstBrokerSettlement"), DropDownList)
    Dim lstExternal As DropDownList = CType(frmUser.FindControl("lstExternal"), DropDownList)
    Dim lstReverseTR As DropDownList = CType(frmUser.FindControl("lstReverseTR"), DropDownList)
    Dim lstClaimBillEdit As DropDownList = CType(frmUser.FindControl("lstClaimBillEdit"), DropDownList)
    Dim lstBankMaster As DropDownList = CType(frmUser.FindControl("lstBankMaster"), DropDownList)
    Dim lstClaimBillVerify As DropDownList = CType(frmUser.FindControl("lstClaimBillVerify"), DropDownList)
    Dim lstUserAccount As DropDownList = CType(frmUser.FindControl("lstUserAccount"), DropDownList)
    Dim lstBudgetedFreightReport As DropDownList = CType(frmUser.FindControl("lstBudgetedFreightReport"), DropDownList)
    Dim lstShipmentSchedule As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule"), DropDownList)
    Dim lstInsuranceReport As DropDownList = CType(frmUser.FindControl("lstInsuranceReport"), DropDownList)
    Dim lstShipmentSchedule3Columns As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule3Columns"), DropDownList)
    Dim lstShortWeightClaimReport As DropDownList = CType(frmUser.FindControl("lstShortWeightClaimReport"), DropDownList)
    Dim lstOutstandingReceivableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingReceivableReport"), DropDownList)
    Dim lstImportSupplier As DropDownList = CType(frmUser.FindControl("lstImportSupplier"), DropDownList)
    Dim lstSIKOFReceipt As DropDownList = CType(frmUser.FindControl("lstSIKOFReceipt"), DropDownList)
    Dim lstMasterData As DropDownList = CType(frmUser.FindControl("lstMasterData"), DropDownList)
    If lstCopyUser.SelectedValue = "" Then
      txtDepartment.Text = String.Empty
      lstVessel.SelectedIndex = 0
      lstOutstandingPayableReport.SelectedIndex = 0
      lstShipmentSupplier.SelectedIndex = 0
      lstICOFPositionReport.SelectedIndex = 0
      lstShipmentImportExport.SelectedIndex = 0
      lstLoanPositionReport.SelectedIndex = 0
      lstProvisionalInvoice.SelectedIndex = 0
      lstMonthlyShipmentPL.SelectedIndex = 0
      lstFinalInvoice.SelectedIndex = 0
      lstDailyTransactionReport.SelectedIndex = 0
      lstTRDetails.SelectedIndex = 0
      lstPurchasesReport.SelectedIndex = 0
      lstTRRedemption.SelectedIndex = 0
      lstMonthlyExportReport.SelectedIndex = 0
      lstExportSettlement.SelectedIndex = 0
      lstLCNegoBankReport.SelectedIndex = 0
      lstBrokerSettlement.SelectedIndex = 0
      lstExternal.SelectedIndex = 0
      lstReverseTR.SelectedIndex = 0
      lstClaimBillEdit.SelectedIndex = 0
      lstBankMaster.SelectedIndex = 0
      lstClaimBillVerify.SelectedIndex = 0
      lstUserAccount.SelectedIndex = 0
      lstBudgetedFreightReport.SelectedIndex = 0
      lstShipmentSchedule.SelectedIndex = 0
      lstInsuranceReport.SelectedIndex = 0
      lstShipmentSchedule3Columns.SelectedIndex = 0
      lstShortWeightClaimReport.SelectedIndex = 0
      lstOutstandingReceivableReport.SelectedIndex = 0
      lstImportSupplier.SelectedIndex = 0
      lstSIKOFReceipt.SelectedIndex = 0
      lstMasterData.SelectedIndex = 0
    Else
      Dim objMessage As MessageObject = New MessageObject
      Dim objFPS As FPS = FPSManager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
      If Not objFPS Is Nothing Then
        txtDepartment.Text = objFPS.Department
        lstVessel.SelectedValue = objFPS.Vessel
        lstOutstandingPayableReport.SelectedValue = objFPS.Outstanding_Payable_Report
        lstShipmentSupplier.SelectedValue = objFPS.Shipment_Supplier
        lstICOFPositionReport.SelectedValue = objFPS.ICOF_Position_Report
        lstShipmentImportExport.SelectedValue = objFPS.Shipment_Import_Export
        lstLoanPositionReport.SelectedValue = objFPS.Loan_Position_Report
        lstProvisionalInvoice.SelectedValue = objFPS.Provisional_Invoice
        lstMonthlyShipmentPL.SelectedValue = objFPS.Monthly_Shipment_PL
        lstFinalInvoice.SelectedValue = objFPS.Final_Invoice
        lstDailyTransactionReport.SelectedValue = objFPS.Daily_Transaction_Report
        lstTRDetails.SelectedValue = objFPS.TR_Details
        lstPurchasesReport.SelectedValue = objFPS.Purchases_Report
        lstTRRedemption.SelectedValue = objFPS.TR_Redemption
        lstMonthlyExportReport.SelectedValue = objFPS.Monthly_Export_Report
        lstExportSettlement.SelectedValue = objFPS.Export_Settlement
        lstLCNegoBankReport.SelectedValue = objFPS.LC_Nego_Bank_Report
        lstBrokerSettlement.SelectedValue = objFPS.Broker_Settlement
        lstExternal.SelectedValue = objFPS.Gold_Hill
        lstReverseTR.SelectedValue = objFPS.Reverse_TR
        lstClaimBillEdit.SelectedValue = objFPS.Claim_Bill_Edit
        lstBankMaster.SelectedValue = objFPS.Bank_Master
        lstClaimBillVerify.SelectedValue = objFPS.Claim_Bill_Verify
        lstUserAccount.SelectedValue = objFPS.User_Account
        lstBudgetedFreightReport.SelectedValue = objFPS.Budgeted_Freight_Report
        lstShipmentSchedule.SelectedValue = objFPS.Shipment_Schedule
        lstInsuranceReport.SelectedValue = objFPS.Insurance_Report
        lstShipmentSchedule3Columns.SelectedValue = objFPS.Shipment_Schedule_3_Columns
        lstShortWeightClaimReport.SelectedValue = objFPS.Short_Weight_Claim_Report
        lstOutstandingReceivableReport.SelectedValue = objFPS.Outstanding_Receivable_Report
        lstImportSupplier.SelectedValue = objFPS.Import_Supplier
        lstSIKOFReceipt.SelectedValue = objFPS.SIKOF_Receipt
        lstMasterData.SelectedValue = objFPS.Master_Data
      End If
    End If
    SetLimitedAdminAccess()
  End Sub

  Protected Sub btnHelp_Click()

    Dim objMessage As MessageObject = New MessageObject
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

    If objSystemAccess IsNot Nothing Then
      If objSystemAccess.Template_URL <> "" Then
        Dim strHelpPage As String = "<script language='javascript'>" & vbCrLf & "window.open('" & objSystemAccess.Template_URL & "');" & vbCrLf & "</script>"
        ClientScript.RegisterStartupScript(Me.GetType, "HelpPage", strHelpPage)
      Else
        Call ShowPopupMessage(Resources.Message.HelpRequired, "I")
      End If
    End If

  End Sub

#End Region

#Region "OnChanged Handler"
  Protected Sub txtDepartment_OnTextChanged()
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    If txtDepartment.Text.ToLower.Contains("ladmin") Then
      Dim lstVessel As DropDownList = CType(frmUser.FindControl("lstVessel"), DropDownList)
      Dim lstOutstandingPayableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingPayableReport"), DropDownList)
      Dim lstShipmentSupplier As DropDownList = CType(frmUser.FindControl("lstShipmentSupplier"), DropDownList)
      Dim lstICOFPositionReport As DropDownList = CType(frmUser.FindControl("lstICOFPositionReport"), DropDownList)
      Dim lstShipmentImportExport As DropDownList = CType(frmUser.FindControl("lstShipmentImportExport"), DropDownList)
      Dim lstLoanPositionReport As DropDownList = CType(frmUser.FindControl("lstLoanPositionReport"), DropDownList)
      Dim lstProvisionalInvoice As DropDownList = CType(frmUser.FindControl("lstProvisionalInvoice"), DropDownList)
      Dim lstMonthlyShipmentPL As DropDownList = CType(frmUser.FindControl("lstMonthlyShipmentPL"), DropDownList)
      Dim lstFinalInvoice As DropDownList = CType(frmUser.FindControl("lstFinalInvoice"), DropDownList)
      Dim lstDailyTransactionReport As DropDownList = CType(frmUser.FindControl("lstDailyTransactionReport"), DropDownList)
      Dim lstTRDetails As DropDownList = CType(frmUser.FindControl("lstTRDetails"), DropDownList)
      Dim lstPurchasesReport As DropDownList = CType(frmUser.FindControl("lstPurchasesReport"), DropDownList)
      Dim lstTRRedemption As DropDownList = CType(frmUser.FindControl("lstTRRedemption"), DropDownList)
      Dim lstMonthlyExportReport As DropDownList = CType(frmUser.FindControl("lstMonthlyExportReport"), DropDownList)
      Dim lstExportSettlement As DropDownList = CType(frmUser.FindControl("lstExportSettlement"), DropDownList)
      Dim lstLCNegoBankReport As DropDownList = CType(frmUser.FindControl("lstLCNegoBankReport"), DropDownList)
      Dim lstBrokerSettlement As DropDownList = CType(frmUser.FindControl("lstBrokerSettlement"), DropDownList)
      Dim lstExternal As DropDownList = CType(frmUser.FindControl("lstExternal"), DropDownList)
      Dim lstReverseTR As DropDownList = CType(frmUser.FindControl("lstReverseTR"), DropDownList)
      Dim lstClaimBillEdit As DropDownList = CType(frmUser.FindControl("lstClaimBillEdit"), DropDownList)
      Dim lstBankMaster As DropDownList = CType(frmUser.FindControl("lstBankMaster"), DropDownList)
      Dim lstClaimBillVerify As DropDownList = CType(frmUser.FindControl("lstClaimBillVerify"), DropDownList)
      Dim lstUserAccount As DropDownList = CType(frmUser.FindControl("lstUserAccount"), DropDownList)
      Dim lstBudgetedFreightReport As DropDownList = CType(frmUser.FindControl("lstBudgetedFreightReport"), DropDownList)
      Dim lstShipmentSchedule As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule"), DropDownList)
      Dim lstInsuranceReport As DropDownList = CType(frmUser.FindControl("lstInsuranceReport"), DropDownList)
      Dim lstShipmentSchedule3Columns As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule3Columns"), DropDownList)
      Dim lstShortWeightClaimReport As DropDownList = CType(frmUser.FindControl("lstShortWeightClaimReport"), DropDownList)
      Dim lstOutstandingReceivableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingReceivableReport"), DropDownList)
      Dim lstImportSupplier As DropDownList = CType(frmUser.FindControl("lstImportSupplier"), DropDownList)
      lstVessel.SelectedValue = 3
      lstOutstandingPayableReport.SelectedValue = 3
      lstShipmentSupplier.SelectedValue = 3
      lstICOFPositionReport.SelectedValue = 3
      lstShipmentImportExport.SelectedValue = 3
      lstLoanPositionReport.SelectedValue = 3
      lstProvisionalInvoice.SelectedValue = 3
      lstMonthlyShipmentPL.SelectedValue = 3
      lstFinalInvoice.SelectedValue = 3
      lstDailyTransactionReport.SelectedValue = 3
      lstTRDetails.SelectedValue = 3
      lstPurchasesReport.SelectedValue = 3
      lstTRRedemption.SelectedValue = 3
      lstMonthlyExportReport.SelectedValue = 3
      lstExportSettlement.SelectedValue = 3
      lstLCNegoBankReport.SelectedValue = 3
      lstBrokerSettlement.SelectedValue = 3
      lstExternal.SelectedValue = 3
      lstReverseTR.SelectedValue = 3
      lstClaimBillEdit.SelectedValue = 3
      lstBankMaster.SelectedValue = 3
      lstClaimBillVerify.SelectedValue = 3
      lstUserAccount.SelectedValue = 1
      lstBudgetedFreightReport.SelectedValue = 3
      lstShipmentSchedule.SelectedValue = 3
      lstInsuranceReport.SelectedValue = 3
      lstShipmentSchedule3Columns.SelectedValue = 3
      lstShortWeightClaimReport.SelectedValue = 3
      lstOutstandingReceivableReport.SelectedValue = 3
      lstImportSupplier.SelectedValue = 3
    End If
  End Sub

  Protected Sub txtSelectedUserID_OnValueChanged()
    Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim strUserID As String = ""
    Dim objMessage As MessageObject = New MessageObject

    Dim objEmployee As Employee
    Dim objOrgStruct As OrgStruct
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
    If objSystemAccess IsNot Nothing Then
      If gppUser IsNot Nothing Then
        If gppUser.SelectedDescription <> "" Then
          Select Case objSystemAccess.UserID_Format
            Case "1"
              txtUserID.Text = txtSelectedUserID.Value
            Case "2"
              If gppUser.SelectedEmail.Contains("@") Then
                strUserID = gppUser.SelectedEmail
                strUserID = strUserID.Substring(0, strUserID.IndexOf("@"))
                If strUserID.Length > 12 Then strUserID = strUserID.Substring(0, 12)
              End If
              txtUserID.Text = strUserID
            Case Else
              txtUserID.Text = ""
          End Select
          txtUserName.Text = gppUser.SelectedDescription
          txtEmail.Text = gppUser.SelectedEmail
          txtEmployeeID.Text = gppUser.SelectedCode

          objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
          objOrgStruct = OrgStructManager.GetOrgStructDept(objEmployee.OrgStruct_Code, objEmployee.Department_Code, objMessage)
          If objOrgStruct IsNot Nothing Then txtDepartment.Text = objOrgStruct.Department_Desc

        End If
      End If
    End If
  End Sub


  Protected Sub cvEffectiveDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtRequestDate As HiddenField = CType(frmUser.FindControl("txtRequestDate"), HiddenField)
    Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
    Dim dtJoinedDate As Date = Date.Now
    Dim dtRequestDate As Date = Date.Now
    If IsDate(txtEffectiveDate.Text) Then
      args.IsValid = True
      dtJoinedDate = Convert.ToDateTime(txtEffectiveDate.Text)
      If txtRequestDate IsNot Nothing Then
        If IsDate(txtRequestDate.Value) Then
          dtRequestDate = Convert.ToDateTime(txtRequestDate.Value)
        End If
      End If
      If DateDiff(DateInterval.Day, dtJoinedDate, dtRequestDate) > 0 Then
        cvEffectiveDate.ErrorMessage = Resources.Message.InvalidDatePeriod
        args.IsValid = False
      End If
    Else
      args.IsValid = False
    End If

  End Sub

  Protected Sub txtEffectiveDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)

    If IsDate(txtEffectiveDate.Text) Then
      txtEffectiveDate.Text = Format(Convert.ToDateTime(txtEffectiveDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    Else
      cvEffectiveDate.ErrorMessage = Resources.Message.DateFormat
    End If
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtOrgStructDept As HiddenField = CType(frmUser.FindControl("txtOrgStructDept"), HiddenField)
    Dim objMessage As MessageObject = New MessageObject
    If Request.QueryString("type") Is Nothing Then
      Response.Redirect("FPSUserBrowse.aspx?t=" & Request.QueryString("t"))
    Else
      If Request.QueryString("type") = "N" Or Request.QueryString("type") = "E" Then
        If txtOrgStructDept.Value = "" Then
          Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
          txtOrgStructDept.Value = objEmployee.OrgStruct_Code & objEmployee.Department_Code
        End If
        'Response.Redirect("SystemUserBrowse.aspx?type=" & Request.QueryString("type") & "&eid=" & txtEmployeeID.Text & "&d=" & txtOrgStructDept.Value)
        Response.Redirect("ApprovalList.aspx?StatusType=P")
      ElseIf Request.QueryString("type") = "O" Then
        'Response.Redirect("ApprovalList.aspx")
        Response.Redirect("ApprovalList.aspx?StatusType=P")
      ElseIf Request.QueryString("type") = "R" Then
        Response.Redirect("RequestSystemEntry.aspx")
      Else
        'Response.Redirect("SystemUserBrowse.aspx?type=E&eid=" & txtEmployeeID.Text)
        Response.Redirect("ApprovalList.aspx?StatusType=P")
      End If
    End If
  End Sub

  Private Sub BackToRequestList()
    Response.Redirect("ApprovalList.aspx?StatusType=P")
  End Sub

  Private Sub ReloadPage(ByVal rStrSourceTable As String)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Response.Redirect("FPSUserEntry.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType)
  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)
    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)
    Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)
    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)
    Dim btnCloseUser As Button = CType(frmUser.FindControl("btnCloseUser"), Button)
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
    Dim pnlEffectiveDate As Panel = CType(frmUser.FindControl("pnlEffectiveDate"), Panel)
    pnlEffectiveDate.Visible = rBlnValue

    btnSaveUser.Visible = rBlnValue
    btnSaveNewUser.Visible = rBlnValue
    btnDeleteUser.Visible = rBlnValue
    btnAddNewUser.Visible = Not rBlnValue
    btnAuditUser.Visible = Not rBlnValue
    btnPrintUser.Visible = Not rBlnValue
    btnCloseUser.Visible = Not rBlnValue
    btnCopyProfile.Visible = Not rBlnValue
    btnSubmit.Visible = rBlnValue

    btnSaveUser.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnSaveNewUser.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    If Request.QueryString("sourceTable") = "" Then
      btnDeleteUser.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    Else
      btnDeleteUser.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    btnAddNewUser.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditUser.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintUser.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButtonMid")
    btnCloseUser.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCopyProfile.CssClass = IIf(rBlnValue, "cssButtonMidDisabled", "cssButtonMid")
    'btnSubmit.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")

    If (rBlnValue) Then
      btnLockModeUser.CommandArgument = "View"
      btnLockModeUser.Text = Resources.Caption.ViewMode
      btnLockModeUser.CssClass = "cssButtonMid"
    Else
      btnLockModeUser.CommandArgument = "Edit"
      btnLockModeUser.Text = Resources.Caption.EditMode
      btnLockModeUser.CausesValidation = False
      btnLockModeUser.CssClass = "cssButton"
    End If
    SetLimitedAdminAccess()
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
    CheckRestriction_EditMode_AllButton()

  End Sub

  Private Sub SetHiddenButton(ByVal rBlnTempTable As Boolean)
    'rBlnTempTable = true to show button for Temp Information
    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
    Dim btnAcknowledge As Button = CType(frmUser.FindControl("btnAcknowledge"), Button)
    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)
    Dim objMessage As MessageObject = Nothing
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
    Dim pnlEffectiveDate As Panel = CType(frmUser.FindControl("pnlEffectiveDate"), Panel)
    pnlEffectiveDate.Visible = rBlnTempTable
    Dim txtApprovalStatus As HiddenField = CType(frmUser.FindControl("txtApprovalStatus"), HiddenField)
    Dim pnlApproval As Panel = CType(frmUser.FindControl("pnlApproval"), Panel)
    If rBlnTempTable = True Then
      If txtApprovalStatus.Value = "" Then
        pnlApproval.Visible = False
      Else
        pnlApproval.Visible = True
      End If
    End If
    If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
      Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
      btnSubmit.Visible = False
    Else
      Dim txtApprovalCondition As TextBox = CType(frmUser.FindControl("txtApprovalCondition"), TextBox)
      Dim txtApprover1ID As TextBox = CType(frmUser.FindControl("txtApprover1ID"), TextBox)
      Dim txtApprover2ID As TextBox = CType(frmUser.FindControl("txtApprover2ID"), TextBox)
      Dim objUser As User
      txtApprovalCondition.Text = objSystemAccess.ApprovalCondition_Description
      If objSystemAccess.Approver1_By <> "" Then
        objUser = UserManager.GetUser(objSystemAccess.Approver1_By, objMessage)
        txtApprover1ID.Text = objUser.User_Name
        Dim txtApprover1ByName As TextBox = CType(frmUser.FindControl("txtApprover1ByName"), TextBox)
        If txtApprover1ID.Text <> txtApprover1ByName.Text And txtApprover1ByName.Text <> "" Then
          txtApprover1ByName.Text = txtApprover1ID.Text & " (via " & txtApprover1ByName.Text & ")"
        End If
      End If
      If objSystemAccess.Approver2_By <> "" Then
        objUser = UserManager.GetUser(objSystemAccess.Approver2_By, objMessage)
        txtApprover2ID.Text = objUser.User_Name
      End If

      Dim txtHODApproverIDName As TextBox = CType(frmUser.FindControl("txtHODApproverIDName"), TextBox)
      Dim txtHODApproverID As HiddenField = CType(frmUser.FindControl("txtHODApproverID"), HiddenField)

      If txtHODApproverID.Value <> "" Then
        Dim objEmployee As Employee
        objEmployee = EmployeeManager.GetEmployee(txtHODApproverID.Value, objMessage)
        If objEmployee IsNot Nothing Then
          txtHODApproverIDName.Text = objEmployee.Employee_Name
          Dim txtHODApproverByName As TextBox = CType(frmUser.FindControl("txtHODApproverByName"), TextBox)
          If txtHODApproverIDName.Text <> txtHODApproverByName.Text And txtHODApproverByName.Text <> "" Then
            txtHODApproverByName.Text = txtHODApproverIDName.Text & " (via " & txtHODApproverByName.Text & ")"
          End If
        End If
      End If
    End If
    btnAddNewUser.Visible = Not rBlnTempTable
    btnCopyProfile.Visible = Not rBlnTempTable
    If btnReactivateUser.Visible = True Then btnReactivateUser.Visible = Not rBlnTempTable
    'btnResetPassword.Visible = Not rBlnTempTable
    'btnSubmit.Visible = rBlnTempTable
    btnAcknowledge.Visible = rBlnTempTable
    If btnPrintUser.CssClass = "cssButtonDisabled" Then
      btnPrintUser.Visible = False
    Else
      btnPrintUser.Visible = rBlnTempTable
    End If
    If objSystemAccess.Password_Generate = GeneralManager.GetNoCode Then
      btnResetPassword.Visible = False
    End If
  End Sub

  Private Sub HideAllButton()
    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)
    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)
    Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)
    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)
    Dim btnCloseUser As Button = CType(frmUser.FindControl("btnCloseUser"), Button)
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)

    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)

    Dim btnAcknowledge As Button = CType(frmUser.FindControl("btnAcknowledge"), Button)
    
    btnSaveUser.Visible = False
    btnSaveNewUser.Visible = False
    btnDeleteUser.Visible = False
    btnLockModeUser.Visible = False
    btnAddNewUser.Visible = False
    btnAuditUser.Visible = False
    btnPrintUser.Visible = False
    btnCopyProfile.Visible = False
    btnSubmit.Visible = False
    btnReactivateUser.Visible = False
    btnResetPassword.Visible = False
    btnAcknowledge.Visible = False
    btnCloseUser.Visible = False
    LockingManager.SetShowHideMenu(Me.Master, False)
    'objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Text, objMessage)
    'If objApproval IsNot Nothing Then
    '  If objApproval.Request_Type <> GeneralManager.GetRequestNew Then
    '    SetValueChanged()
    '  End If
    'End If
    SetValueChanged()
  End Sub

  Private Sub SetApproverView()
    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)
    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)
    Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)
    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)
    Dim btnCloseUser As Button = CType(frmUser.FindControl("btnCloseUser"), Button)
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)

    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)

    Dim btnAcknowledge As Button = CType(frmUser.FindControl("btnAcknowledge"), Button)

    btnSaveUser.Visible = False
    btnSaveNewUser.Visible = False
    btnDeleteUser.Visible = False
    btnLockModeUser.Visible = False
    btnAddNewUser.Visible = False
    btnAuditUser.Visible = False
    btnPrintUser.Visible = False
    btnCopyProfile.Visible = False
    btnSubmit.Visible = False
    btnReactivateUser.Visible = False
    btnResetPassword.Visible = False
    btnAcknowledge.Visible = False

  End Sub

  Private Sub SetValueChanged()
    Dim objApproval As Approval = Nothing
    
    Dim objFPS As FPS = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim lstVessel As DropDownList = CType(frmUser.FindControl("lstVessel"), DropDownList)
    Dim lstOutstandingPayableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingPayableReport"), DropDownList)
    Dim lstShipmentSupplier As DropDownList = CType(frmUser.FindControl("lstShipmentSupplier"), DropDownList)
    Dim lstICOFPositionReport As DropDownList = CType(frmUser.FindControl("lstICOFPositionReport"), DropDownList)
    Dim lstShipmentImportExport As DropDownList = CType(frmUser.FindControl("lstShipmentImportExport"), DropDownList)
    Dim lstLoanPositionReport As DropDownList = CType(frmUser.FindControl("lstLoanPositionReport"), DropDownList)
    Dim lstProvisionalInvoice As DropDownList = CType(frmUser.FindControl("lstProvisionalInvoice"), DropDownList)
    Dim lstMonthlyShipmentPL As DropDownList = CType(frmUser.FindControl("lstMonthlyShipmentPL"), DropDownList)
    Dim lstFinalInvoice As DropDownList = CType(frmUser.FindControl("lstFinalInvoice"), DropDownList)
    Dim lstDailyTransactionReport As DropDownList = CType(frmUser.FindControl("lstDailyTransactionReport"), DropDownList)
    Dim lstTRDetails As DropDownList = CType(frmUser.FindControl("lstTRDetails"), DropDownList)
    Dim lstPurchasesReport As DropDownList = CType(frmUser.FindControl("lstPurchasesReport"), DropDownList)
    Dim lstTRRedemption As DropDownList = CType(frmUser.FindControl("lstTRRedemption"), DropDownList)
    Dim lstMonthlyExportReport As DropDownList = CType(frmUser.FindControl("lstMonthlyExportReport"), DropDownList)
    Dim lstExportSettlement As DropDownList = CType(frmUser.FindControl("lstExportSettlement"), DropDownList)
    Dim lstLCNegoBankReport As DropDownList = CType(frmUser.FindControl("lstLCNegoBankReport"), DropDownList)
    Dim lstBrokerSettlement As DropDownList = CType(frmUser.FindControl("lstBrokerSettlement"), DropDownList)
    Dim lstExternal As DropDownList = CType(frmUser.FindControl("lstExternal"), DropDownList)
    Dim lstReverseTR As DropDownList = CType(frmUser.FindControl("lstReverseTR"), DropDownList)
    Dim lstClaimBillEdit As DropDownList = CType(frmUser.FindControl("lstClaimBillEdit"), DropDownList)
    Dim lstBankMaster As DropDownList = CType(frmUser.FindControl("lstBankMaster"), DropDownList)
    Dim lstClaimBillVerify As DropDownList = CType(frmUser.FindControl("lstClaimBillVerify"), DropDownList)
    Dim lstUserAccount As DropDownList = CType(frmUser.FindControl("lstUserAccount"), DropDownList)
    Dim lstBudgetedFreightReport As DropDownList = CType(frmUser.FindControl("lstBudgetedFreightReport"), DropDownList)
    Dim lstShipmentSchedule As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule"), DropDownList)
    Dim lstInsuranceReport As DropDownList = CType(frmUser.FindControl("lstInsuranceReport"), DropDownList)
    Dim lstShipmentSchedule3Columns As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule3Columns"), DropDownList)
    Dim lstShortWeightClaimReport As DropDownList = CType(frmUser.FindControl("lstShortWeightClaimReport"), DropDownList)
    Dim lstOutstandingReceivableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingReceivableReport"), DropDownList)
    Dim lstImportSupplier As DropDownList = CType(frmUser.FindControl("lstImportSupplier"), DropDownList)
    Dim lstSIKOFReceipt As DropDownList = CType(frmUser.FindControl("lstSIKOFReceipt"), DropDownList)
    Dim lstMasterData As DropDownList = CType(frmUser.FindControl("lstMasterData"), DropDownList)


    Dim lblUserNameValueChanged As Label = CType(frmUser.FindControl("lblUserNameValueChanged"), Label)
    Dim lblEmailValueChanged As Label = CType(frmUser.FindControl("lblEmailValueChanged"), Label)
    Dim lblDepartmentValueChanged As Label = CType(frmUser.FindControl("lblDepartmentValueChanged"), Label)
    Dim lblStatusValueChanged As Label = CType(frmUser.FindControl("lblStatusValueChanged"), Label)
    Dim lblVesselValueChanged As Label = CType(frmUser.FindControl("lblVesselValueChanged"), Label)
    Dim lblOutstandingPayableReportValueChanged As Label = CType(frmUser.FindControl("lblOutstandingPayableReportValueChanged"), Label)
    Dim lblShipmentSupplierValueChanged As Label = CType(frmUser.FindControl("lblShipmentSupplierValueChanged"), Label)
    Dim lblICOFPositionReportValueChanged As Label = CType(frmUser.FindControl("lblICOFPositionReportValueChanged"), Label)
    Dim lblShipmentImportExportValueChanged As Label = CType(frmUser.FindControl("lblShipmentImportExportValueChanged"), Label)
    Dim lblLoanPositionReportValueChanged As Label = CType(frmUser.FindControl("lblLoanPositionReportValueChanged"), Label)
    Dim lblProvisionalInvoiceValueChanged As Label = CType(frmUser.FindControl("lblProvisionalInvoiceValueChanged"), Label)
    Dim lblMonthlyShipmentPLValueChanged As Label = CType(frmUser.FindControl("lblMonthlyShipmentPLValueChanged"), Label)
    Dim lblFinalInvoiceValueChanged As Label = CType(frmUser.FindControl("lblFinalInvoiceValueChanged"), Label)
    Dim lblDailyTransactionReportValueChanged As Label = CType(frmUser.FindControl("lblDailyTransactionReportValueChanged"), Label)
    Dim lblTRDetailsValueChanged As Label = CType(frmUser.FindControl("lblTRDetailsValueChanged"), Label)
    Dim lblPurchasesReportValueChanged As Label = CType(frmUser.FindControl("lblPurchasesReportValueChanged"), Label)
    Dim lblTRRedemptionValueChanged As Label = CType(frmUser.FindControl("lblTRRedemptionValueChanged"), Label)
    Dim lblMonthlyExportReportValueChanged As Label = CType(frmUser.FindControl("lblMonthlyExportReportValueChanged"), Label)
    Dim lblExportSettlementValueChanged As Label = CType(frmUser.FindControl("lblExportSettlementValueChanged"), Label)
    Dim lblLCNegoBankReportValueChanged As Label = CType(frmUser.FindControl("lblLCNegoBankReportValueChanged"), Label)
    Dim lblBrokerSettlementValueChanged As Label = CType(frmUser.FindControl("lblBrokerSettlementValueChanged"), Label)
    Dim lblExternalValueChanged As Label = CType(frmUser.FindControl("lblExternalValueChanged"), Label)
    Dim lblReverseTRValueChanged As Label = CType(frmUser.FindControl("lblReverseTRValueChanged"), Label)
    Dim lblClaimBillEditValueChanged As Label = CType(frmUser.FindControl("lblClaimBillEditValueChanged"), Label)
    Dim lblBankMasterValueChanged As Label = CType(frmUser.FindControl("lblBankMasterValueChanged"), Label)
    Dim lblClaimBillVerifyValueChanged As Label = CType(frmUser.FindControl("lblClaimBillVerifyValueChanged"), Label)
    Dim lblUserAccountValueChanged As Label = CType(frmUser.FindControl("lblUserAccountValueChanged"), Label)
    Dim lblBudgetedFreightReportValueChanged As Label = CType(frmUser.FindControl("lblBudgetedFreightReportValueChanged"), Label)
    Dim lblShipmentScheduleValueChanged As Label = CType(frmUser.FindControl("lblShipmentScheduleValueChanged"), Label)
    Dim lblInsuranceReportValueChanged As Label = CType(frmUser.FindControl("lblInsuranceReportValueChanged"), Label)
    Dim lblShipmentSchedule3ColumnsValueChanged As Label = CType(frmUser.FindControl("lblShipmentSchedule3ColumnsValueChanged"), Label)
    Dim lblShortWeightClaimReportValueChanged As Label = CType(frmUser.FindControl("lblShortWeightClaimReportValueChanged"), Label)
    Dim lblOutstandingReceivableReportValueChanged As Label = CType(frmUser.FindControl("lblOutstandingReceivableReportValueChanged"), Label)
    Dim lblImportSupplierValueChanged As Label = CType(frmUser.FindControl("lblImportSupplierValueChanged"), Label)
    Dim lblEmployeeIDValueChanged As Label = CType(frmUser.FindControl("lblEmployeeIDValueChanged"), Label)
    Dim lblEffectiveDateValueChanged As Label = CType(frmUser.FindControl("lblEffectiveDateValueChanged"), Label)
    Dim lblSIKOFReceiptValueChanged As Label = CType(frmUser.FindControl("lblSIKOFReceiptValueChanged"), Label)
    Dim lblMasterDataValueChanged As Label = CType(frmUser.FindControl("lblMasterDataValueChanged"), Label)

    objFPS = FPSManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)
    objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Text, objMessage)

    If Not objApproval Is Nothing Then
      If objApproval.Request_Type = GeneralManager.GetRequestNew Then
        lblUserNameValueChanged.CssClass = "cssLabelOK"
        lblEmailValueChanged.CssClass = "cssLabelOK"
        lblEmployeeIDValueChanged.CssClass = "cssLabelOK"
        lblDepartmentValueChanged.CssClass = "cssLabelOK"
        lblStatusValueChanged.CssClass = "cssLabelOK"
        lblVesselValueChanged.CssClass = "cssLabelOK"
        lblOutstandingPayableReportValueChanged.CssClass = "cssLabelOK"
        lblShipmentSupplierValueChanged.CssClass = "cssLabelOK"
        lblICOFPositionReportValueChanged.CssClass = "cssLabelOK"
        lblShipmentImportExportValueChanged.CssClass = "cssLabelOK"
        lblLoanPositionReportValueChanged.CssClass = "cssLabelOK"
        lblProvisionalInvoiceValueChanged.CssClass = "cssLabelOK"
        lblMonthlyShipmentPLValueChanged.CssClass = "cssLabelOK"
        lblFinalInvoiceValueChanged.CssClass = "cssLabelOK"
        lblDailyTransactionReportValueChanged.CssClass = "cssLabelOK"
        lblTRDetailsValueChanged.CssClass = "cssLabelOK"
        lblPurchasesReportValueChanged.CssClass = "cssLabelOK"
        lblTRRedemptionValueChanged.CssClass = "cssLabelOK"
        lblMonthlyExportReportValueChanged.CssClass = "cssLabelOK"
        lblExportSettlementValueChanged.CssClass = "cssLabelOK"
        lblLCNegoBankReportValueChanged.CssClass = "cssLabelOK"
        lblBrokerSettlementValueChanged.CssClass = "cssLabelOK"
        lblExternalValueChanged.CssClass = "cssLabelOK"
        lblReverseTRValueChanged.CssClass = "cssLabelOK"
        lblClaimBillEditValueChanged.CssClass = "cssLabelOK"
        lblBankMasterValueChanged.CssClass = "cssLabelOK"
        lblClaimBillVerifyValueChanged.CssClass = "cssLabelOK"
        lblUserAccountValueChanged.CssClass = "cssLabelOK"
        lblBudgetedFreightReportValueChanged.CssClass = "cssLabelOK"
        lblShipmentScheduleValueChanged.CssClass = "cssLabelOK"
        lblInsuranceReportValueChanged.CssClass = "cssLabelOK"
        lblShipmentSchedule3ColumnsValueChanged.CssClass = "cssLabelOK"
        lblShortWeightClaimReportValueChanged.CssClass = "cssLabelOK"
        lblOutstandingReceivableReportValueChanged.CssClass = "cssLabelOK"
        lblImportSupplierValueChanged.CssClass = "cssLabelOK"
        lblSIKOFReceiptValueChanged.CssClass = "cssLabelOK"
        lblMasterDataValueChanged.CssClass = "cssLabelOK"
      Else
        lblUserNameValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objFPS.User_Name
        lblEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objFPS.Email
        lblEmployeeIDValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objFPS.Employee_ID
        lblDepartmentValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objFPS.Department
        lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstStatusCode.Items.FindByValue(objFPS.Status_User).Text
        lblVesselValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstVessel.Items.FindByValue(objFPS.Vessel).Text
        lblOutstandingPayableReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstOutstandingPayableReport.Items.FindByValue(objFPS.Outstanding_Payable_Report).Text
        lblShipmentSupplierValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstShipmentSupplier.Items.FindByValue(objFPS.Shipment_Supplier).Text
        lblICOFPositionReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstICOFPositionReport.Items.FindByValue(objFPS.ICOF_Position_Report).Text
        lblShipmentImportExportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstShipmentImportExport.Items.FindByValue(objFPS.Shipment_Import_Export).Text
        lblLoanPositionReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstLoanPositionReport.Items.FindByValue(objFPS.Loan_Position_Report).Text
        lblProvisionalInvoiceValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstProvisionalInvoice.Items.FindByValue(objFPS.Provisional_Invoice).Text
        lblMonthlyShipmentPLValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstMonthlyShipmentPL.Items.FindByValue(objFPS.Monthly_Shipment_PL).Text
        lblFinalInvoiceValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstFinalInvoice.Items.FindByValue(objFPS.Final_Invoice).Text
        lblDailyTransactionReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstDailyTransactionReport.Items.FindByValue(objFPS.Daily_Transaction_Report).Text
        lblTRDetailsValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstTRDetails.Items.FindByValue(objFPS.TR_Details).Text
        lblPurchasesReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstPurchasesReport.Items.FindByValue(objFPS.Purchases_Report).Text
        lblTRRedemptionValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstTRRedemption.Items.FindByValue(objFPS.TR_Redemption).Text
        lblMonthlyExportReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstMonthlyExportReport.Items.FindByValue(objFPS.Monthly_Export_Report).Text
        lblExportSettlementValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstExportSettlement.Items.FindByValue(objFPS.Export_Settlement).Text
        lblLCNegoBankReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstLCNegoBankReport.Items.FindByValue(objFPS.LC_Nego_Bank_Report).Text
        lblBrokerSettlementValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstBrokerSettlement.Items.FindByValue(objFPS.Broker_Settlement).Text
        lblExternalValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstExternal.Items.FindByValue(objFPS.Gold_Hill).Text
        lblReverseTRValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstReverseTR.Items.FindByValue(objFPS.Reverse_TR).Text
        lblClaimBillEditValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstClaimBillEdit.Items.FindByValue(objFPS.Claim_Bill_Edit).Text
        lblBankMasterValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstBankMaster.Items.FindByValue(objFPS.Bank_Master).Text
        lblClaimBillVerifyValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstClaimBillVerify.Items.FindByValue(objFPS.Claim_Bill_Verify).Text
        lblUserAccountValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstUserAccount.Items.FindByValue(objFPS.User_Account).Text
        lblBudgetedFreightReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstBudgetedFreightReport.Items.FindByValue(objFPS.Budgeted_Freight_Report).Text
        lblShipmentScheduleValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstShipmentSchedule.Items.FindByValue(objFPS.Shipment_Schedule).Text
        lblInsuranceReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstInsuranceReport.Items.FindByValue(objFPS.Insurance_Report).Text
        lblShipmentSchedule3ColumnsValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstShipmentSchedule3Columns.Items.FindByValue(objFPS.Shipment_Schedule_3_Columns).Text
        lblShortWeightClaimReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstShortWeightClaimReport.Items.FindByValue(objFPS.Short_Weight_Claim_Report).Text
        lblOutstandingReceivableReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstOutstandingReceivableReport.Items.FindByValue(objFPS.Outstanding_Receivable_Report).Text
        lblImportSupplierValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstImportSupplier.Items.FindByValue(objFPS.Import_Supplier).Text
        lblSIKOFReceiptValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstSIKOFReceipt.Items.FindByValue(objFPS.SIKOF_Receipt).Text
        lblMasterDataValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstMasterData.Items.FindByValue(objFPS.Master_Data).Text
      End If
    End If
    If objFPS.User_Name <> txtUserName.Text Then
      lblUserNameValueChanged.Visible = True
    End If
    If objFPS.Email <> txtEmail.Text Then
      lblEmailValueChanged.Visible = True
    End If
    If objFPS.Employee_ID <> txtEmployeeID.Text Then
      lblEmployeeIDValueChanged.Visible = True
    End If
    If txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> "" Then
      lblEffectiveDateValueChanged.Visible = True
    End If
    If objFPS.Department <> txtDepartment.Text Then
      lblDepartmentValueChanged.Visible = True
    End If
    If objFPS.Status_User <> lstStatusCode.SelectedValue Then
      lblStatusValueChanged.Visible = True
    End If
    If objFPS.Vessel <> lstVessel.SelectedValue Then
      lblVesselValueChanged.Visible = True
    End If
    If objFPS.Outstanding_Payable_Report <> lstOutstandingPayableReport.SelectedValue Then
      lblOutstandingPayableReportValueChanged.Visible = True
    End If
    If objFPS.Shipment_Supplier <> lstShipmentSupplier.SelectedValue Then
      lblShipmentSupplierValueChanged.Visible = True
    End If
    If objFPS.ICOF_Position_Report <> lstICOFPositionReport.SelectedValue Then
      lblICOFPositionReportValueChanged.Visible = True
    End If
    If objFPS.Shipment_Import_Export <> lstShipmentImportExport.SelectedValue Then
      lblShipmentImportExportValueChanged.Visible = True
    End If
    If objFPS.Loan_Position_Report <> lstLoanPositionReport.SelectedValue Then
      lblLoanPositionReportValueChanged.Visible = True
    End If
    If objFPS.Provisional_Invoice <> lstProvisionalInvoice.SelectedValue Then
      lblProvisionalInvoiceValueChanged.Visible = True
    End If
    If objFPS.Monthly_Shipment_PL <> lstMonthlyShipmentPL.SelectedValue Then
      lblMonthlyShipmentPLValueChanged.Visible = True
    End If
    If objFPS.Final_Invoice <> lstFinalInvoice.SelectedValue Then
      lblFinalInvoiceValueChanged.Visible = True
    End If
    If objFPS.Daily_Transaction_Report <> lstDailyTransactionReport.SelectedValue Then
      lblDailyTransactionReportValueChanged.Visible = True
    End If
    If objFPS.TR_Details <> lstTRDetails.SelectedValue Then
      lblTRDetailsValueChanged.Visible = True
    End If
    If objFPS.Purchases_Report <> lstPurchasesReport.SelectedValue Then
      lblPurchasesReportValueChanged.Visible = True
    End If
    If objFPS.TR_Redemption <> lstTRRedemption.SelectedValue Then
      lblTRRedemptionValueChanged.Visible = True
    End If
    If objFPS.Monthly_Export_Report <> lstMonthlyExportReport.SelectedValue Then
      lblMonthlyExportReportValueChanged.Visible = True
    End If
    If objFPS.Export_Settlement <> lstExportSettlement.SelectedValue Then
      lblExportSettlementValueChanged.Visible = True
    End If
    If objFPS.LC_Nego_Bank_Report <> lstLCNegoBankReport.SelectedValue Then
      lblLCNegoBankReportValueChanged.Visible = True
    End If
    If objFPS.Broker_Settlement <> lstBrokerSettlement.SelectedValue Then
      lblBrokerSettlementValueChanged.Visible = True
    End If
    If objFPS.Gold_Hill <> lstExternal.SelectedValue Then
      lblExternalValueChanged.Visible = True
    End If
    If objFPS.Reverse_TR <> lstReverseTR.SelectedValue Then
      lblReverseTRValueChanged.Visible = True
    End If
    If objFPS.Claim_Bill_Edit <> lstClaimBillEdit.SelectedValue Then
      lblClaimBillEditValueChanged.Visible = True
    End If
    If objFPS.Bank_Master <> lstBankMaster.SelectedValue Then
      lblBankMasterValueChanged.Visible = True
    End If
    If objFPS.Claim_Bill_Verify <> lstClaimBillVerify.SelectedValue Then
      lblClaimBillVerifyValueChanged.Visible = True
    End If
    If objFPS.User_Account <> lstUserAccount.SelectedValue Then
      lblUserAccountValueChanged.Visible = True
    End If
    If objFPS.Budgeted_Freight_Report <> lstBudgetedFreightReport.SelectedValue Then
      lblBudgetedFreightReportValueChanged.Visible = True
    End If
    If objFPS.Shipment_Schedule <> lstShipmentSchedule.SelectedValue Then
      lblShipmentScheduleValueChanged.Visible = True
    End If
    If objFPS.Insurance_Report <> lstInsuranceReport.SelectedValue Then
      lblInsuranceReportValueChanged.Visible = True
    End If
    If objFPS.Shipment_Schedule_3_Columns <> lstShipmentSchedule3Columns.SelectedValue Then
      lblShipmentSchedule3ColumnsValueChanged.Visible = True
    End If
    If objFPS.Short_Weight_Claim_Report <> lstShortWeightClaimReport.SelectedValue Then
      lblShortWeightClaimReportValueChanged.Visible = True
    End If
    If objFPS.Outstanding_Receivable_Report <> lstOutstandingReceivableReport.SelectedValue Then
      lblOutstandingReceivableReportValueChanged.Visible = True
    End If
    If objFPS.Import_Supplier <> lstImportSupplier.SelectedValue Then
      lblImportSupplierValueChanged.Visible = True
    End If
    If objFPS.SIKOF_Receipt <> lstSIKOFReceipt.SelectedValue Then
      lblSIKOFReceiptValueChanged.Visible = True
    End If
    If objFPS.Master_Data <> lstMasterData.SelectedValue Then
      lblMasterDataValueChanged.Visible = True
    End If

    If objApproval IsNot Nothing Then
      If objApproval.Request_Type = GeneralManager.GetRequestNew Then
        lblUserNameValueChanged.Visible = True
        lblEmailValueChanged.Visible = True
        lblDepartmentValueChanged.Visible = True
        lblStatusValueChanged.Visible = True
        lblVesselValueChanged.Visible = True
        lblOutstandingPayableReportValueChanged.Visible = True
        lblShipmentSupplierValueChanged.Visible = True
        lblICOFPositionReportValueChanged.Visible = True
        lblShipmentImportExportValueChanged.Visible = True
        lblLoanPositionReportValueChanged.Visible = True
        lblProvisionalInvoiceValueChanged.Visible = True
        lblMonthlyShipmentPLValueChanged.Visible = True
        lblFinalInvoiceValueChanged.Visible = True
        lblDailyTransactionReportValueChanged.Visible = True
        lblTRDetailsValueChanged.Visible = True
        lblPurchasesReportValueChanged.Visible = True
        lblTRRedemptionValueChanged.Visible = True
        lblMonthlyExportReportValueChanged.Visible = True
        lblExportSettlementValueChanged.Visible = True
        lblLCNegoBankReportValueChanged.Visible = True
        lblBrokerSettlementValueChanged.Visible = True
        lblExternalValueChanged.Visible = True
        lblReverseTRValueChanged.Visible = True
        lblClaimBillEditValueChanged.Visible = True
        lblBankMasterValueChanged.Visible = True
        lblClaimBillVerifyValueChanged.Visible = True
        lblUserAccountValueChanged.Visible = True
        lblBudgetedFreightReportValueChanged.Visible = True
        lblShipmentScheduleValueChanged.Visible = True
        lblInsuranceReportValueChanged.Visible = True
        lblShipmentSchedule3ColumnsValueChanged.Visible = True
        lblShortWeightClaimReportValueChanged.Visible = True
        lblOutstandingReceivableReportValueChanged.Visible = True
        lblImportSupplierValueChanged.Visible = True
        lblSIKOFReceiptValueChanged.Visible = True
        lblMasterDataValueChanged.Visible = True
      End If
    End If

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub SetLimitedAdminAccess()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim cvDepartment As CustomValidator = CType(frmUser.FindControl("cvDepartment"), CustomValidator)
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    'If Current User is Limited Admin, Should not be able to edit/create LimitedAdmin or Admin
    'If Current User is Limited Admin, should not be able to reset password for OtherLimitedAdmin or Admin
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject
    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    If objUser IsNot Nothing Then
      If cvDepartment IsNot Nothing Then cvDepartment.Enabled = True
      If btnLockModeUser IsNot Nothing And txtDepartment.Text.ToLower.Contains("admin") Then
        If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
        'btnLockModeUser.CssClass = "cssButtonDisabled"
        btnLockModeUser.Visible = False
        If btnResetPassword IsNot Nothing And txtUserID.Text <> GeneralManager.GetCurrentUserID Then
          'btnResetPassword.CssClass = "cssButtonMidDisabled"
          btnResetPassword.Visible = False
        End If
      End If

      'Check for Admin/LimitedAdmin profile should not be used for Copy Profile
      If txtDepartment.Text.ToLower.Contains("admin") = True And btnCopyProfile IsNot Nothing Then
        btnCopyProfile.Visible = False
        'btnCopyProfile.CssClass = "cssButtonMidDisabled"
      End If
    End If
  End Sub

  Private Sub SaveInitialData()
    'For change validation
    If Not IsPostBack Then
      Dim coll As New NameValueCollection
      coll.Add("User_Name", DataBinder.Eval(frmUser.DataItem, "User_Name"))
      coll.Add("Email", DataBinder.Eval(frmUser.DataItem, "Email"))
      coll.Add("Department", DataBinder.Eval(frmUser.DataItem, "Department"))
      coll.Add("Request_Remarks", DataBinder.Eval(frmUser.DataItem, "Request_Remarks"))
      coll.Add("Effective_Date", DataBinder.Eval(frmUser.DataItem, "Effective_Date"))
      coll.Add("Effective_Time", DataBinder.Eval(frmUser.DataItem, "Effective_Time"))
      coll.Add("Vessel", DataBinder.Eval(frmUser.DataItem, "Vessel"))
      coll.Add("Shipment_Supplier", DataBinder.Eval(frmUser.DataItem, "Shipment_Supplier"))
      coll.Add("Shipment_Import_Export", DataBinder.Eval(frmUser.DataItem, "Shipment_Import_Export"))
      coll.Add("Provisional_Invoice", DataBinder.Eval(frmUser.DataItem, "Provisional_Invoice"))
      coll.Add("Final_Invoice", DataBinder.Eval(frmUser.DataItem, "Final_Invoice"))
      coll.Add("TR_Details", DataBinder.Eval(frmUser.DataItem, "TR_Details"))
      coll.Add("TR_Redemption", DataBinder.Eval(frmUser.DataItem, "TR_Redemption"))
      coll.Add("Export_Settlement", DataBinder.Eval(frmUser.DataItem, "Export_Settlement"))
      coll.Add("Broker_Settlement", DataBinder.Eval(frmUser.DataItem, "Broker_Settlement"))
      coll.Add("Reverse_TR", DataBinder.Eval(frmUser.DataItem, "Reverse_TR"))
      coll.Add("User_Account", DataBinder.Eval(frmUser.DataItem, "User_Account"))
      coll.Add("Shipment_Schedule", DataBinder.Eval(frmUser.DataItem, "Shipment_Schedule"))
      coll.Add("Shipment_Schedule_3_Columns", DataBinder.Eval(frmUser.DataItem, "Shipment_Schedule_3_Columns"))
      coll.Add("Outstanding_Receivable_Report", DataBinder.Eval(frmUser.DataItem, "Outstanding_Receivable_Report"))
      coll.Add("Outstanding_Payable_Report", DataBinder.Eval(frmUser.DataItem, "Outstanding_Payable_Report"))
      coll.Add("ICOF_Position_Report", DataBinder.Eval(frmUser.DataItem, "ICOF_Position_Report"))
      coll.Add("Loan_Position_Report", DataBinder.Eval(frmUser.DataItem, "Loan_Position_Report"))
      coll.Add("Monthly_Shipment_PL", DataBinder.Eval(frmUser.DataItem, "Monthly_Shipment_PL"))
      coll.Add("Daily_Transaction_Report", DataBinder.Eval(frmUser.DataItem, "Daily_Transaction_Report"))
      coll.Add("Purchases_Report", DataBinder.Eval(frmUser.DataItem, "Purchases_Report"))
      coll.Add("Monthly_Export_Report", DataBinder.Eval(frmUser.DataItem, "Monthly_Export_Report"))
      coll.Add("LC_Nego_Bank_Report", DataBinder.Eval(frmUser.DataItem, "LC_Nego_Bank_Report"))
      coll.Add("External", DataBinder.Eval(frmUser.DataItem, "External"))
      coll.Add("Claim_Bill_Edit", DataBinder.Eval(frmUser.DataItem, "Claim_Bill_Edit"))
      coll.Add("Claim_Bill_Verify", DataBinder.Eval(frmUser.DataItem, "Claim_Bill_Verify"))
      coll.Add("Budgeted_Freight_Report", DataBinder.Eval(frmUser.DataItem, "Budgeted_Freight_Report"))
      coll.Add("Insurance_Report", DataBinder.Eval(frmUser.DataItem, "Insurance_Report"))
      coll.Add("Short_Weight_Claim_Report", DataBinder.Eval(frmUser.DataItem, "Short_Weight_Claim_Report"))
      OldData = coll
    End If
  End Sub

  Private Function CheckDataChanged(ByRef rObjMessage As MessageObject) As Boolean

    Dim blnChangedData As Boolean = False
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim lstVessel As DropDownList = CType(frmUser.FindControl("lstVessel"), DropDownList)
    Dim lstOutstandingPayableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingPayableReport"), DropDownList)
    Dim lstShipmentSupplier As DropDownList = CType(frmUser.FindControl("lstShipmentSupplier"), DropDownList)
    Dim lstICOFPositionReport As DropDownList = CType(frmUser.FindControl("lstICOFPositionReport"), DropDownList)
    Dim lstShipmentImportExport As DropDownList = CType(frmUser.FindControl("lstShipmentImportExport"), DropDownList)
    Dim lstLoanPositionReport As DropDownList = CType(frmUser.FindControl("lstLoanPositionReport"), DropDownList)
    Dim lstProvisionalInvoice As DropDownList = CType(frmUser.FindControl("lstProvisionalInvoice"), DropDownList)
    Dim lstMonthlyShipmentPL As DropDownList = CType(frmUser.FindControl("lstMonthlyShipmentPL"), DropDownList)
    Dim lstFinalInvoice As DropDownList = CType(frmUser.FindControl("lstFinalInvoice"), DropDownList)
    Dim lstDailyTransactionReport As DropDownList = CType(frmUser.FindControl("lstDailyTransactionReport"), DropDownList)
    Dim lstTRDetails As DropDownList = CType(frmUser.FindControl("lstTRDetails"), DropDownList)
    Dim lstPurchasesReport As DropDownList = CType(frmUser.FindControl("lstPurchasesReport"), DropDownList)
    Dim lstTRRedemption As DropDownList = CType(frmUser.FindControl("lstTRRedemption"), DropDownList)
    Dim lstMonthlyExportReport As DropDownList = CType(frmUser.FindControl("lstMonthlyExportReport"), DropDownList)
    Dim lstExportSettlement As DropDownList = CType(frmUser.FindControl("lstExportSettlement"), DropDownList)
    Dim lstLCNegoBankReport As DropDownList = CType(frmUser.FindControl("lstLCNegoBankReport"), DropDownList)
    Dim lstBrokerSettlement As DropDownList = CType(frmUser.FindControl("lstBrokerSettlement"), DropDownList)
    Dim lstExternal As DropDownList = CType(frmUser.FindControl("lstExternal"), DropDownList)
    Dim lstReverseTR As DropDownList = CType(frmUser.FindControl("lstReverseTR"), DropDownList)
    Dim lstClaimBillEdit As DropDownList = CType(frmUser.FindControl("lstClaimBillEdit"), DropDownList)
    Dim lstBankMaster As DropDownList = CType(frmUser.FindControl("lstBankMaster"), DropDownList)
    Dim lstClaimBillVerify As DropDownList = CType(frmUser.FindControl("lstClaimBillVerify"), DropDownList)
    Dim lstUserAccount As DropDownList = CType(frmUser.FindControl("lstUserAccount"), DropDownList)
    Dim lstBudgetedFreightReport As DropDownList = CType(frmUser.FindControl("lstBudgetedFreightReport"), DropDownList)
    Dim lstShipmentSchedule As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule"), DropDownList)
    Dim lstInsuranceReport As DropDownList = CType(frmUser.FindControl("lstInsuranceReport"), DropDownList)
    Dim lstShipmentSchedule3Columns As DropDownList = CType(frmUser.FindControl("lstShipmentSchedule3Columns"), DropDownList)
    Dim lstShortWeightClaimReport As DropDownList = CType(frmUser.FindControl("lstShortWeightClaimReport"), DropDownList)
    Dim lstOutstandingReceivableReport As DropDownList = CType(frmUser.FindControl("lstOutstandingReceivableReport"), DropDownList)
    Dim lstImportSupplier As DropDownList = CType(frmUser.FindControl("lstImportSupplier"), DropDownList)
    Dim lstSIKOFReceipt As DropDownList = CType(frmUser.FindControl("lstSIKOFReceipt"), DropDownList)
    Dim lstMasterData As DropDownList = CType(frmUser.FindControl("lstMasterData"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)

    If String.Compare(OldData("User_Name"), txtUserName.Text, True) <> 0 Or _
      String.Compare(OldData("Email"), txtEmail.Text, True) <> 0 Or _
      String.Compare(OldData("Department"), txtDepartment.Text, True) Or _
      String.Compare(OldData("Request_Remarks"), txtRemarks.Text, True) <> 0 Or _
      CInt(OldData("Vessel")) <> CInt(lstVessel.SelectedValue) Or _
      CInt(OldData("Shipment_Supplier")) <> CInt(lstShipmentSupplier.SelectedValue) Or _
      CInt(OldData("Shipment_Import_Export")) <> CInt(lstShipmentImportExport.SelectedValue) Or _
      CInt(OldData("Provisional_Invoice")) <> CInt(lstProvisionalInvoice.SelectedValue) Or _
      CInt(OldData("Final_Invoice")) <> CInt(lstFinalInvoice.SelectedValue) Or _
      CInt(OldData("TR_Details")) <> CInt(lstTRDetails.SelectedValue) Or _
      CInt(OldData("TR_Redemption")) <> CInt(lstTRRedemption.SelectedValue) Or _
      CInt(OldData("Export_Settlement")) <> CInt(lstExportSettlement.SelectedValue) Or _
      CInt(OldData("Broker_Settlement")) <> CInt(lstBrokerSettlement.SelectedValue) Or _
      CInt(OldData("Reverse_TR")) <> CInt(lstReverseTR.SelectedValue) Or _
      CInt(OldData("User_Account")) <> CInt(lstUserAccount.SelectedValue) Or _
      CInt(OldData("Shipment_Schedule")) <> CInt(lstShipmentSchedule.SelectedValue) Or _
      CInt(OldData("Shipment_Schedule_3_Columns")) <> CInt(lstShipmentSchedule3Columns.SelectedValue) Or _
      CInt(OldData("Outstanding_Receivable_Report")) <> CInt(lstOutstandingReceivableReport.SelectedValue) Or _
      CInt(OldData("Outstanding_Payable_Report")) <> CInt(lstOutstandingPayableReport.SelectedValue) Or _
      CInt(OldData("ICOF_Position_Report")) <> CInt(lstICOFPositionReport.SelectedValue) Or _
      CInt(OldData("Loan_Position_Report")) <> CInt(lstLoanPositionReport.SelectedValue) Or _
      CInt(OldData("Monthly_Shipment_PL")) <> CInt(lstMonthlyShipmentPL.SelectedValue) Or _
      CInt(OldData("Daily_Transaction_Report")) <> CInt(lstDailyTransactionReport.SelectedValue) Or _
      CInt(OldData("Purchases_Report")) <> CInt(lstPurchasesReport.SelectedValue) Or _
      CInt(OldData("Monthly_Export_Report")) <> CInt(lstMonthlyExportReport.SelectedValue) Or _
      CInt(OldData("LC_Nego_Bank_Report")) <> CInt(lstLCNegoBankReport.SelectedValue) Or _
      CInt(OldData("External")) <> CInt(lstExternal.SelectedValue) Or _
      CInt(OldData("Claim_Bill_Edit")) <> CInt(lstClaimBillEdit.SelectedValue) Or _
      CInt(OldData("Claim_Bill_Verify")) <> CInt(lstClaimBillVerify.SelectedValue) Or _
      CInt(OldData("Budgeted_Freight_Report")) <> CInt(lstBudgetedFreightReport.SelectedValue) Or _
      CInt(OldData("Insurance_Report")) <> CInt(lstInsuranceReport.SelectedValue) Or _
      CInt(OldData("Short_Weight_Claim_Report")) <> CInt(lstShortWeightClaimReport.SelectedValue) Then
      blnChangedData = True
    End If
    'Effective Date
    If Not blnChangedData Then
      If OldData("Effective_Date") <> "" Then
        Dim dtExistingEffectiveDate As Date = DateTime.Parse(OldData("Effective_Date") & " " & OldData("Effective_Time"))
        Dim dtRequestedEffectiveDate As Date = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
        blnChangedData = DateTime.Compare(dtRequestedEffectiveDate, dtExistingEffectiveDate) <> 0
      End If
    End If
    If Not blnChangedData Then
      rObjMessage = New MessageObject
      rObjMessage.MsgCode = "NoChangesFound"
      rObjMessage.MsgType = "E"
      Return False
    Else
      Return True
    End If
  End Function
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

    Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim objMessage As MessageObject = Nothing

    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
      Dim strLockedMessage As String = ""


      Dim strSessionID As String = UserManager.GetUserObjectProperty().Section_ID
      Dim strRecordID As String = txtUserID.Text

      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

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

      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_EditMode_AllButton()
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)
    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)
    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
    Dim pnlSystemSetup As Panel = CType(frmUser.FindControl("pnlSystemSetup"), Panel)
    Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
    Dim btnAcknowledge As Button = CType(frmUser.FindControl("btnAcknowledge"), Button)
    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)
    Dim pnlAdditionalField As Panel = CType(frmUser.FindControl("pnlAdditionalField"), Panel)
    Dim txtApprovalStatus As HiddenField = CType(frmUser.FindControl("txtApprovalStatus"), HiddenField)

    If lstStatusCode.SelectedValue <> GeneralManager.GetStatusActive Then
      If txtApprovalStatus.Value = GeneralManager.GetRequestStatusRejected Then
        btnReactivateUser.Visible = False
        'btnReactivateUser.CssClass = "cssButtonMidDisabled"
        btnSaveUser.Visible = False
        ' btnSaveUser.CssClass = "cssButtonDisabled"
        btnSaveNewUser.Visible = False
        'btnSaveNewUser.CssClass = "cssButtonDisabled"
        'btnDeleteUser.Enabled = False
        'If Request.QueryString("sourceTable") = "" Then
        '  btnDeleteUser.CssClass = "cssButtonMidDisabled"
        'Else
        '  btnDeleteUser.CssClass = "cssButtonDisabled"
        'End If
        btnResetPassword.Visible = False
        'btnResetPassword.CssClass = "cssButtonMidDisabled"
        'btnSubmit.Enabled = False
        'btnSubmit.CssClass = "cssButtonDisabled"

      ElseIf txtApprovalStatus.Value <> "" And txtApprovalStatus.Value <> GeneralManager.GetRequestStatusCancelled Then
        If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
        'btnReactivateUser.Enabled = True
        'btnReactivateUser.CssClass = "cssButtonMid"

        btnReactivateUser.Visible = False
        'btnReactivateUser.CssClass = "cssButtonMidDisabled"
        btnReactivateUser.Visible = False
        'btnReactivateUser.CssClass = "cssButtonMidDisabled"
        btnSaveUser.Visible = False
        'btnSaveUser.CssClass = "cssButtonDisabled"
        btnSaveNewUser.Visible = False
        'btnSaveNewUser.CssClass = "cssButtonDisabled"
        btnDeleteUser.Visible = False
        'If Request.QueryString("sourceTable") = "" Then
        '  btnDeleteUser.CssClass = "cssButtonMidDisabled"
        'Else
        '  btnDeleteUser.CssClass = "cssButtonDisabled"
        'End If
        btnResetPassword.Visible = False
        ' btnResetPassword.CssClass = "cssButtonMidDisabled"
        pnlSystemSetup.Enabled = False
        pnlAdditionalField.Enabled = False
      End If
      btnLockModeUser.Visible = False
      ' btnLockModeUser.CssClass = "cssButtonDisabled"
      If Request.QueryString("sourceTable") = "" Then
        btnDeleteUser.Enabled = False
        btnDeleteUser.CssClass = "cssButtonMidDisabled"
        btnSubmit.Enabled = False
        btnSubmit.CssClass = "cssButtonDisabled"
      End If
    Else
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
      btnLockModeUser.Visible = True
      'btnLockModeUser.CssClass = "cssButton"
      'btnResetPassword.Enabled = True
      'btnResetPassword.CssClass = "cssButtonMid"
    End If

    ' If txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingHODApproval Or txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
    If txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingHODApproval Or _
     txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingAccountApproval Or _
     txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
      If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
      btnLockModeUser.Visible = False
      'btnLockModeUser.CssClass = "cssButtonDisabled"
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
      btnSubmit.Visible = False
      'btnSubmit.CssClass = "cssButtonDisabled"
      btnAcknowledge.Visible = False
      'btnAcknowledge.CssClass = "cssButtonMidDisabled"
    ElseIf txtApprovalStatus.Value = GeneralManager.GetRequestStatusRejected Then
      'If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
      btnLockModeUser.Visible = True
      'btnLockModeUser.CssClass = "cssButton"
      'btnReactivateUser.Enabled = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
      'btnSubmit.Enabled = False
      'btnSubmit.CssClass = "cssButtonDisabled"
      'btnAcknowledge.Enabled = True
      'btnAcknowledge.CssClass = "cssButtonMid"
      'btnPrintUser.Enabled = False
      'btnPrintUser.CssClass = "cssButtonDisabled"
    ElseIf txtApprovalStatus.Value = GeneralManager.GetRequestStatusCancelled Then

      btnAcknowledge.Visible = False
      'btnAcknowledge.CssClass = "cssButtonMidDisabled"
    ElseIf txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
      btnSubmit.Visible = False
      'btnSubmit.CssClass = "cssButtonDisabled"
      btnLockModeUser.Visible = False
      'btnLockModeUser.CssClass = "cssButtonDisabled"

    ElseIf txtApprovalStatus.Value = "" Then
      btnAcknowledge.Visible = False
      'btnAcknowledge.CssClass = "cssButtonMidDisabled"
      btnPrintUser.Visible = False
      'btnPrintUser.CssClass = "cssButtonDisabled"
    End If


    If Request.QueryString("sourceTable") <> GeneralManager.GetTemporaryTable Then
      If txtApprovalStatus.Value <> "" Then
        If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
        btnLockModeUser.Visible = False
        'btnLockModeUser.CssClass = "cssButtonDisabled"
        btnReactivateUser.Visible = False
        'btnReactivateUser.CssClass = "cssButtonMidDisabled"
        btnSubmit.Visible = False
        'btnSubmit.CssClass = "cssButtonDisabled"
        btnAcknowledge.Visible = False
        'btnAcknowledge.CssClass = "cssButtonMidDisabled"
        btnPrintUser.Visible = False
        'btnPrintUser.CssClass = "cssButtonDisabled"
      Else
        Dim objFPS As FPS
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        objFPS = FPSManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
        If objFPS.User_ID <> "" Then
          If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
          btnLockModeUser.Visible = False
          'btnLockModeUser.CssClass = "cssButtonDisabled"
          btnReactivateUser.Visible = False
          'btnReactivateUser.CssClass = "cssButtonMidDisabled"
          btnSubmit.Visible = False
          'btnSubmit.CssClass = "cssButtonDisabled"
          btnAcknowledge.Visible = False
          'btnAcknowledge.CssClass = "cssButtonMidDisabled"
          btnPrintUser.Visible = False
          'btnPrintUser.CssClass = "cssButtonDisabled"
        Else
          btnLockModeUser.Visible = True
          If btnLockModeUser.CommandArgument = "View" Then
            btnSubmit.Visible = True
            'btnSubmit.CssClass = "cssButton"
          Else
            btnSubmit.Visible = False
            'btnSubmit.CssClass = "cssButtonDisabled"
          End If
        End If
      End If
    End If
  End Sub

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("FPUH002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("FPUH003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserButton()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)

    If (UserManager.GetIsRestrictedAccess("FPUH007", True)) Then
      btnLockModeUser.Visible = False
      'btnLockModeUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)

    If (UserManager.GetIsRestrictedAccess("FPUH005", True)) Then
      btnSaveUser.Visible = False
      'btnSaveUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("FPUH004", True)) Or (UserManager.GetIsRestrictedAccess("FPUH005", True)) Then
      btnSaveNewUser.Visible = False
      'btnSaveNewUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserButton()

    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)

    If (UserManager.GetIsRestrictedAccess("FPUH006", True)) Then
      btnDeleteUser.Visible = False
      'btnDeleteUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserButton()

    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("FPUH004", True)) Then
      btnAddNewUser.Visible = False
      'btnAddNewUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserButton()

    'Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("FPUH008", True)) Then
    '  btnAuditUser.Enabled = False
    '  btnAuditUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintUserButton()

    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)

    If (UserManager.GetIsRestrictedAccess("FPUH009", True)) Then
      btnPrintUser.Visible = False
      'btnPrintUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_ResetPasswordUserButton()

    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)

    If (UserManager.GetIsRestrictedAccess("FPUH010", True)) Then
      btnResetPassword.Visible = False
      'btnResetPassword.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_UserPasswordAccess()

    'Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)

    'If (UserManager.GetIsRestrictedAccess("FPUH011", True)) Then
    '  lblUserPassword.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_ReactivateUserButton()

    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)

    If (UserManager.GetIsRestrictedAccess("FPUH013", True)) Then
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SubmitUserButton()

    Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)

    If (UserManager.GetIsRestrictedAccess("FPUH014", True)) Then
      btnSubmit.Visible = False
      'btnSubmit.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_CopyProfileButton()

    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)

    If (UserManager.GetIsRestrictedAccess("FPUH015", True)) Then
      btnCopyProfile.Visible = False
      'btnCopyProfile.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

#End Region
End Class
