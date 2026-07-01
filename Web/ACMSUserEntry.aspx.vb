Imports System.IO
Imports System.Collections.Generic

Partial Class ACMSUserEntry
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
      Dim lblUserGroup As Label = CType(frmUser.FindControl("lblUserGroup"), Label)
      Dim lblDeleted As Label = CType(frmUser.FindControl("lblDeleted"), Label)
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
      Dim rfvUserGroup As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserGroup"), RequiredFieldValidator)
      Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)

      '--- Set Language
      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = objSystemAccess.System_Description
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName

      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry

      lblUserID.Text = Resources.Caption.UserID
      lblUserName.Text = Resources.Caption.UserName
      lblEmail.Text = Resources.Caption.Email
      lblEmployeeID.Text = Resources.Caption.EmployeeID
      lblDepartment.Text = Resources.ACMSCaption.Department
      lblUserGroup.Text = Resources.ACMSCaption.UserGroup
      lblDeleted.Text = Resources.ACMSCaption.Deleted
      If lblEffectiveDate IsNot Nothing Then lblEffectiveDate.Text = Resources.Caption.RequestEffectiveDate
      If lblRemarks IsNot Nothing Then lblRemarks.Text = Resources.Caption.Remarks

      btnSaveUser.Text = Resources.Caption.ButtonSaveAsDraft
      btnSaveNewUser.Text = Resources.Caption.ButtonSaveNew
      btnSubmit.Text = Resources.Caption.ButtonSubmit
      If btnSubmit IsNot Nothing Then btnSubmit.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSubmit, Nothing) + ";")

      If btnSaveUser IsNot Nothing Then btnSaveUser.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSaveUser, Nothing) + ";")
 
      btnCloseUser.Text = Resources.Caption.ButtonClose
      btnHelp.Text = Resources.Caption.ButtonHelp

      rfvUserName.ErrorMessage = Resources.Message.UserNameRequired
      rfvEmail.ErrorMessage = Resources.Message.EmailRequired
      revEmail.ErrorMessage = Resources.Message.RegularExpressionValidatorEmail
      rfvDepartment.ErrorMessage = Resources.ACMSMessage.DepartmentRequired
      rfvUserGroup.ErrorMessage = Resources.Message.GroupRequired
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

        If Request.QueryString("sourceTable") = "" Then
          litDeleteUserConfirmation.Text = Resources.Message.InactiveConfirmation
        Else
          litDeleteUserConfirmation.Text = Resources.Message.DeleteConfirmation
        End If

        litResetPasswordConfirmation.Text = Resources.Message.ResetPasswordConfirmation
        litResetPasswordDone.Text = Resources.Message.ResetPasswordCompletion
        litReactivateUserConfirmation.Text = Resources.Message.ReactivateUserConfirmation

        '--------------------User group settings 
        Dim lblGroupSetup As Label = CType(frmUser.FindControl("lblGroupSetup"), Label)
        Dim chkMaster As CheckBox = CType(frmUser.FindControl("chkMaster"), CheckBox)
        Dim chkBasis As CheckBox = CType(frmUser.FindControl("chkBasis"), CheckBox)
        Dim chkBusinessPartner As CheckBox = CType(frmUser.FindControl("chkBusinessPartner"), CheckBox)
        Dim chkContainerSize As CheckBox = CType(frmUser.FindControl("chkContainerSize"), CheckBox)
        Dim chkContractTerms As CheckBox = CType(frmUser.FindControl("chkContractTerms"), CheckBox)
        Dim chkCountry As CheckBox = CType(frmUser.FindControl("chkCountry"), CheckBox)
        Dim chkCurrency As CheckBox = CType(frmUser.FindControl("chkCurrency"), CheckBox)
        Dim chkPacking As CheckBox = CType(frmUser.FindControl("chkPacking"), CheckBox)
        Dim chkPaymentTerms As CheckBox = CType(frmUser.FindControl("chkPaymentTerms"), CheckBox)
        Dim chkPort As CheckBox = CType(frmUser.FindControl("chkPort"), CheckBox)
        Dim chkProduct As CheckBox = CType(frmUser.FindControl("chkProduct"), CheckBox)
        Dim chkProductGroup As CheckBox = CType(frmUser.FindControl("chkProductGroup"), CheckBox)
        Dim chkProductGroupPacking As CheckBox = CType(frmUser.FindControl("chkProductGroupPacking"), CheckBox)
        Dim chkProductGroupUOM As CheckBox = CType(frmUser.FindControl("chkProductGroupUOM"), CheckBox)
        Dim chkTradeOffice As CheckBox = CType(frmUser.FindControl("chkTradeOffice"), CheckBox)
        Dim chkUOM As CheckBox = CType(frmUser.FindControl("chkUOM"), CheckBox)
        Dim chkVessel As CheckBox = CType(frmUser.FindControl("chkVessel"), CheckBox)
        Dim chkWeightQuality As CheckBox = CType(frmUser.FindControl("chkWeightQuality"), CheckBox)
        Dim chkMaintenance As CheckBox = CType(frmUser.FindControl("chkMaintenance"), CheckBox)
        Dim chkContractEnquiry As CheckBox = CType(frmUser.FindControl("chkContractEnquiry"), CheckBox)
        Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
        Dim chkCreateUpdateContract As CheckBox = CType(frmUser.FindControl("chkCreateUpdateContract"), CheckBox)
        Dim chkCopyContract As CheckBox = CType(frmUser.FindControl("chkCopyContract"), CheckBox)
        Dim chkDefaultContract As CheckBox = CType(frmUser.FindControl("chkDefaultContract"), CheckBox)
        Dim chkDeleteContract As CheckBox = CType(frmUser.FindControl("chkDeleteContract"), CheckBox)
        Dim chkSplitContract As CheckBox = CType(frmUser.FindControl("chkSplitContract"), CheckBox)
        Dim chkLinkUnlinkContract As CheckBox = CType(frmUser.FindControl("chkLinkUnlinkContract"), CheckBox)
        Dim chkGenerateDraftContract As CheckBox = CType(frmUser.FindControl("chkGenerateDraftContract"), CheckBox)
        Dim chkUpdateGoldenRulesPrice As CheckBox = CType(frmUser.FindControl("chkUpdateGoldenRulesPrice"), CheckBox)
        Dim chkMatchUnmatchedQty As CheckBox = CType(frmUser.FindControl("chkMatchUnmatchedQty"), CheckBox)
        Dim chkContractAudit As CheckBox = CType(frmUser.FindControl("chkContractAudit"), CheckBox)
        Dim chkTools As CheckBox = CType(frmUser.FindControl("chkTools"), CheckBox)
        Dim chkBLUpdating As CheckBox = CType(frmUser.FindControl("chkBLUpdating"), CheckBox)
        Dim chkConfirmSCPC As CheckBox = CType(frmUser.FindControl("chkConfirmSCPC"), CheckBox)
        Dim chkExportFPS As CheckBox = CType(frmUser.FindControl("chkExportFPS"), CheckBox)
        Dim chkReport As CheckBox = CType(frmUser.FindControl("chkReport"), CheckBox)
        Dim chkContractReport As CheckBox = CType(frmUser.FindControl("chkContractReport"), CheckBox)
        Dim chkContractListing As CheckBox = CType(frmUser.FindControl("chkContractListing"), CheckBox)

        Dim chkSetup As CheckBox = CType(frmUser.FindControl("chkSetup"), CheckBox)
        Dim chkDefaultValueSetup As CheckBox = CType(frmUser.FindControl("chkDefaultValueSetup"), CheckBox)
        Dim chkUserSetup As CheckBox = CType(frmUser.FindControl("chkUserSetup"), CheckBox)
        Dim chkUserGroupAccessRights As CheckBox = CType(frmUser.FindControl("chkUserGroupAccessRights"), CheckBox)
        Dim chkResetUserPassword As CheckBox = CType(frmUser.FindControl("chkResetUserPassword"), CheckBox)

        lblGroupSetup.Text = Resources.ACMSCaption.GroupSetting
        chkMaster.Text = Resources.ACMSCaption.Master
        chkBasis.Text = Resources.ACMSCaption.Basis
        chkBusinessPartner.Text = Resources.ACMSCaption.BusinessPartner
        chkContainerSize.Text = Resources.ACMSCaption.ContainersSize
        chkContractTerms.Text = Resources.ACMSCaption.ContractTerms
        chkCountry.Text = Resources.ACMSCaption.Country
        chkCurrency.Text = Resources.ACMSCaption.Currency
        chkPacking.Text = Resources.ACMSCaption.Packing
        chkPaymentTerms.Text = Resources.ACMSCaption.PaymentTerms
        chkPort.Text = Resources.ACMSCaption.Port
        chkProduct.Text = Resources.ACMSCaption.Product
        chkProductGroup.Text = Resources.ACMSCaption.ProductGroup
        chkProductGroupPacking.Text = Resources.ACMSCaption.ProductGroupPacking
        chkProductGroupUOM.Text = Resources.ACMSCaption.ProductGroupUOM
        chkTradeOffice.Text = Resources.ACMSCaption.TradeOffice
        chkUOM.Text = Resources.ACMSCaption.UOM
        chkVessel.Text = Resources.ACMSCaption.Vessel
        chkWeightQuality.Text = Resources.ACMSCaption.WeightQuality
        chkMaintenance.Text = Resources.ACMSCaption.Maintenance
        chkContractEnquiry.Text = Resources.ACMSCaption.ContractEnquiry
        chkContract.Text = Resources.ACMSCaption.Contract
        chkCreateUpdateContract.Text = Resources.ACMSCaption.CreateUpdateContract
        chkCopyContract.Text = Resources.ACMSCaption.CopyContract
        chkDefaultContract.Text = Resources.ACMSCaption.DefaultContract
        chkDeleteContract.Text = Resources.ACMSCaption.DeleteContract
        chkSplitContract.Text = Resources.ACMSCaption.SplitContract
        chkLinkUnlinkContract.Text = Resources.ACMSCaption.LinkUnlinkContract
        chkGenerateDraftContract.Text = Resources.ACMSCaption.GenerateDraftContract
        chkUpdateGoldenRulesPrice.Text = Resources.ACMSCaption.UpdateGoldenRulesPrice
        chkMatchUnmatchedQty.Text = Resources.ACMSCaption.MatchUnmatchedQty
        chkContractAudit.Text = Resources.ACMSCaption.Audit
        chkTools.Text = Resources.ACMSCaption.Tools
        chkBLUpdating.Text = Resources.ACMSCaption.BLUpdating
        chkConfirmSCPC.Text = Resources.ACMSCaption.ConfirmSCPC
        chkExportFPS.Text = Resources.ACMSCaption.ExportFPS
        chkReport.Text = Resources.ACMSCaption.Report
        chkContractReport.Text = Resources.ACMSCaption.Contract
        chkContractListing.Text = Resources.ACMSCaption.ContractListing

        chkSetup.Text = Resources.ACMSCaption.Setup
        chkDefaultValueSetup.Text = Resources.ACMSCaption.DefaultValueSetup
        chkUserSetup.Text = Resources.ACMSCaption.UserSetup
        chkUserGroupAccessRights.Text = Resources.ACMSCaption.UserGroupAccessRights
        chkResetUserPassword.Text = Resources.ACMSCaption.ResetUserPassword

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
      '--- Set expression
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig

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
      Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
      Dim revEmployeeID As RegularExpressionValidator = CType(frmUser.FindControl("revEmployeeID"), RegularExpressionValidator)
      Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)
      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
      Dim txtOrgStructDept As HiddenField = CType(frmUser.FindControl("txtOrgStructDept"), HiddenField)


      '--- Set expression
      revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
      revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      SetLimitedAdminAccess()
      If Not Page.IsPostBack Then

        gppUser.TargetControlID = txtSelectedUserID.ClientID
      End If

      Dim objUser As User = Nothing
      Dim objMessage As MessageObject = Nothing
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser IsNot Nothing Then
        If objUser.Group_Code <> "" Then
          Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
          Dim lstAdminGroup As List(Of ACMS) = New List(Of ACMS)
          Dim objAdminGroup As ACMS = Nothing
          lstAdminGroup = ACMSManager.GetAdminUserGroups(Request.QueryString("t"), objMessage)
          For Each objAdminGroup In lstAdminGroup
            lstUserGroup.Items.Remove(New ListItem(objAdminGroup.User_Group_Name, objAdminGroup.User_Group_ID))
          Next
          lstAdminGroup = ACMSManager.GetLimitedAdminUserGroups(Request.QueryString("t"), objMessage)
          For Each objAdminGroup In lstAdminGroup
            lstUserGroup.Items.Remove(New ListItem(objAdminGroup.User_Group_Name, objAdminGroup.User_Group_ID))
          Next
        End If
      End If

      If Request.QueryString("eid") IsNot Nothing Then
        If Request.QueryString("eid") <> "" Then
          txtSelectedUserID.Value = Request.QueryString("eid")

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
    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("System_Code") = Request.QueryString("t")
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Values("User_Group_ID") = lstUserGroup.SelectedValue
    'If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
    e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
    'Else
    'e.Values("Source_Table_Type") = ""
    'End If

  End Sub

  Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUser.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("System_Code") = Request.QueryString("t")
    e.NewValues("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.NewValues("User_Group_ID") = lstUserGroup.SelectedValue
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.NewValues("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.NewValues("Source_Table_Type") = ""
    End If

    Dim dtExistingEffectiveDate As Date = DateTime.Parse(e.OldValues("Effective_Date") & " " & e.OldValues("Effective_Time"))
    Dim dtRequestedEffectiveDate As Date = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
    If DateTime.Compare(dtExistingEffectiveDate, dtRequestedEffectiveDate) <> 0 Then
      e.NewValues("Changed_EffectiveDate") = True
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
          ApprovalManager.TransferACMSUsers(objSystemAccess, "", objMessage)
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
        'Call BackToBrowsePage()
        btnLockModeUser_Click()
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

        If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
        If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
          'ApprovalManager.TransferEffectiveUser(True, objMessage)
          ApprovalManager.TransferACMSUsers(objSystemAccess, "", objMessage)
          ReloadPage("")
          'BackToRequestList()
        Else
          ReloadPage(GeneralManager.GetTemporaryTable)
          'BackToRequestList()
        End If
      End If
    Else
    Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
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
    Response.Redirect("ACMSUserEntry.aspx?t=" & Request.QueryString("t"))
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
    Response.Redirect("ACMSUserAudit.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnCopyProfile_Click()

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    Response.Redirect("ACMSUserCopyProfile.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnReactivateUser_Click()

    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim chkDeleted As CheckBox = CType(frmUser.FindControl("chkDeleted"), CheckBox)
    Dim objACMS As ACMS = New ACMS()
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    objACMS = ACMSManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)
    objACMS.System_Code = Request.QueryString("t")
    objACMS.User_ID = txtUserID.Text
    objACMS.Deleted = chkDeleted.Checked
    objACMS.Company_Code = GeneralManager.GetCurrentCompanyCode
    If txtEffectiveDate.Text <> "" Then
      objACMS.Effective_Date = txtEffectiveDate.Text
      objACMS.Effective_Time = txtEffectiveTime.Text
    Else
      objACMS.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objACMS.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objACMS.Request_Remarks = txtRemarks.Text
    objMessage = ACMSManager.ReactivateUser(objACMS)

    If (objMessage.MsgCode = "") Then '--- Check For Error  
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      Dim strTransType As String = String.Empty
      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If
      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferACMSUsers(objSystemAccess, "", objMessage)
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
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
    Dim chkDeleted As CheckBox = CType(frmUser.FindControl("chkDeleted"), CheckBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now

    Dim objACMS As ACMS = New ACMS()
    If Request.QueryString("sourceTable") <> GeneralManager.GetTemporaryTable Then
      Dim objACMSTemp As ACMS = New ACMS()
      objACMSTemp = ACMSManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
      If Not objACMSTemp Is Nothing Then
        If objACMSTemp.User_ID <> "" Then
          ShowPopupMessage(Resources.Message.DuplicationRecordTemp, "W")
          Exit Sub
        End If
      End If
    End If
    objACMS.System_Code = Request.QueryString("t")
    objACMS.User_ID = txtUserID.Text
    objACMS.User_Name = txtUserName.Text
    objACMS.Email = txtEmail.Text
    objACMS.Employee_ID = txtEmployeeID.Text
    objACMS.Department = txtDepartment.Text
    objACMS.User_Group_ID = lstUserGroup.SelectedValue
    objACMS.Deleted = chkDeleted.Checked
    objACMS.Company_Code = GeneralManager.GetCurrentCompanyCode
    objACMS.Section_ID = UserManager.GetUserObjectProperty().Section_ID
    If txtEffectiveDate.Text <> "" Then
      objACMS.Effective_Date = txtEffectiveDate.Text
      objACMS.Effective_Time = txtEffectiveTime.Text
    Else
      objACMS.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objACMS.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objACMS.Source_Table_Type = GeneralManager.GetTemporaryTable
    objACMS.Request_Remarks = txtRemarks.Text
    objMessage = ACMSManager.DeleteUser(objACMS, False)

    If (objMessage.MsgCode = "") Then '--- Check For Error      

      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferACMSUsers(objSystemAccess, "", objMessage)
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
    Dim strPassword As String = ACMSManager.ResetUserPassword(Request.QueryString("t"), "", txtUserID.Text, objMessage, True)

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
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
    Dim chkDeleted As CheckBox = CType(frmUser.FindControl("chkDeleted"), CheckBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim objACMS As ACMS = New ACMS()
    objACMS.System_Code = Request.QueryString("t")
    objACMS.User_ID = txtUserID.Text
    objACMS.User_Name = txtUserName.Text
    objACMS.Email = txtEmail.Text
    objACMS.Employee_ID = txtEmployeeID.Text
    objACMS.Department = txtDepartment.Text
    objACMS.User_Group_ID = lstUserGroup.SelectedValue
    objACMS.Deleted = chkDeleted.Checked
    objACMS.Company_Code = GeneralManager.GetCurrentCompanyCode
    objACMS.Source_Table_Type = GeneralManager.GetTemporaryTable
    If txtEffectiveDate.Text <> "" Then
      objACMS.Effective_Date = txtEffectiveDate.Text
      objACMS.Effective_Time = txtEffectiveTime.Text
    Else
      objACMS.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objACMS.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objACMS.Request_ID = txtRequestID.Text
    'objMessage = ACMSManager.AcknowledgeUser(objACMS)
    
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
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
    Dim chkDeleted As CheckBox = CType(frmUser.FindControl("chkDeleted"), CheckBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim rfvUserGroup As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserGroup"), RequiredFieldValidator)

    Dim objACMS As ACMS = New ACMS()

    Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

    Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
    If cvEffectiveDate.IsValid = False Then
      Exit Sub
    End If

    If revRemarks.IsValid = False Then
      Exit Sub
    End If

    If rfvUserGroup.IsValid = False Then Exit Sub

    If CheckDataChanged(objMessage) Then

      objACMS.System_Code = Request.QueryString("t")
      objACMS.User_ID = txtUserID.Text
      objACMS.User_Name = txtUserName.Text
      objACMS.Email = txtEmail.Text
      objACMS.Employee_ID = txtEmployeeID.Text
      objACMS.Department = txtDepartment.Text
      objACMS.User_Group_ID = lstUserGroup.SelectedValue
      objACMS.Deleted = chkDeleted.Checked
      objACMS.Company_Code = GeneralManager.GetCurrentCompanyCode
      objACMS.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
        objACMS.Source_Table_Type = Request.QueryString("sourceTable")
      Else
        objACMS.Source_Table_Type = ""
      End If
      If txtEffectiveDate.Text <> "" Then
        objACMS.Effective_Date = txtEffectiveDate.Text
        objACMS.Effective_Time = txtEffectiveTime.Text
      Else
        objACMS.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
        objACMS.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
      End If
      If txtRequestID IsNot Nothing Then objACMS.Request_ID = txtRequestID.Text
      objACMS.Request_Remarks = txtRemarks.Text
      Dim txtRequestType As HiddenField = CType(frmUser.FindControl("txtRequestType"), HiddenField)
      If txtRequestType Is Nothing Then
        objACMS.Action = "INSERT"
      Else
        If txtRequestType.Value = GeneralManager.GetRequestNew Then
          objACMS.Action = "INSERT"
        Else
          objACMS.Action = "UPDATE"
        End If
      End If

      objMessage = ACMSManager.SubmitUser(objACMS)

    End If

    If (objMessage.MsgCode = "") Then '--- Check For Error
      'ReloadPage(GeneralManager.GetTemporaryTable)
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
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=ACMS_APPROVALFORM" & "&t=" & Request.QueryString("t") & "&para1=" & txtUserID.Text & "&para2=" & txtRequestID.Text & "&para3=" & strPreviousRequestID & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

  Protected Sub chkLimitedAdmin_CheckedChanged()
    SetLimitedAdminAccess()
  End Sub

  Protected Sub chkAdminRole_CheckedChanged()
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
  Protected Sub txtSelectedUserID_OnValueChanged()
    Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim strUserID As String = ""
    Dim objEmployee As Employee
    Dim objOrgStruct As OrgStruct
    Dim objMessage As MessageObject = New MessageObject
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

  Protected Sub lstUserGroup_DropDownCode_DataBound()

    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)

    If (lstUserGroup.Items(0).Value <> "") Then
      lstUserGroup.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    Else
      lstUserGroup.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    End If

  End Sub

  Protected Sub lstUserGroup_DropDownCode_PreRender()

    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)

    If (lstUserGroup.Items(0).Value <> "") Then
      lstUserGroup.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    Else
      lstUserGroup.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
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
    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
    If lstCopyUser.SelectedValue = "" Then
      txtDepartment.Text = String.Empty
      lstUserGroup.SelectedIndex = 0
    Else
      Dim objMessage As MessageObject = New MessageObject
      Dim objACMS As ACMS = ACMSManager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
      If Not objACMS Is Nothing Then
        txtDepartment.Text = objACMS.Department
        lstUserGroup.SelectedIndex = lstUserGroup.Items.IndexOf(lstUserGroup.Items.FindByValue(objACMS.User_Group_ID))
      End If
    End If
    SetLimitedAdminAccess()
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
      Response.Redirect("ACMSUserBrowse.aspx?t=" & Request.QueryString("t"))
    Else
      If Request.QueryString("type") = "N" Or Request.QueryString("type") = "E" Then
        If txtOrgStructDept.Value = "" Then
          Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
          txtOrgStructDept.Value = objEmployee.OrgStruct_Code & objEmployee.Department_Code
        End If
        'Response.Redirect("SystemUserBrowse.aspx?type=" & Request.QueryString("type") & "&eid=" & txtEmployeeID.Text & "&d=" & txtOrgStructDept.Value)
        Response.Redirect("ApprovalList.aspx?StatusType=P")
      ElseIf Request.QueryString("type") = "O" Then
        '        Response.Redirect("ApprovalList.aspx")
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
    Response.Redirect("ACMSUserEntry.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType)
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
    'btnSubmit.Enabled = rBlnValue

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
    ' btnSubmit.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")

    If (rBlnValue) Then
      btnLockModeUser.CommandArgument = "View"
      btnLockModeUser.Text = Resources.Caption.ViewMode
      btnLockModeUser.CssClass = "cssButtonMid"
      Dim objUser As User = Nothing
      Dim objMessage As MessageObject = Nothing
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser IsNot Nothing Then
        If objUser.Group_Code <> "" Then
          Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
          Dim lstAdminGroup As List(Of ACMS) = New List(Of ACMS)
          Dim objAdminGroup As ACMS = Nothing
          lstAdminGroup = ACMSManager.GetAdminUserGroups(Request.QueryString("t"), objMessage)
          For Each objAdminGroup In lstAdminGroup
            lstUserGroup.Items.Remove(New ListItem(objAdminGroup.User_Group_Name, objAdminGroup.User_Group_ID))
          Next
          lstAdminGroup = ACMSManager.GetLimitedAdminUserGroups(Request.QueryString("t"), objMessage)
          For Each objAdminGroup In lstAdminGroup
            lstUserGroup.Items.Remove(New ListItem(objAdminGroup.User_Group_Name, objAdminGroup.User_Group_ID))
          Next
        End If
      End If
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
    Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
    Dim objMessage As MessageObject = Nothing
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
    Dim pnlEffectiveDate As Panel = CType(frmUser.FindControl("pnlEffectiveDate"), Panel)
    pnlEffectiveDate.Visible = rBlnTempTable
    'btnSubmit.Visible = rBlnTempTable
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
    Dim pnlGroupSetup As Panel = CType(frmUser.FindControl("pnlGroupSetup"), Panel)
    pnlGroupSetup.Visible = True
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
    Dim pnlGroupSetup As Panel = CType(frmUser.FindControl("pnlGroupSetup"), Panel)
    pnlGroupSetup.Visible = True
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
    Dim objACMS As ACMS = Nothing
    Dim objMessage As MessageObject = Nothing

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
    Dim chkDeleted As CheckBox = CType(frmUser.FindControl("chkDeleted"), CheckBox)

    Dim lblUserID As Label = CType(frmUser.FindControl("lblUserID"), Label)
    Dim lblUserNameValueChanged As Label = CType(frmUser.FindControl("lblUserNameValueChanged"), Label)
    Dim lblEmailValueChanged As Label = CType(frmUser.FindControl("lblEmailValueChanged"), Label)
    Dim lblDepartmentValueChanged As Label = CType(frmUser.FindControl("lblDepartmentValueChanged"), Label)
    Dim lblUserGroupValueChanged As Label = CType(frmUser.FindControl("lblUserGroupValueChanged"), Label)
    Dim lblDeletedValueChanged As Label = CType(frmUser.FindControl("lblDeletedValueChanged"), Label)
    Dim lblEmployeeIDValueChanged As Label = CType(frmUser.FindControl("lblEmployeeIDValueChanged"), Label)
    Dim lblEffectiveDateValueChanged As Label = CType(frmUser.FindControl("lblEffectiveDateValueChanged"), Label)
    Dim objApproval As Approval
    objACMS = ACMSManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)

    objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Text, objMessage)
    If Not objApproval Is Nothing Then
      If objApproval.Request_Type = GeneralManager.GetRequestNew Then
        lblDeletedValueChanged.CssClass = "cssLabelOK"
        lblUserNameValueChanged.CssClass = "cssLabelOK"
        lblEmailValueChanged.CssClass = "cssLabelOK"
        lblDepartmentValueChanged.CssClass = "cssLabelOK"
        lblUserGroupValueChanged.CssClass = "cssLabelOK"
        lblEmployeeIDValueChanged.CssClass = "cssLabelOK"

      Else
        lblDeletedValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Deleted
        lblUserNameValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.User_Name
        lblEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Email
        lblDepartmentValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Department
        lblUserGroupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstUserGroup.Items.FindByValue(objACMS.User_Group_ID).Text
        lblEmployeeIDValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Employee_ID

      End If
    End If
    If objACMS.Deleted <> chkDeleted.Checked Then
      lblDeletedValueChanged.Visible = True
    End If
    If objACMS.User_Name <> txtUserName.Text Then
      lblUserNameValueChanged.Visible = True
    End If
    If objACMS.Email <> txtEmail.Text Then
      lblEmailValueChanged.Visible = True
    End If
    If objACMS.Department <> txtDepartment.Text Then
      lblDepartmentValueChanged.Visible = True
    End If
    If objACMS.User_Group_ID <> lstUserGroup.SelectedValue Then
      lblUserGroupValueChanged.Visible = True
    End If
    If objACMS.Employee_ID <> txtEmployeeID.Text Then
      lblEmployeeIDValueChanged.Visible = True
    End If
    If txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> "" Then
      lblEffectiveDateValueChanged.Visible = True
    End If

    Dim chkMaster As CheckBox = CType(frmUser.FindControl("chkMaster"), CheckBox)
    Dim chkBasis As CheckBox = CType(frmUser.FindControl("chkBasis"), CheckBox)
    Dim chkBusinessPartner As CheckBox = CType(frmUser.FindControl("chkBusinessPartner"), CheckBox)
    Dim chkContainerSize As CheckBox = CType(frmUser.FindControl("chkContainerSize"), CheckBox)
    Dim chkContractTerms As CheckBox = CType(frmUser.FindControl("chkContractTerms"), CheckBox)
    Dim chkCountry As CheckBox = CType(frmUser.FindControl("chkCountry"), CheckBox)
    Dim chkCurrency As CheckBox = CType(frmUser.FindControl("chkCurrency"), CheckBox)
    Dim chkPacking As CheckBox = CType(frmUser.FindControl("chkPacking"), CheckBox)
    Dim chkPaymentTerms As CheckBox = CType(frmUser.FindControl("chkPaymentTerms"), CheckBox)
    Dim chkPort As CheckBox = CType(frmUser.FindControl("chkPort"), CheckBox)
    Dim chkProduct As CheckBox = CType(frmUser.FindControl("chkProduct"), CheckBox)
    Dim chkProductGroup As CheckBox = CType(frmUser.FindControl("chkProductGroup"), CheckBox)
    Dim chkProductGroupPacking As CheckBox = CType(frmUser.FindControl("chkProductGroupPacking"), CheckBox)
    Dim chkProductGroupUOM As CheckBox = CType(frmUser.FindControl("chkProductGroupUOM"), CheckBox)
    Dim chkTradeOffice As CheckBox = CType(frmUser.FindControl("chkTradeOffice"), CheckBox)
    Dim chkUOM As CheckBox = CType(frmUser.FindControl("chkUOM"), CheckBox)
    Dim chkVessel As CheckBox = CType(frmUser.FindControl("chkVessel"), CheckBox)
    Dim chkWeightQuality As CheckBox = CType(frmUser.FindControl("chkWeightQuality"), CheckBox)
    Dim chkMaintenance As CheckBox = CType(frmUser.FindControl("chkMaintenance"), CheckBox)
    Dim chkContractEnquiry As CheckBox = CType(frmUser.FindControl("chkContractEnquiry"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
    Dim chkCreateUpdateContract As CheckBox = CType(frmUser.FindControl("chkCreateUpdateContract"), CheckBox)
    Dim chkCopyContract As CheckBox = CType(frmUser.FindControl("chkCopyContract"), CheckBox)
    Dim chkDefaultContract As CheckBox = CType(frmUser.FindControl("chkDefaultContract"), CheckBox)
    Dim chkDeleteContract As CheckBox = CType(frmUser.FindControl("chkDeleteContract"), CheckBox)
    Dim chkSplitContract As CheckBox = CType(frmUser.FindControl("chkSplitContract"), CheckBox)
    Dim chkLinkUnlinkContract As CheckBox = CType(frmUser.FindControl("chkLinkUnlinkContract"), CheckBox)
    Dim chkGenerateDraftContract As CheckBox = CType(frmUser.FindControl("chkGenerateDraftContract"), CheckBox)
    Dim chkUpdateGoldenRulesPrice As CheckBox = CType(frmUser.FindControl("chkUpdateGoldenRulesPrice"), CheckBox)
    Dim chkMatchUnmatchedQty As CheckBox = CType(frmUser.FindControl("chkMatchUnmatchedQty"), CheckBox)
    Dim chkContractAudit As CheckBox = CType(frmUser.FindControl("chkContractAudit"), CheckBox)
    Dim chkTools As CheckBox = CType(frmUser.FindControl("chkTools"), CheckBox)
    Dim chkBLUpdating As CheckBox = CType(frmUser.FindControl("chkBLUpdating"), CheckBox)
    Dim chkConfirmSCPC As CheckBox = CType(frmUser.FindControl("chkConfirmSCPC"), CheckBox)
    Dim chkExportFPS As CheckBox = CType(frmUser.FindControl("chkExportFPS"), CheckBox)
    Dim chkReport As CheckBox = CType(frmUser.FindControl("chkReport"), CheckBox)
    Dim chkContractReport As CheckBox = CType(frmUser.FindControl("chkContractReport"), CheckBox)
    Dim chkContractListing As CheckBox = CType(frmUser.FindControl("chkContractListing"), CheckBox)

    Dim chkSetup As CheckBox = CType(frmUser.FindControl("chkSetup"), CheckBox)
    Dim chkDefaultValueSetup As CheckBox = CType(frmUser.FindControl("chkDefaultValueSetup"), CheckBox)
    Dim chkUserSetup As CheckBox = CType(frmUser.FindControl("chkUserSetup"), CheckBox)
    Dim chkUserGroupAccessRights As CheckBox = CType(frmUser.FindControl("chkUserGroupAccessRights"), CheckBox)
    Dim chkResetUserPassword As CheckBox = CType(frmUser.FindControl("chkResetUserPassword"), CheckBox)
    Dim rdoAdmin As RadioButton = CType(frmUser.FindControl("rdoAdmin"), RadioButton)
    Dim rdoLimitedAdmin As RadioButton = CType(frmUser.FindControl("rdoLimitedAdmin"), RadioButton)

    Dim lblMasterValueChanged As Label = CType(frmUser.FindControl("lblMasterValueChanged"), Label)
    Dim lblBasisValueChanged As Label = CType(frmUser.FindControl("lblBasisValueChanged"), Label)
    Dim lblBusinessPartnerValueChanged As Label = CType(frmUser.FindControl("lblBusinessPartnerValueChanged"), Label)
    Dim lblContainerSizeValueChanged As Label = CType(frmUser.FindControl("lblContainerSizeValueChanged"), Label)
    Dim lblContractTermsValueChanged As Label = CType(frmUser.FindControl("lblContractTermsValueChanged"), Label)
    Dim lblCountryValueChanged As Label = CType(frmUser.FindControl("lblCountryValueChanged"), Label)
    Dim lblCurrencyValueChanged As Label = CType(frmUser.FindControl("lblCurrencyValueChanged"), Label)
    Dim lblPackingValueChanged As Label = CType(frmUser.FindControl("lblPackingValueChanged"), Label)
    Dim lblPaymentTermsValueChanged As Label = CType(frmUser.FindControl("lblPaymentTermsValueChanged"), Label)
    Dim lblPortValueChanged As Label = CType(frmUser.FindControl("lblPortValueChanged"), Label)
    Dim lblProductValueChanged As Label = CType(frmUser.FindControl("lblProductValueChanged"), Label)
    Dim lblProductGroupValueChanged As Label = CType(frmUser.FindControl("lblProductGroupValueChanged"), Label)
    Dim lblProductGroupPackingValueChanged As Label = CType(frmUser.FindControl("lblProductGroupPackingValueChanged"), Label)
    Dim lblProductGroupUOMValueChanged As Label = CType(frmUser.FindControl("lblProductGroupUOMValueChanged"), Label)
    Dim lblTradeOfficeValueChanged As Label = CType(frmUser.FindControl("lblTradeOfficeValueChanged"), Label)
    Dim lblUOMValueChanged As Label = CType(frmUser.FindControl("lblUOMValueChanged"), Label)
    Dim lblVesselValueChanged As Label = CType(frmUser.FindControl("lblVesselValueChanged"), Label)
    Dim lblWeightQualityValueChanged As Label = CType(frmUser.FindControl("lblWeightQualityValueChanged"), Label)
    Dim lblMaintenanceValueChanged As Label = CType(frmUser.FindControl("lblMaintenanceValueChanged"), Label)
    Dim lblContractEnquiryValueChanged As Label = CType(frmUser.FindControl("lblContractEnquiryValueChanged"), Label)
    Dim lblContractValueChanged As Label = CType(frmUser.FindControl("lblContractValueChanged"), Label)
    Dim lblCreateUpdateContractValueChanged As Label = CType(frmUser.FindControl("lblCreateUpdateContractValueChanged"), Label)
    Dim lblCopyContractValueChanged As Label = CType(frmUser.FindControl("lblCopyContractValueChanged"), Label)
    Dim lblDefaultContractValueChanged As Label = CType(frmUser.FindControl("lblDefaultContractValueChanged"), Label)
    Dim lblDeleteContractValueChanged As Label = CType(frmUser.FindControl("lblDeleteContractValueChanged"), Label)
    Dim lblSplitContractValueChanged As Label = CType(frmUser.FindControl("lblSplitContractValueChanged"), Label)
    Dim lblLinkUnlinkContractValueChanged As Label = CType(frmUser.FindControl("lblLinkUnlinkContractValueChanged"), Label)
    Dim lblGenerateDraftContractValueChanged As Label = CType(frmUser.FindControl("lblGenerateDraftContractValueChanged"), Label)
    Dim lblUpdateGoldenRulesPriceValueChanged As Label = CType(frmUser.FindControl("lblUpdateGoldenRulesPriceValueChanged"), Label)
    Dim lblMatchUnmatchedQtyValueChanged As Label = CType(frmUser.FindControl("lblMatchUnmatchedQtyValueChanged"), Label)
    Dim lblContractAuditValueChanged As Label = CType(frmUser.FindControl("lblContractAuditValueChanged"), Label)
    Dim lblToolsValueChanged As Label = CType(frmUser.FindControl("lblToolsValueChanged"), Label)
    Dim lblBLUpdatingValueChanged As Label = CType(frmUser.FindControl("lblBLUpdatingValueChanged"), Label)
    Dim lblConfirmSCPCValueChanged As Label = CType(frmUser.FindControl("lblConfirmSCPCValueChanged"), Label)
    Dim lblExportFPSValueChanged As Label = CType(frmUser.FindControl("lblExportFPSValueChanged"), Label)
    Dim lblReportValueChanged As Label = CType(frmUser.FindControl("lblReportValueChanged"), Label)
    Dim lblContractReportValueChanged As Label = CType(frmUser.FindControl("lblContractReportValueChanged"), Label)
    Dim lblContractListingValueChanged As Label = CType(frmUser.FindControl("lblContractListingValueChanged"), Label)

    Dim lblSetupValueChanged As Label = CType(frmUser.FindControl("lblSetupValueChanged"), Label)
    Dim lblDefaultValueSetupValueChanged As Label = CType(frmUser.FindControl("lblDefaultValueSetupValueChanged"), Label)
    Dim lblUserSetupValueChanged As Label = CType(frmUser.FindControl("lblUserSetupValueChanged"), Label)
    Dim lblUserGroupAccessRightsValueChanged As Label = CType(frmUser.FindControl("lblUserGroupAccessRightsValueChanged"), Label)
    Dim lblResetUserPasswordValueChanged As Label = CType(frmUser.FindControl("lblResetUserPasswordValueChanged"), Label)
    Dim lblUserSetupAccessModeValueChanged As Label = CType(frmUser.FindControl("lblUserSetupAccessModeValueChanged"), Label)

    If Not objApproval Is Nothing Then
      If objApproval.Request_Type = GeneralManager.GetRequestNew Then
        lblMasterValueChanged.CssClass = "cssLabelOK"
        lblBasisValueChanged.CssClass = "cssLabelOK"
        lblBusinessPartnerValueChanged.CssClass = "cssLabelOK"
        lblContainerSizeValueChanged.CssClass = "cssLabelOK"
        lblContractTermsValueChanged.CssClass = "cssLabelOK"
        lblCountryValueChanged.CssClass = "cssLabelOK"
        lblCurrencyValueChanged.CssClass = "cssLabelOK"
        lblPackingValueChanged.CssClass = "cssLabelOK"
        lblPaymentTermsValueChanged.CssClass = "cssLabelOK"
        lblPortValueChanged.CssClass = "cssLabelOK"
        lblProductValueChanged.CssClass = "cssLabelOK"
        lblProductGroupValueChanged.CssClass = "cssLabelOK"
        lblProductGroupPackingValueChanged.CssClass = "cssLabelOK"
        lblProductGroupUOMValueChanged.CssClass = "cssLabelOK"
        lblTradeOfficeValueChanged.CssClass = "cssLabelOK"
        lblUOMValueChanged.CssClass = "cssLabelOK"
        lblVesselValueChanged.CssClass = "cssLabelOK"
        lblWeightQualityValueChanged.CssClass = "cssLabelOK"
        lblMaintenanceValueChanged.CssClass = "cssLabelOK"
        lblContractEnquiryValueChanged.CssClass = "cssLabelOK"
        lblContractValueChanged.CssClass = "cssLabelOK"
        lblCreateUpdateContractValueChanged.CssClass = "cssLabelOK"
        lblCopyContractValueChanged.CssClass = "cssLabelOK"
        lblDefaultContractValueChanged.CssClass = "cssLabelOK"
        lblDeleteContractValueChanged.CssClass = "cssLabelOK"
        lblSplitContractValueChanged.CssClass = "cssLabelOK"
        lblLinkUnlinkContractValueChanged.CssClass = "cssLabelOK"
        lblGenerateDraftContractValueChanged.CssClass = "cssLabelOK"
        lblUpdateGoldenRulesPriceValueChanged.CssClass = "cssLabelOK"
        lblMatchUnmatchedQtyValueChanged.CssClass = "cssLabelOK"
        lblContractAuditValueChanged.CssClass = "cssLabelOK"
        lblToolsValueChanged.CssClass = "cssLabelOK"
        lblBLUpdatingValueChanged.CssClass = "cssLabelOK"
        lblConfirmSCPCValueChanged.CssClass = "cssLabelOK"
        lblExportFPSValueChanged.CssClass = "cssLabelOK"
        lblReportValueChanged.CssClass = "cssLabelOK"
        lblContractReportValueChanged.CssClass = "cssLabelOK"
        lblContractListingValueChanged.CssClass = "cssLabelOK"
        lblSetupValueChanged.CssClass = "cssLabelOK"
        lblDefaultValueSetupValueChanged.CssClass = "cssLabelOK"
        lblUserSetupValueChanged.CssClass = "cssLabelOK"
        lblUserGroupAccessRightsValueChanged.CssClass = "cssLabelOK"
        lblResetUserPasswordValueChanged.CssClass = "cssLabelOK"
        lblUserSetupAccessModeValueChanged.CssClass = "cssLabelOK"

      Else
        lblMasterValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Menu_Master
        lblBasisValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Basis
        lblBusinessPartnerValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Business_Partner
        lblContainerSizeValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Container_Size
        lblContractTermsValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Contract_Terms
        lblCountryValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Country
        lblCurrencyValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Currency
        lblPackingValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Packing
        lblPaymentTermsValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Payment_Terms
        lblPortValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Port
        lblProductValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Product
        lblProductGroupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Product_Group
        lblProductGroupPackingValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Product_Group_Packing
        lblProductGroupUOMValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Product_Group_UOM
        lblTradeOfficeValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Trade_Office
        lblUOMValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Unit_of_Measurement
        lblVesselValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Vessel
        lblWeightQualityValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Weight_Quality
        lblMaintenanceValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Menu_Maintenance
        lblContractEnquiryValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Contract_Enquiry
        lblContractValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Contract
        lblCreateUpdateContractValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Function_Create_Update_Contract
        lblCopyContractValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Function_Copy_Contract
        lblDefaultContractValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Function_Default_Contract
        lblDeleteContractValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Function_Delete_Contract
        lblSplitContractValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Function_Split_Contract
        lblLinkUnlinkContractValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Function_Link_Unlink_Contract
        lblGenerateDraftContractValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Function_Generate_Draft_Contract
        lblUpdateGoldenRulesPriceValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Function_Update_Golden_Rules_Price
        lblMatchUnmatchedQtyValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Function_Match_Unmatched_Qty
        lblContractAuditValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Function_Contract_Audit
        lblToolsValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Menu_Tools
        lblBLUpdatingValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Bl_Updating
        lblConfirmSCPCValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Confirm_SCPC
        lblExportFPSValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Export_FPS
        lblReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Menu_Reports
        lblContractReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Contract_Report
        lblContractListingValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Contract_Listing
        lblSetupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Menu_Setup
        lblDefaultValueSetupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Default_Value_Setup
        lblUserSetupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_User_Setup
        lblUserGroupAccessRightsValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_User_Group_Access_Rights
        lblResetUserPasswordValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objACMS.Form_Reset_User_Password
        lblUserSetupAccessModeValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & vbCrLf & Resources.ACMSCaption.Admin & ": " & objACMS.Function_Admin & vbCrLf & Resources.ACMSCaption.LimitedAdmin & ": " & objACMS.Function_Limited_Admin

      End If
    End If

    If objACMS.Menu_Master <> chkMaster.Checked Then
      lblMasterValueChanged.Visible = True
    End If
    If objACMS.Form_Basis <> chkBasis.Checked Then
      lblBasisValueChanged.Visible = True
    End If
    If objACMS.Form_Business_Partner <> chkBusinessPartner.Checked Then
      lblBusinessPartnerValueChanged.Visible = True
    End If
    If objACMS.Form_Container_Size <> chkContainerSize.Checked Then
      lblContainerSizeValueChanged.Visible = True
    End If
    If objACMS.Form_Contract_Terms <> chkContractTerms.Checked Then
      lblContractTermsValueChanged.Visible = True
    End If
    If objACMS.Form_Country <> chkCountry.Checked Then
      lblCountryValueChanged.Visible = True
    End If
    If objACMS.Form_Currency <> chkCurrency.Checked Then
      lblCurrencyValueChanged.Visible = True
    End If
    If objACMS.Form_Packing <> chkPacking.Checked Then
      lblPackingValueChanged.Visible = True
    End If
    If objACMS.Form_Payment_Terms <> chkPaymentTerms.Checked Then
      lblPaymentTermsValueChanged.Visible = True
    End If
    If objACMS.Form_Port <> chkPort.Checked Then
      lblPortValueChanged.Visible = True
    End If
    If objACMS.Form_Product <> chkProduct.Checked Then
      lblProductValueChanged.Visible = True
    End If
    If objACMS.Form_Product_Group <> chkProductGroup.Checked Then
      lblProductGroupValueChanged.Visible = True
    End If
    If objACMS.Form_Product_Group_Packing <> chkProductGroupPacking.Checked Then
      lblProductGroupPackingValueChanged.Visible = True
    End If
    If objACMS.Form_Product_Group_UOM <> chkProductGroupUOM.Checked Then
      lblProductGroupUOMValueChanged.Visible = True
    End If
    If objACMS.Form_Trade_Office <> chkTradeOffice.Checked Then
      lblTradeOfficeValueChanged.Visible = True
    End If
    If objACMS.Form_Unit_of_Measurement <> chkUOM.Checked Then
      lblUOMValueChanged.Visible = True
    End If
    If objACMS.Form_Vessel <> chkVessel.Checked Then
      lblVesselValueChanged.Visible = True
    End If
    If objACMS.Form_Weight_Quality <> chkWeightQuality.Checked Then
      lblWeightQualityValueChanged.Visible = True
    End If
    If objACMS.Menu_Maintenance <> chkMaintenance.Checked Then
      lblMaintenanceValueChanged.Visible = True
    End If
    If objACMS.Form_Contract_Enquiry <> chkContractEnquiry.Checked Then
      lblContractEnquiryValueChanged.Visible = True
    End If
    If objACMS.Form_Contract <> chkContract.Checked Then
      lblContractValueChanged.Visible = True
    End If
    If objACMS.Function_Create_Update_Contract <> chkCreateUpdateContract.Checked Then
      lblCreateUpdateContractValueChanged.Visible = True
    End If
    If objACMS.Function_Copy_Contract <> chkCopyContract.Checked Then
      lblCopyContractValueChanged.Visible = True
    End If
    If objACMS.Function_Default_Contract <> chkDefaultContract.Checked Then
      lblDefaultContractValueChanged.Visible = True
    End If
    If objACMS.Function_Delete_Contract <> chkDeleteContract.Checked Then
      lblDeleteContractValueChanged.Visible = True
    End If
    If objACMS.Function_Split_Contract <> chkSplitContract.Checked Then
      lblSplitContractValueChanged.Visible = True
    End If
    If objACMS.Function_Link_Unlink_Contract <> chkLinkUnlinkContract.Checked Then
      lblLinkUnlinkContractValueChanged.Visible = True
    End If
    If objACMS.Function_Generate_Draft_Contract <> chkGenerateDraftContract.Checked Then
      lblGenerateDraftContractValueChanged.Visible = True
    End If
    If objACMS.Function_Update_Golden_Rules_Price <> chkUpdateGoldenRulesPrice.Checked Then
      lblUpdateGoldenRulesPriceValueChanged.Visible = True
    End If
    If objACMS.Function_Match_Unmatched_Qty <> chkMatchUnmatchedQty.Checked Then
      lblMatchUnmatchedQtyValueChanged.Visible = True
    End If
    If objACMS.Function_Contract_Audit <> chkContractAudit.Checked Then
      lblContractAuditValueChanged.Visible = True
    End If
    If objACMS.Menu_Tools <> chkTools.Checked Then
      lblToolsValueChanged.Visible = True
    End If
    If objACMS.Form_Bl_Updating <> chkBLUpdating.Checked Then
      lblBLUpdatingValueChanged.Visible = True
    End If
    If objACMS.Form_Confirm_SCPC <> chkConfirmSCPC.Checked Then
      lblConfirmSCPCValueChanged.Visible = True
    End If
    If objACMS.Form_Export_FPS <> chkExportFPS.Checked Then
      lblExportFPSValueChanged.Visible = True
    End If
    If objACMS.Menu_Reports <> chkReport.Checked Then
      lblReportValueChanged.Visible = True
    End If
    If objACMS.Form_Contract_Report <> chkContractReport.Checked Then
      lblContractReportValueChanged.Visible = True
    End If
    If objACMS.Form_Contract_Listing <> chkContractListing.Checked Then
      lblContractListingValueChanged.Visible = True
    End If
    If objACMS.Menu_Setup <> chkSetup.Checked Then
      lblSetupValueChanged.Visible = True
    End If
    If objACMS.Form_Default_Value_Setup <> chkDefaultValueSetup.Checked Then
      lblDefaultValueSetupValueChanged.Visible = True
    End If
    If objACMS.Form_User_Setup <> chkUserSetup.Checked Then
      lblUserSetupValueChanged.Visible = True
    End If
    If objACMS.Form_User_Group_Access_Rights <> chkUserGroupAccessRights.Checked Then
      lblUserGroupAccessRightsValueChanged.Visible = True
    End If
    If objACMS.Form_Reset_User_Password <> chkResetUserPassword.Checked Then
      lblResetUserPasswordValueChanged.Visible = True
    End If
    If objACMS.Function_Admin <> rdoAdmin.Checked Or objACMS.Function_Limited_Admin <> rdoLimitedAdmin.Checked Then
      lblUserSetupAccessModeValueChanged.Visible = True
    End If

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)

    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)

  End Sub

  Protected Sub SetLimitedAdminAccess()
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim blnLimitedAdmin As Boolean = False
    Dim blnAllModules As Boolean = False
    Dim blnUserSetup As Boolean = False
    Dim objACMS As ACMS = Nothing
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject

    objACMS = ACMSManager.GetUserGroup(Request.QueryString("t"), lstUserGroup.SelectedValue, objMessage)
    If objACMS IsNot Nothing Then
      blnUserSetup = objACMS.Form_User_Setup
      'blnLimitedAdmin = objACMS.Function_Limited_Admin
      'blnAllModules = objACMS.Function_Admin
    End If

    'If Current User is LimitedAdmin, should not be able to edit/create LimitedAdmin or Admin
    'If Current User is Limited Admin, should not be able to reset password for OtherLimitedAdmin or Admin

    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    If objUser IsNot Nothing Then
      'If (blnLimitedAdmin = True Or blnAllModules = True) And btnLockModeUser IsNot Nothing Then
      If btnLockModeUser IsNot Nothing Then
        If blnUserSetup = True Then
          If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
          'btnLockModeUser.CssClass = "cssButtonDisabled"
          btnLockModeUser.Visible = False
          If btnResetPassword IsNot Nothing And txtUserID.Text <> GeneralManager.GetCurrentUserID Then
            'btnResetPassword.CssClass = "cssButtonMidDisabled"
            btnResetPassword.Visible = False
          End If
        End If
      End If
      'Check for Admin/LimitedAdmin profile should not be used for Copy Profile
      If lstUserGroup.SelectedValue.ToLower.Contains("admin") = True And btnCopyProfile IsNot Nothing Then
        btnCopyProfile.Visible = False
        ' btnCopyProfile.CssClass = "cssButtonMidDisabled"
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
      coll.Add("User_Group_ID", DataBinder.Eval(frmUser.DataItem, "User_Group_ID"))
      coll.Add("Request_Remarks", DataBinder.Eval(frmUser.DataItem, "Request_Remarks"))
      coll.Add("Effective_Date", DataBinder.Eval(frmUser.DataItem, "Effective_Date"))
      coll.Add("Effective_Time", DataBinder.Eval(frmUser.DataItem, "Effective_Time"))
      OldData = coll
    End If
  End Sub

  Private Function CheckDataChanged(ByRef rObjMessage As MessageObject) As Boolean
    Dim blnChangedData As Boolean = False
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtDepartment As TextBox = CType(frmUser.FindControl("txtDepartment"), TextBox)
    Dim lstUserGroup As DropDownList = CType(frmUser.FindControl("lstUserGroup"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)

    If frmUser.CurrentMode = FormViewMode.Insert Then
      'new or save as draft request
      blnChangedData = True
    Else
      'modify request
      Dim txtApprovalStatus As HiddenField = CType(frmUser.FindControl("txtApprovalStatus"), HiddenField)
      If txtApprovalStatus.Value = GeneralManager.GetRequestStatusNew Then 'save as draft request
        blnChangedData = True
      Else
        If String.Compare(OldData("User_Name"), txtUserName.Text, True) <> 0 Or _
          String.Compare(OldData("Email"), txtEmail.Text, True) <> 0 Or _
          String.Compare(OldData("User_Group_ID"), lstUserGroup.SelectedValue, True) <> 0 Or _
          String.Compare(OldData("Department"), txtDepartment.Text, True) <> 0 Or _
          String.Compare(OldData("Request_Remarks"), txtRemarks.Text, True) <> 0 Then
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

    Dim chkDeleted As CheckBox = CType(frmUser.FindControl("chkDeleted"), CheckBox)
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)
    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)
    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
    Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
    Dim btnAcknowledge As Button = CType(frmUser.FindControl("btnAcknowledge"), Button)
    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)
    Dim txtApprovalStatus As HiddenField = CType(frmUser.FindControl("txtApprovalStatus"), HiddenField)

    If chkDeleted.Checked = True Then
      If txtApprovalStatus.Value = GeneralManager.GetRequestStatusRejected Then
        btnReactivateUser.Visible = False
        'btnReactivateUser.CssClass = "cssButtonMidDisabled"
        btnSaveUser.Visible = False
        'btnSaveUser.CssClass = "cssButtonDisabled"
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
        'btnResetPassword.CssClass = "cssButtonMidDisabled"

      End If
      btnLockModeUser.Visible = False
      'btnLockModeUser.CssClass = "cssButtonDisabled"
      If Request.QueryString("sourceTable") = "" Then
        btnDeleteUser.Visible = False
        'btnDeleteUser.CssClass = "cssButtonMidDisabled"
        btnSubmit.Visible = False
        'btnSubmit.CssClass = "cssButtonDisabled"
      End If
    Else
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
      btnLockModeUser.Visible = True
      ' btnLockModeUser.CssClass = "cssButton"
      'btnResetPassword.Enabled = True
      'btnResetPassword.CssClass = "cssButtonMid"
    End If

    'If txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingHODApproval Or txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
    If txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingHODApproval Or _
     txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingAccountApproval Or _
     txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
      If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
      btnLockModeUser.Visible = False
      'btnLockModeUser.CssClass = "cssButtonDisabled"
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
      btnSubmit.Visible = False
      'btnSubmit.CssClass = "cssButtonDisabled"
      btnAcknowledge.Visible = False
      ' btnAcknowledge.CssClass = "cssButtonMidDisabled"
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
        ' btnReactivateUser.CssClass = "cssButtonMidDisabled"
        btnSubmit.Visible = False
        ' btnSubmit.CssClass = "cssButtonDisabled"
        btnAcknowledge.Visible = False
        ' btnAcknowledge.CssClass = "cssButtonMidDisabled"
        btnPrintUser.Visible = False
        ' btnPrintUser.CssClass = "cssButtonDisabled"
      Else
        Dim objACMS As ACMS
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        objACMS = ACMSManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
        If objACMS.User_ID <> "" Then
          If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
          btnLockModeUser.Visible = False
          ' btnLockModeUser.CssClass = "cssButtonDisabled"
          btnReactivateUser.Visible = False
          'btnReactivateUser.CssClass = "cssButtonMidDisabled"
          btnSubmit.Visible = False
          ' btnSubmit.CssClass = "cssButtonDisabled"
          btnAcknowledge.Visible = False
          ' btnAcknowledge.CssClass = "cssButtonMidDisabled"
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

    Call UserManager.GetIsRestrictedAccess("ACUH002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ACUH003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserButton()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUH007", True)) Then
      btnLockModeUser.Visible = False
      'btnLockModeUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUH005", True)) Then
      btnSaveUser.Visible = False
      'btnSaveUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUH004", True)) Or (UserManager.GetIsRestrictedAccess("ACUH005", True)) Then
      btnSaveNewUser.Visible = False
      'btnSaveNewUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserButton()

    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUH006", True)) Then
      btnDeleteUser.Visible = False
      ' btnDeleteUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserButton()

    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUH004", True)) Then
      btnAddNewUser.Visible = False
      'btnAddNewUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserButton()

    'Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("ACUH008", True)) Then
    '  btnAuditUser.Enabled = False
    '  btnAuditUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintUserButton()

    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUH009", True)) Then
      btnPrintUser.Visible = False
      'btnPrintUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_ResetPasswordUserButton()

    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUH010", True)) Then
      btnResetPassword.Visible = False
      ' btnResetPassword.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_UserPasswordAccess()

    'Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)

    'If (UserManager.GetIsRestrictedAccess("ACUH011", True)) Then
    '  lblUserPassword.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_ReactivateUserButton()

    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUH013", True)) Then
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SubmitUserButton()

    Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUH014", True)) Then
      btnSubmit.Visible = False
      'btnSubmit.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_CopyProfileButton()

    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUH015", True)) Then
      btnCopyProfile.Visible = False
      'btnCopyProfile.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

#End Region

End Class
