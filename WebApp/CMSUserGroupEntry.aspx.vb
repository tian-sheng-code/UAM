Imports System.IO

Partial Class CMSUserGroupEntry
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
        'If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
        frmUserGroup.DefaultMode = FormViewMode.Edit
        frmUserGroup.DataBind()
        'Else
        'GeneralManager.RedirectToErrorPage()
        'End If
      Else
        frmUserGroup.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)
      End If
      If (frmUserGroup.DefaultMode = FormViewMode.Edit) And (frmUserGroup.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If


    End If

  End Sub

  Private Sub SetHandler()
    If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If
  End Sub

  Protected Sub frmUserGroup_DataBound() Handles frmUserGroup.DataBound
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
      Dim lblPageTitle As Label = CType(frmUserGroup.FindControl("lblPageTitle"), Label)
      Dim lblSystemCompanyName As Label = CType(frmUserGroup.FindControl("lblSystemCompanyName"), Label)
      Dim lblUserGroupID As Label = CType(frmUserGroup.FindControl("lblUserGroupID"), Label)
      Dim lblUserGroupName As Label = CType(frmUserGroup.FindControl("lblUserGroupName"), Label)
      Dim lblDeleted As Label = CType(frmUserGroup.FindControl("lblDeleted"), Label)

      Dim btnSaveUserGroup As Button = CType(frmUserGroup.FindControl("btnSaveUserGroup"), Button)
      Dim btnSaveNewUserGroup As Button = CType(frmUserGroup.FindControl("btnSaveNewUserGroup"), Button)
      Dim btnCloseUserGroup As Button = CType(frmUserGroup.FindControl("btnCloseUserGroup"), Button)
      Dim rfvUserGroupName As RequiredFieldValidator = CType(frmUserGroup.FindControl("rfvUserGroupName"), RequiredFieldValidator)
      
      Dim txtCompanyCode As HiddenField = CType(frmUserGroup.FindControl("txtCompanyCode"), HiddenField)
      Dim lblTradeReportAccessMode As Label = CType(frmUserGroup.FindControl("lblTradeReportAccessMode"), Label)
      Dim lblVesselRegisterAccessMode As Label = CType(frmUserGroup.FindControl("lblVesselRegisterAccessMode"), Label)
      Dim lblForexAccessMode As Label = CType(frmUserGroup.FindControl("lblForexAccessMode"), Label)
      Dim lblUserSetupAccessMode As Label = CType(frmUserGroup.FindControl("lblUserSetupAccessMode"), Label)

      Dim chkMaster As CheckBox = CType(frmUserGroup.FindControl("chkMaster"), CheckBox)
      Dim chkBasis As CheckBox = CType(frmUserGroup.FindControl("chkBasis"), CheckBox)
      Dim chkBudget As CheckBox = CType(frmUserGroup.FindControl("chkBudget"), CheckBox)
      Dim chkBusinessPartner As CheckBox = CType(frmUserGroup.FindControl("chkBusinessPartner"), CheckBox)
      Dim chkContractTerms As CheckBox = CType(frmUserGroup.FindControl("chkContractTerms"), CheckBox)
      Dim chkCountry As CheckBox = CType(frmUserGroup.FindControl("chkCountry"), CheckBox)
      Dim chkCurrency As CheckBox = CType(frmUserGroup.FindControl("chkCurrency"), CheckBox)
      Dim chkPaymentTerms As CheckBox = CType(frmUserGroup.FindControl("chkPaymentTerms"), CheckBox)
      Dim chkPort As CheckBox = CType(frmUserGroup.FindControl("chkPort"), CheckBox)
      Dim chkProduct As CheckBox = CType(frmUserGroup.FindControl("chkProduct"), CheckBox)
      Dim chkTradeOffice As CheckBox = CType(frmUserGroup.FindControl("chkTradeOffice"), CheckBox)
      Dim chkTrader As CheckBox = CType(frmUserGroup.FindControl("chkTrader"), CheckBox)
      Dim chkVessel As CheckBox = CType(frmUserGroup.FindControl("chkVessel"), CheckBox)
      Dim chkWeightQuality As CheckBox = CType(frmUserGroup.FindControl("chkWeightQuality"), CheckBox)
      Dim chkMaintenance As CheckBox = CType(frmUserGroup.FindControl("chkMaintenance"), CheckBox)
      Dim chkTradeReportEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkTradeReportEnquiry"), CheckBox)
      Dim chkTradeReport As CheckBox = CType(frmUserGroup.FindControl("chkTradeReport"), CheckBox)
      Dim chkVesselRegister As CheckBox = CType(frmUserGroup.FindControl("chkVesselRegister"), CheckBox)
      Dim chkFOREX As CheckBox = CType(frmUserGroup.FindControl("chkFOREX"), CheckBox)
      Dim chkCreateUpdateTR As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTR"), CheckBox)
      Dim chkConfirmTR As CheckBox = CType(frmUserGroup.FindControl("chkConfirmTR"), CheckBox)
      Dim chkCopyTR As CheckBox = CType(frmUserGroup.FindControl("chkCopyTR"), CheckBox)
      Dim chkDefaultTR As CheckBox = CType(frmUserGroup.FindControl("chkDefaultTR"), CheckBox)
      Dim chkDeleteTR As CheckBox = CType(frmUserGroup.FindControl("chkDeleteTR"), CheckBox)
      Dim chkSplitTR As CheckBox = CType(frmUserGroup.FindControl("chkSplitTR"), CheckBox)
      Dim chkAccessTROnly As CheckBox = CType(frmUserGroup.FindControl("chkAccessTROnly"), CheckBox)
      Dim chkCreateUpdateTCPC As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTCPC"), CheckBox)
      Dim chkCopyPC As CheckBox = CType(frmUserGroup.FindControl("chkCopyPC"), CheckBox)
      Dim chkDeleteTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDeleteTCPC"), CheckBox)
      Dim chkDefaultTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDefaultTCPC"), CheckBox)
      Dim chkSplitTCPC As CheckBox = CType(frmUserGroup.FindControl("chkSplitTCPC"), CheckBox)
      Dim chkGenerateDraftTC As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftTC"), CheckBox)
      Dim chkLinkUnlinkDraftTC As CheckBox = CType(frmUserGroup.FindControl("chkLinkUnlinkDraftTC"), CheckBox)
      Dim chkLinkUnlinkTRTCPC As CheckBox = CType(frmUserGroup.FindControl("chkLinkUnlinkTRTCPC"), CheckBox)
      Dim chkUpdateGoldenRulesPrice As CheckBox = CType(frmUserGroup.FindControl("chkUpdateGoldenRulesPrice"), CheckBox)
      Dim chkMatchUnmatchedQty As CheckBox = CType(frmUserGroup.FindControl("chkMatchUnmatchedQty"), CheckBox)
      Dim chkTRAudit As CheckBox = CType(frmUserGroup.FindControl("chkTRAudit"), CheckBox)
      Dim chkVRAudit As CheckBox = CType(frmUserGroup.FindControl("chkVRAudit"), CheckBox)
      Dim chkUpdateTRFOREX As CheckBox = CType(frmUserGroup.FindControl("chkUpdateTRFOREX"), CheckBox)
      Dim chkAddRemoveTRFOREX As CheckBox = CType(frmUserGroup.FindControl("chkAddRemoveTRFOREX"), CheckBox)
      Dim chkAddRemoveTRFOREXConfirmed As CheckBox = CType(frmUserGroup.FindControl("chkAddRemoveTRFOREXConfirmed"), CheckBox)
      Dim chkUnlockTRFOREX As CheckBox = CType(frmUserGroup.FindControl("chkUnlockTRFOREX"), CheckBox)
      Dim chkConfirmTRFOREX As CheckBox = CType(frmUserGroup.FindControl("chkConfirmTRFOREX"), CheckBox)
      Dim chkConfirmFX As CheckBox = CType(frmUserGroup.FindControl("chkConfirmFX"), CheckBox)
      Dim chkDeleteFOREX As CheckBox = CType(frmUserGroup.FindControl("chkDeleteFOREX"), CheckBox)
      Dim chkCreateFOREXFX As CheckBox = CType(frmUserGroup.FindControl("chkCreateFOREXFX"), CheckBox)
      Dim chkUpdateFX As CheckBox = CType(frmUserGroup.FindControl("chkUpdateFX"), CheckBox)
      Dim chkDeleteFX As CheckBox = CType(frmUserGroup.FindControl("chkDeleteFX"), CheckBox)
      Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
      Dim chkBLUpdating As CheckBox = CType(frmUserGroup.FindControl("chkBLUpdating"), CheckBox)
      Dim chkDeclareTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDeclareTCPC"), CheckBox)
      Dim chkReport As CheckBox = CType(frmUserGroup.FindControl("chkReport"), CheckBox)
      Dim chkTRReport As CheckBox = CType(frmUserGroup.FindControl("chkTRReport"), CheckBox)
      Dim chkTCPCReport As CheckBox = CType(frmUserGroup.FindControl("chkTCPCReport"), CheckBox)
      Dim chkShipmentScheduleReport As CheckBox = CType(frmUserGroup.FindControl("chkShipmentScheduleReport"), CheckBox)
      Dim chkContractListing As CheckBox = CType(frmUserGroup.FindControl("chkContractListing"), CheckBox)
      Dim chkAuditReport As CheckBox = CType(frmUserGroup.FindControl("chkAuditReport"), CheckBox)
      Dim chkOSFOREXTrade As CheckBox = CType(frmUserGroup.FindControl("chkOSFOREXTrade"), CheckBox)
      Dim chkThirdPartyPurchaseReport As CheckBox = CType(frmUserGroup.FindControl("chkThirdPartyPurchaseReport"), CheckBox)
      Dim chkTradeConcludedICOFSG As CheckBox = CType(frmUserGroup.FindControl("chkTradeConcludedICOFSG"), CheckBox)
      Dim chkSetup As CheckBox = CType(frmUserGroup.FindControl("chkSetup"), CheckBox)
      Dim chkDefaultValueSetup As CheckBox = CType(frmUserGroup.FindControl("chkDefaultValueSetup"), CheckBox)
      Dim chkResetUserPassword As CheckBox = CType(frmUserGroup.FindControl("chkResetUserPassword"), CheckBox)
      Dim chkUserGroupAccessRights As CheckBox = CType(frmUserGroup.FindControl("chkUserGroupAccessRights"), CheckBox)
      Dim chkUserSetup As CheckBox = CType(frmUserGroup.FindControl("chkUserSetup"), CheckBox)

      Dim rdoAdmin As RadioButton = CType(frmUserGroup.FindControl("rdoAdmin"), RadioButton)
      Dim rdoLimitedAdmin As RadioButton = CType(frmUserGroup.FindControl("rdoLimitedAdmin"), RadioButton)

      lblTradeReportAccessMode.Text = Resources.CMSCaption.TradeReportAccessMode
      lblVesselRegisterAccessMode.Text = Resources.CMSCaption.VesselRegisterAccessMode
      lblForexAccessMode.Text = Resources.CMSCaption.FOREXAccessMode
      lblUserSetupAccessMode.Text = Resources.ACMSCaption.UserSetupAccessMode
      rdoAdmin.Text = Resources.ACMSCaption.Admin
      rdoLimitedAdmin.Text = Resources.ACMSCaption.LimitedAdmin

      chkMaster.Text = Resources.CMSCaption.Master
      chkBasis.Text = Resources.CMSCaption.Basis
      chkBudget.Text = Resources.CMSCaption.Budget
      chkBusinessPartner.Text = Resources.CMSCaption.BusinessPartner
      chkContractTerms.Text = Resources.CMSCaption.ContractTerms
      chkCountry.Text = Resources.CMSCaption.Country
      chkCurrency.Text = Resources.CMSCaption.Currency
      chkPaymentTerms.Text = Resources.CMSCaption.PaymentTerms
      chkPort.Text = Resources.CMSCaption.Port
      chkProduct.Text = Resources.CMSCaption.Product
      chkTradeOffice.Text = Resources.CMSCaption.TradeOffice
      chkTrader.Text = Resources.CMSCaption.Trader
      chkVessel.Text = Resources.CMSCaption.Vessel
      chkWeightQuality.Text = Resources.CMSCaption.WeightQuality
      chkMaintenance.Text = Resources.CMSCaption.Maintenance
      chkTradeReportEnquiry.Text = Resources.CMSCaption.TradeReportEnquiry
      chkTradeReport.Text = Resources.CMSCaption.TradeReport
      chkVesselRegister.Text = Resources.CMSCaption.VesselRegister
      chkFOREX.Text = Resources.CMSCaption.FOREX
      chkCreateUpdateTR.Text = Resources.CMSCaption.CreateUpdateTR
      chkConfirmTR.Text = Resources.CMSCaption.ConfirmTR
      chkCopyTR.Text = Resources.CMSCaption.CopyTR
      chkDefaultTR.Text = Resources.CMSCaption.DefaultTR
      chkDeleteTR.Text = Resources.CMSCaption.DeleteTR
      chkSplitTR.Text = Resources.CMSCaption.SplitTR
      chkAccessTROnly.Text = Resources.CMSCaption.AccessTROnly
      chkCreateUpdateTCPC.Text = Resources.CMSCaption.CreateUpdateTCPC
      chkCopyPC.Text = Resources.CMSCaption.CopyPC
      chkDeleteTCPC.Text = Resources.CMSCaption.DeleteTCPC
      chkDefaultTCPC.Text = Resources.CMSCaption.DefaultTCPC
      chkSplitTCPC.Text = Resources.CMSCaption.SplitTCPC
      chkGenerateDraftTC.Text = Resources.CMSCaption.GenerateDraftTC
      chkLinkUnlinkDraftTC.Text = Resources.CMSCaption.LinkUnlinkDraftTC
      chkLinkUnlinkTRTCPC.Text = Resources.CMSCaption.LinkUnlinkConfirmedTRTCPC
      chkUpdateGoldenRulesPrice.Text = Resources.CMSCaption.UpdateGoldenRulesPrice
      chkMatchUnmatchedQty.Text = Resources.CMSCaption.MatchUnmatchedQty
      chkTRAudit.Text = Resources.CMSCaption.Audit
      chkVRAudit.Text = Resources.CMSCaption.Audit
      chkUpdateTRFOREX.Text = Resources.CMSCaption.UpdateTRFOREX
      chkAddRemoveTRFOREX.Text = Resources.CMSCaption.AddRemoveTRDraft
      chkAddRemoveTRFOREXConfirmed.Text = Resources.CMSCaption.AddRemoveTRConfirmed
      chkUnlockTRFOREX.Text = Resources.CMSCaption.UnlockTRfromFOREX
      chkConfirmTRFOREX.Text = Resources.CMSCaption.ConfirmTRFOREX
      chkConfirmFX.Text = Resources.CMSCaption.ConfirmFXTradesDoneWithBank
      chkDeleteFOREX.Text = Resources.CMSCaption.DeleteFOREX
      chkCreateFOREXFX.Text = Resources.CMSCaption.CreateFOREX
      chkUpdateFX.Text = Resources.CMSCaption.UpdateFXTrades
      chkDeleteFX.Text = Resources.CMSCaption.DeleteFXTrades
      chkTools.Text = Resources.CMSCaption.Tools
      chkBLUpdating.Text = Resources.CMSCaption.BLUpdating
      chkDeclareTCPC.Text = Resources.CMSCaption.DeclareTCPC
      chkReport.Text = Resources.CMSCaption.Report
      chkTRReport.Text = Resources.CMSCaption.TR
      chkTCPCReport.Text = Resources.CMSCaption.TCPC
      chkShipmentScheduleReport.Text = Resources.CMSCaption.ShipmentSchedule
      chkContractListing.Text = Resources.CMSCaption.ContractListing
      chkAuditReport.Text = Resources.CMSCaption.AuditReport
      chkOSFOREXTrade.Text = Resources.CMSCaption.OutstandingTR
      chkThirdPartyPurchaseReport.Text = Resources.CMSCaption.ThirdPartyPurchaseReport
      chkTradeConcludedICOFSG.Text = Resources.CMSCaption.TradeConcluded
      chkSetup.Text = Resources.CMSCaption.Setup
      chkDefaultValueSetup.Text = Resources.CMSCaption.DefaultValueSetup
      chkResetUserPassword.Text = Resources.CMSCaption.ResetUserPassword
      chkUserGroupAccessRights.Text = Resources.CMSCaption.UserGroupAccessRight
      chkUserSetup.Text = Resources.CMSCaption.UserSetup

      '--- Set Language
      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenMasterUserGroupBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenMasterUserGroupEntry
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName

      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenMasterUserGroupEntry

      lblUserGroupID.Text = Resources.Caption.UserGroupID
      lblUserGroupName.Text = Resources.Caption.UserGroupName
      lblDeleted.Text = Resources.CMSCaption.Deleted

      btnSaveUserGroup.Text = Resources.Caption.ButtonSave
      btnSaveNewUserGroup.Text = Resources.Caption.ButtonSaveNew
      btnCloseUserGroup.Text = Resources.Caption.ButtonClose

      rfvUserGroupName.ErrorMessage = Resources.Message.UserNameRequired
    

      txtCompanyCode.Value = GeneralManager.GetCurrentCompanyCode
      If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim btnAddNewUserGroup As Button = CType(frmUserGroup.FindControl("btnAddNewUserGroup"), Button)
        Dim btnDeleteUserGroupOK As Button = CType(frmUserGroup.FindControl("btnDeleteUserGroupOK"), Button)
        Dim btnDeleteUserGroupCancel As Button = CType(frmUserGroup.FindControl("btnDeleteUserGroupCancel"), Button)
        Dim btnAuditUserGroup As Button = CType(frmUserGroup.FindControl("btnAuditUserGroup"), Button)
        Dim btnPrintUserGroup As Button = CType(frmUserGroup.FindControl("btnPrintUserGroup"), Button)
        Dim lblDeleteUserGroupTitle As Label = CType(frmUserGroup.FindControl("lblDeleteUserGroupTitle"), Label)
        Dim litDeleteUserGroupConfirmation As Literal = CType(frmUserGroup.FindControl("litDeleteUserGroupConfirmation"), Literal)
        
        '--- Set Language
      
        btnAddNewUserGroup.Text = Resources.Caption.ButtonAddNew
        btnDeleteUserGroupOK.Text = Resources.Caption.ButtonDelete
        btnDeleteUserGroupCancel.Text = Resources.Caption.ButtonCancel
        btnAuditUserGroup.Text = Resources.Caption.ButtonAudit
        btnPrintUserGroup.Text = Resources.Caption.ButtonPrint
       
        lblDeleteUserGroupTitle.Text = Resources.Caption.Confirmation
        litDeleteUserGroupConfirmation.Text = Resources.Message.DeleteConfirmation
        
      Else '--- NEW
        Dim rfvUserGroupID As RequiredFieldValidator = CType(frmUserGroup.FindControl("rfvUserGroupID"), RequiredFieldValidator)
        
        rfvUserGroupID.ErrorMessage = Resources.Message.UserIDRequired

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

    If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(blnEditMode) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeUserButton()
      Call CheckRestriction_EditMode_AddNewUserButton()
      Call CheckRestriction_EditMode_AuditUserButton()
      Call CheckRestriction_EditMode_PrintUserButton()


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

    If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      SetLimitedAdminAccess()

    Else '--- NEW

      chkMaster_CheckedChanged(Me, Nothing)
      chkMaintenance_CheckedChanged(Me, Nothing)
      chkTools_CheckedChanged(Me, Nothing)
      chkReport_CheckedChanged(Me, Nothing)
      chkSetup_CheckedChanged(Me, Nothing)
      chkTradeReportEnquiry_CheckedChanged(Me, Nothing)
      chkTradeReport_CheckedChanged(Me, Nothing)
      chkVesselRegister_CheckedChanged(Me, Nothing)
      chkDeclareTCPC_CheckedChanged(Me, Nothing)
      chkFOREX_CheckedChanged(Me, Nothing)
      chkCreateUpdateTR_CheckedChanged(Me, Nothing)
      chkConfirmTR_CheckedChanged(Me, Nothing)
      chkCopyTR_CheckedChanged(Me, Nothing)
      chkCreateUpdateTCPC_CheckedChanged(Me, Nothing)
      chkCopyPC_CheckedChanged(Me, Nothing)
      chkGenerateDraftTC_CheckedChanged(Me, Nothing)
      chkUserSetup_CheckedChanged(Me, Nothing)
      SetLimitedAdminAccess()
    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmUserGroup_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUserGroup.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
    Dim lstUserGroup As DropDownList = CType(frmUserGroup.FindControl("lstUserGroup"), DropDownList)
    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("System_Code") = Request.QueryString("t")
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode

  End Sub

  Protected Sub frmUserGroup_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUserGroup.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
    Dim lstUserGroup As DropDownList = CType(frmUserGroup.FindControl("lstUserGroup"), DropDownList)
    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("System_Code") = Request.QueryString("t")
    e.NewValues("Company_Code") = GeneralManager.GetCurrentCompanyCode

  End Sub

  Protected Sub frmUserGroup_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmUserGroup.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmUserGroup.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmUserGroup.FindControl("txtUserGroupID"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmUserGroup.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("System_Code") = Request.QueryString("t")
    e.Keys("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Keys("User_Group_ID") = txtUserGroupID.Text
    e.Keys("Section_ID") = txtSectionID.Value

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmUserGroup_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmUserGroup.ItemInserted

    GeneralManager.PreservedInsertedData(frmUserGroup, e)

  End Sub

  Protected Sub frmUserGroup_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmUserGroup.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmUserGroup, e)

  End Sub

  Protected Sub dtsUser_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroup.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
      Dim txtUserGroupID As TextBox = CType(frmUserGroup.FindControl("txtUserGroupID"), TextBox)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUserGroup_Click()
      Else
        Response.Redirect("CMSUserGroupEntry.aspx?id=" & txtUserGroupID.Text & "&t=" & Request.QueryString("t"))
      End If
    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsUser_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroup.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
      Dim txtUserGroupID As TextBox = CType(frmUserGroup.FindControl("txtUserGroupID"), TextBox)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUserGroup_Click()
      Else
        'Call BackToBrowsePage()
        btnLockModeUserGroup_Click()
        Response.Redirect("CMSUserGroupEntry.aspx?id=" & txtUserGroupID.Text & "&t=" & Request.QueryString("t"))
      End If
    Else
      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsUserGroup_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroup.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsUser_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroup.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseUserGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewUserGroup_Click()
    Response.Redirect("CMSUserEntry.aspx?t=" & Request.QueryString("t"))
  End Sub

  Protected Sub btnLockModeUserGroup_Click()

    Dim btnLockModeUserGroup As Button = CType(frmUserGroup.FindControl("btnLockModeUserGroup"), Button)

    If (btnLockModeUserGroup.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewUserButton()
      Call CheckRestriction_EditMode_AuditUserButton()
      Call CheckRestriction_EditMode_PrintUserButton()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveUserButton()
      Call CheckRestriction_EditMode_SaveNewUserButton()
      Call CheckRestriction_EditMode_DeleteUserButton()
    End If

  End Sub

  Protected Sub btnAuditUserGroup_Click()

    Dim txtUserGroupID As TextBox = CType(frmUserGroup.FindControl("txtUserGroupID"), TextBox)
    Response.Redirect("CMSUserGroupAudit.aspx?id=" & txtUserGroupID.Text & "&t=" & Request.QueryString("t"))

  End Sub


  Protected Sub btnPrintUserGroup_Click()

    'Dim txtUserGroupID As TextBox = CType(frmUserGroup.FindControl("txtUserGroupID"), TextBox)
    'Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=SAMPLE_REPORT" & "&para1=" & txtUserGroupID.Text & "&para2=','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    'ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

  Protected Sub btnSaveCreate_Click()
    Dim chkMaster As CheckBox = CType(frmUserGroup.FindControl("chkMaster"), CheckBox)
    Dim chkBasis As CheckBox = CType(frmUserGroup.FindControl("chkBasis"), CheckBox)
    Dim chkBudget As CheckBox = CType(frmUserGroup.FindControl("chkBudget"), CheckBox)
    Dim chkBusinessPartner As CheckBox = CType(frmUserGroup.FindControl("chkBusinessPartner"), CheckBox)
    Dim chkContractTerms As CheckBox = CType(frmUserGroup.FindControl("chkContractTerms"), CheckBox)
    Dim chkCountry As CheckBox = CType(frmUserGroup.FindControl("chkCountry"), CheckBox)
    Dim chkCurrency As CheckBox = CType(frmUserGroup.FindControl("chkCurrency"), CheckBox)
    Dim chkPaymentTerms As CheckBox = CType(frmUserGroup.FindControl("chkPaymentTerms"), CheckBox)
    Dim chkPort As CheckBox = CType(frmUserGroup.FindControl("chkPort"), CheckBox)
    Dim chkProduct As CheckBox = CType(frmUserGroup.FindControl("chkProduct"), CheckBox)
    Dim chkTradeOffice As CheckBox = CType(frmUserGroup.FindControl("chkTradeOffice"), CheckBox)
    Dim chkTrader As CheckBox = CType(frmUserGroup.FindControl("chkTrader"), CheckBox)
    Dim chkVessel As CheckBox = CType(frmUserGroup.FindControl("chkVessel"), CheckBox)
    Dim chkWeightQuality As CheckBox = CType(frmUserGroup.FindControl("chkWeightQuality"), CheckBox)
    Dim chkMaintenance As CheckBox = CType(frmUserGroup.FindControl("chkMaintenance"), CheckBox)
    Dim chkTradeReportEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkTradeReportEnquiry"), CheckBox)
    Dim chkTradeReport As CheckBox = CType(frmUserGroup.FindControl("chkTradeReport"), CheckBox)
    Dim chkVesselRegister As CheckBox = CType(frmUserGroup.FindControl("chkVesselRegister"), CheckBox)
    Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
    Dim chkBLUpdating As CheckBox = CType(frmUserGroup.FindControl("chkBLUpdating"), CheckBox)
    Dim chkDeclareTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDeclareTCPC"), CheckBox)
    Dim chkReport As CheckBox = CType(frmUserGroup.FindControl("chkReport"), CheckBox)
    Dim chkTRReport As CheckBox = CType(frmUserGroup.FindControl("chkTRReport"), CheckBox)
    Dim chkTCPCReport As CheckBox = CType(frmUserGroup.FindControl("chkTCPCReport"), CheckBox)
    Dim chkAuditReport As CheckBox = CType(frmUserGroup.FindControl("chkAuditReport"), CheckBox)
    Dim chkContractListing As CheckBox = CType(frmUserGroup.FindControl("chkContractListing"), CheckBox)
    Dim chkShipmentScheduleReport As CheckBox = CType(frmUserGroup.FindControl("chkShipmentScheduleReport"), CheckBox)
    Dim chkOSFOREXTrade As CheckBox = CType(frmUserGroup.FindControl("chkOSFOREXTrade"), CheckBox)
    Dim chkThirdPartyPurchaseReport As CheckBox = CType(frmUserGroup.FindControl("chkThirdPartyPurchaseReport"), CheckBox)
    Dim chkTradeConcludedICOFSG As CheckBox = CType(frmUserGroup.FindControl("chkTradeConcludedICOFSG"), CheckBox)
    Dim chkSetup As CheckBox = CType(frmUserGroup.FindControl("chkSetup"), CheckBox)
    Dim chkDefaultValueSetup As CheckBox = CType(frmUserGroup.FindControl("chkDefaultValueSetup"), CheckBox)
    Dim chkUserSetup As CheckBox = CType(frmUserGroup.FindControl("chkUserSetup"), CheckBox)
    Dim chkUserGroupAccessRights As CheckBox = CType(frmUserGroup.FindControl("chkUserGroupAccessRights"), CheckBox)
    Dim chkResetUserPassword As CheckBox = CType(frmUserGroup.FindControl("chkResetUserPassword"), CheckBox)

    Dim strMessage As New StringBuilder("")
    Dim blnValidated As Boolean = True

    If chkMaster.Checked = False And (chkBasis.Checked Or chkBudget.Checked Or chkBusinessPartner.Checked Or chkContractTerms.Checked Or _
        chkCountry.Checked Or chkCurrency.Checked Or chkPaymentTerms.Checked Or chkPort.Checked Or _
        chkProduct.Checked Or chkTradeOffice.Checked Or chkTrader.Checked Or chkVessel.Checked Or chkWeightQuality.Checked) Then

      strMessage.Append(Resources.CMSMessage.MasterMenuAccessRequired & vbCrLf)
      blnValidated = False
    ElseIf blnValidated AndAlso chkMaintenance.Checked = False AndAlso (chkTradeReportEnquiry.Checked Or chkTradeReport.Checked Or chkVesselRegister.Checked) Then
      strMessage.Append(Resources.CMSMessage.MaintenanceMenuAccessRequired & vbCrLf)
      blnValidated = False
    ElseIf blnValidated AndAlso chkTools.Checked = False AndAlso (chkBLUpdating.Checked Or chkDeclareTCPC.Checked) Then
      strMessage.Append(Resources.CMSMessage.ToolsMenuAccessRequired & vbCrLf)
      blnValidated = False
    ElseIf blnValidated AndAlso chkReport.Checked = False AndAlso (chkTRReport.Checked Or chkTCPCReport.Checked Or chkAuditReport.Checked Or chkContractListing.Checked Or chkShipmentScheduleReport.Checked Or chkOSFOREXTrade.Checked Or chkThirdPartyPurchaseReport.Checked Or chkTradeConcludedICOFSG.Checked) Then
      strMessage.Append(Resources.CMSMessage.ReportMenuAccessRequired & vbCrLf)
      blnValidated = False
    ElseIf blnValidated AndAlso chkSetup.Checked = False AndAlso (chkDefaultValueSetup.Checked Or chkUserSetup.Checked Or chkUserGroupAccessRights.Checked Or chkResetUserPassword.Checked) Then
      strMessage.Append(Resources.CMSMessage.SetupMenuAccessRequired & vbCrLf)
      blnValidated = False
    End If

    If blnValidated = True Then
      frmUserGroup.InsertItem(True)
    Else
      Call ShowPopupMessage(strMessage.ToString, "W")
    End If
  End Sub

  Protected Sub btnSaveUserGroup_Click()
    Dim chkDeleted As CheckBox = CType(frmUserGroup.FindControl("chkDeleted"), CheckBox)
    If chkDeleted.Checked = True Then
      Dim mpeDeleteUserGroup As AjaxControlToolkit.ModalPopupExtender = CType(frmUserGroup.FindControl("mpeDeleteUserGroup"), AjaxControlToolkit.ModalPopupExtender)
      mpeDeleteUserGroup.Show()
    Else
      frmUserGroup.UpdateItem(True)
    End If
  End Sub

  Protected Sub btnDeleteUserGroupOK_Click()
    frmUserGroup.UpdateItem(True)
  End Sub

  Protected Sub chkMaster_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkMaster As CheckBox = CType(frmUserGroup.FindControl("chkMaster"), CheckBox)
    Call SetMasterFormAccessMode(chkMaster.Checked)
  End Sub

  Protected Sub chkMaintenance_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkMaintenance As CheckBox = CType(frmUserGroup.FindControl("chkMaintenance"), CheckBox)
    Call SetMaintenanceFormAccessMode(chkMaintenance.Checked)
  End Sub

  Protected Sub chkTradeReportEnquiry_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkTradeReportEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkTradeReportEnquiry"), CheckBox)
    Dim chkTradeReport As CheckBox = CType(frmUserGroup.FindControl("chkTradeReport"), CheckBox)
    Call SetTRFunctionAccessMode(chkTradeReportEnquiry.Checked, chkTradeReport.Checked)
  End Sub

  Protected Sub chkTradeReport_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkTradeReportEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkTradeReportEnquiry"), CheckBox)
    Dim chkTradeReport As CheckBox = CType(frmUserGroup.FindControl("chkTradeReport"), CheckBox)

    Call SetTRFunctionAccessMode(chkTradeReport.Checked, chkTradeReportEnquiry.Checked)
  End Sub

  Protected Sub chkVesselRegister_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkVesselRegister As CheckBox = CType(frmUserGroup.FindControl("chkVesselRegister"), CheckBox)
    Call SetVRFunctionAccessMode(chkVesselRegister.Checked)
  End Sub

  Protected Sub chkFOREX_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkFOREX As CheckBox = CType(frmUserGroup.FindControl("chkFOREX"), CheckBox)
    Call SetFOREXFunctionAccessMode(chkFOREX.Checked)
  End Sub

  Protected Sub chkTools_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
    SetToolsFormAccessMode(chkTools.Checked)
  End Sub

  Protected Sub chkReport_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkReport As CheckBox = CType(frmUserGroup.FindControl("chkReport"), CheckBox)
    Call SetReportFormAccessMode(chkReport.Checked)
  End Sub

  Protected Sub chkSetup_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkSetup As CheckBox = CType(frmUserGroup.FindControl("chkSetup"), CheckBox)
    Call SetSetupFormAccessMode(chkSetup.Checked)
  End Sub

  Protected Sub chkCreateUpdateTR_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkConfirmTR As CheckBox = CType(frmUserGroup.FindControl("chkConfirmTR"), CheckBox)
    Dim chkCreateUpdateTR As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTR"), CheckBox)
    Dim chkCopyTR As CheckBox = CType(frmUserGroup.FindControl("chkCopyTR"), CheckBox)
    SetToggleCreateConfirmTRTCPC(chkConfirmTR, Not chkCreateUpdateTR.Checked And Not chkCopyTR.Checked)
  End Sub

  Protected Sub chkCopyTR_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkConfirmTR As CheckBox = CType(frmUserGroup.FindControl("chkConfirmTR"), CheckBox)
    Dim chkCreateUpdateTR As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTR"), CheckBox)
    Dim chkCopyTR As CheckBox = CType(frmUserGroup.FindControl("chkCopyTR"), CheckBox)
    SetToggleCreateConfirmTRTCPC(chkConfirmTR, Not chkCopyTR.Checked And Not chkCreateUpdateTR.Checked)
  End Sub

  Protected Sub chkConfirmTR_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkConfirmTR As CheckBox = CType(frmUserGroup.FindControl("chkConfirmTR"), CheckBox)
    Dim chkCreateUpdateTR As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTR"), CheckBox)
    Dim chkCopyTR As CheckBox = CType(frmUserGroup.FindControl("chkCopyTR"), CheckBox)
    SetToggleCreateConfirmTRTCPC(chkCreateUpdateTR, Not chkConfirmTR.Checked)
    SetToggleCreateConfirmTRTCPC(chkCopyTR, Not chkConfirmTR.Checked)
  End Sub

  Protected Sub chkCreateUpdateTCPC_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Dim chkDeclareTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDeclareTCPC"), CheckBox)
    Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
    Dim chkCreateUpdateTCPC As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTCPC"), CheckBox)
    Dim chkGenerateDraftTC As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftTC"), CheckBox)
    Dim chkCopyPC As CheckBox = CType(frmUserGroup.FindControl("chkCopyPC"), CheckBox)
    SetToggleCreateConfirmTRTCPC(chkDeclareTCPC, chkTools.Checked And Not chkCreateUpdateTCPC.Checked And Not chkGenerateDraftTC.Checked And Not chkCopyPC.Checked)
  End Sub

  Protected Sub chkGenerateDraftTC_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkDeclareTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDeclareTCPC"), CheckBox)
    Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
    Dim chkCreateUpdateTCPC As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTCPC"), CheckBox)
    Dim chkGenerateDraftTC As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftTC"), CheckBox)
    Dim chkCopyPC As CheckBox = CType(frmUserGroup.FindControl("chkCopyPC"), CheckBox)
    SetToggleCreateConfirmTRTCPC(chkDeclareTCPC, chkTools.Checked And Not chkGenerateDraftTC.Checked And Not chkCreateUpdateTCPC.Checked And Not chkCopyPC.Checked)
  End Sub

  Protected Sub chkCopyPC_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkDeclareTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDeclareTCPC"), CheckBox)
    Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
    Dim chkCreateUpdateTCPC As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTCPC"), CheckBox)
    Dim chkGenerateDraftTC As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftTC"), CheckBox)
    Dim chkCopyPC As CheckBox = CType(frmUserGroup.FindControl("chkCopyPC"), CheckBox)
    SetToggleCreateConfirmTRTCPC(chkDeclareTCPC, chkTools.Checked And Not chkCopyPC.Checked And Not chkCreateUpdateTCPC.Checked And Not chkGenerateDraftTC.Checked)
  End Sub

  Protected Sub chkDeclareTCPC_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkDeclareTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDeclareTCPC"), CheckBox)
    Dim chkCreateUpdateTCPC As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTCPC"), CheckBox)
    Dim chkGenerateDraftTC As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftTC"), CheckBox)
    Dim chkCopyPC As CheckBox = CType(frmUserGroup.FindControl("chkCopyPC"), CheckBox)
    Dim chkTradeReport As CheckBox = CType(frmUserGroup.FindControl("chkTradeReport"), CheckBox)
    Dim chkTradeReportEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkTradeReportEnquiry"), CheckBox)

    SetToggleCreateConfirmTRTCPC(chkCreateUpdateTCPC, (chkTradeReport.Checked Or chkTradeReportEnquiry.Checked) And Not chkDeclareTCPC.Checked)
    SetToggleCreateConfirmTRTCPC(chkGenerateDraftTC, (chkTradeReport.Checked Or chkTradeReportEnquiry.Checked) And Not chkDeclareTCPC.Checked)
    SetToggleCreateConfirmTRTCPC(chkCopyPC, (chkTradeReport.Checked Or chkTradeReportEnquiry.Checked) And Not chkDeclareTCPC.Checked)
  End Sub

  Protected Sub chkUserSetup_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkUserSetup As CheckBox = CType(frmUserGroup.FindControl("chkUserSetup"), CheckBox)
    Call SetUserSetupFunctionAccessMode(chkUserSetup.Checked)
  End Sub

  Protected Sub rdoAdmin_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Dim chkMaster As CheckBox = CType(frmUserGroup.FindControl("chkMaster"), CheckBox)
    Dim chkMaintenance As CheckBox = CType(frmUserGroup.FindControl("chkMaintenance"), CheckBox)
    Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
    Dim chkReport As CheckBox = CType(frmUserGroup.FindControl("chkReport"), CheckBox)
    Dim chkDefaultValueSetup As CheckBox = CType(frmUserGroup.FindControl("chkDefaultValueSetup"), CheckBox)
    Dim chkUserGroupAccessRights As CheckBox = CType(frmUserGroup.FindControl("chkUserGroupAccessRights"), CheckBox)

    Dim rdoAdmin As RadioButton = CType(frmUserGroup.FindControl("rdoAdmin"), RadioButton)

    chkMaster.Enabled = rdoAdmin.Checked
    Call SetMasterFormAccessMode(chkMaster.Checked)

    chkMaintenance.Enabled = rdoAdmin.Checked
    Call SetMaintenanceFormAccessMode(chkMaintenance.Checked)

    chkTools.Enabled = rdoAdmin.Checked
    Call SetToolsFormAccessMode(chkTools.Checked)

    chkReport.Enabled = rdoAdmin.Checked
    Call SetReportFormAccessMode(chkReport.Checked)

    chkDefaultValueSetup.Enabled = rdoAdmin.Checked
    chkUserGroupAccessRights.Enabled = rdoAdmin.Checked

  End Sub

  Protected Sub rdoLimitedAdmin_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkMaster As CheckBox = CType(frmUserGroup.FindControl("chkMaster"), CheckBox)
    Dim chkMaintenance As CheckBox = CType(frmUserGroup.FindControl("chkMaintenance"), CheckBox)
    Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
    Dim chkReport As CheckBox = CType(frmUserGroup.FindControl("chkReport"), CheckBox)
    Dim chkDefaultValueSetup As CheckBox = CType(frmUserGroup.FindControl("chkDefaultValueSetup"), CheckBox)
    Dim chkUserGroupAccessRights As CheckBox = CType(frmUserGroup.FindControl("chkUserGroupAccessRights"), CheckBox)
    Dim chkContractEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkContractEnquiry"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUserGroup.FindControl("chkContract"), CheckBox)
    Dim chkTradeReportEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkTradeReportEnquiry"), CheckBox)
    Dim chkTradeReport As CheckBox = CType(frmUserGroup.FindControl("chkTradeReport"), CheckBox)
    Dim chkVesselRegister As CheckBox = CType(frmUserGroup.FindControl("chkVesselRegister"), CheckBox)
    Dim chkFOREX As CheckBox = CType(frmUserGroup.FindControl("chkFOREX"), CheckBox)

    Dim rdoLimitedAdmin As RadioButton = CType(frmUserGroup.FindControl("rdoLimitedAdmin"), RadioButton)

    chkMaster.Enabled = Not rdoLimitedAdmin.Checked
    chkMaster.Checked = Not rdoLimitedAdmin.Checked
    Call SetMasterFormAccessMode(chkMaster.Checked)

    chkMaintenance.Enabled = Not rdoLimitedAdmin.Checked
    chkMaintenance.Checked = Not rdoLimitedAdmin.Checked
    Call SetMaintenanceFormAccessMode(chkMaintenance.Checked)
    Call SetTRFunctionAccessMode(chkTradeReport.Checked, chkTradeReportEnquiry.Checked)
    Call SetVRFunctionAccessMode(chkVesselRegister.Checked)
    Call SetFOREXFunctionAccessMode(chkFOREX.Checked)

    chkTools.Enabled = Not rdoLimitedAdmin.Checked
    chkTools.Checked = Not rdoLimitedAdmin.Checked
    Call SetToolsFormAccessMode(chkTools.Checked)

    chkReport.Enabled = Not rdoLimitedAdmin.Checked
    chkReport.Checked = Not rdoLimitedAdmin.Checked
    Call SetReportFormAccessMode(chkReport.Checked)

    chkDefaultValueSetup.Enabled = Not rdoLimitedAdmin.Checked
    chkDefaultValueSetup.Checked = Not rdoLimitedAdmin.Checked
    chkUserGroupAccessRights.Enabled = Not rdoLimitedAdmin.Checked
    chkUserGroupAccessRights.Checked = Not rdoLimitedAdmin.Checked

  End Sub
#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("CMSUserGroupBrowse.aspx?t=" & Request.QueryString("t"))

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveUserGroup As Button = CType(frmUserGroup.FindControl("btnSaveUserGroup"), Button)
    Dim btnSaveNewUserGroup As Button = CType(frmUserGroup.FindControl("btnSaveNewUserGroup"), Button)
    Dim btnLockModeUserGroup As Button = CType(frmUserGroup.FindControl("btnLockModeUserGroup"), Button)
    Dim btnAddNewUserGroup As Button = CType(frmUserGroup.FindControl("btnAddNewUserGroup"), Button)
    Dim btnAuditUserGroup As Button = CType(frmUserGroup.FindControl("btnAuditUserGroup"), Button)
    Dim btnPrintUserGroup As Button = CType(frmUserGroup.FindControl("btnPrintUserGroup"), Button)
    Dim btnCloseUserGroup As Button = CType(frmUserGroup.FindControl("btnCloseUserGroup"), Button)

    btnSaveUserGroup.Enabled = rBlnValue
    btnSaveNewUserGroup.Enabled = rBlnValue
    btnAddNewUserGroup.Enabled = Not rBlnValue
    btnAuditUserGroup.Enabled = Not rBlnValue
    btnPrintUserGroup.Enabled = Not rBlnValue
    btnCloseUserGroup.Enabled = Not rBlnValue

    btnSaveUserGroup.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewUserGroup.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnAddNewUserGroup.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditUserGroup.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintUserGroup.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCloseUserGroup.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeUserGroup.CommandArgument = "View"
      btnLockModeUserGroup.Text = Resources.Caption.ViewMode
    Else
      btnLockModeUserGroup.CommandArgument = "Edit"
      btnLockModeUserGroup.Text = Resources.Caption.EditMode
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
    CheckRestriction_EditMode_AllButton()
    SetLimitedAdminAccess()
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)

    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)

  End Sub

  Protected Sub SetLimitedAdminAccess()
    Dim chkUserSetup As CheckBox = CType(frmUserGroup.FindControl("chkUserSetup"), CheckBox)
    Dim chkUserGroupAccessRights As CheckBox = CType(frmUserGroup.FindControl("chkUserGroupAccessRights"), CheckBox)
    Dim btnLockModeUserGroup As Button = CType(frmUserGroup.FindControl("btnLockModeUserGroup"), Button)

    Dim blnLimitedAdmin As Boolean = False
    Dim blnAllModules As Boolean = False
    Dim objCMS As CMS = Nothing
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject
    
    'If Current User is LimitedAdmin, should not be able to edit/create LimitedAdmin or Admin
    'If Current User is Limited Admin, should not be able to reset password for OtherLimitedAdmin or Admin

    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    If objUser IsNot Nothing Then
      'If (blnLimitedAdmin = True Or blnAllModules = True) And btnLockModeUser IsNot Nothing Then
      If btnLockModeUserGroup IsNot Nothing Then
        If chkUserSetup.Checked = True Then
          If btnLockModeUserGroup.CommandArgument = "View" Then btnLockModeUserGroup_Click()
          btnLockModeUserGroup.CssClass = "cssButtonDisabled"
          btnLockModeUserGroup.Enabled = False
        Else
          chkUserSetup.Checked = False
          chkUserSetup.Enabled = False
          chkUserGroupAccessRights.Checked = False
          chkUserGroupAccessRights.Enabled = False
        End If
      Else
        chkUserSetup.Checked = False
        chkUserSetup.Enabled = False
        chkUserGroupAccessRights.Checked = False
        chkUserGroupAccessRights.Enabled = False
      End If
    End If

    'Check for Admin/LimitedAdmin profile should not be used for Copy Profile
    'If lstUserGroup.SelectedValue.ToLower.Contains("admin") = True And btnCopyProfile IsNot Nothing Then
    '  btnCopyProfile.Enabled = False
    '  btnCopyProfile.CssClass = "cssButtonMidDisabled"
    'End If

  End Sub

  Private Sub SetTRFunctionAccessMode(ByVal blnChecked As Boolean, ByVal blnOtherChecked As Boolean)
    Dim chkCreateUpdateTR As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTR"), CheckBox)
    Dim chkConfirmTR As CheckBox = CType(frmUserGroup.FindControl("chkConfirmTR"), CheckBox)
    Dim chkCopyTR As CheckBox = CType(frmUserGroup.FindControl("chkCopyTR"), CheckBox)
    Dim chkDefaultTR As CheckBox = CType(frmUserGroup.FindControl("chkDefaultTR"), CheckBox)
    Dim chkDeleteTR As CheckBox = CType(frmUserGroup.FindControl("chkDeleteTR"), CheckBox)
    Dim chkSplitTR As CheckBox = CType(frmUserGroup.FindControl("chkSplitTR"), CheckBox)
    Dim chkAccessTROnly As CheckBox = CType(frmUserGroup.FindControl("chkAccessTROnly"), CheckBox)
    Dim chkCreateUpdateTCPC As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTCPC"), CheckBox)
    Dim chkDeclareTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDeclareTCPC"), CheckBox)
    Dim chkCopyPC As CheckBox = CType(frmUserGroup.FindControl("chkCopyPC"), CheckBox)
    Dim chkDeleteTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDeleteTCPC"), CheckBox)
    Dim chkDefaultTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDefaultTCPC"), CheckBox)
    Dim chkSplitTCPC As CheckBox = CType(frmUserGroup.FindControl("chkSplitTCPC"), CheckBox)
    Dim chkLinkUnlinkTRTCPC As CheckBox = CType(frmUserGroup.FindControl("chkLinkUnlinkTRTCPC"), CheckBox)
    Dim chkGenerateDraftTC As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftTC"), CheckBox)
    Dim chkLinkUnlinkDraftTC As CheckBox = CType(frmUserGroup.FindControl("chkLinkUnlinkDraftTC"), CheckBox)
    Dim chkUpdateGoldenRulesPrice As CheckBox = CType(frmUserGroup.FindControl("chkUpdateGoldenRulesPrice"), CheckBox)
    Dim chkMatchUnmatchedQty As CheckBox = CType(frmUserGroup.FindControl("chkMatchUnmatchedQty"), CheckBox)
    Dim chkTRAudit As CheckBox = CType(frmUserGroup.FindControl("chkTRAudit"), CheckBox)

    chkCreateUpdateTR.Enabled = (blnChecked Or blnOtherChecked) And Not chkConfirmTR.Checked
    chkConfirmTR.Enabled = (blnChecked Or blnOtherChecked) And Not chkCreateUpdateTR.Checked And Not chkCopyTR.Checked
    chkCopyTR.Enabled = (blnChecked Or blnOtherChecked) And Not chkConfirmTR.Checked
    chkDefaultTR.Enabled = blnChecked Or blnOtherChecked
    chkDeleteTR.Enabled = blnChecked Or blnOtherChecked
    chkSplitTR.Enabled = blnChecked Or blnOtherChecked
    chkAccessTROnly.Enabled = blnChecked Or blnOtherChecked

    chkCreateUpdateTCPC.Enabled = (blnChecked Or blnOtherChecked) And Not chkDeclareTCPC.Checked
    chkCopyPC.Enabled = (blnChecked Or blnOtherChecked) And Not chkDeclareTCPC.Checked
    chkDeleteTCPC.Enabled = blnChecked Or blnOtherChecked
    chkDefaultTCPC.Enabled = blnChecked Or blnOtherChecked
    chkSplitTCPC.Enabled = blnChecked Or blnOtherChecked
    chkLinkUnlinkTRTCPC.Enabled = blnChecked Or blnOtherChecked

    chkGenerateDraftTC.Enabled = (blnChecked Or blnOtherChecked) And Not chkDeclareTCPC.Checked
    chkLinkUnlinkDraftTC.Enabled = blnChecked Or blnOtherChecked
    chkUpdateGoldenRulesPrice.Enabled = blnChecked Or blnOtherChecked
    chkMatchUnmatchedQty.Enabled = blnChecked Or blnOtherChecked
    chkTRAudit.Enabled = blnChecked Or blnOtherChecked

    If blnChecked = False And blnOtherChecked = False Then
      chkCreateUpdateTR.Checked = (blnChecked Or blnOtherChecked) And Not chkConfirmTR.Checked
      chkConfirmTR.Checked = (blnChecked Or blnOtherChecked) And Not chkCreateUpdateTR.Checked And Not chkCopyTR.Checked
      chkCopyTR.Checked = (blnChecked Or blnOtherChecked) And Not chkConfirmTR.Checked
      chkDefaultTR.Checked = blnChecked Or blnOtherChecked
      chkDeleteTR.Checked = blnChecked Or blnOtherChecked
      chkSplitTR.Checked = blnChecked Or blnOtherChecked
      chkAccessTROnly.Checked = blnChecked Or blnOtherChecked

      chkCreateUpdateTCPC.Checked = (blnChecked Or blnOtherChecked) And Not chkDeclareTCPC.Checked
      chkCopyPC.Checked = (blnChecked Or blnOtherChecked) And Not chkDeclareTCPC.Checked
      chkDeleteTCPC.Checked = blnChecked Or blnOtherChecked
      chkDefaultTCPC.Checked = blnChecked Or blnOtherChecked
      chkSplitTCPC.Checked = blnChecked Or blnOtherChecked
      chkLinkUnlinkTRTCPC.Checked = blnChecked Or blnOtherChecked

      chkGenerateDraftTC.Checked = (blnChecked Or blnOtherChecked) And Not chkDeclareTCPC.Checked
      chkLinkUnlinkDraftTC.Checked = blnChecked Or blnOtherChecked
      chkUpdateGoldenRulesPrice.Checked = blnChecked Or blnOtherChecked
      chkMatchUnmatchedQty.Checked = blnChecked Or blnOtherChecked
      chkTRAudit.Checked = blnChecked Or blnOtherChecked
    End If
  End Sub

  Private Sub SetVRFunctionAccessMode(ByVal blnChecked As Boolean)
    Dim chkVRAudit As CheckBox = CType(frmUserGroup.FindControl("chkVRAudit"), CheckBox)
    chkVRAudit.Enabled = blnChecked
    If blnChecked = False Then
      chkVRAudit.Checked = blnChecked
    End If
  End Sub

  Private Sub SetFOREXFunctionAccessMode(ByVal blnChecked As Boolean)
    Dim chkUpdateTRFOREX As CheckBox = CType(frmUserGroup.FindControl("chkUpdateTRFOREX"), CheckBox)
    Dim chkAddRemoveTRFOREX As CheckBox = CType(frmUserGroup.FindControl("chkAddRemoveTRFOREX"), CheckBox)
    Dim chkAddRemoveTRFOREXConfirmed As CheckBox = CType(frmUserGroup.FindControl("chkAddRemoveTRFOREXConfirmed"), CheckBox)
    Dim chkUnlockTRFOREX As CheckBox = CType(frmUserGroup.FindControl("chkUnlockTRFOREX"), CheckBox)
    Dim chkConfirmTRFOREX As CheckBox = CType(frmUserGroup.FindControl("chkConfirmTRFOREX"), CheckBox)
    Dim chkConfirmFX As CheckBox = CType(frmUserGroup.FindControl("chkConfirmFX"), CheckBox)
    Dim chkDeleteFOREX As CheckBox = CType(frmUserGroup.FindControl("chkDeleteFOREX"), CheckBox)
    Dim chkCreateFOREXFX As CheckBox = CType(frmUserGroup.FindControl("chkCreateFOREXFX"), CheckBox)
    Dim chkUpdateFX As CheckBox = CType(frmUserGroup.FindControl("chkUpdateFX"), CheckBox)
    Dim chkDeleteFX As CheckBox = CType(frmUserGroup.FindControl("chkDeleteFX"), CheckBox)

    chkUpdateTRFOREX.Enabled = blnChecked
    chkAddRemoveTRFOREX.Enabled = blnChecked
    chkAddRemoveTRFOREXConfirmed.Enabled = blnChecked
    chkUnlockTRFOREX.Enabled = blnChecked
    chkConfirmTRFOREX.Enabled = blnChecked
    chkConfirmFX.Enabled = blnChecked
    chkDeleteFOREX.Enabled = blnChecked
    chkCreateFOREXFX.Enabled = blnChecked
    chkUpdateFX.Enabled = blnChecked
    chkDeleteFX.Enabled = blnChecked
    If blnChecked = False Then
      chkUpdateTRFOREX.Checked = blnChecked
      chkAddRemoveTRFOREX.Checked = blnChecked
      chkAddRemoveTRFOREXConfirmed.Checked = blnChecked
      chkUnlockTRFOREX.Checked = blnChecked
      chkConfirmTRFOREX.Checked = blnChecked
      chkConfirmFX.Checked = blnChecked
      chkDeleteFOREX.Checked = blnChecked
      chkCreateFOREXFX.Checked = blnChecked
      chkUpdateFX.Checked = blnChecked
      chkDeleteFX.Checked = blnChecked
    End If
  End Sub

  Private Sub SetMasterFormAccessMode(ByVal blnChecked As Boolean)
    Dim chkBasis As CheckBox = CType(frmUserGroup.FindControl("chkBasis"), CheckBox)
    Dim chkBudget As CheckBox = CType(frmUserGroup.FindControl("chkBudget"), CheckBox)
    Dim chkBusinessPartner As CheckBox = CType(frmUserGroup.FindControl("chkBusinessPartner"), CheckBox)
    Dim chkContractTerms As CheckBox = CType(frmUserGroup.FindControl("chkContractTerms"), CheckBox)
    Dim chkCountry As CheckBox = CType(frmUserGroup.FindControl("chkCountry"), CheckBox)
    Dim chkCurrency As CheckBox = CType(frmUserGroup.FindControl("chkCurrency"), CheckBox)
    Dim chkPaymentTerms As CheckBox = CType(frmUserGroup.FindControl("chkPaymentTerms"), CheckBox)
    Dim chkPort As CheckBox = CType(frmUserGroup.FindControl("chkPort"), CheckBox)
    Dim chkProduct As CheckBox = CType(frmUserGroup.FindControl("chkProduct"), CheckBox)
    Dim chkTradeOffice As CheckBox = CType(frmUserGroup.FindControl("chkTradeOffice"), CheckBox)
    Dim chkTrader As CheckBox = CType(frmUserGroup.FindControl("chkTrader"), CheckBox)
    Dim chkVessel As CheckBox = CType(frmUserGroup.FindControl("chkVessel"), CheckBox)
    Dim chkWeightQuality As CheckBox = CType(frmUserGroup.FindControl("chkWeightQuality"), CheckBox)
    Dim chkExchangeRate As CheckBox = CType(frmUserGroup.FindControl("chkExchangeRate"), CheckBox)

    chkBasis.Enabled = blnChecked
    chkBudget.Enabled = blnChecked
    chkBusinessPartner.Enabled = blnChecked
    chkContractTerms.Enabled = blnChecked
    chkCountry.Enabled = blnChecked
    chkCurrency.Enabled = blnChecked
    chkPaymentTerms.Enabled = blnChecked
    chkPort.Enabled = blnChecked
    chkProduct.Enabled = blnChecked
    chkTradeOffice.Enabled = blnChecked
    chkTrader.Enabled = blnChecked
    chkVessel.Enabled = blnChecked
    chkWeightQuality.Enabled = blnChecked
    chkExchangeRate.Enabled = blnChecked
    If blnChecked = False Then
      chkBasis.Checked = blnChecked
      chkBudget.Checked = blnChecked
      chkBusinessPartner.Checked = blnChecked
      chkContractTerms.Checked = blnChecked
      chkCountry.Checked = blnChecked
      chkCurrency.Checked = blnChecked
      chkPaymentTerms.Checked = blnChecked
      chkPort.Checked = blnChecked
      chkProduct.Checked = blnChecked
      chkTradeOffice.Checked = blnChecked
      chkTrader.Checked = blnChecked
      chkVessel.Checked = blnChecked
      chkWeightQuality.Checked = blnChecked
      chkExchangeRate.Checked = blnChecked
    End If
  End Sub

  Private Sub SetMaintenanceFormAccessMode(ByVal blnChecked As Boolean)
    Dim chkTradeReportEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkTradeReportEnquiry"), CheckBox)
    Dim chkTradeReport As CheckBox = CType(frmUserGroup.FindControl("chkTradeReport"), CheckBox)
    Dim chkVesselRegister As CheckBox = CType(frmUserGroup.FindControl("chkVesselRegister"), CheckBox)
    Dim chkFOREX As CheckBox = CType(frmUserGroup.FindControl("chkFOREX"), CheckBox)

    chkTradeReportEnquiry.Enabled = blnChecked
    chkTradeReport.Enabled = blnChecked
    chkVesselRegister.Enabled = blnChecked
    chkFOREX.Enabled = blnChecked
    If blnChecked = False Then
      chkTradeReportEnquiry.Checked = blnChecked
      chkTradeReport.Checked = blnChecked
      chkVesselRegister.Checked = blnChecked
      chkFOREX.Checked = blnChecked
    End If
  End Sub

  Private Sub SetToolsFormAccessMode(ByVal blnChecked As Boolean)
    Dim chkBLUpdating As CheckBox = CType(frmUserGroup.FindControl("chkBLUpdating"), CheckBox)
    Dim chkDeclareTCPC As CheckBox = CType(frmUserGroup.FindControl("chkDeclareTCPC"), CheckBox)
    Dim chkCreateUpdateTCPC As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateTCPC"), CheckBox)
    Dim chkGenerateDraftTC As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftTC"), CheckBox)
    Dim chkCopyPC As CheckBox = CType(frmUserGroup.FindControl("chkCopyPC"), CheckBox)

    chkBLUpdating.Enabled = blnChecked
    chkDeclareTCPC.Enabled = Not chkCreateUpdateTCPC.Checked And Not chkGenerateDraftTC.Checked And Not chkCopyPC.Checked And blnChecked
    If blnChecked = False Then
      chkBLUpdating.Checked = blnChecked
      chkDeclareTCPC.Checked = Not chkCreateUpdateTCPC.Checked And Not chkGenerateDraftTC.Checked And Not chkCopyPC.Checked And blnChecked
    End If
  End Sub

  Private Sub SetReportFormAccessMode(ByVal blnChecked As Boolean)
    Dim chkTRReport As CheckBox = CType(frmUserGroup.FindControl("chkTRReport"), CheckBox)
    Dim chkTCPCReport As CheckBox = CType(frmUserGroup.FindControl("chkTCPCReport"), CheckBox)
    Dim chkAuditReport As CheckBox = CType(frmUserGroup.FindControl("chkAuditReport"), CheckBox)
    Dim chkOSFOREXTrade As CheckBox = CType(frmUserGroup.FindControl("chkOSFOREXTrade"), CheckBox)
    Dim chkThirdPartyPurchaseReport As CheckBox = CType(frmUserGroup.FindControl("chkThirdPartyPurchaseReport"), CheckBox)
    Dim chkTradeConcludedICOFSG As CheckBox = CType(frmUserGroup.FindControl("chkTradeConcludedICOFSG"), CheckBox)
    Dim chkContractListing As CheckBox = CType(frmUserGroup.FindControl("chkContractListing"), CheckBox)
    Dim chkShipmentScheduleReport As CheckBox = CType(frmUserGroup.FindControl("chkShipmentScheduleReport"), CheckBox)

    chkTRReport.Enabled = blnChecked
    chkTCPCReport.Enabled = blnChecked
    chkAuditReport.Enabled = blnChecked
    chkOSFOREXTrade.Enabled = blnChecked
    chkThirdPartyPurchaseReport.Enabled = blnChecked
    chkTradeConcludedICOFSG.Enabled = blnChecked
    chkContractListing.Enabled = blnChecked
    chkShipmentScheduleReport.Enabled = blnChecked
    If blnChecked = False Then
      chkTRReport.Checked = blnChecked
      chkTCPCReport.Checked = blnChecked
      chkAuditReport.Checked = blnChecked
      chkOSFOREXTrade.Checked = blnChecked
      chkThirdPartyPurchaseReport.Checked = blnChecked
      chkTradeConcludedICOFSG.Checked = blnChecked
      chkContractListing.Checked = blnChecked
      chkShipmentScheduleReport.Checked = blnChecked
    End If
  End Sub

  Private Sub SetSetupFormAccessMode(ByVal blnChecked As Boolean)
    Dim chkDefaultValueSetup As CheckBox = CType(frmUserGroup.FindControl("chkDefaultValueSetup"), CheckBox)
    Dim chkUserSetup As CheckBox = CType(frmUserGroup.FindControl("chkUserSetup"), CheckBox)
    Dim chkResetUserPassword As CheckBox = CType(frmUserGroup.FindControl("chkResetUserPassword"), CheckBox)
    Dim chkUserGroupAccessRights As CheckBox = CType(frmUserGroup.FindControl("chkUserGroupAccessRights"), CheckBox)

    chkDefaultValueSetup.Enabled = blnChecked
    chkUserSetup.Enabled = blnChecked
    chkResetUserPassword.Enabled = blnChecked
    chkUserGroupAccessRights.Enabled = blnChecked
    If blnChecked = False Then
      chkDefaultValueSetup.Checked = blnChecked
      chkUserSetup.Checked = blnChecked
      chkResetUserPassword.Checked = blnChecked
      chkUserGroupAccessRights.Checked = blnChecked
    End If
    SetLimitedAdminAccess()
  End Sub

  Private Sub SetUserSetupFunctionAccessMode(ByVal blnChecked As Boolean)
    Dim rdoAdmin As RadioButton = CType(frmUserGroup.FindControl("rdoAdmin"), RadioButton)
    Dim rdoLimitedAdmin As RadioButton = CType(frmUserGroup.FindControl("rdoLimitedAdmin"), RadioButton)

    rdoAdmin.Enabled = blnChecked
    rdoLimitedAdmin.Enabled = blnChecked

    If blnChecked = False Then
      rdoAdmin.Checked = blnChecked
      rdoLimitedAdmin.Checked = blnChecked
    End If
  End Sub

  Private Sub SetToggleCreateConfirmTRTCPC(ByVal chkCheckbox As CheckBox, ByVal blnEnabled As Boolean)
    chkCheckbox.Enabled = blnEnabled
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

    Dim txtCompanyCode As HiddenField = CType(frmUserGroup.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmUserGroup.FindControl("txtUserGroupID"), TextBox)
    Dim objMessage As MessageObject = Nothing

    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserGroupID.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCompanyCode As HiddenField = CType(frmUserGroup.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserGroupID As TextBox = CType(frmUserGroup.FindControl("txtUserGroupID"), TextBox)
      Dim strLockedMessage As String = ""


      Dim strSessionID As String = UserManager.GetUserObjectProperty().Section_ID
      Dim strRecordID As String = txtUserGroupID.Text

      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserGroupID.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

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

      Dim txtCompanyCode As HiddenField = CType(frmUserGroup.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserGroupID As TextBox = CType(frmUserGroup.FindControl("txtUserGroupID"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserGroupID.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_EditMode_AllButton()
    Dim btnLockModeUserGroup As Button = CType(frmUserGroup.FindControl("btnLockModeUserGroup"), Button)
    If btnLockModeUserGroup.CommandArgument = "View" Then

      chkMaster_CheckedChanged(Me, Nothing)
      chkMaintenance_CheckedChanged(Me, Nothing)
      chkTools_CheckedChanged(Me, Nothing)
      chkReport_CheckedChanged(Me, Nothing)
      chkSetup_CheckedChanged(Me, Nothing)
      chkTradeReportEnquiry_CheckedChanged(Me, Nothing)
      chkTradeReport_CheckedChanged(Me, Nothing)
      chkVesselRegister_CheckedChanged(Me, Nothing)
      chkDeclareTCPC_CheckedChanged(Me, Nothing)
      chkFOREX_CheckedChanged(Me, Nothing)
      chkCreateUpdateTR_CheckedChanged(Me, Nothing)
      chkConfirmTR_CheckedChanged(Me, Nothing)
      chkCopyTR_CheckedChanged(Me, Nothing)
      chkCreateUpdateTCPC_CheckedChanged(Me, Nothing)
      chkCopyPC_CheckedChanged(Me, Nothing)
      chkGenerateDraftTC_CheckedChanged(Me, Nothing)
      chkUserSetup_CheckedChanged(Me, Nothing)

    End If
  End Sub

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("CMUG002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("CMUG003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserButton()

    Dim btnLockModeUser As Button = CType(frmUserGroup.FindControl("btnLockModeUser"), Button)

    If (UserManager.GetIsRestrictedAccess("CMUG007", True)) Then
      btnLockModeUser.Enabled = False
      btnLockModeUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    'Dim btnSaveUser As Button = CType(frmUserGroup.FindControl("btnSaveUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("CMUG005", True)) Then
    '  btnSaveUser.Enabled = False
    '  btnSaveUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewUser As Button = CType(frmUserGroup.FindControl("btnSaveNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("CMUG004", True)) Or (UserManager.GetIsRestrictedAccess("CMUG005", True)) Then
      btnSaveNewUser.Enabled = False
      btnSaveNewUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserButton()

    'Dim btnDeleteUser As Button = CType(frmUserGroup.FindControl("btnDeleteUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("CMUG006", True)) Then
    '  btnDeleteUser.Enabled = False
    '  btnDeleteUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserButton()

    Dim btnAddNewUser As Button = CType(frmUserGroup.FindControl("btnAddNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("CMUG004", True)) Then
      btnAddNewUser.Enabled = False
      btnAddNewUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserButton()

    'Dim btnAuditUser As Button = CType(frmUserGroup.FindControl("btnAuditUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("CMUG008", True)) Then
    '  btnAuditUser.Enabled = False
    '  btnAuditUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintUserButton()

    'Dim btnPrintUser As Button = CType(frmUserGroup.FindControl("btnPrintUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("CMUG009", True)) Then
    '  btnPrintUser.Enabled = False
    '  btnPrintUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

#End Region

End Class
