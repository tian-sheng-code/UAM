Imports System.IO

Partial Class ACMSUserGroupEntry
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

      Dim lblContractAccessMode As Label = CType(frmUserGroup.FindControl("lblContractAccessMode"), Label)
      Dim lblUserSetupAccessMode As Label = CType(frmUserGroup.FindControl("lblUserSetupAccessMode"), Label)
      Dim chkMaster As CheckBox = CType(frmUserGroup.FindControl("chkMaster"), CheckBox)
      Dim chkBasis As CheckBox = CType(frmUserGroup.FindControl("chkBasis"), CheckBox)
      Dim chkBusinessPartner As CheckBox = CType(frmUserGroup.FindControl("chkBusinessPartner"), CheckBox)
      Dim chkContainerSize As CheckBox = CType(frmUserGroup.FindControl("chkContainerSize"), CheckBox)
      Dim chkContractTerms As CheckBox = CType(frmUserGroup.FindControl("chkContractTerms"), CheckBox)
      Dim chkCountry As CheckBox = CType(frmUserGroup.FindControl("chkCountry"), CheckBox)
      Dim chkCurrency As CheckBox = CType(frmUserGroup.FindControl("chkCurrency"), CheckBox)
      Dim chkPacking As CheckBox = CType(frmUserGroup.FindControl("chkPacking"), CheckBox)
      Dim chkPaymentTerms As CheckBox = CType(frmUserGroup.FindControl("chkPaymentTerms"), CheckBox)
      Dim chkPort As CheckBox = CType(frmUserGroup.FindControl("chkPort"), CheckBox)
      Dim chkProduct As CheckBox = CType(frmUserGroup.FindControl("chkProduct"), CheckBox)
      Dim chkProductGroup As CheckBox = CType(frmUserGroup.FindControl("chkProductGroup"), CheckBox)
      Dim chkProductGroupPacking As CheckBox = CType(frmUserGroup.FindControl("chkProductGroupPacking"), CheckBox)
      Dim chkProductGroupUOM As CheckBox = CType(frmUserGroup.FindControl("chkProductGroupUOM"), CheckBox)
      Dim chkTradeOffice As CheckBox = CType(frmUserGroup.FindControl("chkTradeOffice"), CheckBox)
      Dim chkUOM As CheckBox = CType(frmUserGroup.FindControl("chkUOM"), CheckBox)
      Dim chkVessel As CheckBox = CType(frmUserGroup.FindControl("chkVessel"), CheckBox)
      Dim chkWeightQuality As CheckBox = CType(frmUserGroup.FindControl("chkWeightQuality"), CheckBox)
      Dim chkMaintenance As CheckBox = CType(frmUserGroup.FindControl("chkMaintenance"), CheckBox)
      Dim chkContractEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkContractEnquiry"), CheckBox)
      Dim chkContract As CheckBox = CType(frmUserGroup.FindControl("chkContract"), CheckBox)
      Dim chkCreateUpdateContract As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateContract"), CheckBox)
      Dim chkCopyContract As CheckBox = CType(frmUserGroup.FindControl("chkCopyContract"), CheckBox)
      Dim chkDefaultContract As CheckBox = CType(frmUserGroup.FindControl("chkDefaultContract"), CheckBox)
      Dim chkDeleteContract As CheckBox = CType(frmUserGroup.FindControl("chkDeleteContract"), CheckBox)
      Dim chkSplitContract As CheckBox = CType(frmUserGroup.FindControl("chkSplitContract"), CheckBox)
      Dim chkLinkUnlinkContract As CheckBox = CType(frmUserGroup.FindControl("chkLinkUnlinkContract"), CheckBox)
      Dim chkGenerateDraftContract As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftContract"), CheckBox)
      Dim chkUpdateGoldenRulesPrice As CheckBox = CType(frmUserGroup.FindControl("chkUpdateGoldenRulesPrice"), CheckBox)
      Dim chkMatchUnmatchedQty As CheckBox = CType(frmUserGroup.FindControl("chkMatchUnmatchedQty"), CheckBox)
      Dim chkContractAudit As CheckBox = CType(frmUserGroup.FindControl("chkContractAudit"), CheckBox)
      Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
      Dim chkBLUpdating As CheckBox = CType(frmUserGroup.FindControl("chkBLUpdating"), CheckBox)
      Dim chkConfirmSCPC As CheckBox = CType(frmUserGroup.FindControl("chkConfirmSCPC"), CheckBox)
      Dim chkExportFPS As CheckBox = CType(frmUserGroup.FindControl("chkExportFPS"), CheckBox)
      Dim chkReport As CheckBox = CType(frmUserGroup.FindControl("chkReport"), CheckBox)
      Dim chkContractReport As CheckBox = CType(frmUserGroup.FindControl("chkContractReport"), CheckBox)
      Dim chkContractListing As CheckBox = CType(frmUserGroup.FindControl("chkContractListing"), CheckBox)

      Dim chkSetup As CheckBox = CType(frmUserGroup.FindControl("chkSetup"), CheckBox)
      Dim chkDefaultValueSetup As CheckBox = CType(frmUserGroup.FindControl("chkDefaultValueSetup"), CheckBox)
      Dim chkUserSetup As CheckBox = CType(frmUserGroup.FindControl("chkUserSetup"), CheckBox)
      Dim chkUserGroupAccessRights As CheckBox = CType(frmUserGroup.FindControl("chkUserGroupAccessRights"), CheckBox)
      Dim chkResetUserPassword As CheckBox = CType(frmUserGroup.FindControl("chkResetUserPassword"), CheckBox)

      Dim rdoAdmin As RadioButton = CType(frmUserGroup.FindControl("rdoAdmin"), RadioButton)
      Dim rdoLimitedAdmin As RadioButton = CType(frmUserGroup.FindControl("rdoLimitedAdmin"), RadioButton)

      lblContractAccessMode.Text = Resources.ACMSCaption.ContractAccessMode
      lblUserSetupAccessMode.Text = Resources.ACMSCaption.UserSetupAccessMode
      rdoAdmin.Text = Resources.ACMSCaption.Admin
      rdoLimitedAdmin.Text = Resources.ACMSCaption.LimitedAdmin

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


      '--- Set Language
      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenMasterUserGroupBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenMasterUserGroupEntry
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenMasterUserGroupEntry

      lblUserGroupID.Text = Resources.Caption.UserGroupID
      lblUserGroupName.Text = Resources.Caption.UserGroupName
      lblDeleted.Text = Resources.ACMSCaption.Deleted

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
      chkContractEnquiry_CheckedChanged(Me, Nothing)
      chkContract_CheckedChanged(Me, Nothing)
      chkTools_CheckedChanged(Me, Nothing)
      chkReport_CheckedChanged(Me, Nothing)
      chkSetup_CheckedChanged(Me, Nothing)
      chkCreateUpdateContract_CheckedChanged(Me, Nothing)
      chkCopyContract_CheckedChanged(Me, Nothing)
      chkGenerateDraftContract_CheckedChanged(Me, Nothing)
      chkConfirmSCPC_CheckedChanged(Me, Nothing)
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
        Response.Redirect("ACMSUserGroupEntry.aspx?id=" & txtUserGroupID.Text & "&t=" & Request.QueryString("t"))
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
        Response.Redirect("ACMSUserGroupEntry.aspx?id=" & txtUserGroupID.Text & "&t=" & Request.QueryString("t"))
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
    Response.Redirect("ACMSUserEntry.aspx?t=" & Request.QueryString("t"))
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
    Response.Redirect("ACMSUserGroupAudit.aspx?id=" & txtUserGroupID.Text & "&t=" & Request.QueryString("t"))

  End Sub


  Protected Sub btnPrintUserGroup_Click()

    'Dim txtUserGroupID As TextBox = CType(frmUserGroup.FindControl("txtUserGroupID"), TextBox)
    'Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=SAMPLE_REPORT" & "&para1=" & txtUserGroupID.Text & "&para2=','Report');" & vbCrLf & "</script>" & vbCrLf
    'ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

  Protected Sub btnSaveCreate_Click()
    Dim chkMaster As CheckBox = CType(frmUserGroup.FindControl("chkMaster"), CheckBox)
    Dim chkBasis As CheckBox = CType(frmUserGroup.FindControl("chkBasis"), CheckBox)
    Dim chkBusinessPartner As CheckBox = CType(frmUserGroup.FindControl("chkBusinessPartner"), CheckBox)
    Dim chkContainerSize As CheckBox = CType(frmUserGroup.FindControl("chkContainerSize"), CheckBox)
    Dim chkContractTerms As CheckBox = CType(frmUserGroup.FindControl("chkContractTerms"), CheckBox)
    Dim chkCountry As CheckBox = CType(frmUserGroup.FindControl("chkCountry"), CheckBox)
    Dim chkCurrency As CheckBox = CType(frmUserGroup.FindControl("chkCurrency"), CheckBox)
    Dim chkPacking As CheckBox = CType(frmUserGroup.FindControl("chkPacking"), CheckBox)
    Dim chkPaymentTerms As CheckBox = CType(frmUserGroup.FindControl("chkPaymentTerms"), CheckBox)
    Dim chkPort As CheckBox = CType(frmUserGroup.FindControl("chkPort"), CheckBox)
    Dim chkProduct As CheckBox = CType(frmUserGroup.FindControl("chkProduct"), CheckBox)
    Dim chkProductGroup As CheckBox = CType(frmUserGroup.FindControl("chkProductGroup"), CheckBox)
    Dim chkProductGroupPacking As CheckBox = CType(frmUserGroup.FindControl("chkProductGroupPacking"), CheckBox)
    Dim chkProductGroupUOM As CheckBox = CType(frmUserGroup.FindControl("chkProductGroupUOM"), CheckBox)
    Dim chkTradeOffice As CheckBox = CType(frmUserGroup.FindControl("chkTradeOffice"), CheckBox)
    Dim chkUOM As CheckBox = CType(frmUserGroup.FindControl("chkUOM"), CheckBox)
    Dim chkVessel As CheckBox = CType(frmUserGroup.FindControl("chkVessel"), CheckBox)
    Dim chkWeightQuality As CheckBox = CType(frmUserGroup.FindControl("chkWeightQuality"), CheckBox)
    Dim chkMaintenance As CheckBox = CType(frmUserGroup.FindControl("chkMaintenance"), CheckBox)
    Dim chkContractEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkContractEnquiry"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUserGroup.FindControl("chkContract"), CheckBox)
    Dim chkCreateUpdateContract As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateContract"), CheckBox)
    Dim chkCopyContract As CheckBox = CType(frmUserGroup.FindControl("chkCopyContract"), CheckBox)
    Dim chkDefaultContract As CheckBox = CType(frmUserGroup.FindControl("chkDefaultContract"), CheckBox)
    Dim chkDeleteContract As CheckBox = CType(frmUserGroup.FindControl("chkDeleteContract"), CheckBox)
    Dim chkSplitContract As CheckBox = CType(frmUserGroup.FindControl("chkSplitContract"), CheckBox)
    Dim chkLinkUnlinkContract As CheckBox = CType(frmUserGroup.FindControl("chkLinkUnlinkContract"), CheckBox)
    Dim chkGenerateDraftContract As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftContract"), CheckBox)
    Dim chkUpdateGoldenRulesPrice As CheckBox = CType(frmUserGroup.FindControl("chkUpdateGoldenRulesPrice"), CheckBox)
    Dim chkMatchUnmatchedQty As CheckBox = CType(frmUserGroup.FindControl("chkMatchUnmatchedQty"), CheckBox)
    Dim chkContractAudit As CheckBox = CType(frmUserGroup.FindControl("chkContractAudit"), CheckBox)
    Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
    Dim chkBLUpdating As CheckBox = CType(frmUserGroup.FindControl("chkBLUpdating"), CheckBox)
    Dim chkConfirmSCPC As CheckBox = CType(frmUserGroup.FindControl("chkConfirmSCPC"), CheckBox)
    Dim chkExportFPS As CheckBox = CType(frmUserGroup.FindControl("chkExportFPS"), CheckBox)
    Dim chkReport As CheckBox = CType(frmUserGroup.FindControl("chkReport"), CheckBox)
    Dim chkContractReport As CheckBox = CType(frmUserGroup.FindControl("chkContractReport"), CheckBox)
    Dim chkContractListing As CheckBox = CType(frmUserGroup.FindControl("chkContractListing"), CheckBox)

    Dim chkSetup As CheckBox = CType(frmUserGroup.FindControl("chkSetup"), CheckBox)
    Dim chkDefaultValueSetup As CheckBox = CType(frmUserGroup.FindControl("chkDefaultValueSetup"), CheckBox)
    Dim chkUserSetup As CheckBox = CType(frmUserGroup.FindControl("chkUserSetup"), CheckBox)
    Dim chkUserGroupAccessRights As CheckBox = CType(frmUserGroup.FindControl("chkUserGroupAccessRights"), CheckBox)
    Dim chkResetUserPassword As CheckBox = CType(frmUserGroup.FindControl("chkResetUserPassword"), CheckBox)

    Dim strMessage As New StringBuilder("")
    Dim blnValidated As Boolean = True

    If chkMaster.Checked = False And (chkBasis.Checked Or chkBusinessPartner.Checked Or _
             chkContainerSize.Checked Or chkContractTerms.Checked Or chkCountry.Checked Or _
             chkCurrency.Checked Or chkPacking.Checked Or chkPaymentTerms.Checked Or chkPort.Checked Or _
             chkProduct.Checked Or chkProductGroup.Checked Or chkProductGroupPacking.Checked Or _
             chkProductGroupUOM.Checked Or chkTradeOffice.Checked Or chkUOM.Checked Or _
             chkVessel.Checked Or chkWeightQuality.Checked) Then

      strMessage.Append("Please select the Master menu access rights." & vbCrLf)
      blnValidated = False
    End If

    If blnValidated AndAlso chkMaintenance.Checked = False AndAlso (chkContractEnquiry.Checked Or chkContract.Checked) Then
      strMessage.Append("Please select the Maintenance menu access rights." & vbCrLf)
      blnValidated = False
    End If

    If blnValidated AndAlso chkTools.Checked = False AndAlso (chkBLUpdating.Checked Or chkConfirmSCPC.Checked Or chkExportFPS.Checked) Then
      strMessage.Append("Please select the Tools menu access rights." & vbCrLf)
      blnValidated = False
    End If

    If blnValidated AndAlso chkReport.Checked = False AndAlso (chkContractReport.Checked Or chkContractListing.Checked) Then
      strMessage.Append("Please select the Report menu access rights." & vbCrLf)
      blnValidated = False
    End If

    If blnValidated AndAlso chkSetup.Checked = False AndAlso (chkDefaultValueSetup.Checked Or chkUserSetup.Checked Or chkUserGroupAccessRights.Checked Or chkResetUserPassword.Checked) Then
      strMessage.Append("Please select the Setup menu access rights." & vbCrLf)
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

  Protected Sub chkContractEnquiry_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkContractEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkContractEnquiry"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUserGroup.FindControl("chkContract"), CheckBox)
    Call SetContractFunctionAccessMode(chkContractEnquiry.Checked, chkContract.Checked)
  End Sub

  Protected Sub chkContract_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkContract As CheckBox = CType(frmUserGroup.FindControl("chkContract"), CheckBox)
    Dim chkContractEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkContractEnquiry"), CheckBox)
    Call SetContractFunctionAccessMode(chkContract.Checked, chkContractEnquiry.Checked)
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

  Protected Sub chkCreateUpdateContract_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkCreateUpdateContract As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateContract"), CheckBox)
    Dim chkConfirmSCPC As CheckBox = CType(frmUserGroup.FindControl("chkConfirmSCPC"), CheckBox)
    Dim chkCopyContract As CheckBox = CType(frmUserGroup.FindControl("chkCopyContract"), CheckBox)
    Dim chkGenerateDraftContract As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftContract"), CheckBox)
    SetToggleCreateConfirmContract(chkConfirmSCPC, Not chkCreateUpdateContract.Checked And Not chkCopyContract.Checked And Not chkGenerateDraftContract.Checked)
  End Sub

  Protected Sub chkCopyContract_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkCreateUpdateContract As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateContract"), CheckBox)
    Dim chkConfirmSCPC As CheckBox = CType(frmUserGroup.FindControl("chkConfirmSCPC"), CheckBox)
    Dim chkCopyContract As CheckBox = CType(frmUserGroup.FindControl("chkCopyContract"), CheckBox)
    Dim chkGenerateDraftContract As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftContract"), CheckBox)
    SetToggleCreateConfirmContract(chkConfirmSCPC, Not chkCopyContract.Checked And Not chkCreateUpdateContract.Checked And Not chkGenerateDraftContract.Checked)
  End Sub

  Protected Sub chkGenerateDraftContract_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkCreateUpdateContract As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateContract"), CheckBox)
    Dim chkConfirmSCPC As CheckBox = CType(frmUserGroup.FindControl("chkConfirmSCPC"), CheckBox)
    Dim chkCopyContract As CheckBox = CType(frmUserGroup.FindControl("chkCopyContract"), CheckBox)
    Dim chkGenerateDraftContract As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftContract"), CheckBox)
    Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
    SetToggleCreateConfirmContract(chkConfirmSCPC, chkTools.Checked And Not chkGenerateDraftContract.Checked And _
        Not chkCreateUpdateContract.Checked And Not chkCopyContract.Checked)
  End Sub

  Protected Sub chkConfirmSCPC_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim chkCreateUpdateContract As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateContract"), CheckBox)
    Dim chkConfirmSCPC As CheckBox = CType(frmUserGroup.FindControl("chkConfirmSCPC"), CheckBox)
    Dim chkCopyContract As CheckBox = CType(frmUserGroup.FindControl("chkCopyContract"), CheckBox)
    Dim chkGenerateDraftContract As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftContract"), CheckBox)
    Dim chkTools As CheckBox = CType(frmUserGroup.FindControl("chkTools"), CheckBox)
    Dim chkContractEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkContractEnquiry"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUserGroup.FindControl("chkContract"), CheckBox)
    SetToggleCreateConfirmContract(chkCreateUpdateContract, (chkContract.Checked Or chkContractEnquiry.Checked) And Not chkConfirmSCPC.Checked)
    SetToggleCreateConfirmContract(chkGenerateDraftContract, (chkContract.Checked Or chkContractEnquiry.Checked) And Not chkConfirmSCPC.Checked)
    SetToggleCreateConfirmContract(chkCopyContract, (chkContract.Checked Or chkContractEnquiry.Checked) And Not chkConfirmSCPC.Checked)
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

    Dim rdoLimitedAdmin As RadioButton = CType(frmUserGroup.FindControl("rdoLimitedAdmin"), RadioButton)

    chkMaster.Enabled = Not rdoLimitedAdmin.Checked
    chkMaster.Checked = Not rdoLimitedAdmin.Checked
    Call SetMasterFormAccessMode(chkMaster.Checked)

    chkMaintenance.Enabled = Not rdoLimitedAdmin.Checked
    chkMaintenance.Checked = Not rdoLimitedAdmin.Checked
    Call SetMaintenanceFormAccessMode(chkMaintenance.Checked)
    Call SetContractFunctionAccessMode(chkContract.Checked, chkContractEnquiry.Checked)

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

    Response.Redirect("ACMSUserGroupBrowse.aspx?t=" & Request.QueryString("t"))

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
    Dim objACMS As ACMS = Nothing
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

  Private Sub SetContractFunctionAccessMode(ByVal blnChecked As Boolean, ByVal blnOtherChecked As Boolean)
    Dim chkCreateUpdateContract As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateContract"), CheckBox)
    Dim chkCopyContract As CheckBox = CType(frmUserGroup.FindControl("chkCopyContract"), CheckBox)
    Dim chkDefaultContract As CheckBox = CType(frmUserGroup.FindControl("chkDefaultContract"), CheckBox)
    Dim chkDeleteContract As CheckBox = CType(frmUserGroup.FindControl("chkDeleteContract"), CheckBox)
    Dim chkSplitContract As CheckBox = CType(frmUserGroup.FindControl("chkSplitContract"), CheckBox)
    Dim chkLinkUnlinkContract As CheckBox = CType(frmUserGroup.FindControl("chkLinkUnlinkContract"), CheckBox)
    Dim chkGenerateDraftContract As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftContract"), CheckBox)
    Dim chkUpdateGoldenRulesPrice As CheckBox = CType(frmUserGroup.FindControl("chkUpdateGoldenRulesPrice"), CheckBox)
    Dim chkMatchUnmatchedQty As CheckBox = CType(frmUserGroup.FindControl("chkMatchUnmatchedQty"), CheckBox)
    Dim chkContractAudit As CheckBox = CType(frmUserGroup.FindControl("chkContractAudit"), CheckBox)
    Dim chkConfirmSCPC As CheckBox = CType(frmUserGroup.FindControl("chkConfirmSCPC"), CheckBox)

    chkCreateUpdateContract.Enabled = (blnChecked Or blnOtherChecked) And Not chkConfirmSCPC.Checked
    chkConfirmSCPC.Enabled = (blnChecked Or blnOtherChecked) And Not chkCreateUpdateContract.Checked And Not chkCopyContract.Checked And Not chkGenerateDraftContract.Checked
    chkCopyContract.Enabled = (blnChecked Or blnOtherChecked) And Not chkConfirmSCPC.Checked
    chkDefaultContract.Enabled = blnChecked Or blnOtherChecked
    chkDeleteContract.Enabled = blnChecked Or blnOtherChecked
    chkSplitContract.Enabled = blnChecked Or blnOtherChecked

    chkGenerateDraftContract.Enabled = (blnChecked Or blnOtherChecked) And Not chkConfirmSCPC.Checked
    chkLinkUnlinkContract.Enabled = blnChecked Or blnOtherChecked
    chkUpdateGoldenRulesPrice.Enabled = blnChecked Or blnOtherChecked
    chkMatchUnmatchedQty.Enabled = blnChecked Or blnOtherChecked
    chkContractAudit.Enabled = blnChecked Or blnOtherChecked

    If blnChecked = False And blnOtherChecked = False Then
      chkCreateUpdateContract.Checked = (blnChecked Or blnOtherChecked) And Not chkConfirmSCPC.Checked
      chkConfirmSCPC.Checked = (blnChecked Or blnOtherChecked) And Not chkCreateUpdateContract.Checked And Not chkCopyContract.Checked And Not chkGenerateDraftContract.Checked
      chkCopyContract.Checked = (blnChecked Or blnOtherChecked) And Not chkConfirmSCPC.Checked
      chkDefaultContract.Checked = blnChecked Or blnOtherChecked
      chkDeleteContract.Checked = blnChecked Or blnOtherChecked
      chkSplitContract.Checked = blnChecked Or blnOtherChecked

      chkGenerateDraftContract.Checked = (blnChecked Or blnOtherChecked) And Not chkConfirmSCPC.Checked
      chkLinkUnlinkContract.Checked = blnChecked Or blnOtherChecked
      chkUpdateGoldenRulesPrice.Checked = blnChecked Or blnOtherChecked
      chkMatchUnmatchedQty.Checked = blnChecked Or blnOtherChecked
      chkContractAudit.Checked = blnChecked Or blnOtherChecked
    End If
  End Sub

  Private Sub SetMasterFormAccessMode(ByVal blnChecked As Boolean)
    Dim chkBasis As CheckBox = CType(frmUserGroup.FindControl("chkBasis"), CheckBox)
    Dim chkBusinessPartner As CheckBox = CType(frmUserGroup.FindControl("chkBusinessPartner"), CheckBox)
    Dim chkContainerSize As CheckBox = CType(frmUserGroup.FindControl("chkContainerSize"), CheckBox)
    Dim chkContractTerms As CheckBox = CType(frmUserGroup.FindControl("chkContractTerms"), CheckBox)
    Dim chkCountry As CheckBox = CType(frmUserGroup.FindControl("chkCountry"), CheckBox)
    Dim chkCurrency As CheckBox = CType(frmUserGroup.FindControl("chkCurrency"), CheckBox)
    Dim chkPacking As CheckBox = CType(frmUserGroup.FindControl("chkPacking"), CheckBox)
    Dim chkPaymentTerms As CheckBox = CType(frmUserGroup.FindControl("chkPaymentTerms"), CheckBox)
    Dim chkPort As CheckBox = CType(frmUserGroup.FindControl("chkPort"), CheckBox)
    Dim chkProduct As CheckBox = CType(frmUserGroup.FindControl("chkProduct"), CheckBox)
    Dim chkProductGroup As CheckBox = CType(frmUserGroup.FindControl("chkProductGroup"), CheckBox)
    Dim chkProductGroupPacking As CheckBox = CType(frmUserGroup.FindControl("chkProductGroupPacking"), CheckBox)
    Dim chkProductGroupUOM As CheckBox = CType(frmUserGroup.FindControl("chkProductGroupUOM"), CheckBox)
    Dim chkTradeOffice As CheckBox = CType(frmUserGroup.FindControl("chkTradeOffice"), CheckBox)
    Dim chkUOM As CheckBox = CType(frmUserGroup.FindControl("chkUOM"), CheckBox)
    Dim chkVessel As CheckBox = CType(frmUserGroup.FindControl("chkVessel"), CheckBox)
    Dim chkWeightQuality As CheckBox = CType(frmUserGroup.FindControl("chkWeightQuality"), CheckBox)

    chkBasis.Enabled = blnChecked
    chkBusinessPartner.Enabled = blnChecked
    chkContainerSize.Enabled = blnChecked
    chkContractTerms.Enabled = blnChecked
    chkCountry.Enabled = blnChecked
    chkCurrency.Enabled = blnChecked
    chkPacking.Enabled = blnChecked
    chkPaymentTerms.Enabled = blnChecked
    chkPort.Enabled = blnChecked
    chkProduct.Enabled = blnChecked
    chkProductGroup.Enabled = blnChecked
    chkProductGroupPacking.Enabled = blnChecked
    chkProductGroupUOM.Enabled = blnChecked
    chkTradeOffice.Enabled = blnChecked
    chkUOM.Enabled = blnChecked
    chkVessel.Enabled = blnChecked
    chkWeightQuality.Enabled = blnChecked

    If blnChecked = False Then
      chkBasis.Checked = blnChecked
      chkBusinessPartner.Checked = blnChecked
      chkContainerSize.Checked = blnChecked
      chkContractTerms.Checked = blnChecked
      chkCountry.Checked = blnChecked
      chkCurrency.Checked = blnChecked
      chkPacking.Checked = blnChecked
      chkPaymentTerms.Checked = blnChecked
      chkPort.Checked = blnChecked
      chkProduct.Checked = blnChecked
      chkProductGroup.Checked = blnChecked
      chkProductGroupPacking.Checked = blnChecked
      chkProductGroupUOM.Checked = blnChecked
      chkTradeOffice.Checked = blnChecked
      chkUOM.Checked = blnChecked
      chkVessel.Checked = blnChecked
      chkWeightQuality.Checked = blnChecked
    End If
  End Sub

  Private Sub SetMaintenanceFormAccessMode(ByVal blnChecked As Boolean)
    Dim chkContractEnquiry As CheckBox = CType(frmUserGroup.FindControl("chkContractEnquiry"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUserGroup.FindControl("chkContract"), CheckBox)

    chkContractEnquiry.Enabled = blnChecked
    chkContract.Enabled = blnChecked

    If blnChecked = False Then
      chkContractEnquiry.Checked = blnChecked
      chkContract.Checked = blnChecked
    End If
  End Sub

  Private Sub SetToolsFormAccessMode(ByVal blnChecked As Boolean)
    Dim chkBLUpdating As CheckBox = CType(frmUserGroup.FindControl("chkBLUpdating"), CheckBox)
    Dim chkConfirmSCPC As CheckBox = CType(frmUserGroup.FindControl("chkConfirmSCPC"), CheckBox)
    Dim chkExportFPS As CheckBox = CType(frmUserGroup.FindControl("chkExportFPS"), CheckBox)
    Dim chkGenerateDraftContract As CheckBox = CType(frmUserGroup.FindControl("chkGenerateDraftContract"), CheckBox)
    Dim chkCreateUpdateContract As CheckBox = CType(frmUserGroup.FindControl("chkCreateUpdateContract"), CheckBox)
    Dim chkCopyContract As CheckBox = CType(frmUserGroup.FindControl("chkCopyContract"), CheckBox)

    chkBLUpdating.Enabled = blnChecked
    chkConfirmSCPC.Enabled = Not chkCreateUpdateContract.Checked And Not chkGenerateDraftContract.Checked And Not chkCopyContract.Checked And blnChecked
    chkExportFPS.Enabled = blnChecked

    If blnChecked = False Then
      chkBLUpdating.Checked = blnChecked
      chkConfirmSCPC.Checked = Not chkCreateUpdateContract.Checked And Not chkGenerateDraftContract.Checked And Not chkCopyContract.Checked And blnChecked
      chkExportFPS.Checked = blnChecked
    End If
  End Sub

  Private Sub SetReportFormAccessMode(ByVal blnChecked As Boolean)
    Dim chkContractReport As CheckBox = CType(frmUserGroup.FindControl("chkContractReport"), CheckBox)
    Dim chkContractListing As CheckBox = CType(frmUserGroup.FindControl("chkContractListing"), CheckBox)

    chkContractReport.Enabled = blnChecked
    chkContractListing.Enabled = blnChecked

    If blnChecked = False Then
      chkContractReport.Checked = blnChecked
      chkContractListing.Checked = blnChecked
    End If
  End Sub

  Private Sub SetSetupFormAccessMode(ByVal blnChecked As Boolean)
    Dim chkDefaultValueSetup As CheckBox = CType(frmUserGroup.FindControl("chkDefaultValueSetup"), CheckBox)
    Dim chkUserSetup As CheckBox = CType(frmUserGroup.FindControl("chkUserSetup"), CheckBox)
    Dim chkUserGroupAccessRights As CheckBox = CType(frmUserGroup.FindControl("chkUserGroupAccessRights"), CheckBox)
    Dim chkResetUserPassword As CheckBox = CType(frmUserGroup.FindControl("chkResetUserPassword"), CheckBox)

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

  Private Sub SetToggleCreateConfirmContract(ByVal chkCheckbox As CheckBox, ByVal blnEnabled As Boolean)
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
      chkContractEnquiry_CheckedChanged(Me, Nothing)
      chkContract_CheckedChanged(Me, Nothing)
      chkCreateUpdateContract_CheckedChanged(Me, Nothing)
      chkCopyContract_CheckedChanged(Me, Nothing)
      chkGenerateDraftContract_CheckedChanged(Me, Nothing)
      chkConfirmSCPC_CheckedChanged(Me, Nothing)
      chkUserSetup_CheckedChanged(Me, Nothing)

    End If
  End Sub

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ACUG002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ACUG003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserButton()

    Dim btnLockModeUser As Button = CType(frmUserGroup.FindControl("btnLockModeUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUG007", True)) Then
      btnLockModeUser.Enabled = False
      btnLockModeUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    Dim btnSaveUser As Button = CType(frmUserGroup.FindControl("btnSaveUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUG005", True)) Then
      btnSaveUser.Enabled = False
      btnSaveUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewUser As Button = CType(frmUserGroup.FindControl("btnSaveNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUG004", True)) Or (UserManager.GetIsRestrictedAccess("ACUG005", True)) Then
      btnSaveNewUser.Enabled = False
      btnSaveNewUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserButton()

    'Dim btnDeleteUser As Button = CType(frmUserGroup.FindControl("btnDeleteUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("ACUG006", True)) Then
    '  btnDeleteUser.Enabled = False
    '  btnDeleteUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserButton()

    Dim btnAddNewUser As Button = CType(frmUserGroup.FindControl("btnAddNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("ACUG004", True)) Then
      btnAddNewUser.Enabled = False
      btnAddNewUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserButton()

    'Dim btnAuditUser As Button = CType(frmUserGroup.FindControl("btnAuditUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("ACUG008", True)) Then
    '  btnAuditUser.Enabled = False
    '  btnAuditUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintUserButton()

    'Dim btnPrintUser As Button = CType(frmUserGroup.FindControl("btnPrintUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("ACUG009", True)) Then
    '  btnPrintUser.Enabled = False
    '  btnPrintUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

#End Region

End Class
