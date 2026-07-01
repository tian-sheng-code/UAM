Imports System.IO
Imports System.Collections.Generic
Imports System.Linq

Partial Class Standard3UserEntry

  Inherits BasePage

#Region "Page Standard"
  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------
    'Session("gSessionLogin") = UserManager.ValidateUserLogin("ADMIN", "123456", Nothing)
    'Session("gSessionLogin").Login = "Y"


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
            Response.Write(ex.Message)
            Response.Write(ex.StackTrace)
            'GeneralManager.RedirectToErrorPage()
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
          If pnlApproval IsNot Nothing Then pnlApproval.Visible = True
          If pnlRequestID IsNot Nothing Then pnlRequestID.Visible = True
          SetHiddenButton(True)
        Else
          If pnlApproval IsNot Nothing Then pnlApproval.Visible = False
          If pnlRequestID IsNot Nothing Then pnlRequestID.Visible = False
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
          lstCopyUser.DataBind()
        End If
        Standard3LockingManager.SetEnableDisableMenu(Me.Master, False)
      End If
      If (frmUser.DefaultMode = FormViewMode.Edit) And (frmUser.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If

    End If
    ShowHideAdditionalColumn()
  End Sub

  Private Sub SetHandler()
    If (frmUser.CurrentMode = FormViewMode.Edit) Then
      Dim popShowSessionExpirationPopup As ShowPopup = CType(frmUser.FindControl("popShowSessionExpirationPopup"), ShowPopup)
      Dim popShowSessionExtensionPopup As ShowPopup = CType(frmUser.FindControl("popShowSessionExtensionPopup"), ShowPopup)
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
      Dim lblUserID As Label = CType(frmUser.FindControl("lblUserID"), Label)
      Dim lblUserName As Label = CType(frmUser.FindControl("lblUserName"), Label)
      Dim lblEmail As Label = CType(frmUser.FindControl("lblEmail"), Label)
      Dim lblEmailAuthentication As Label = CType(frmUser.FindControl("lblEmailAuthentication"), Label)
      Dim lblEmployeeID As Label = CType(frmUser.FindControl("lblEmployeeID"), Label)
      Dim lblStatus As Label = CType(frmUser.FindControl("lblStatus"), Label)
      Dim lblActiveFrom As Label = CType(frmUser.FindControl("lblActiveFrom"), Label)
      Dim lblActiveUntil As Label = CType(frmUser.FindControl("lblActiveUntil"), Label)
      Dim lblPhoneNo As Label = CType(frmUser.FindControl("lblPhoneNo"), Label)
      Dim lblMobileNo As Label = CType(frmUser.FindControl("lblMobileNo"), Label)
      Dim lblJobTitle As Label = CType(frmUser.FindControl("lblJobTitle"), Label)
      Dim lblLanguage As Label = CType(frmUser.FindControl("lblLanguage"), Label)
      Dim lblUserGroup As Label = CType(frmUser.FindControl("trUserGroup").FindControl("lblUserGroup"), Label)
      Dim lblSameAccess As Label = CType(frmUser.FindControl("lblSameAccess"), Label)
      Dim lblEffectiveDate As Label = CType(frmUser.FindControl("lblEffectiveDate"), Label)
      Dim lblRemarks As Label = CType(frmUser.FindControl("lblRemarks"), Label)

      Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
      Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
      Dim btnCloseUser As Button = CType(frmUser.FindControl("btnCloseUser"), Button)
      Dim btnHelp As Button = CType(frmUser.FindControl("btnHelp"), Button)

      Dim rfvUserName As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserName"), RequiredFieldValidator)
      Dim rfvUserType As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserType"), RequiredFieldValidator)
      Dim rfvEmail As RequiredFieldValidator = CType(frmUser.FindControl("rfvEmail"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
      Dim revEmailAuthentication As RegularExpressionValidator = CType(frmUser.FindControl("revEmailAuthentication"), RegularExpressionValidator)
      Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)
      Dim cvActiveFrom As CustomValidator = CType(frmUser.FindControl("cvActiveFrom"), CustomValidator)
      Dim cvActiveUntil As CustomValidator = CType(frmUser.FindControl("cvActiveUntil"), CustomValidator)


            '--- Set Language
            Dim lblPageTitle As Label = CType(frmUser.FindControl("lblPageTitle"), Label)
      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = objSystemAccess.System_Description
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry

      If btnSaveUser IsNot Nothing Then btnSaveUser.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled';" + ClientScript.GetPostBackEventReference(btnSaveUser, Nothing) + ";")

      lblUserID.Text = Resources.Standard3Caption.UserID
      lblUserName.Text = Resources.Standard3Caption.UserName
      lblEmail.Text = Resources.Standard3Caption.Email
      lblEmailAuthentication.Text = Resources.Standard3Caption.EmailAuthentication
      lblEmployeeID.Text = Resources.Standard3Caption.EmployeeID
      lblPhoneNo.Text = Resources.Standard3Caption.PhoneNo
      lblMobileNo.Text = Resources.Standard3Caption.MobileNo
      lblStatus.Text = Resources.Caption.Status
      lblJobTitle.Text = Resources.Standard3Caption.JobTitle
      lblLanguage.Text = Resources.Standard3Caption.Language
      lblUserGroup.Text = Resources.Standard3Caption.UserGroup
      lblActiveFrom.Text = Resources.Standard3Caption.ActiveFrom
      lblActiveUntil.Text = Resources.Standard3Caption.ActiveUntil
      If lblEffectiveDate IsNot Nothing Then lblEffectiveDate.Text = Resources.Caption.RequestEffectiveDate
      If lblRemarks IsNot Nothing Then lblRemarks.Text = Resources.Caption.ReasonForSystemAccessRequest

      'lblSameAccess.Text = Resources.Standard3Caption.SameAccess
      btnSaveUser.Text = Resources.Caption.ButtonSaveAsDraft
      btnCloseUser.Text = Resources.Caption.ButtonClose
      btnSubmit.Text = Resources.Caption.ButtonSubmit
      btnHelp.Text = Resources.Caption.ButtonHelp

      If btnSubmit IsNot Nothing Then btnSubmit.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled';" + ClientScript.GetPostBackEventReference(btnSubmit, Nothing) + ";")

      rfvUserName.ErrorMessage = Resources.Standard3Message.UserNameRequired
      rfvEmail.ErrorMessage = Resources.Standard3Message.EmailRequired
      revEmail.ErrorMessage = Resources.Standard3Message.InvalidEmail
      revEmailAuthentication.ErrorMessage = Resources.Standard3Message.InvalidEmail
      revRemarks.ErrorMessage = Resources.Message.InvalidRemarks
      cvActiveFrom.ErrorMessage = Resources.Standard3Message.InvalidActiveFrom
      cvActiveUntil.ErrorMessage = Resources.Standard3Message.InvalidActiveUntil

      If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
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
          btnDeleteUser.CausesValidation = False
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

        '--- Control Declarations
        Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
        Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
        Dim lblAuto As Label = CType(frmUser.FindControl("lblAuto"), Label)

        '--- Set Language
        rfvUserID.ErrorMessage = Resources.Standard3Message.UserIDRequired
        revUserID.ErrorMessage = Resources.Standard3Message.InvalidUserID
        lblAuto.Text = Resources.Caption.AutoNum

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
    Dim lstUserGroup As New List(Of Standard3.UserGroup)
    Dim lstUserAssetGroup As New List(Of Standard3.UserAssetGroup)
    Dim lstUserCompGroup As New List(Of Standard3.UserCompGroup)
    Dim lstUserItemGroup As New List(Of Standard3.UserItemGroup)
    Dim lstUserAssetCategory As New List(Of Standard3.UserAssetCategory)
    Dim lstUserLocation As New List(Of Standard3.UserLocation)
    Dim lstUserCompany As New List(Of Standard3.UserCompany)
    Dim objMessage As MessageObject = New MessageObject
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim cexActiveFrom As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveFrom"), AjaxControlToolkit.CalendarExtender)
    Dim cexActiveUntil As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveUntil"), AjaxControlToolkit.CalendarExtender)
    Dim cexEffectiveDate As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexEffectiveDate"), AjaxControlToolkit.CalendarExtender)
    cexEffectiveDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexActiveFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexActiveUntil.Format = GeneralManager.GetDateTimeEntryFormatConfig

    If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim objUser As Standard3 = CType(frmUser.DataItem(), Standard3)

      lstUserGroup = objUser.UserGroupList
      lstUserAssetGroup = objUser.UserAssetGroupList
      lstUserCompGroup = objUser.UserCompGroupList
      lstUserItemGroup = objUser.UserItemGroupList
      lstUserAssetCategory = objUser.UserAssetCategoryList
      lstUserLocation = objUser.UserLocationList
      lstUserCompany = objUser.UserCompanyList

      ddlItemGroupAll_SelectedIndexChanged()
      hdnddlAssetCategoryAll_OnValueChanged(Me, Nothing)
      ddlAssetCategoryAll_SelectedIndexChanged()
      hdnddlLocationAll_OnValueChanged(Me, Nothing)
            ddlLocationAll_SelectedIndexChanged()
            ddlReportingTo_SelectedIndexChanged(objUser.Dept_Approver_Emp_ID)

            Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)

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

      lstUserGroup = New List(Of Standard3.UserGroup)()

      lstUserAssetGroup = New List(Of Standard3.UserAssetGroup)()

      lstUserCompGroup = New List(Of Standard3.UserCompGroup)()

      lstUserItemGroup = New List(Of Standard3.UserItemGroup)()

      lstUserAssetCategory = New List(Of Standard3.UserAssetCategory)()

      lstUserLocation = Standard3Manager.GetLocations(Request.QueryString("t"), "", "1", objMessage, "") 'New List(Of Standard3.UserLocation)()

      lstUserCompany = New List(Of Standard3.UserCompany)()

      '--- Control Declarations
      Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
      Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
      Dim revEmailAuthentication As RegularExpressionValidator = CType(frmUser.FindControl("revEmailAuthentication"), RegularExpressionValidator)
      Dim lblAuto As Label = CType(frmUser.FindControl("lblAuto"), Label)
      Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
      Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
      Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
      Dim revEmployeeID As RegularExpressionValidator = CType(frmUser.FindControl("revEmployeeID"), RegularExpressionValidator)
      Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)
      Dim txtOrgStructDept As HiddenField = CType(frmUser.FindControl("txtOrgStructDept"), HiddenField)
            Dim txtReportingTo As HiddenField = CType(frmUser.FindControl("txtReportingTo"), HiddenField)
            Dim lstReportingTo As DropDownList = CType(frmUser.FindControl("lstReportingTo"), DropDownList)
            Dim ddlItemGroupAll As DropDownList = CType(frmUser.FindControl("ddlItemGroupAll"), DropDownList)


            '--- Set expression
            revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
      revEmailAuthentication.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
      revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

      'If (GeneralManager.GetIsAutoNumberUserHeadConfig) Then
      '  txtUserID.CssClass = "cssTextBoxReadOnly"
      '  txtUserID.ReadOnly = True
      '  rfvUserID.Enabled = False
      '  lblAuto.Visible = True
      'End If

      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
      txtCompanyCode.Value = Standard3Manager.GetCurrentCompanyCode(Request.QueryString("t"), objMessage)
      If Not Page.IsPostBack Then

        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim hdnddlStatus As HiddenField = CType(frmUser.FindControl("hdnddlStatus"), HiddenField)
        lstStatusCode.Items.Add(New ListItem(Resources.Caption.Active, True))
        lstStatusCode.Items.Add(New ListItem(Resources.Caption.Inactive, False))
        Call GeneralManager.AddBlankDropDownAll(lstStatusCode, "")
        lstStatusCode.SelectedValue = GeneralManager.GetTrueBoolean
        hdnddlStatus.Value = GeneralManager.GetTrueBoolean
        gppUser.TargetControlID = txtSelectedUserID.ClientID
      End If
      'Dim lblPageTitle As Label = CType(frmUser.FindControl("lblPageTitle"), Label)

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

                    txtReportingTo.Value = objEmployee.ReportingTo_ID
                    lstReportingTo.SelectedValue = objEmployee.ReportingTo_ID
                    gppUser.SelectedCode = objEmployee.Employee_ID
                    gppUser.SelectedDescription = objEmployee.Employee_Name

                    ddlItemGroupAll.SelectedValue = "Y"
                    ddlItemGroupAll_SelectedIndexChanged()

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
      Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
      Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
      Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
      txtLoginUserID.ReadOnly = True
      txtLoginUserID.CssClass = "cssTextBoxReadOnly"
      txtUserName.ReadOnly = True
      txtUserName.CssClass = "cssTextBoxReadOnly"
      txtEmail.ReadOnly = True
      txtEmail.CssClass = "cssTextBoxReadOnly"
    End If

    If Not Page.IsPostBack Then

    End If

    SaveInitialData()

    'lstUserGroup.Add(New Standard3.UserGroup) 'insert empty row
    ViewState("UserGroupDetail") = lstUserGroup
    lstUserAssetGroup.Add(New Standard3.UserAssetGroup) 'insert empty row
    ViewState("UserAssetGroupDetail") = lstUserAssetGroup
    lstUserCompGroup.Add(New Standard3.UserCompGroup) 'insert empty row
    ViewState("UserCompGroupDetail") = lstUserCompGroup
    lstUserItemGroup.Add(New Standard3.UserItemGroup) 'insert empty row
    ViewState("UserItemGroupDetail") = lstUserItemGroup
    lstUserAssetCategory.Add(New Standard3.UserAssetCategory) 'insert empty row
    ViewState("UserAssetCategoryDetail") = lstUserAssetCategory
    'lstUserLocation.Add(New Standard3.UserLocation) 'insert empty row
    ViewState("UserLocationDetail") = lstUserLocation
    lstUserCompany.Add(New Standard3.UserCompany) 'insert empty row
    ViewState("UserCompanyDetail") = lstUserCompany
    InitTree()
    ShowHideAdditionalColumn()
    Call RefreshDetail()
    Call RefreshDetailAssetGroup()
    Call RefreshDetailCompGroup()
    Call RefreshDetailItemGroup()
    Call RefreshDetailAssetCategory()
        Call RefreshDetailCompany()
        Call gvwUserGroupSelected_Bind()
        Call gvwUserGroup_Bind()
    End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmUser_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUser.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim ddlLanguage As DropDownList = CType(frmUser.FindControl("ddlLanguage"), DropDownList)
    Dim hdnddlStatus As HiddenField = CType(frmUser.FindControl("hdnddlStatus"), HiddenField)
    Dim trUserCompGroup As HtmlControl = CType(frmUser.FindControl("trUserCompGroup"), HtmlControl)
    Dim trUserAssetGroup As HtmlControl = CType(frmUser.FindControl("trUserAssetGroup"), HtmlControl)
    Dim trUserItemGroupAll As HtmlControl = CType(frmUser.FindControl("trUserItemGroupAll"), HtmlControl)
    Dim trUserItemGroup As HtmlControl = CType(frmUser.FindControl("trUserItemGroup"), HtmlControl)
    Dim trUserAssetCategoryAll As HtmlControl = CType(frmUser.FindControl("trUserAssetCategoryAll"), HtmlControl)
    Dim trUserAssetCategory As HtmlControl = CType(frmUser.FindControl("trUserAssetCategory"), HtmlControl)
    Dim trUserLocationAll As HtmlControl = CType(frmUser.FindControl("trUserLocationAll"), HtmlControl)
    Dim trUserLocation As HtmlControl = CType(frmUser.FindControl("trUserLocation"), HtmlControl)
    Dim trUserCompanyAll As HtmlControl = CType(frmUser.FindControl("trUserCompanyAll"), HtmlControl)
    Dim trUserCompany As HtmlControl = CType(frmUser.FindControl("trUserCompany"), HtmlControl)
    Dim objMessage As MessageObject = New MessageObject()

    If GetUserGroups().Count() < 1 Then
      ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.UserGroupRequired, "Please select User Group information"), "W")
      e.Cancel = True
    End If

    If trUserAssetGroup.Visible = True Then
      If GetUserAssetGroups().Count() < 1 Then
        ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetGroupRequired, "Please select User Asset Group information"), "W")
        e.Cancel = True
      End If
    End If

    If trUserCompGroup.Visible = True Then
      If GetUserCompGroups().Count() < 1 Then
        ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompGroupRequired, "Please select User Company Group information"), "W")
        e.Cancel = True
      End If
    End If

    If trUserItemGroupAll.Visible = True Then
      Dim ddlItemGroupAll As DropDownList = CType(frmUser.FindControl("ddlItemGroupAll"), DropDownList)
      If ddlItemGroupAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserItemGroups().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.ItemGroupRequired, "Please select User Company Group information"), "W")
          Exit Sub
        End If
      End If
    Else
      If trUserItemGroup.Visible = True Then
        If GetUserItemGroups().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.ItemGroupRequired, "Please select User Company Group information"), "W")
          Exit Sub
        End If
      End If
    End If



    If trUserAssetCategoryAll.Visible = True Then
      Dim ddlAssetCategoryAll As DropDownList = CType(frmUser.FindControl("ddlAssetCategoryAll"), DropDownList)
      If ddlAssetCategoryAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserAssetCategories().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetCategoryRequired, "Please select User Asset Category information"), "W")
          Exit Sub
        End If
      End If
    Else
      If trUserAssetCategory.Visible = True Then
        If GetUserAssetCategories().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetCategoryRequired, "Please select User Asset Category information"), "W")
          Exit Sub
        End If
      End If
    End If


    If trUserLocationAll.Visible = True Then
      Dim ddlLocationAll As DropDownList = CType(frmUser.FindControl("ddlLocationAll"), DropDownList)
      If ddlLocationAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserLocations().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.LocationRequired, "Please select User Location information"), "W")
          Exit Sub
        End If
      End If
    Else
      If trUserLocation.Visible = True Then
        If GetUserLocations().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.LocationRequired, "Please select User Location information"), "W")
          Exit Sub
        End If
      End If
    End If

    If trUserCompanyAll.Visible = True Then
      Dim ddlCompanyAll As DropDownList = CType(frmUser.FindControl("ddlCompanyAll"), DropDownList)
      If ddlCompanyAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserCompanies().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompanyRequired, "Please select User Company information"), "W")
          Exit Sub
        End If
      End If
    Else
      If trUserCompany.Visible = True Then
        If GetUserCompanies().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompanyRequired, "Please select User Company information"), "W")
          Exit Sub
        End If
      End If
    End If


    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = Standard3DB.GetCurrentCompanyCode(Request.QueryString("t"), objMessage) 'GeneralManager.GetCurrentCompanyCode
    e.Values("Status") = lstStatusCode.SelectedValue
    e.Values("Is_Active") = CBool(hdnddlStatus.Value)
    e.Values("System_Code") = Request.QueryString("t")
    'If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
    e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
    'Else
    'e.Values("Source_Table_Type") = ""
    'End If

    If trUserItemGroupAll.Visible = True Then
      Dim ddlItemGroupAll As DropDownList = CType(frmUser.FindControl("ddlItemGroupAll"), DropDownList)
      e.Values("Is_All_Groups") = ddlItemGroupAll.SelectedValue

    End If
    If trUserAssetCategoryAll.Visible = True Then
      Dim ddlAssetCategoryAll As DropDownList = CType(frmUser.FindControl("ddlAssetCategoryAll"), DropDownList)
      e.Values("Is_All_AssetCategories") = ddlAssetCategoryAll.SelectedValue

    End If
    If trUserLocationAll.Visible = True Then
      Dim ddlLocationAll As DropDownList = CType(frmUser.FindControl("ddlLocationAll"), DropDownList)
      e.Values("Is_All_Locations") = ddlLocationAll.SelectedValue

    End If

    e.Values("Culture_Code") = ddlLanguage.SelectedValue
    e.Values("UserGroupList") = GetUserGroups()
    e.Values("UserAssetGroupList") = GetUserAssetGroups()
    e.Values("UserCompGroupList") = GetUserCompGroups()
    e.Values("UserItemGroupList") = GetUserItemGroups()
    e.Values("UserAssetCategoryList") = GetUserAssetCategories()
    e.Values("UserLocationList") = GetUserLocations()
    e.Values("UserCompanyList") = GetUserCompanies()

    Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)

    If lstCopyUser.SelectedValue <> "" Then
      Dim objCopyUser As Standard3 = Standard3Manager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
      e.Values("UserGroupList") = objCopyUser.UserGroupList
      e.Values("UserAssetGroupList") = objCopyUser.UserAssetGroupList
      e.Values("UserCompGroupList") = objCopyUser.UserCompGroupList
      e.Values("UserItemGroupList") = objCopyUser.UserItemGroupList
      e.Values("UserAssetCategoryList") = objCopyUser.UserAssetCategoryList
      e.Values("UserLocationList") = objCopyUser.UserLocationList
      e.Values("UserCompanyList") = objCopyUser.UserCompanyList
    End If
  End Sub

  Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUser.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim ddlLanguage As DropDownList = CType(frmUser.FindControl("ddlLanguage"), DropDownList)
    Dim hdnddlStatus As HiddenField = CType(frmUser.FindControl("hdnddlStatus"), HiddenField)
    Dim trUserCompGroup As HtmlControl = CType(frmUser.FindControl("trUserCompGroup"), HtmlControl)
    Dim trUserAssetGroup As HtmlControl = CType(frmUser.FindControl("trUserAssetGroup"), HtmlControl)
    Dim trUserItemGroupAll As HtmlControl = CType(frmUser.FindControl("trUserItemGroupAll"), HtmlControl)
    Dim trUserItemGroup As HtmlControl = CType(frmUser.FindControl("trUserItemGroup"), HtmlControl)
    Dim trUserAssetCategoryAll As HtmlControl = CType(frmUser.FindControl("trUserAssetCategoryAll"), HtmlControl)
    Dim trUserAssetCategory As HtmlControl = CType(frmUser.FindControl("trUserAssetCategory"), HtmlControl)
    Dim trUserLocationAll As HtmlControl = CType(frmUser.FindControl("trUserLocationAll"), HtmlControl)
    Dim trUserLocation As HtmlControl = CType(frmUser.FindControl("trUserLocation"), HtmlControl)
    Dim trUserCompanyAll As HtmlControl = CType(frmUser.FindControl("trUserCompanyAll"), HtmlControl)
    Dim trUserCompany As HtmlControl = CType(frmUser.FindControl("trUserCompany"), HtmlControl)

    txtSaveNew.Value = e.CommandArgument



    If GetUserGroups().Count() < 1 Then
      ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.UserGroupRequired, "Please select User Group information"), "W")
      e.Cancel = True
    End If

    If trUserAssetGroup.Visible = True Then
      If GetUserAssetGroups().Count() < 1 Then
        ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetGroupRequired, "Please select User Asset Group information"), "W")
        e.Cancel = True
      End If
    End If

    If trUserCompGroup.Visible = True Then
      If GetUserCompGroups().Count() < 1 Then
        ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompGroupRequired, "Please select User Company Group information"), "W")
        e.Cancel = True
      End If
    End If

    If trUserItemGroupAll.Visible = True Then
      Dim ddlItemGroupAll As DropDownList = CType(frmUser.FindControl("ddlItemGroupAll"), DropDownList)
      If ddlItemGroupAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserItemGroups().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.ItemGroupRequired, "Please select User Company Group information"), "W")
          Exit Sub
        End If
      End If
    Else
      If trUserItemGroup.Visible = True Then
        If GetUserItemGroups().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.ItemGroupRequired, "Please select User Company Group information"), "W")
          Exit Sub
        End If
      End If
    End If

    If trUserAssetCategoryAll.Visible = True Then
      Dim ddlAssetCategoryAll As DropDownList = CType(frmUser.FindControl("ddlAssetCategoryAll"), DropDownList)
      If ddlAssetCategoryAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserAssetCategories().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetCategoryRequired, "Please select User Asset Category information"), "W")
          e.Cancel = True
        End If
      End If
    Else
      If trUserAssetCategory.Visible = True Then
        If GetUserAssetCategories().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetCategoryRequired, "Please select User Asset Category information"), "W")
          e.Cancel = True
        End If
      End If
    End If

    If trUserLocationAll.Visible = True Then
      Dim ddlLocationAll As DropDownList = CType(frmUser.FindControl("ddlLocationAll"), DropDownList)
      If ddlLocationAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserLocations().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.LocationRequired, "Please select User Location information"), "W")
          e.Cancel = True
        End If
      End If
    Else
      If trUserLocation.Visible = True Then
        If GetUserLocations().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.LocationRequired, "Please select User Location information"), "W")
          e.Cancel = True
        End If
      End If
    End If

    If trUserCompanyAll.Visible = True Then
      Dim ddlCompanyAll As DropDownList = CType(frmUser.FindControl("ddlCompanyAll"), DropDownList)
      If ddlCompanyAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserCompanies().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompanyRequired, "Please select User Company information"), "W")
          e.Cancel = True
        End If
      End If
    Else
      If trUserCompany.Visible = True Then
        If GetUserCompanies().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompanyRequired, "Please select User Company information"), "W")
          e.Cancel = True
        End If
      End If
    End If

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Status") = lstStatusCode.SelectedValue
    e.NewValues("Is_Active") = CBool(hdnddlStatus.Value)

    e.NewValues("System_Code") = Request.QueryString("t")
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.NewValues("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.NewValues("Source_Table_Type") = ""
    End If

    If trUserItemGroupAll.Visible = True Then
      Dim ddlItemGroupAll As DropDownList = CType(frmUser.FindControl("ddlItemGroupAll"), DropDownList)
      e.NewValues("Is_All_Groups") = ddlItemGroupAll.SelectedValue

    End If

    If trUserAssetCategoryAll.Visible = True Then
      Dim ddlAssetCategoryAll As DropDownList = CType(frmUser.FindControl("ddlAssetCategoryAll"), DropDownList)
      e.NewValues("Is_All_AssetCategories") = ddlAssetCategoryAll.SelectedValue

    End If

    If trUserLocationAll.Visible = True Then
      Dim ddlLocationAll As DropDownList = CType(frmUser.FindControl("ddlLocationAll"), DropDownList)
      e.NewValues("Is_All_Locations") = ddlLocationAll.SelectedValue

    End If

    If trUserCompanyAll.Visible = True Then
      Dim ddlCompanyAll As DropDownList = CType(frmUser.FindControl("ddlCompanyAll"), DropDownList)
      e.NewValues("Is_All_Companies") = ddlCompanyAll.SelectedValue

    End If

    e.NewValues("Culture_Code") = ddlLanguage.SelectedValue
    e.NewValues("UserGroupList") = GetUserGroups()
    e.NewValues("UserAssetGroupList") = GetUserAssetGroups()
    e.NewValues("UserCompGroupList") = GetUserCompGroups()
    e.NewValues("UserItemGroupList") = GetUserItemGroups()
    e.NewValues("UserAssetCategoryList") = GetUserAssetCategories()
    e.NewValues("UserLocationList") = GetUserLocations()
    e.NewValues("UserCompanyList") = GetUserCompanies()
  End Sub

  Protected Sub frmUser_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmUser.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim txtSectionID As HiddenField = CType(frmUser.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("System_Code") = Request.QueryString("t")
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("User_ID") = txtUserID.Value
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
      Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
      Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
      Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
      Dim dteEffective As Date = Date.Now
      Dim objMessage As MessageObject = Nothing
      Dim strTransType As String = String.Empty
      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If

      txtUserID.Value = CType(e.ReturnValue, MessageObject).ReturnKey

      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUser_Click()
      Else
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
        If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
          'ApprovalManager.TransferEffectiveUser(True, objMessage)
          ApprovalManager.TransferStandard3Users(objSystemAccess, "", objMessage)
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
      Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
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
          ApprovalManager.TransferStandard3Users(objSystemAccess, "", objMessage)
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
    Response.Redirect("Standard3UserEntry.aspx?t=" & Request.QueryString("t"))
  End Sub

  Protected Sub btnLockModeUser_Click()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)

    If (btnLockModeUser.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()

      frmUser.DataBind()
      'Call CheckRestriction_EditMode_AddNewUserButton()
      'Call CheckRestriction_EditMode_AuditUserButton()
      'Call CheckRestriction_EditMode_PrintUserButton()
      ''ctrUserGroupBrowse.Lock_Mode = False
      ''ctrUserSectionOwnerBrowse.Lock_Mode = False
      'Dim pnlApproval As Panel = CType(frmUser.FindControl("pnlApproval"), Panel)
      'Dim pnlRequestID As Panel = CType(frmUser.FindControl("pnlRequestID"), Panel)
      'If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      '  pnlApproval.Visible = True
      '  pnlRequestID.Visible = True
      '  SetHiddenButton(True)
      'Else
      '  pnlApproval.Visible = False
      '  pnlRequestID.Visible = False
      '  SetHiddenButton(False)
      'End If



    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveUserButton()
      Call CheckRestriction_EditMode_SaveNewUserButton()
      Call CheckRestriction_EditMode_DeleteUserButton()
      'ctrUserGroupBrowse.Lock_Mode = True
      'ctrUserSectionOwnerBrowse.Lock_Mode = True
    End If

  End Sub

  Protected Sub btnAuditUser_Click()

    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)

    Response.Redirect("StandardUserAudit.aspx?id=" & txtUserID.Value & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnCopyProfile_Click()

    'Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    'Response.Redirect("StandardUserCopyProfile.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnReactivateUser_Click()

    Dim objMessage As MessageObject = Nothing
    Dim objUser As Standard3 = New Standard3()
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    objUser = Standard3Manager.GetUser(Request.QueryString("t"), "", txtUserID.Value, objMessage)

    objUser.System_Code = Request.QueryString("t")
    objUser.User_ID = txtUserID.Value
    objUser.Status = GeneralManager.GetStatusActive
    objUser.Is_Active = GeneralManager.GetTrueBoolean
    objUser.Company_Code = Standard3Manager.GetCurrentCompanyCode(Request.QueryString("t"), objMessage)
    If txtEffectiveDate.Text <> "" Then
      objUser.Effective_Date = txtEffectiveDate.Text
      objUser.Effective_Time = txtEffectiveTime.Text
    Else
      objUser.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objUser.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objUser.LastUpdated_By = GeneralManager.GetCurrentUserID
    'objUser.Action = "UPDATE"
    objUser.Action = GeneralManager.GetRequestReactivate
    objUser.Request_Remarks = txtRemarks.Text
    'objMessage = Standard3UserManager.UpdateUserStatus(objUser)
    objMessage = Standard3Manager.InsertUpdateUser(objUser)

    If (objMessage.MsgCode = "") Then '--- Check For Error    
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      Dim strTransType As String = String.Empty
      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If
      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferStandard3Users(objSystemAccess, "", objMessage)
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
    Dim objUser As Standard3 = New Standard3()
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim ddlLanguage As DropDownList = CType(frmUser.FindControl("ddlLanguage"), DropDownList)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    If Request.QueryString("sourceTable") <> GeneralManager.GetTemporaryTable Then
      Dim objUserTemp As Standard3 = New Standard3()
      objUserTemp = Standard3Manager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Value, objMessage)
      If Not objUserTemp Is Nothing Then
        If objUserTemp.User_ID <> "" Then
          ShowPopupMessage(Resources.Message.DuplicationRecordTemp, "W")
          Exit Sub
        End If
      End If
    End If
    objUser.System_Code = Request.QueryString("t")
    objUser.User_ID = txtUserID.Value
    objUser.User_Login_ID = txtLoginUserID.Text
    objUser.User_Name = txtUserName.Text
    objUser.Email = txtEmail.Text
    objUser.Email_Authentication = txtEmailAuthentication.Text
    objUser.Employee_ID = txtEmployeeID.Text
    objUser.Phone_No = txtPhoneNo.Text
    objUser.Mobile_No = txtMobileNo.Text
    objUser.Job_Title = txtJobTitle.Text
    objUser.Culture_Code = ddlLanguage.SelectedValue
    objUser.Active_From = txtActiveFrom.Text
    objUser.Active_Until = txtActiveUntil.Text
    objUser.Status = GeneralManager.GetStatusInactive
    objUser.Is_Active = GeneralManager.GetFalseBoolean
    objUser.Company_Code = Standard3Manager.GetCurrentCompanyCode(Request.QueryString("t"), objMessage)
    objUser.Section_ID = Standard3Manager.GetUserObjectProperty().Section_ID
    If txtEffectiveDate.Text <> "" Then
      objUser.Effective_Date = txtEffectiveDate.Text
      objUser.Effective_Time = txtEffectiveTime.Text
    Else
      objUser.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objUser.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
    objUser.Request_Remarks = txtRemarks.Text
    objMessage = Standard3Manager.DeleteUser(objUser, False)

    If (objMessage.MsgCode = "") Then '--- Check For Error      
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferStandard3Users(objSystemAccess, "", objMessage)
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

    'Dim objMessage As MessageObject = Nothing
    'Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    'Dim strPassword As String = StandardUserManager.ResetUserPassword(Request.QueryString("t"), "", txtUserID.Text, objMessage, True)

    'If (objMessage.MsgCode <> "") Then
    '  Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    'End If

    ''--- From the first modal popup button onclick event open the second modalPopup 
    ''Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)
    ''lblUserPassword.Text = Replace(Resources.Message.UserPassword, "<Password>", strPassword)

    'Dim mpeResetDone As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("mpeResetDone"), AjaxControlToolkit.ModalPopupExtender)
    'mpeResetDone.Show()

  End Sub

  Protected Sub btnAcknowledge_Click()
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim objUser As Standard3 = New Standard3()
    objUser.System_Code = Request.QueryString("t")
    objUser.User_ID = txtUserID.Value
    objUser.User_Name = txtUserName.Text
    objUser.Email = txtEmail.Text
    objUser.Employee_ID = txtEmployeeID.Text
    objUser.Phone_No = txtPhoneNo.Text
    objUser.Active_From = txtActiveFrom.Text
    objUser.Active_Until = txtActiveUntil.Text
    objUser.Status = lstStatusCode.SelectedValue
    objUser.Is_Active = lstStatusCode.SelectedValue
    objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
    objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
    If txtEffectiveDate.Text <> "" Then
      objUser.Effective_Date = txtEffectiveDate.Text
      objUser.Effective_Time = txtEffectiveTime.Text
    Else
      objUser.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objUser.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objUser.Request_ID = txtRequestID.Text
    ' objMessage = Standard3Manager.AcknowledgeUser(objUser)

    If (objMessage.MsgCode = "") Then '--- Check For Error      
      ReloadPage(GeneralManager.GetTemporaryTable)
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    End If
  End Sub

  Protected Sub btnSubmit_Click()
    If Not IsValid() Then Exit Sub
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim ddlLanguage As DropDownList = CType(frmUser.FindControl("ddlLanguage"), DropDownList)
    Dim hdnddlStatus As HiddenField = CType(frmUser.FindControl("hdnddlStatus"), HiddenField)
        Dim lstReportingTo As DropDownList = CType(frmUser.FindControl("lstReportingTo"), DropDownList)
        Dim objUser As Standard3 = New Standard3()
    Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

    Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
    If cvEffectiveDate.IsValid = False Then
      Exit Sub
    End If

    If revRemarks.IsValid = False Then
      Exit Sub
    End If

    If GetUserGroups().Count() < 1 Then
      ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.UserGroupRequired, "Please select User Group information"), "W")
      Exit Sub
    End If
    Dim trUserCompGroup As HtmlControl = CType(frmUser.FindControl("trUserCompGroup"), HtmlControl)
    Dim trUserAssetGroup As HtmlControl = CType(frmUser.FindControl("trUserAssetGroup"), HtmlControl)

    If trUserAssetGroup.Visible = True Then
      If GetUserAssetGroups().Count() < 1 Then
        ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetGroupRequired, "Please select User Asset Group information"), "W")
        Exit Sub
      End If
    End If

    If trUserCompGroup.Visible = True Then
      If GetUserCompGroups().Count() < 1 Then
        ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompGroupRequired, "Please select User Company Group information"), "W")
        Exit Sub
      End If

    End If

    Dim trUserItemGroupAll As HtmlControl = CType(frmUser.FindControl("trUserItemGroupAll"), HtmlControl)
    Dim trUserItemGroup As HtmlControl = CType(frmUser.FindControl("trUserItemGroup"), HtmlControl)

    If trUserItemGroupAll.Visible = True Then
      Dim ddlItemGroupAll As DropDownList = CType(frmUser.FindControl("ddlItemGroupAll"), DropDownList)
      If ddlItemGroupAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserItemGroups().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.ItemGroupRequired, "Please select User Company Group information"), "W")
          Exit Sub
        End If
      End If
    Else
      If trUserItemGroup.Visible = True Then
        If GetUserItemGroups().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.ItemGroupRequired, "Please select User Company Group information"), "W")
          Exit Sub
        End If
      End If
    End If

    Dim trUserAssetCategoryAll As HtmlControl = CType(frmUser.FindControl("trUserAssetCategoryAll"), HtmlControl)
    Dim trUserAssetCategory As HtmlControl = CType(frmUser.FindControl("trUserAssetCategory"), HtmlControl)

    If trUserAssetCategoryAll.Visible = True Then
      Dim ddlAssetCategoryAll As DropDownList = CType(frmUser.FindControl("ddlAssetCategoryAll"), DropDownList)
      If ddlAssetCategoryAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserAssetCategories().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetCategoryRequired, "Please select User Asset Category information"), "W")
          Exit Sub
        End If
      End If
    Else
      If trUserAssetCategory.Visible = True Then
        If GetUserAssetCategories().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.AssetCategoryRequired, "Please select User Asset Category information"), "W")
          Exit Sub
        End If
      End If
    End If


    Dim trUserLocationAll As HtmlControl = CType(frmUser.FindControl("trUserLocationAll"), HtmlControl)
    Dim trUserLocation As HtmlControl = CType(frmUser.FindControl("trUserLocation"), HtmlControl)

    If trUserLocationAll.Visible = True Then
      Dim ddlLocationAll As DropDownList = CType(frmUser.FindControl("ddlLocationAll"), DropDownList)
      If ddlLocationAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserLocations().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.LocationRequired, "Please select User Location information"), "W")
          Exit Sub
        End If
      End If
    Else
      If trUserLocation.Visible = True Then
        If GetUserLocations().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.LocationRequired, "Please select User Location information"), "W")
          Exit Sub
        End If
      End If
    End If



    Dim trUserCompanyAll As HtmlControl = CType(frmUser.FindControl("trUserCompanyAll"), HtmlControl)
    Dim trUserCompany As HtmlControl = CType(frmUser.FindControl("trUserCompany"), HtmlControl)

    If trUserCompanyAll.Visible = True Then
      Dim ddlCompanyAll As DropDownList = CType(frmUser.FindControl("ddlCompanyAll"), DropDownList)
      If ddlCompanyAll.SelectedValue = GeneralManager.GetNoCode Then
        If GetUserCompanies().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompanyRequired, "Please select User Company information"), "W")
          Exit Sub
        End If
      End If
    Else
      If trUserCompany.Visible = True Then
        If GetUserCompanies().Count() < 1 Then
          ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard3Message.CompanyRequired, "Please select User Company information"), "W")
          Exit Sub
        End If
      End If
    End If


    If CheckDataChanged(objMessage) Then

      objUser.System_Code = Request.QueryString("t")
      objUser.User_ID = txtUserID.Value
      objUser.User_Login_ID = txtLoginUserID.Text
      objUser.User_Name = txtUserName.Text
      objUser.Email = txtEmail.Text
      objUser.Email_Authentication = txtEmailAuthentication.Text
      objUser.Employee_ID = txtEmployeeID.Text
      objUser.Phone_No = txtPhoneNo.Text
      objUser.Mobile_No = txtMobileNo.Text
      objUser.Job_Title = txtJobTitle.Text
      objUser.Culture_Code = ddlLanguage.SelectedValue
      objUser.Active_From = txtActiveFrom.Text
      objUser.Active_Until = txtActiveUntil.Text
      objUser.Status = lstStatusCode.SelectedValue
      objUser.Is_Active = hdnddlStatus.Value 'GeneralManager.GetTrueBoolean
      objUser.Company_Code = Standard3DB.GetCurrentCompanyCode(Request.QueryString("t"), objMessage) 'GeneralManager.GetCurrentCompanyCode
      objUser.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
        objUser.Source_Table_Type = Request.QueryString("sourceTable")
      Else
        objUser.Source_Table_Type = ""
      End If
      If txtEffectiveDate.Text <> "" Then
        objUser.Effective_Date = txtEffectiveDate.Text
        objUser.Effective_Time = txtEffectiveTime.Text
      Else
        objUser.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
        objUser.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
      End If
      If txtRequestID IsNot Nothing Then objUser.Request_ID = txtRequestID.Text
      objUser.Request_Remarks = txtRemarks.Text
      Dim txtRequestType As HiddenField = CType(frmUser.FindControl("txtRequestType"), HiddenField)
            If txtRequestType Is Nothing Then
                objUser.Action = "INSERT"
            Else
                If txtRequestType.Value = GeneralManager.GetRequestNew Then
                    objUser.Action = "INSERT"
                Else
                    objUser.Action = "UPDATE"
                End If
            End If

            If (String.IsNullOrEmpty(lstReportingTo.SelectedValue)) Then
                Dim objEmp As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
                objUser.Dept_Approver_Emp_ID = objEmp.ReportingTo_ID
            Else
                objUser.Dept_Approver_Emp_ID = lstReportingTo.SelectedValue
            End If


            objUser.UserGroupList = GetUserGroups()
            objUser.UserAssetGroupList = GetUserAssetGroups()
      objUser.UserCompGroupList = GetUserCompGroups()
      If trUserItemGroupAll.Visible = True Then
        Dim ddlItemGroupAll As DropDownList = CType(frmUser.FindControl("ddlItemGroupAll"), DropDownList)
        objUser.Is_All_Groups = ddlItemGroupAll.SelectedValue
      End If
      objUser.UserItemGroupList = GetUserItemGroups()
      If trUserAssetCategoryAll.Visible = True Then
        Dim ddlAssetCategoryAll As DropDownList = CType(frmUser.FindControl("ddlAssetCategoryAll"), DropDownList)
        objUser.Is_All_AssetCategories = ddlAssetCategoryAll.SelectedValue
      End If
      objUser.UserAssetCategoryList = GetUserAssetCategories()
      If trUserLocationAll.Visible = True Then
        Dim ddlLocationAll As DropDownList = CType(frmUser.FindControl("ddlLocationAll"), DropDownList)
        objUser.Is_All_Locations = ddlLocationAll.SelectedValue
      End If
      objUser.UserLocationList = GetUserLocations()
      If trUserCompanyAll.Visible = True Then
        Dim ddlCompanyAll As DropDownList = CType(frmUser.FindControl("ddlCompanyAll"), DropDownList)
        objUser.Is_All_Companies = ddlCompanyAll.SelectedValue
      End If
      objUser.UserCompanyList = GetUserCompanies()

      objMessage = Standard3Manager.SubmitUser(objUser)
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

    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim objMessage As MessageObject = New MessageObject
    Dim objPreviousRequest As SystemAccess = SystemAccessManager.GetPreviousRequest(Request.QueryString("t"), txtEmployeeID.Text, "", objMessage)
    Dim strPreviousRequestID As String = ""
    If objPreviousRequest IsNot Nothing Then strPreviousRequestID = objPreviousRequest.Request_ID
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=Standard3_APPROVALFORM" & "&t=" & Request.QueryString("t") & "&para1=" & txtUserID.Value & "&para2=" & txtRequestID.Text & "&para3=" & strPreviousRequestID & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

  Protected Sub btnAccessRights_Click()
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Response.Redirect("StandardAccessControlEntry.aspx?id=" & txtUserID.Value & "&pv1=U&t=" & Request.QueryString("t") & "&sourceTable=" & Request.QueryString("sourceTable") & strTransType)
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
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim txtDeptApproverEmpID As HiddenField = CType(frmUser.FindControl("txtDeptApproverEmpID"), HiddenField)

    Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
    Dim pnlPhoneNo As Panel = CType(frmUser.FindControl("pnlPhoneNo"), Panel)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim pnlMobileNo As Panel = CType(frmUser.FindControl("pnlMobileNo"), Panel)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim objEmployee As Employee

    Dim strUserID As String = ""
    Dim objMessage As MessageObject = New MessageObject
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
    If objSystemAccess IsNot Nothing Then
      If gppUser IsNot Nothing Then
        If gppUser.SelectedDescription <> "" Then
          Select Case objSystemAccess.UserID_Format
            Case "1"
              txtLoginUserID.Text = txtSelectedUserID.Value
            Case "2"
              If gppUser.SelectedEmail.Contains("@") Then
                strUserID = gppUser.SelectedEmail
                strUserID = strUserID.Substring(0, strUserID.IndexOf("@"))
                If strUserID.Length > 12 Then strUserID = strUserID.Substring(0, 12)
              End If
              txtLoginUserID.Text = strUserID
            Case Else
              txtLoginUserID.Text = ""
          End Select
          txtUserName.Text = gppUser.SelectedDescription
          txtEmail.Text = gppUser.SelectedEmail
          txtEmployeeID.Text = gppUser.SelectedCode
          objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
          If objEmployee IsNot Nothing Then
            txtPhoneNo.Text = objEmployee.Ext_Number
            txtDeptApproverEmpID.Value = objEmployee.ReportingTo_ID
            txtJobTitle.Text = objEmployee.Designation
            txtMobileNo.Text = objEmployee.Phone_Number
          End If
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

  Protected Sub hdnddlStatus_OnValueChanged(ByVal sender As Object, ByVal e As EventArgs)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim hdnddlStatus As HiddenField = CType(frmUser.FindControl("hdnddlStatus"), HiddenField)
    lstStatusCode.Items.Add(New ListItem(Resources.Caption.Active, True))
    lstStatusCode.Items.Add(New ListItem(Resources.Caption.Inactive, False))
    Call GeneralManager.AddBlankDropDownAll(lstStatusCode, "")
    If lstStatusCode.Items.FindByValue(hdnddlStatus.Value) IsNot Nothing Then
      lstStatusCode.SelectedValue = hdnddlStatus.Value
    End If

  End Sub

  Protected Sub hdnddlItemGroupAll_OnValueChanged(ByVal sender As Object, ByVal e As EventArgs)
    Dim ddlItemGroupAll As DropDownList = CType(frmUser.FindControl("ddlItemGroupAll"), DropDownList)
    Dim hdnddlItemGroupAll As HiddenField = CType(frmUser.FindControl("hdnddlItemGroupAll"), HiddenField)

    Call GeneralManager.AddBlankDropDownAll(ddlItemGroupAll, "")
    If ddlItemGroupAll.Items.FindByValue(hdnddlItemGroupAll.Value) IsNot Nothing Then
      ddlItemGroupAll.SelectedValue = hdnddlItemGroupAll.Value
    End If

  End Sub


  Protected Sub hdnddlAssetCategoryAll_OnValueChanged(ByVal sender As Object, ByVal e As EventArgs)
    Dim ddlAssetCategoryAll As DropDownList = CType(frmUser.FindControl("ddlAssetCategoryAll"), DropDownList)
    Dim hdnddlAssetCategoryAll As HiddenField = CType(frmUser.FindControl("hdnddlAssetCategoryAll"), HiddenField)

    Call GeneralManager.AddBlankDropDownAll(ddlAssetCategoryAll, "")
    If ddlAssetCategoryAll.Items.FindByValue(hdnddlAssetCategoryAll.Value) IsNot Nothing Then
      ddlAssetCategoryAll.SelectedValue = hdnddlAssetCategoryAll.Value
    End If

  End Sub

  Protected Sub hdnddlLocationAll_OnValueChanged(ByVal sender As Object, ByVal e As EventArgs)
    Dim ddlLocationAll As DropDownList = CType(frmUser.FindControl("ddlLocationAll"), DropDownList)
    Dim hdnddlLocationAll As HiddenField = CType(frmUser.FindControl("hdnddlLocationAll"), HiddenField)

    Call GeneralManager.AddBlankDropDownAll(ddlLocationAll, "")
    If ddlLocationAll.Items.FindByValue(hdnddlLocationAll.Value) IsNot Nothing Then
      ddlLocationAll.SelectedValue = hdnddlLocationAll.Value
    End If

  End Sub


  Protected Sub hdnddlCompanyAll_OnValueChanged(ByVal sender As Object, ByVal e As EventArgs)
    Dim ddlCompanyAll As DropDownList = CType(frmUser.FindControl("ddlCompanyAll"), DropDownList)
    Dim hdnddlCompanyAll As HiddenField = CType(frmUser.FindControl("hdnddlCompanyAll"), HiddenField)

    Call GeneralManager.AddBlankDropDownAll(ddlCompanyAll, "")
    If ddlCompanyAll.Items.FindByValue(hdnddlCompanyAll.Value) IsNot Nothing Then
      ddlCompanyAll.SelectedValue = hdnddlCompanyAll.Value
    End If

  End Sub



  Protected Sub rfvUserGroup2_ServerValidate(source As Object, args As ServerValidateEventArgs)
    Dim lst As List(Of Standard3.UserGroup) = ViewState("UserGroupDetail")
    Dim gvw As GridView = CType(frmUser.FindControl("trUserGroup").FindControl("gvwDetail"), GridView)
    Dim ddlUserGroup As DropDownList = CType(gvw.Rows(gvw.EditIndex).FindControl("ddlUserGroup"), DropDownList)
    Dim i As Integer
    For i = 0 To lst.Count - 1
      If i <> gvw.EditIndex AndAlso ddlUserGroup.SelectedValue.ToUpper() = lst(i).Code.ToUpper() Then
        args.IsValid = False
        Exit Sub
      End If
    Next

    args.IsValid = True
  End Sub


  Protected Sub rfvUserAssetGroup2_ServerValidate(source As Object, args As ServerValidateEventArgs)
    Dim lst As List(Of Standard3.UserAssetGroup) = ViewState("UserAssetGroupDetail")
    Dim gvw As GridView = CType(frmUser.FindControl("trUserAssetGroup").FindControl("gvwUserAssetGroup"), GridView)
    Dim ddlUserAssetGroup As DropDownList = CType(gvw.Rows(gvw.EditIndex).FindControl("ddlUserAssetGroup"), DropDownList)
    Dim i As Integer
    For i = 0 To lst.Count - 1
      If i <> gvw.EditIndex AndAlso ddlUserAssetGroup.SelectedValue.ToUpper() = lst(i).Code.ToUpper() Then
        args.IsValid = False
        Exit Sub
      End If
    Next

    args.IsValid = True
  End Sub


  Protected Sub rfvUserCompGroup2_ServerValidate(source As Object, args As ServerValidateEventArgs)
    Dim lst As List(Of Standard3.UserCompGroup) = ViewState("UserCompGroupDetail")
    Dim gvw As GridView = CType(frmUser.FindControl("trUserCompGroup").FindControl("gvwUserCompGroup"), GridView)
    Dim ddlUserAssetGroup As DropDownList = CType(gvw.Rows(gvw.EditIndex).FindControl("ddlUserCompGroup"), DropDownList)
    Dim i As Integer
    For i = 0 To lst.Count - 1
      If i <> gvw.EditIndex AndAlso ddlUserAssetGroup.SelectedValue.ToUpper() = lst(i).Code.ToUpper() Then
        args.IsValid = False
        Exit Sub
      End If
    Next

    args.IsValid = True
  End Sub



  Protected Sub rfvUserItemGroup2_ServerValidate(source As Object, args As ServerValidateEventArgs)
    Dim lst As List(Of Standard3.UserItemGroup) = ViewState("UserItemGroupDetail")
    Dim gvw As GridView = CType(frmUser.FindControl("trUserItemGroup").FindControl("gvwUserItemGroup"), GridView)
    Dim ddlUserItemGroup As DropDownList = CType(gvw.Rows(gvw.EditIndex).FindControl("ddlUserItemGroup"), DropDownList)
    Dim i As Integer
    For i = 0 To lst.Count - 1
      If i <> gvw.EditIndex AndAlso ddlUserItemGroup.SelectedValue.ToUpper() = lst(i).Code.ToUpper() Then
        args.IsValid = False
        Exit Sub
      End If
    Next

    args.IsValid = True
  End Sub

  Protected Sub rfvUserAssetCategory2_ServerValidate(source As Object, args As ServerValidateEventArgs)
    Dim lst As List(Of Standard3.UserAssetCategory) = ViewState("UserAssetCategoryDetail")
    Dim gvw As GridView = CType(frmUser.FindControl("trUserItemGroup").FindControl("gvwUserAssetCategory"), GridView)
    Dim ddlUserAssetCategory As DropDownList = CType(gvw.Rows(gvw.EditIndex).FindControl("ddlUserAssetCategory"), DropDownList)
    Dim i As Integer
    For i = 0 To lst.Count - 1
      If i <> gvw.EditIndex AndAlso ddlUserAssetCategory.SelectedValue.ToUpper() = lst(i).Code.ToUpper() Then
        args.IsValid = False
        Exit Sub
      End If
    Next

    args.IsValid = True
  End Sub

  Protected Sub rfvUserCompany2_ServerValidate(source As Object, args As ServerValidateEventArgs)
    Dim lst As List(Of Standard3.UserCompany) = ViewState("UserCompanyDetail")
    Dim gvw As GridView = CType(frmUser.FindControl("trUserCompany").FindControl("gvwUserCompany"), GridView)
    Dim ddlUserCompany As DropDownList = CType(gvw.Rows(gvw.EditIndex).FindControl("ddlUserCompany"), DropDownList)
    Dim i As Integer
    For i = 0 To lst.Count - 1
      If i <> gvw.EditIndex AndAlso ddlUserCompany.SelectedValue.ToUpper() = lst(i).Code.ToUpper() Then
        args.IsValid = False
        Exit Sub
      End If
    Next

    args.IsValid = True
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
      Response.Redirect("Standard3UserBrowse.aspx?t=" & Request.QueryString("t"))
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
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
    Dim objMessage As MessageObject = New MessageObject
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    If rStrSourceTable = GeneralManager.GetTemporaryTable Then
      Dim objUser As Standard3 = Standard3Manager.GetUser(Request.QueryString("t"), rStrSourceTable, txtLoginUserID.Text, objMessage)
      Response.Redirect("Standard3UserEntry.aspx?id=" & objUser.User_ID & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType)
    End If
    Response.Redirect("Standard3UserEntry.aspx?id=" & txtUserID.Value & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType)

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

    Dim btnDetailAddNew As Button = CType(frmUser.FindControl("btnDetailAddNew"), Button)
    Dim gvwDetail As GridView = CType(frmUser.FindControl("trUserGroup").FindControl("gvwDetail"), GridView)

    btnDetailAddNew.Enabled = rBlnValue
    gvwDetail.Enabled = rBlnValue
    btnDetailAddNew.CssClass = IIf(btnDetailAddNew.Enabled, "cssButton", "cssButtonDisabled")


    Dim btnDetailAddNewCompGroup As Button = CType(frmUser.FindControl("btnDetailAddNewCompGroup"), Button)
    Dim gvwUserCompGroup As GridView = CType(frmUser.FindControl("trUserCompGroup").FindControl("gvwUserCompGroup"), GridView)

    btnDetailAddNewCompGroup.Enabled = rBlnValue
    gvwUserCompGroup.Enabled = rBlnValue
    btnDetailAddNewCompGroup.CssClass = IIf(btnDetailAddNewCompGroup.Enabled, "cssButton", "cssButtonDisabled")


    Dim btnDetailAddNewAssetGroup As Button = CType(frmUser.FindControl("btnDetailAddNewAssetGroup"), Button)
    Dim gvwUserAssetGroup As GridView = CType(frmUser.FindControl("trUserAssetGroup").FindControl("gvwUserAssetGroup"), GridView)

    btnDetailAddNewAssetGroup.Enabled = rBlnValue
    gvwUserAssetGroup.Enabled = rBlnValue
    btnDetailAddNewAssetGroup.CssClass = IIf(btnDetailAddNewAssetGroup.Enabled, "cssButton", "cssButtonDisabled")

    Dim btnDetailAddNewItemGroup As Button = CType(frmUser.FindControl("btnDetailAddNewItemGroup"), Button)
    Dim gvwUserItemGroup As GridView = CType(frmUser.FindControl("trUserItemGroup").FindControl("gvwUserItemGroup"), GridView)

    btnDetailAddNewItemGroup.Enabled = rBlnValue
    gvwUserItemGroup.Enabled = rBlnValue
    btnDetailAddNewItemGroup.CssClass = IIf(btnDetailAddNewItemGroup.Enabled, "cssButton", "cssButtonDisabled")

    Dim btnDetailAddNewAssetCategory As Button = CType(frmUser.FindControl("btnDetailAddNewAssetCategory"), Button)
    Dim gvwUserAssetCategory As GridView = CType(frmUser.FindControl("trUserAssetCategory").FindControl("gvwUserAssetCategory"), GridView)

    btnDetailAddNewAssetCategory.Enabled = rBlnValue
    gvwUserAssetCategory.Enabled = rBlnValue
    btnDetailAddNewAssetCategory.CssClass = IIf(btnDetailAddNewAssetCategory.Enabled, "cssButton", "cssButtonDisabled")

    Dim btnDetailAddNewCompany As Button = CType(frmUser.FindControl("btnDetailAddNewCompany"), Button)
    Dim gvwUserCompany As GridView = CType(frmUser.FindControl("trUserCompany").FindControl("gvwUserCompany"), GridView)

    btnDetailAddNewCompany.Enabled = rBlnValue
    gvwUserCompany.Enabled = rBlnValue
    btnDetailAddNewCompany.CssClass = IIf(btnDetailAddNewCompany.Enabled, "cssButton", "cssButtonDisabled")


        Dim btnAddUserGrp As Button = CType(frmUser.FindControl("btnAddUserGrp"), Button)
        btnAddUserGrp.Enabled = rBlnValue
        btnAddUserGrp.CssClass = IIf(btnAddUserGrp.Enabled, "cssButton", "cssButtonDisabled")

        Dim gvwUserGroupSelected As GridView = CType(frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected"), GridView)
        gvwUserGroupSelected.Enabled = rBlnValue

        For i = 0 To gvwUserGroupSelected.Rows.Count - 1
            Dim btnUserGroupSelectedDelete As Button = CType(gvwUserGroupSelected.Rows(i).Cells(2).FindControl("btnUserGroupSelectedDelete"), Button)

            btnUserGroupSelectedDelete.Enabled = rBlnValue
            btnUserGroupSelectedDelete.CssClass = IIf(btnUserGroupSelectedDelete.Enabled, "cssButton", "cssButtonDisabled")
        Next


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

    Standard3LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    Standard3LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
    CheckRestriction_EditMode_AllButton()
  End Sub

  Private Sub SetHiddenButton(ByVal rBlnTempTable As Boolean)
    'rBlnTempTable = true to show button for Temp Information
    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
    Dim btnAcknowledge As Button = CType(frmUser.FindControl("btnAcknowledge"), Button)
    Dim btnAccessRight As Button = CType(frmUser.FindControl("btnAccessRight"), Button)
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



                Dim objEmployee As Employee
                objEmployee = EmployeeManager.GetEmployee(objSystemAccess.Approver1_By, objMessage)
                If Not (objEmployee Is Nothing) Then
                    txtApprover1ID.Text = objEmployee.Employee_ID
                End If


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
    btnAccessRight.Visible = Not rBlnTempTable
    'btnSubmit.Visible = rBlnTempTable
    btnAcknowledge.Visible = rBlnTempTable
    If btnPrintUser.CssClass = "cssButtonDisabled" Then
      btnPrintUser.Visible = False
    Else
      btnPrintUser.Visible = rBlnTempTable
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

    'Dim ctrUserGroupBrowse As StandardUserGroupBrowse = CType(frmUser.FindControl("ctrUserGroupBrowse"), StandardUserGroupBrowse)
    'ctrUserGroupBrowse.SetEnableDisableGridview(False)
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
    Dim objUser As Standard3 = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim ddlLanguage As DropDownList = CType(frmUser.FindControl("ddlLanguage"), DropDownList)

    Dim lblUserNameValueChanged As Label = CType(frmUser.FindControl("lblUserNameValueChanged"), Label)
    Dim lblEmailValueChanged As Label = CType(frmUser.FindControl("lblEmailValueChanged"), Label)
    Dim lblEmailAuthenticationValueChanged As Label = CType(frmUser.FindControl("lblEmailAuthenticationValueChanged"), Label)
    Dim lblJobTitleValueChanged As Label = CType(frmUser.FindControl("lblJobTitleValueChanged"), Label)
    Dim lblActiveFromValueChanged As Label = CType(frmUser.FindControl("lblActiveFromValueChanged"), Label)
    Dim lblActiveUntilValueChanged As Label = CType(frmUser.FindControl("lblActiveUntilValueChanged"), Label)
    Dim lblStatusValueChanged As Label = CType(frmUser.FindControl("lblStatusValueChanged"), Label)
    Dim lblEmployeeIDValueChanged As Label = CType(frmUser.FindControl("lblEmployeeIDValueChanged"), Label)
    Dim lblEffectiveDateValueChanged As Label = CType(frmUser.FindControl("lblEffectiveDateValueChanged"), Label)
    Dim lblPhoneNoValueChanged As Label = CType(frmUser.FindControl("lblPhoneNoValueChanged"), Label)
    Dim lblMobileNoValueChanged As Label = CType(frmUser.FindControl("lblMobileNoValueChanged"), Label)
    Dim lblLanguageValueChanged As Label = CType(frmUser.FindControl("lblLanguageValueChanged"), Label)

    Dim objApproval As Approval
    objUser = Standard3Manager.GetUser(Request.QueryString("t"), "", txtUserID.Value, objMessage)
    objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Value, objMessage)
    If objUser IsNot Nothing Then
      If Not objApproval Is Nothing Then
        If objApproval.Request_Type = GeneralManager.GetRequestNew Then
          lblUserNameValueChanged.CssClass = "cssLabelOK"
          lblEmailValueChanged.CssClass = "cssLabelOK"
          lblEmailAuthenticationValueChanged.CssClass = "cssLabelOK"
          lblLanguageValueChanged.CssClass = "cssLabelOK"
          lblJobTitleValueChanged.CssClass = "cssLabelOK"
          lblMobileNoValueChanged.CssClass = "cssLabelOK"
          lblPhoneNoValueChanged.CssClass = "cssLabelOK"
          lblStatusValueChanged.CssClass = "cssLabelOK"
          lblActiveFromValueChanged.CssClass = "cssLabelOK"
          lblActiveUntilValueChanged.CssClass = "cssLabelOK"
          lblEmployeeIDValueChanged.CssClass = "cssLabelOK"
        Else
          lblUserNameValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.User_Name
          lblEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Email
          lblEmailAuthenticationValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Email_Authentication
          lblPhoneNoValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Phone_No
          lblMobileNoValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Mobile_No
          If lstStatusCode.Items.FindByValue(objUser.Status) Is Nothing Then
            lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
          Else
            lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstStatusCode.Items.FindByValue(objUser.Status).Text
          End If
          lblActiveFromValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Active_From
          lblActiveUntilValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Active_Until
          lblEmployeeIDValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Employee_ID
          lblJobTitleValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Job_Title

          If ddlLanguage.Items.FindByValue(objUser.Culture_Code) Is Nothing Then
            lblLanguageValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
          Else
            lblLanguageValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & ddlLanguage.Items.FindByValue(objUser.Culture_Code).Text
          End If
        End If
      End If

      lblUserNameValueChanged.Visible = objUser.User_Name <> txtUserName.Text
      lblEmailValueChanged.Visible = objUser.Email <> txtEmail.Text
      lblEmailAuthenticationValueChanged.Visible = objUser.Email_Authentication <> txtEmailAuthentication.Text
      lblPhoneNoValueChanged.Visible = objUser.Phone_No <> txtPhoneNo.Text
      lblMobileNoValueChanged.Visible = objUser.Mobile_No <> txtMobileNo.Text
      lblStatusValueChanged.Visible = objUser.Status <> lstStatusCode.SelectedValue
      lblActiveFromValueChanged.Visible = objUser.Active_From <> txtActiveFrom.Text
      lblActiveUntilValueChanged.Visible = objUser.Active_Until <> txtActiveUntil.Text
      lblEmployeeIDValueChanged.Visible = txtEmployeeID.Text <> objUser.Employee_ID
      lblEffectiveDateValueChanged.Visible = txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> ""
      lblJobTitleValueChanged.Visible = objUser.Job_Title <> txtJobTitle.Text
      lblLanguageValueChanged.Visible = objUser.Culture_Code <> ddlLanguage.SelectedValue
    Else
      lblUserNameValueChanged.Visible = txtUserName.Text <> ""
      lblEmailValueChanged.Visible = txtEmail.Text <> ""
      lblEmailAuthenticationValueChanged.Visible = txtEmailAuthentication.Text <> ""
      lblMobileNoValueChanged.Visible = txtMobileNo.Text <> ""
      lblPhoneNoValueChanged.Visible = txtPhoneNo.Text <> ""
      lblStatusValueChanged.Visible = True
      lblActiveFromValueChanged.Visible = txtActiveFrom.Text <> ""
      lblActiveUntilValueChanged.Visible = txtActiveUntil.Text <> ""
      lblEmployeeIDValueChanged.Visible = txtEmployeeID.Text <> ""
      lblEffectiveDateValueChanged.Visible = txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> ""
      lblJobTitleValueChanged.Visible = txtJobTitle.Text <> ""
      lblLanguageValueChanged.Visible = ddlLanguage.SelectedValue <> ""

      If objApproval.Request_Type = GeneralManager.GetRequestNew Then
        lblUserNameValueChanged.CssClass = "cssLabelOK"
        lblEmailValueChanged.CssClass = "cssLabelOK"
        lblEmailAuthenticationValueChanged.CssClass = "cssLabelOK"
        lblJobTitleValueChanged.CssClass = "cssLabelOK"
        lblMobileNoValueChanged.CssClass = "cssLabelOK"
        lblPhoneNoValueChanged.CssClass = "cssLabelOK"
        lblStatusValueChanged.CssClass = "cssLabelOK"
        lblActiveFromValueChanged.CssClass = "cssLabelOK"
        lblActiveUntilValueChanged.CssClass = "cssLabelOK"
        lblEmployeeIDValueChanged.CssClass = "cssLabelOK"
      End If
    End If
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub cvActiveFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)

    If IsDate(txtActiveFrom.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

  Protected Sub cvActiveUntil_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)

    If IsDate(txtActiveUntil.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

  Private Sub SetLimitedAdminAccess()
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
    Dim blnLimitedAdmin As Boolean = False
    Dim blnAllModules As Boolean = False
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject

    If StandardUserManager.GetUserGroup(Request.QueryString("t"), "", txtUserID.Value, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Then
      blnLimitedAdmin = True
    End If
    If StandardUserManager.GetUserGroup(Request.QueryString("t"), "", txtUserID.Value, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Then
      blnAllModules = True
    End If
    If StandardUserManager.GetUserGroup(Request.QueryString("t"), "", txtUserID.Value, "MANAGER", objMessage) IsNot Nothing Then
      blnAllModules = True
    End If

    'If Current User is LimitedAdmin, should not be able to edit LimitedAdmin or Admin
    'If Current User is Limited Admin, should not be able to reset password for OtherLimitedAdmin or Admin
    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    If objUser IsNot Nothing Then
      If (blnLimitedAdmin = True Or blnAllModules = True) And btnLockModeUser IsNot Nothing Then
        If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
        ' btnLockModeUser.CssClass = "cssButtonDisabled"
        btnLockModeUser.Visible = False
        If btnResetPassword IsNot Nothing And txtUserID.Value <> GeneralManager.GetCurrentUserID Then
          'btnResetPassword.CssClass = "cssButtonMidDisabled"
          btnResetPassword.Visible = False
        End If
      End If

      'Check for Admin/LimitedAdmin profile should not be used for Copy Profile
      If (blnLimitedAdmin = True Or blnAllModules = True) And btnCopyProfile IsNot Nothing Then
        btnCopyProfile.Visible = False
        ' btnCopyProfile.CssClass = "cssButtonMidDisabled"
      End If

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


  Protected Function IsCopyUser() As Boolean
    Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
    If lstCopyUser Is Nothing Then Return False
    Return lstCopyUser.SelectedIndex > 0
  End Function


  Protected Sub lstCopyUser_SelectedIndexChanged()
    Dim trUserGroup As HtmlControl = CType(frmUser.FindControl("trUserGroup"), HtmlControl)
    'trUserGroup.Visible = Not IsCopyUser()

    Dim trUserType As HtmlControl = CType(frmUser.FindControl("trUserType"), HtmlControl)
    'trUserType.Visible = Not IsCopyUser()

    Dim objMessage As MessageObject = New MessageObject
    Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
    Dim ddlLanguage As DropDownList = CType(frmUser.FindControl("ddlLanguage"), DropDownList)

    Dim objCopyUser As Standard3 = Standard3Manager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
    If objCopyUser IsNot Nothing Then
      ddlLanguage.SelectedIndex = ddlLanguage.Items.IndexOf(ddlLanguage.Items.FindByValue(objCopyUser.Culture_Code))

      objCopyUser.UserGroupList.Add(New Standard3.UserGroup())
      ViewState("UserGroupDetail") = objCopyUser.UserGroupList

      objCopyUser.UserAssetGroupList.Add(New Standard3.UserAssetGroup())
      ViewState("UserAssetGroupDetail") = objCopyUser.UserAssetGroupList

      objCopyUser.UserCompGroupList.Add(New Standard3.UserCompGroup())
      ViewState("UserCompGroupDetail") = objCopyUser.UserCompGroupList


      objCopyUser.UserItemGroupList.Add(New Standard3.UserItemGroup())
      ViewState("UserItemGroupDetail") = objCopyUser.UserItemGroupList

      objCopyUser.UserAssetCategoryList.Add(New Standard3.UserAssetCategory())
      ViewState("UserAssetCategoryDetail") = objCopyUser.UserAssetCategoryList

      objCopyUser.UserCompanyList.Add(New Standard3.UserCompany())
      ViewState("UserCompanyDetail") = objCopyUser.UserCompanyList

      RefreshDetail()
      RefreshDetailAssetGroup()
      RefreshDetailCompGroup()
      RefreshDetailItemGroup()
    End If

  End Sub

  Private Sub ShowHideAdditionalColumn()

    Dim objMessage As MessageObject = New MessageObject()
    Dim strSystemCode = Request.QueryString("t")

    Dim pnlEmailAuthentication As Panel = CType(frmUser.FindControl("pnlEmailAuthentication"), Panel)
    Dim pnlPhoneNo As Panel = CType(frmUser.FindControl("pnlPhoneNo"), Panel)
    Dim pnlMobileNo As Panel = CType(frmUser.FindControl("pnlMobileNo"), Panel)
    Dim pnlJobTitle As Panel = CType(frmUser.FindControl("pnlJobTitle"), Panel)

    Dim objOptionalField As Standard3 = Standard3Manager.GetOptionalFieldStatus(strSystemCode, objMessage)
    pnlEmailAuthentication.Visible = objOptionalField.Email_Authentication_Exists
    pnlPhoneNo.Visible = objOptionalField.Phone_No_Exists
    pnlMobileNo.Visible = objOptionalField.Mobile_No_Exists
    pnlJobTitle.Visible = objOptionalField.Job_Title_Exists

    Dim trUserCompGroup As HtmlControl = CType(frmUser.FindControl("trUserCompGroup"), HtmlControl)
        Dim trUserAssetGroup As HtmlControl = CType(frmUser.FindControl("trUserAssetGroup"), HtmlControl)
        Dim trReportingTo As HtmlControl = CType(frmUser.FindControl("trReportingTo"), HtmlControl)
        trUserCompGroup.Visible = objOptionalField.User_CompGroup_Exists
    trUserAssetGroup.Visible = objOptionalField.User_AssetGroup_Exists
        trReportingTo.Visible = objOptionalField.Dept_Approver_Emp_ID_Exists

        Dim trUserItemGroupAll As HtmlControl = CType(frmUser.FindControl("trUserItemGroupAll"), HtmlControl)
    Dim trUserItemGroup As HtmlControl = CType(frmUser.FindControl("trUserItemGroup"), HtmlControl)
        trUserItemGroupAll.Visible = objOptionalField.Is_All_Groups_Exists
        trUserItemGroup.Visible = objOptionalField.User_ItemGroup_Exists

        If trUserItemGroup.Visible = True Then
      ddlItemGroupAll_SelectedIndexChanged()
    End If

    Dim trUserAssetCategoryAll As HtmlControl = CType(frmUser.FindControl("trUserAssetCategoryAll"), HtmlControl)
    Dim trUserAssetCategory As HtmlControl = CType(frmUser.FindControl("trUserAssetCategory"), HtmlControl)
    trUserAssetCategoryAll.Visible = objOptionalField.Is_All_AssetCategories_Exists
    trUserAssetCategory.Visible = objOptionalField.User_AssetCategory_Exists
    If trUserAssetCategory.Visible = True Then
      ddlAssetCategoryAll_SelectedIndexChanged()
    End If

    Dim trUserLocationAll As HtmlControl = CType(frmUser.FindControl("trUserLocationAll"), HtmlControl)
    Dim trUserLocation As HtmlControl = CType(frmUser.FindControl("trUserLocation"), HtmlControl)
    trUserLocationAll.Visible = objOptionalField.Is_All_Locations_Exists
    trUserLocation.Visible = objOptionalField.User_Location_Exists
    If trUserLocation.Visible = True Then
      ddlLocationAll_SelectedIndexChanged()
    End If

    Dim trUserCompanyAll As HtmlControl = CType(frmUser.FindControl("trUserCompanyAll"), HtmlControl)
    Dim trUserCompany As HtmlControl = CType(frmUser.FindControl("trUserCompany"), HtmlControl)
    trUserCompanyAll.Visible = objOptionalField.Is_All_Companies_Exists
    trUserCompany.Visible = objOptionalField.User_Company_Exists
    If trUserCompany.Visible = True Then
      ddlCompanyAll_SelectedIndexChanged()
    End If
  End Sub

  Private Sub SaveInitialData()
    'For change validation
    If Not IsPostBack Then

      Dim objUser As Standard3 = CType(frmUser.DataItem(), Standard3)
      Dim coll As New NameValueCollection
      coll.Add("User_Name", DataBinder.Eval(frmUser.DataItem, "User_Name"))
      coll.Add("Email", DataBinder.Eval(frmUser.DataItem, "Email"))
      coll.Add("Email_Authentication", DataBinder.Eval(frmUser.DataItem, "Email_Authentication"))
      coll.Add("Phone_No", DataBinder.Eval(frmUser.DataItem, "Phone_No"))
      coll.Add("Mobile_No", DataBinder.Eval(frmUser.DataItem, "Mobile_No"))
      coll.Add("Department_Code", DataBinder.Eval(frmUser.DataItem, "Department_Code"))
      coll.Add("Job_Title", DataBinder.Eval(frmUser.DataItem, "Job_Title"))
      coll.Add("Culture_Code", DataBinder.Eval(frmUser.DataItem, "Culture_Code"))
      coll.Add("Request_Remarks", DataBinder.Eval(frmUser.DataItem, "Request_Remarks"))
      coll.Add("Is_All_Groups", DataBinder.Eval(frmUser.DataItem, "Is_All_Groups"))
      coll.Add("Is_All_AssetCategories", DataBinder.Eval(frmUser.DataItem, "Is_All_AssetCategories"))
      coll.Add("Is_All_Locations", DataBinder.Eval(frmUser.DataItem, "Is_All_Locations"))
      coll.Add("Active_From", DataBinder.Eval(frmUser.DataItem, "Active_From"))
      coll.Add("Active_Until", DataBinder.Eval(frmUser.DataItem, "Active_Until"))
      coll.Add("Effective_Date", DataBinder.Eval(frmUser.DataItem, "Effective_Date"))
      coll.Add("Effective_Time", DataBinder.Eval(frmUser.DataItem, "Effective_Time"))
      coll.Add("User_Role", String.Empty)
      If objUser IsNot Nothing Then
        coll.Add("User_Role", String.Join(",", (From obj As Standard3.UserGroup In objUser.UserGroupList Select obj.Code).ToList()))
      Else
        coll.Add("User_Role", String.Empty)
      End If
      coll.Add("User_AssetGroup", String.Empty)
      If objUser IsNot Nothing Then
        coll.Add("User_AssetGroup", String.Join(",", (From obj As Standard3.UserAssetGroup In objUser.UserAssetGroupList Select obj.Code).ToList()))
      Else
        coll.Add("User_AssetGroup", String.Empty)
      End If
      coll.Add("User_CompGroup", String.Empty)
      If objUser IsNot Nothing Then
        coll.Add("User_CompGroup", String.Join(",", (From obj As Standard3.UserCompGroup In objUser.UserCompGroupList Select obj.Code).ToList()))
      Else
        coll.Add("User_CompGroup", String.Empty)
      End If
      If objUser IsNot Nothing Then
        coll.Add("User_ItemGroup", String.Join(",", (From obj As Standard3.UserItemGroup In objUser.UserItemGroupList Select obj.Code).ToList()))
      Else
        coll.Add("User_ItemGroup", String.Empty)
      End If
      If objUser IsNot Nothing Then
        coll.Add("User_AssetCategories", String.Join(",", (From obj As Standard3.UserAssetCategory In objUser.UserAssetCategoryList Select obj.Code).ToList()))
      Else
        coll.Add("User_AssetCategories", String.Empty)
      End If
      If objUser IsNot Nothing Then
        coll.Add("User_Locations", String.Join(",", (From obj As Standard3.UserLocation In objUser.UserLocationList Select obj.Code).ToList()))
      Else
        coll.Add("User_Locations", String.Empty)
      End If
      coll.Add("User_Company", String.Empty)
      If objUser IsNot Nothing Then
        coll.Add("User_Company", String.Join(",", (From obj As Standard3.UserCompany In objUser.UserCompanyList Select obj.Code).ToList()))
      Else
        coll.Add("User_Company", String.Empty)
      End If
      OldData = coll
    End If
  End Sub

  Private Function CheckDataChanged(ByRef rObjMessage As MessageObject) As Boolean
    Dim blnChangedData As Boolean = False
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim ddlLanguage As DropDownList = CType(frmUser.FindControl("ddlLanguage"), DropDownList)
    Dim ddlLocationAll As DropDownList = CType(frmUser.FindControl("ddlLocationAll"), DropDownList)
    Dim ddlAssetCategoryAll As DropDownList = CType(frmUser.FindControl("ddlAssetCategoryAll"), DropDownList)
    Dim ddlCompanyAll As DropDownList = CType(frmUser.FindControl("ddlCompanyAll"), DropDownList)

    If frmUser.CurrentMode = FormViewMode.Insert Then 'new 
      blnChangedData = True
    Else
      'modify request
      Dim txtApprovalStatus As HiddenField = CType(frmUser.FindControl("txtApprovalStatus"), HiddenField)
      If txtApprovalStatus.Value = GeneralManager.GetRequestStatusNew Then 'save as draft request
        blnChangedData = True
      Else
        If String.Compare(OldData("User_Name"), txtUserName.Text, True) <> 0 Or
           String.Compare(OldData("Email"), txtEmail.Text, True) <> 0 Or
           String.Compare(OldData("Email_Authentication"), txtEmailAuthentication.Text, True) <> 0 Or
           String.Compare(OldData("Phone_No"), txtPhoneNo.Text, True) <> 0 Or
           String.Compare(OldData("Mobile_No"), txtMobileNo.Text, True) <> 0 Or
           String.Compare(OldData("Job_Title"), txtJobTitle.Text, True) <> 0 Or
           String.Compare(OldData("Request_Remarks"), txtRemarks.Text, True) <> 0 Or
           String.Compare(OldData("Is_All_AssetCategories"), ddlAssetCategoryAll.SelectedValue, True) <> 0 Or
           String.Compare(OldData("Is_All_Locations"), ddlLocationAll.SelectedValue, True) <> 0 Or
           String.Compare(OldData("Is_All_Companies"), ddlCompanyAll.SelectedValue, True) <> 0 Or
           String.Compare(OldData("Culture_Code"), ddlLanguage.SelectedValue, True) <> 0 Then
          blnChangedData = True
        End If
        'Active Date
        If Not blnChangedData Then
          If OldData("Active_From") <> "" Then
            Dim dtExistingActiveDate As Date = DateTime.Parse(OldData("Active_From") & " " & OldData("Active_Until"))
            Dim dtRequestedActiveDate As Date = DateTime.Parse(txtActiveFrom.Text & " " & txtActiveUntil.Text)
            blnChangedData = DateTime.Compare(dtRequestedActiveDate, dtRequestedActiveDate) > 0
          Else
            If String.Compare(OldData("Active_From"), txtActiveFrom.Text, True) <> 0 Or
               String.Compare(OldData("Active_Until"), txtActiveUntil.Text, True) <> 0 Then
              blnChangedData = True
            End If
          End If
        End If
        'Effective Date
        If Not blnChangedData Then
          If OldData("Effective_Date") <> "" Then
            Dim dtExistingEffectiveDate As Date = DateTime.Parse(OldData("Effective_Date") & " " & OldData("Effective_Time"))
            Dim dtRequestedEffectiveDate As Date = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
            blnChangedData = DateTime.Compare(dtExistingEffectiveDate, dtRequestedEffectiveDate) > 0
          End If
        End If
        'Role
        If Not blnChangedData Then

          Dim oldUserRole As List(Of String) = OldData("User_Role").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldUserRole.Count <> GetUserGroups().Count Then
            blnChangedData = True
          Else
            For Each obj As Standard3.UserGroup In GetUserGroups()
              If oldUserRole.IndexOf(obj.Code) = -1 Then
                blnChangedData = True
                Exit For
              End If
            Next
          End If

        End If
        'Asset Group
        If Not blnChangedData Then

          Dim oldAssetGroup As List(Of String) = OldData("User_AssetGroup").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldAssetGroup.Count <> GetUserAssetGroups().Count Then
            blnChangedData = True
          Else
            For Each obj As Standard3.UserAssetGroup In GetUserAssetGroups()
              If oldAssetGroup.IndexOf(obj.Code) = -1 Then
                blnChangedData = True
                Exit For
              End If
            Next
          End If

        End If


        'Comp Group
        If Not blnChangedData Then

          Dim oldCompGroup As List(Of String) = OldData("User_CompGroup").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldCompGroup.Count <> GetUserCompGroups().Count Then
            blnChangedData = True
          Else
            For Each obj As Standard3.UserCompGroup In GetUserCompGroups()
              If oldCompGroup.IndexOf(obj.Code) = -1 Then
                blnChangedData = True
                Exit For
              End If
            Next
          End If

        End If

        If Not blnChangedData Then

          Dim oldItemGroup As List(Of String) = OldData("User_ItemGroup").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldItemGroup.Count <> GetUserItemGroups().Count Then
            blnChangedData = True
          Else
            For Each obj As Standard3.UserItemGroup In GetUserItemGroups()
              If oldItemGroup.IndexOf(obj.Code) = -1 Then
                blnChangedData = True
                Exit For
              End If
            Next
          End If

        End If

        If Not blnChangedData Then

          Dim oldAssetCategory As List(Of String) = OldData("User_AssetCategories").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldAssetCategory.Count <> GetUserAssetCategories().Count Then
            blnChangedData = True
          Else
            For Each obj As Standard3.UserAssetCategory In GetUserAssetCategories()
              If oldAssetCategory.IndexOf(obj.Code) = -1 Then
                blnChangedData = True
                Exit For
              End If
            Next
          End If

        End If

        If Not blnChangedData Then

          Dim oldLocation As List(Of String) = OldData("User_Locations").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldLocation.Count <> GetUserLocations().Count Then
            blnChangedData = True
          Else
            For Each obj As Standard3.UserLocation In GetUserLocations()
              If oldLocation.IndexOf(obj.Code) = -1 Then
                blnChangedData = True
                Exit For
              End If
            Next
          End If

        End If


        'Company
        If Not blnChangedData Then

          Dim oldCompany As List(Of String) = OldData("User_Company").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldCompany.Count <> GetUserCompanies().Count Then
            blnChangedData = True
          Else
            For Each obj As Standard3.UserCompany In GetUserCompanies()
              If oldCompany.IndexOf(obj.Code) = -1 Then
                blnChangedData = True
                Exit For
              End If
            Next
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
    Dim popShowSessionExpirationPopup As ShowPopup = CType(frmUser.FindControl("popShowSessionExpirationPopup"), ShowPopup)
    Dim popShowSessionExtensionPopup As ShowPopup = CType(frmUser.FindControl("popShowSessionExtensionPopup"), ShowPopup)
    Dim tmrSessionExpiration As Timer = CType(frmUser.FindControl("tmrSessionExpiration"), Timer)

    tmrSessionExpiration.Enabled = False
    popShowSessionExtensionPopup.Hide()
    popShowSessionExpirationPopup.Show(Resources.Message.SessionExpiration, "I")
    Call UnlockRecord()

  End Sub

  Protected Sub tmrSessionExtension_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session extension / warning popup timer is up.  ---
    '-----------------------------------------------------------------------------------------
    Dim popShowSessionExtensionPopup As ShowPopup = CType(frmUser.FindControl("popShowSessionExtensionPopup"), ShowPopup)
    Dim tmrSessionExtension As Timer = CType(frmUser.FindControl("tmrSessionExtension"), Timer)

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
    Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
    Dim objMessage As MessageObject = Nothing

    Dim tmrSessionExpiration As Timer = CType(frmUser.FindControl("tmrSessionExpiration"), Timer)
    Dim txtStartSessionExpiration As HiddenField = CType(frmUser.FindControl("txtStartSessionExpiration"), HiddenField)

    Call Standard3LockingManager.ExtendLockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

  End Sub

  Private Sub CheckLockedRecord()
    Call SetEnableLockUnlockButton(True)
    Return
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

    Dim tmrSessionExpiration As Timer = CType(frmUser.FindControl("tmrSessionExpiration"), Timer)
    Dim tmrSessionExtension As Timer = CType(frmUser.FindControl("tmrSessionExtension"), Timer)
    Dim txtStartSessionExpiration As HiddenField = CType(frmUser.FindControl("txtStartSessionExpiration"), HiddenField)


    Try

      Dim objLocking As Locking = Nothing
      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
      Dim strLockedMessage As String = ""


      Dim strSessionID As String = UserManager.GetUserObjectProperty().Section_ID
      Dim strRecordID As String = txtUserID.Value

      objLocking = Standard3LockingManager.GetLocking(Request.QueryString("t"), strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call Standard3LockingManager.LockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

      Else '--- Reactivate previous locked-record
        If (objLocking.Using_Previous_Session = "Y") Then
          Call SetEnableLockUnlockButton(True)
          If HttpContext.Current.Session("gSessionLogin").LockedStarting_Time = "" Then
            '--- Reactivate previous session
            Call Standard3LockingManager.ReactivatePreviousLockRecord(Request.QueryString("t"), objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
          Else
            '--- Continue previous session
            Call Standard3LockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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
    Return
    '--------------------------------------------------------------------------------------------
    '---  1. This section unlocks locked-record.                                               ---
    '--------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)

      Dim tmrSessionExpiration As Timer = CType(frmUser.FindControl("tmrSessionExpiration"), Timer)
      Dim tmrSessionExtension As Timer = CType(frmUser.FindControl("tmrSessionExtension"), Timer)


      Call Standard3LockingManager.UnlockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_EditMode_AllButton()
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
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

    If lstStatusCode.SelectedValue <> True Then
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
        ' btnResetPassword.CssClass = "cssButtonMidDisabled"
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
        ' btnSaveNewUser.CssClass = "cssButtonDisabled"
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
    'If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
    'If txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingHODApproval Or txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
    If txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingHODApproval Or
     txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingAccountApproval Or
     txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
      If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
      btnLockModeUser.Visible = False
      'btnLockModeUser.CssClass = "cssButtonDisabled"
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
      btnSubmit.Visible = False
      ' btnSubmit.CssClass = "cssButtonDisabled"
      btnAcknowledge.Visible = False
      'btnAcknowledge.CssClass = "cssButtonMidDisabled"
    ElseIf txtApprovalStatus.Value = GeneralManager.GetRequestStatusRejected Then
      'If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
      btnLockModeUser.Visible = True
      ' btnLockModeUser.CssClass = "cssButton"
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
    'End If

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
        Dim objUser As Standard3
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        objUser = Standard3Manager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Value, objMessage)
        If objUser IsNot Nothing Then
          If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
          btnLockModeUser.Visible = False
          'btnLockModeUser.CssClass = "cssButtonDisabled"
          btnReactivateUser.Visible = False
          'btnReactivateUser.CssClass = "cssButtonMidDisabled"
          btnSubmit.Visible = False
          ' btnSubmit.CssClass = "cssButtonDisabled"
          btnAcknowledge.Visible = False
          ' btnAcknowledge.CssClass = "cssButtonMidDisabled"
          btnPrintUser.Visible = False
          ' btnPrintUser.CssClass = "cssButtonDisabled"
        Else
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

    Call UserManager.GetIsRestrictedAccess("SDUH002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("SDUH003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserButton()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUH007", True)) Then
      btnLockModeUser.Visible = False
      'btnLockModeUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUH005", True)) Then
      btnSaveUser.Visible = False
      ' btnSaveUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUH004", True)) Or (UserManager.GetIsRestrictedAccess("SDUH005", True)) Then
      btnSaveNewUser.Visible = False
      'btnSaveNewUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserButton()

    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUH006", True)) Then
      btnDeleteUser.Visible = False
      ' btnDeleteUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserButton()

    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUH004", True)) Then
      btnAddNewUser.Visible = False
      ' btnAddNewUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserButton()

    'Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("USHD008", True)) Then
    '  btnAuditUser.Enabled = False
    '  btnAuditUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintUserButton()

    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUH009", True)) Then
      btnPrintUser.Visible = False
      btnPrintUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_ResetPasswordUserButton()

    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUH010", True)) Then
      btnResetPassword.Visible = False
      'btnResetPassword.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_UserPasswordAccess()

    'Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)

    'If (UserManager.GetIsRestrictedAccess("SDUH011", True)) Then
    '  lblUserPassword.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_ReactivateUserButton()

    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUH013", True)) Then
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_CopyProfileButton()

    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUH015", True)) Then
      btnCopyProfile.Visible = False
      'btnCopyProfile.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

#End Region

#Region "User Group Detail Grid"




    Protected Sub gvwUserGroupSelected_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)

        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim btnAddUserGrp As Button = CType(frmUser.FindControl("btnAddUserGrp"), Button)
        Dim btnUserGroupSelectedDelete As Button = CType(e.Row.Cells(2).FindControl("btnUserGroupSelectedDelete"), Button)
        If (btnAddUserGrp.Enabled = True) Then
            btnUserGroupSelectedDelete.Enabled = True
            btnUserGroupSelectedDelete.CssClass = "cssButton"
        Else
            btnUserGroupSelectedDelete.Enabled = False
            btnUserGroupSelectedDelete.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Protected Sub gvwUserGroup_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim gvw As GridView = CType(sender, GridView)
        Dim txtCode_gvwUserGroup As HiddenField = CType(e.Row.FindControl("txtCode_gvwUserGroup"), HiddenField)

        Dim objList As List(Of Standard3.UserGroup) = ViewState("UserGroupDetail")

        If (objList IsNot Nothing) Then
            For Each g As Standard3.UserGroup In objList

                If (txtCode_gvwUserGroup.Value = g.Code) Then
                    'e.Row.Visible = False
                    e.Row.Enabled = False
                    CType(e.Row.Cells(0).FindControl("chkSelect"), CheckBox).Checked = True
                End If

            Next
        End If

    End Sub

    Protected Sub btnUserGroupOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim objList As New List(Of Standard3.UserGroup)
        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")


        For i = 0 To gvw.Rows.Count - 1

            Dim chkSelect As CheckBox = CType(gvw.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim txtCode_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtCode_gvwUserGroup"), HiddenField)
            Dim txtDescription_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtDescription_gvwUserGroup"), HiddenField)
            Dim txtRemark_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtRemark_gvwUserGroup"), HiddenField)

            If chkSelect.Checked = True Then

                Dim objGrp As New Standard3.UserGroup

                objGrp.Code = txtCode_gvwUserGroup.Value
                objGrp.Description = txtDescription_gvwUserGroup.Value
                objGrp.Remark = txtRemark_gvwUserGroup.Value
                objGrp.Active_From = ""
                objGrp.Active_Until = ""

                objList.Add(objGrp)

            End If
        Next

        If (objList.Count > 0) Then
            ViewState("UserGroupDetail") = objList
        End If

        gvw.DataBind()

        Call gvwUserGroupSelected_Bind()
    End Sub

    Protected Sub gvwUserGroupSelected_Bind()
        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected")
        gvw.DataSource = ViewState("UserGroupDetail")
        gvw.DataBind()
    End Sub

    Protected Sub gvwUserGroup_Bind()
        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")
        gvw.DataBind()
    End Sub

    Protected Sub btnUserGroupSelectedDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim intRowIndex = CType(CType(sender, Control).NamingContainer, GridViewRow).RowIndex
        Dim objList As List(Of Standard3.UserGroup) = ViewState("UserGroupDetail")
        objList.RemoveAt(intRowIndex)

        ViewState("UserGroupDetail") = objList

        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")
        gvw.DataBind()

        Call gvwUserGroupSelected_Bind()
    End Sub


    Protected Sub RefreshDetail(Optional ByVal rEditIndex As Integer = -1)
    Dim gvw As GridView = frmUser.FindControl("trUserGroup").FindControl("gvwDetail")
    If rEditIndex = -2 Then rEditIndex = ViewState("UserGroupDetail").Count - 1
    gvw.EditIndex = rEditIndex
    gvw.DataSource = ViewState("UserGroupDetail")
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

    Dim objList As List(Of Standard3.UserGroup) = ViewState("UserGroupDetail")
    objList.RemoveAt(intRowIndex)

    Call RefreshDetail()
  End Sub

  Protected Sub SaveDetail(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
    Dim ddlUserGroup As DropDownList = CType(rObjRow.FindControl("ddlUserGroup"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(rObjRow.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(rObjRow.FindControl("txtActiveUntil"), TextBox)

    Dim objList As List(Of Standard3.UserGroup) = ViewState("UserGroupDetail")
    Dim objDetail As Standard3.UserGroup = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

    objDetail.Code = ddlUserGroup.SelectedValue
    objDetail.Description = ddlUserGroup.SelectedItem.Text
    objDetail.Active_From = txtActiveFrom.Text
    objDetail.Active_Until = txtActiveUntil.Text

    If rBlnAddNew Then 'add empty item for new record
      objList.Add(New Standard3.UserGroup())
    End If

    Call RefreshDetail()
  End Sub

  Protected Sub btnDetailAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserGroup").FindControl("gvwDetail")
    Call SaveDetail(gvw.Rows(gvw.EditIndex), True)
  End Sub

  Protected Sub btnDetailUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserGroup").FindControl("gvwDetail")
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
    Dim objItem As Standard3.UserGroup = CType(e.Row.DataItem, Standard3.UserGroup)

    e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

    If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
      Dim btnAdd As Button = CType(e.Row.FindControl("btnAdd"), Button)
      Dim btnUpdate As Button = CType(e.Row.FindControl("btnUpdate"), Button)
      btnAdd.Visible = blnEditLastRow
      btnUpdate.Visible = Not blnEditLastRow
    Else 'static row
      Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
      Dim btnDelete As Button = CType(e.Row.FindControl("btnDelete"), Button)
      btnEdit.CommandArgument = e.Row.RowIndex.ToString()
      btnEdit.Visible = Not blnOnlyOneRecord
      btnDelete.CommandArgument = e.Row.RowIndex.ToString()
      btnDelete.Visible = Not blnOnlyOneRecord
    End If

  End Sub


  Protected Overrides Sub OnPreRender(e As EventArgs)
    MyBase.OnPreRender(e)

    Dim strIDs As String() = {"btnAdd", "btnUpdate", "btnEdit", "btnDelete"}
    Dim gvw As GridView = CType(frmUser.FindControl("trUserGroup").FindControl("gvwDetail"), GridView)

    For Each row As GridViewRow In gvw.Rows
      For Each strID As String In strIDs
        Dim btn As Button = CType(row.FindControl(strID), Button)

        If Not IsNothing(btn) Then
          btn.Enabled = gvw.Enabled
          btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
        End If
      Next
    Next


    gvw = CType(frmUser.FindControl("trUserAssetGroup").FindControl("gvwUserAssetGroup"), GridView)

    For Each row As GridViewRow In gvw.Rows
      For Each strID As String In strIDs
        Dim btn As Button = CType(row.FindControl(strID), Button)

        If Not IsNothing(btn) Then
          btn.Enabled = gvw.Enabled
          btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
        End If
      Next
    Next


    gvw = CType(frmUser.FindControl("trUserCompGroup").FindControl("gvwUserCompGroup"), GridView)

    For Each row As GridViewRow In gvw.Rows
      For Each strID As String In strIDs
        Dim btn As Button = CType(row.FindControl(strID), Button)

        If Not IsNothing(btn) Then
          btn.Enabled = gvw.Enabled
          btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
        End If
      Next
    Next

    gvw = CType(frmUser.FindControl("trUserItemGroup").FindControl("gvwUserItemGroup"), GridView)

    For Each row As GridViewRow In gvw.Rows
      For Each strID As String In strIDs
        Dim btn As Button = CType(row.FindControl(strID), Button)

        If Not IsNothing(btn) Then
          btn.Enabled = gvw.Enabled
          btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
        End If
      Next
    Next

    gvw = CType(frmUser.FindControl("trUserAssetCategory").FindControl("gvwUserAssetCategory"), GridView)

    For Each row As GridViewRow In gvw.Rows
      For Each strID As String In strIDs
        Dim btn As Button = CType(row.FindControl(strID), Button)

        If Not IsNothing(btn) Then
          btn.Enabled = gvw.Enabled
          btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
        End If
      Next
    Next

    gvw = CType(frmUser.FindControl("trUserCompany").FindControl("gvwUserCompany"), GridView)

    For Each row As GridViewRow In gvw.Rows
      For Each strID As String In strIDs
        Dim btn As Button = CType(row.FindControl(strID), Button)

        If Not IsNothing(btn) Then
          btn.Enabled = gvw.Enabled
          btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
        End If
      Next
    Next

  End Sub

  Protected Function GetUserGroups() As List(Of Standard3.UserGroup)
    Dim lst As List(Of Standard3.UserGroup) = ViewState("UserGroupDetail")
        'If lst.Count > 0 Then lst = lst.GetRange(0, lst.Count - 1)
        Return lst
  End Function
#End Region


#Region "User Asset Group Grid"

  Protected Sub RefreshDetailAssetGroup(Optional ByVal rEditIndex As Integer = -1)
    Dim gvw As GridView = frmUser.FindControl("trUserAssetGroup").FindControl("gvwUserAssetGroup")
    If rEditIndex = -2 Then rEditIndex = ViewState("UserAssetGroupDetail").Count - 1
    gvw.EditIndex = rEditIndex
    gvw.DataSource = ViewState("UserAssetGroupDetail")
    gvw.DataBind()
  End Sub

  Protected Sub btnDetailAddNewAssetGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailAssetGroup(-2)
  End Sub

  Protected Sub btnDetailEditAssetGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailAssetGroup(Val(CType(sender, Button).CommandArgument))
  End Sub

  Protected Sub btnDetailDeleteAssetGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

    Dim objList As List(Of Standard3.UserAssetGroup) = ViewState("UserAssetGroupDetail")
    objList.RemoveAt(intRowIndex)

    Call RefreshDetailAssetGroup()
  End Sub

  Protected Sub SaveDetailAssetGroup(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
    Dim ddlUserAssetGroup As DropDownList = CType(rObjRow.FindControl("ddlUserAssetGroup"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(rObjRow.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(rObjRow.FindControl("txtActiveUntil"), TextBox)

    Dim objList As List(Of Standard3.UserAssetGroup) = ViewState("UserAssetGroupDetail")
    Dim objDetail As Standard3.UserAssetGroup = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

    objDetail.Code = ddlUserAssetGroup.SelectedValue
    objDetail.Description = ddlUserAssetGroup.SelectedItem.Text
    objDetail.Active_From = txtActiveFrom.Text
    objDetail.Active_Until = txtActiveUntil.Text

    If rBlnAddNew Then 'add empty item for new record
      objList.Add(New Standard3.UserAssetGroup())
    End If

    Call RefreshDetailAssetGroup()
  End Sub

  Protected Sub btnDetailAddAssetGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserAssetGroup").FindControl("gvwUserAssetGroup")
    Call SaveDetailAssetGroup(gvw.Rows(gvw.EditIndex), True)
  End Sub

  Protected Sub btnDetailUpdateAssetGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserAssetGroup").FindControl("gvwUserAssetGroup")
    Call SaveDetailAssetGroup(gvw.Rows(gvw.EditIndex), False)
  End Sub

  Protected Sub btnDetailCancelAssetGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailAssetGroup()
  End Sub

  Protected Sub gvwUserAssetGroup_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

    Dim gvw As GridView = CType(sender, GridView)
    Dim intLastRowIndex = gvw.DataSource.Count - 1
    Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
    Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
    Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)
    Dim objItem As Standard3.UserAssetGroup = CType(e.Row.DataItem, Standard3.UserAssetGroup)

    e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

    If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
      Dim btnAdd As Button = CType(e.Row.FindControl("btnAdd"), Button)
      Dim btnUpdate As Button = CType(e.Row.FindControl("btnUpdate"), Button)
      btnAdd.Visible = blnEditLastRow
      btnUpdate.Visible = Not blnEditLastRow
    Else 'static row
      Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
      Dim btnDelete As Button = CType(e.Row.FindControl("btnDelete"), Button)
      btnEdit.CommandArgument = e.Row.RowIndex.ToString()
      btnEdit.Visible = Not blnOnlyOneRecord
      btnDelete.CommandArgument = e.Row.RowIndex.ToString()
      btnDelete.Visible = Not blnOnlyOneRecord
    End If

  End Sub


  Protected Function GetUserAssetGroups() As List(Of Standard3.UserAssetGroup)
    Dim lst As List(Of Standard3.UserAssetGroup) = ViewState("UserAssetGroupDetail")
    If lst.Count > 0 Then lst = lst.GetRange(0, lst.Count - 1)
    Return lst
  End Function

#End Region


#Region "User Comp Group Grid"

  Protected Sub RefreshDetailCompGroup(Optional ByVal rEditIndex As Integer = -1)
    Dim gvw As GridView = frmUser.FindControl("trUserCompGroup").FindControl("gvwUserCompGroup")
    If rEditIndex = -2 Then rEditIndex = ViewState("UserCompGroupDetail").Count - 1
    gvw.EditIndex = rEditIndex
    gvw.DataSource = ViewState("UserCompGroupDetail")
    gvw.DataBind()
  End Sub

  Protected Sub btnDetailAddNewCompGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailCompGroup(-2)
  End Sub

  Protected Sub btnDetailEditCompGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailCompGroup(Val(CType(sender, Button).CommandArgument))
  End Sub

  Protected Sub btnDetailDeleteCompGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

    Dim objList As List(Of Standard3.UserCompGroup) = ViewState("UserCompGroupDetail")
    objList.RemoveAt(intRowIndex)

    Call RefreshDetailCompGroup()
  End Sub

  Protected Sub SaveDetailCompGroup(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
    Dim ddlUserCompGroup As DropDownList = CType(rObjRow.FindControl("ddlUserCompGroup"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(rObjRow.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(rObjRow.FindControl("txtActiveUntil"), TextBox)

    Dim objList As List(Of Standard3.UserCompGroup) = ViewState("UserCompGroupDetail")
    Dim objDetail As Standard3.UserCompGroup = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

    objDetail.Code = ddlUserCompGroup.SelectedValue
    objDetail.Description = ddlUserCompGroup.SelectedItem.Text
    objDetail.Active_From = txtActiveFrom.Text
    objDetail.Active_Until = txtActiveUntil.Text

    If rBlnAddNew Then 'add empty item for new record
      objList.Add(New Standard3.UserCompGroup())
    End If

    Call RefreshDetailCompGroup()
  End Sub

  Protected Sub btnDetailAddCompGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserCompGroup").FindControl("gvwUserCompGroup")
    Call SaveDetailCompGroup(gvw.Rows(gvw.EditIndex), True)
  End Sub

  Protected Sub btnDetailUpdateCompGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserCompGroup").FindControl("gvwUserCompGroup")
    Call SaveDetailCompGroup(gvw.Rows(gvw.EditIndex), False)
  End Sub

  Protected Sub btnDetailCancelCompGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailCompGroup()
  End Sub

  Protected Sub gvwUserCompGroup_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

    Dim gvw As GridView = CType(sender, GridView)
    Dim intLastRowIndex = gvw.DataSource.Count - 1
    Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
    Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
    Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)
    Dim objItem As Standard3.UserCompGroup = CType(e.Row.DataItem, Standard3.UserCompGroup)

    e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

    If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
      Dim btnAdd As Button = CType(e.Row.FindControl("btnAdd"), Button)
      Dim btnUpdate As Button = CType(e.Row.FindControl("btnUpdate"), Button)
      btnAdd.Visible = blnEditLastRow
      btnUpdate.Visible = Not blnEditLastRow
    Else 'static row
      Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
      Dim btnDelete As Button = CType(e.Row.FindControl("btnDelete"), Button)
      btnEdit.CommandArgument = e.Row.RowIndex.ToString()
      btnEdit.Visible = Not blnOnlyOneRecord
      btnDelete.CommandArgument = e.Row.RowIndex.ToString()
      btnDelete.Visible = Not blnOnlyOneRecord
    End If

  End Sub


  Protected Function GetUserCompGroups() As List(Of Standard3.UserCompGroup)
    Dim lst As List(Of Standard3.UserCompGroup) = ViewState("UserCompGroupDetail")
    If lst.Count > 0 Then lst = lst.GetRange(0, lst.Count - 1)
    Return lst
  End Function

#End Region



#Region "User Item Group Grid"

    Protected Sub ddlReportingTo_SelectedIndexChanged(strReportingto As String)
        Dim txtReportingTo As HiddenField = CType(frmUser.FindControl("txtReportingTo"), HiddenField)
        Dim lstReportingTo As DropDownList = CType(frmUser.FindControl("lstReportingTo"), DropDownList)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)

        If (String.IsNullOrEmpty(strReportingto)) Then
             Dim objMessage As MessageObject = New MessageObject
            Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)

            txtReportingTo.Value = objEmployee.ReportingTo_ID
            lstReportingTo.SelectedValue = txtReportingTo.Value
        Else
            lstReportingTo.SelectedValue = strReportingto
        End If
    End Sub

    Protected Sub ddlItemGroupAll_SelectedIndexChanged()
    Dim ddlItemGroupAll As DropDownList = CType(frmUser.FindControl("ddlItemGroupAll"), DropDownList)
    Dim trUserItemGroupAll As HtmlControl = CType(frmUser.FindControl("trUserItemGroupAll"), HtmlControl)
    Dim trUserItemGroup As HtmlControl = CType(frmUser.FindControl("trUserItemGroup"), HtmlControl)

    If ddlItemGroupAll.SelectedValue = GeneralManager.GetYesCode Then
      trUserItemGroup.Visible = False
      Dim objList As List(Of Standard3.UserItemGroup) = ViewState("UserItemGroupDetail")
      objList = New List(Of Standard3.UserItemGroup)()
      objList.Add(New Standard3.UserItemGroup) 'insert empty row
      ViewState("UserItemGroupDetail") = objList

    Else
      trUserItemGroup.Visible = True
    End If
  End Sub

  Protected Sub RefreshDetailItemGroup(Optional ByVal rEditIndex As Integer = -1)
    Dim gvw As GridView = frmUser.FindControl("trUserItemGroup").FindControl("gvwUserItemGroup")
    If rEditIndex = -2 Then rEditIndex = ViewState("UserItemGroupDetail").Count - 1
    gvw.EditIndex = rEditIndex
    gvw.DataSource = ViewState("UserItemGroupDetail")
    gvw.DataBind()
  End Sub

  Protected Sub btnDetailAddNewItemGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailItemGroup(-2)
  End Sub

  Protected Sub btnDetailEditItemGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailItemGroup(Val(CType(sender, Button).CommandArgument))
  End Sub

  Protected Sub btnDetailDeleteItemGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

    Dim objList As List(Of Standard3.UserItemGroup) = ViewState("UserItemGroupDetail")
    objList.RemoveAt(intRowIndex)

    Call RefreshDetailItemGroup()
  End Sub

  Protected Sub SaveDetailItemGroup(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
    Dim ddlUserItemGroup As DropDownList = CType(rObjRow.FindControl("ddlUserItemGroup"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(rObjRow.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(rObjRow.FindControl("txtActiveUntil"), TextBox)

    Dim objList As List(Of Standard3.UserItemGroup) = ViewState("UserItemGroupDetail")
    Dim objDetail As Standard3.UserItemGroup = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

    objDetail.Code = ddlUserItemGroup.SelectedValue
    objDetail.Description = ddlUserItemGroup.SelectedItem.Text
    objDetail.Active_From = txtActiveFrom.Text
    objDetail.Active_Until = txtActiveUntil.Text

    If rBlnAddNew Then 'add empty item for new record
      objList.Add(New Standard3.UserItemGroup())
    End If

    Call RefreshDetailItemGroup()
  End Sub

  Protected Sub btnDetailAddItemGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserItemGroup").FindControl("gvwUserItemGroup")
    Call SaveDetailItemGroup(gvw.Rows(gvw.EditIndex), True)
  End Sub

  Protected Sub btnDetailUpdateItemGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserItemGroup").FindControl("gvwUserItemGroup")
    Call SaveDetailItemGroup(gvw.Rows(gvw.EditIndex), False)
  End Sub

  Protected Sub btnDetailCancelItemGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailItemGroup()
  End Sub

  Protected Sub gvwUserItemGroup_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

    Dim gvw As GridView = CType(sender, GridView)
    Dim intLastRowIndex = gvw.DataSource.Count - 1
    Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
    Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
    Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)
    Dim objItem As Standard3.UserItemGroup = CType(e.Row.DataItem, Standard3.UserItemGroup)

    e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

    If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
      Dim btnAdd As Button = CType(e.Row.FindControl("btnAdd"), Button)
      Dim btnUpdate As Button = CType(e.Row.FindControl("btnUpdate"), Button)
      btnAdd.Visible = blnEditLastRow
      btnUpdate.Visible = Not blnEditLastRow
    Else 'static row
      Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
      Dim btnDelete As Button = CType(e.Row.FindControl("btnDelete"), Button)
      btnEdit.CommandArgument = e.Row.RowIndex.ToString()
      btnEdit.Visible = Not blnOnlyOneRecord
      btnDelete.CommandArgument = e.Row.RowIndex.ToString()
      btnDelete.Visible = Not blnOnlyOneRecord
    End If

  End Sub


  Protected Function GetUserItemGroups() As List(Of Standard3.UserItemGroup)
    Dim lst As List(Of Standard3.UserItemGroup) = ViewState("UserItemGroupDetail")
    If lst.Count > 0 Then lst = lst.GetRange(0, lst.Count - 1)
    Return lst
  End Function


  Protected Sub ddlItemGroupAll_DataBound(sender As Object, e As EventArgs)
    Dim ddl As DropDownList = CType(sender, DropDownList)
    Dim t As String = Request.Params("t")

    If frmUser.CurrentMode = FormViewMode.Edit Then
      Dim hdn As HiddenField = CType(ddl.Parent.FindControl("hdn" & ddl.ID), HiddenField)
      If hdn Is Nothing Then
        If ddl.Items.Count > 0 Then
          If Not ddl.Items.FindByValue(GeneralManager.GetNoCode) Is Nothing Then
            ddl.Items.FindByValue(GeneralManager.GetNoCode).Selected = True
          End If
        End If
      Else
        If ddl.Items.Count > 0 Then
          If Not ddl.Items.FindByValue(hdn.Value) Is Nothing Then
            ddl.Items.FindByValue(hdn.Value).Selected = True
          Else
            ddl.Items.Add(New ListItem(hdn.Value, hdn.Value))
            ddl.SelectedIndex = ddl.Items.Count - 1
          End If
        Else
          ddl.Items.Add(New ListItem(hdn.Value, hdn.Value))
          ddl.SelectedIndex = ddl.Items.Count - 1
        End If
      End If

    Else
      If ddl.Items.Count > 0 Then
        If Not ddl.Items.FindByValue(GeneralManager.GetNoCode) Is Nothing Then
          ddl.Items.FindByValue(GeneralManager.GetNoCode).Selected = True
        End If
      End If
    End If
  End Sub


#End Region



#Region "User Asset Category Grid"

  Protected Sub ddlAssetCategoryAll_SelectedIndexChanged()
    Dim ddlAssetCategoryAll As DropDownList = CType(frmUser.FindControl("ddlAssetCategoryAll"), DropDownList)
    Dim trUserAssetCategoryAll As HtmlControl = CType(frmUser.FindControl("trUserAssetCategoryAll"), HtmlControl)
    Dim trUserAssetCategory As HtmlControl = CType(frmUser.FindControl("trUserAssetCategory"), HtmlControl)

    If ddlAssetCategoryAll.SelectedValue = GeneralManager.GetYesCode Then
      trUserAssetCategory.Visible = False
      Dim objList As List(Of Standard3.UserAssetCategory) = ViewState("UserAssetCategoryDetail")
      objList = New List(Of Standard3.UserAssetCategory)()
      objList.Add(New Standard3.UserAssetCategory) 'insert empty row
      ViewState("UserAssetCategoryDetail") = objList

    Else
      trUserAssetCategory.Visible = True
    End If

  End Sub

  Protected Sub RefreshDetailAssetCategory(Optional ByVal rEditIndex As Integer = -1)
    Dim gvw As GridView = frmUser.FindControl("trUserAssetCategory").FindControl("gvwUserAssetCategory")
    If rEditIndex = -2 Then rEditIndex = ViewState("UserAssetCategoryDetail").Count - 1
    gvw.EditIndex = rEditIndex
    gvw.DataSource = ViewState("UserAssetCategoryDetail")
    gvw.DataBind()
  End Sub

  Protected Sub btnDetailAddNewAssetCategory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailAssetCategory(-2)
  End Sub

  Protected Sub btnDetailEditAssetCategory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailAssetCategory(Val(CType(sender, Button).CommandArgument))
  End Sub

  Protected Sub btnDetailDeleteAssetCategory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

    Dim objList As List(Of Standard3.UserAssetCategory) = ViewState("UserAssetCategoryDetail")
    objList.RemoveAt(intRowIndex)

    Call RefreshDetailAssetCategory()
  End Sub

  Protected Sub SaveDetailAssetCategory(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
    Dim ddlUserAssetCategory As DropDownList = CType(rObjRow.FindControl("ddlUserAssetCategory"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(rObjRow.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(rObjRow.FindControl("txtActiveUntil"), TextBox)

    Dim objList As List(Of Standard3.UserAssetCategory) = ViewState("UserAssetCategoryDetail")
    Dim objDetail As Standard3.UserAssetCategory = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

    objDetail.Code = ddlUserAssetCategory.SelectedValue
    objDetail.Description = ddlUserAssetCategory.SelectedItem.Text
    objDetail.Active_From = txtActiveFrom.Text
    objDetail.Active_Until = txtActiveUntil.Text

    If rBlnAddNew Then 'add empty item for new record
      objList.Add(New Standard3.UserAssetCategory())
    End If

    Call RefreshDetailAssetCategory()
  End Sub

  Protected Sub btnDetailAddAssetCategory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserAssetCategory").FindControl("gvwUserAssetCategory")
    Call SaveDetailAssetCategory(gvw.Rows(gvw.EditIndex), True)
  End Sub

  Protected Sub btnDetailUpdateAssetCategory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserAssetCategory").FindControl("gvwUserAssetCategory")
    Call SaveDetailAssetCategory(gvw.Rows(gvw.EditIndex), False)
  End Sub

  Protected Sub btnDetailCancelAssetCategory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailAssetCategory()
  End Sub

  Protected Sub gvwUserAssetCategory_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

    Dim gvw As GridView = CType(sender, GridView)
    Dim intLastRowIndex = gvw.DataSource.Count - 1
    Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
    Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
    Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)
    Dim objItem As Standard3.UserAssetCategory = CType(e.Row.DataItem, Standard3.UserAssetCategory)

    e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

    If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
      Dim btnAdd As Button = CType(e.Row.FindControl("btnAdd"), Button)
      Dim btnUpdate As Button = CType(e.Row.FindControl("btnUpdate"), Button)
      btnAdd.Visible = blnEditLastRow
      btnUpdate.Visible = Not blnEditLastRow
    Else 'static row
      Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
      Dim btnDelete As Button = CType(e.Row.FindControl("btnDelete"), Button)
      btnEdit.CommandArgument = e.Row.RowIndex.ToString()
      btnEdit.Visible = Not blnOnlyOneRecord
      btnDelete.CommandArgument = e.Row.RowIndex.ToString()
      btnDelete.Visible = Not blnOnlyOneRecord
    End If

  End Sub


  Protected Function GetUserAssetCategories() As List(Of Standard3.UserAssetCategory)
    Dim lst As List(Of Standard3.UserAssetCategory) = ViewState("UserAssetCategoryDetail")
    If lst.Count > 0 Then lst = lst.GetRange(0, lst.Count - 1)
    Return lst
  End Function


  Protected Sub ddlAssetCategoryAll_DataBound(sender As Object, e As EventArgs)
    Dim ddl As DropDownList = CType(sender, DropDownList)
    Dim t As String = Request.Params("t")

    If frmUser.CurrentMode = FormViewMode.Edit Then
      Dim hdn As HiddenField = CType(ddl.Parent.FindControl("hdn" & ddl.ID), HiddenField)
      If hdn Is Nothing Then
        If ddl.Items.Count > 0 Then
          If Not ddl.Items.FindByValue(GeneralManager.GetNoCode) Is Nothing Then
            ddl.Items.FindByValue(GeneralManager.GetNoCode).Selected = True
          End If
        End If
      Else
        If ddl.Items.Count > 0 Then
          If Not ddl.Items.FindByValue(hdn.Value) Is Nothing Then
            ddl.Items.FindByValue(hdn.Value).Selected = True
          Else
            ddl.Items.Add(New ListItem(hdn.Value, hdn.Value))
            ddl.SelectedIndex = ddl.Items.Count - 1
          End If
        Else
          ddl.Items.Add(New ListItem(hdn.Value, hdn.Value))
          ddl.SelectedIndex = ddl.Items.Count - 1
        End If
      End If

    Else
      If ddl.Items.Count > 0 Then
        If Not ddl.Items.FindByValue(GeneralManager.GetNoCode) Is Nothing Then
          ddl.Items.FindByValue(GeneralManager.GetNoCode).Selected = True
        End If
      End If
    End If
  End Sub


#End Region

#Region "User Location Grid"

  Protected Sub ddlLocationAll_SelectedIndexChanged()
    Dim ddlLocationAll As DropDownList = CType(frmUser.FindControl("ddlLocationAll"), DropDownList)
    Dim trUserLocationAll As HtmlControl = CType(frmUser.FindControl("trUserLocationAll"), HtmlControl)
    Dim trUserLocation As HtmlControl = CType(frmUser.FindControl("trUserLocation"), HtmlControl)

    If ddlLocationAll.SelectedValue = GeneralManager.GetYesCode Then
      trUserLocation.Visible = False
      Dim objList As List(Of Standard3.UserLocation) = ViewState("UserLocationDetail")
      objList = New List(Of Standard3.UserLocation)()
      objList.Add(New Standard3.UserLocation) 'insert empty row
      ViewState("UserLocationDetail") = objList

    Else
      trUserLocation.Visible = True
    End If

  End Sub

  Protected Sub gvwUserLocation_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

    Dim gvw As GridView = CType(sender, GridView)
    Dim intLastRowIndex = gvw.DataSource.Count - 1
    Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
    Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
    Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)
    Dim objItem As Standard3.UserLocation = CType(e.Row.DataItem, Standard3.UserLocation)

    e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

    If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
      Dim btnAdd As Button = CType(e.Row.FindControl("btnAdd"), Button)
      Dim btnUpdate As Button = CType(e.Row.FindControl("btnUpdate"), Button)
      btnAdd.Visible = blnEditLastRow
      btnUpdate.Visible = Not blnEditLastRow
    Else 'static row
      Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
      Dim btnDelete As Button = CType(e.Row.FindControl("btnDelete"), Button)
      btnEdit.CommandArgument = e.Row.RowIndex.ToString()
      btnEdit.Visible = Not blnOnlyOneRecord
      btnDelete.CommandArgument = e.Row.RowIndex.ToString()
      btnDelete.Visible = Not blnOnlyOneRecord
    End If

  End Sub

  Protected Sub ddlLocationAll_DataBound(sender As Object, e As EventArgs)
    Dim ddl As DropDownList = CType(sender, DropDownList)
    Dim t As String = Request.Params("t")

    If frmUser.CurrentMode = FormViewMode.Edit Then
      Dim hdn As HiddenField = CType(ddl.Parent.FindControl("hdn" & ddl.ID), HiddenField)
      If hdn Is Nothing Then
        If ddl.Items.Count > 0 Then
          If Not ddl.Items.FindByValue(GeneralManager.GetNoCode) Is Nothing Then
            ddl.Items.FindByValue(GeneralManager.GetNoCode).Selected = True
          End If
        End If
      Else
        If ddl.Items.Count > 0 Then
          If Not ddl.Items.FindByValue(hdn.Value) Is Nothing Then
            ddl.Items.FindByValue(hdn.Value).Selected = True
          Else
            ddl.Items.Add(New ListItem(hdn.Value, hdn.Value))
            ddl.SelectedIndex = ddl.Items.Count - 1
          End If
        Else
          ddl.Items.Add(New ListItem(hdn.Value, hdn.Value))
          ddl.SelectedIndex = ddl.Items.Count - 1
        End If
      End If

    Else
      If ddl.Items.Count > 0 Then
        If Not ddl.Items.FindByValue(GeneralManager.GetNoCode) Is Nothing Then
          ddl.Items.FindByValue(GeneralManager.GetNoCode).Selected = True
        End If
      End If
    End If
  End Sub

  Protected Function GetUserLocations() As List(Of Standard3.UserLocation)
    Dim lst As List(Of Standard3.UserLocation) = ViewState("UserLocationDetail")
    If lst.Count > 0 Then lst = lst.GetRange(0, lst.Count - 1)


    Return lst
  End Function

  Protected Sub InitTree()
    ' If Not IsPostBack Then
    Dim tvUserLocation As TreeView
    If (frmUser.CurrentMode = FormViewMode.Edit) Then
      tvUserLocation = CType(frmUser.FindControl("tvUserLocationUpdate"), TreeView)
    Else
      tvUserLocation = CType(frmUser.FindControl("tvUserLocation"), TreeView)
    End If
    Dim btnCheck As Button = CType(frmUser.FindControl("btnCheck"), Button)
    CreateNode(Nothing, "", tvUserLocation)
    tvUserLocation.Attributes.Add("onclick", String.Format("TreeViewCheckBoxClicked('{0}',event);", btnCheck.ClientID))
    ' End If
  End Sub

  Protected Sub CreateNode(ByVal rObjNode As TreeNode, ByVal rStrParent As String, ByRef rTvUserLocation As TreeView)
    Dim objMessage As MessageObject = New MessageObject()
    Dim lstLocation As List(Of Standard3.UserLocation) = ViewState("UserLocationDetail") 'Standard3Manager.GetLocations(Request.QueryString("t"), "", "1", objMessage, "")
    Dim lst As List(Of Standard3.UserLocation) = (From itm As Standard3.UserLocation In lstLocation Where itm.Parent_ID = rStrParent Select itm).ToList()
    Dim strCurrentNode As String = ViewState("currentNodeLocation")

    For Each objUser As Standard3.UserLocation In lst
      Dim objNode As TreeNode = New TreeNode()
      objNode.Checked = objUser.Location_Value = GeneralManager.GetYesCode
      objNode.Text = objUser.Description
      objNode.Value = objUser.Code
      objNode.SelectAction = TreeNodeSelectAction.None
      objNode.PopulateOnDemand = True

      If objNode.Value = strCurrentNode Then
        objNode.Expand()
      Else
        objNode.Collapse()
      End If

      If rObjNode Is Nothing Then
        rTvUserLocation.Nodes.Add(objNode)
      Else
        rObjNode.ChildNodes.Add(objNode)
      End If

    Next

  End Sub

  Protected Sub treAccess_TreeNodeCheckChanged(sender As Object, e As TreeNodeEventArgs)
    Dim blnChecked As Boolean = e.Node.Checked
    Dim objMessage As MessageObject = New MessageObject
    Dim lstLocation As List(Of Standard3.UserLocation) = ViewState("UserLocationDetail") 'Standard3Manager.GetLocations(Request.QueryString("t"), "", "1", objMessage, "")

    Dim hdnAccessCheck As HiddenField = CType(frmUser.FindControl("hdnAccessCheck"), HiddenField)
    If (frmUser.CurrentMode = FormViewMode.Edit) Then
      hdnAccessCheck = CType(frmUser.FindControl("hdnAccessCheckUpdate"), HiddenField)
    Else
      hdnAccessCheck = CType(frmUser.FindControl("hdnAccessCheck"), HiddenField)
    End If
    Dim i As Integer = 0

    If hdnAccessCheck.Value <> "1" Then Exit Sub

    hdnAccessCheck.Value = ""

    'update tree
    Dim lstNode As List(Of TreeNode) = New List(Of TreeNode)()
    lstNode.Add(e.Node)

    While i < lstNode.Count
      Dim objNode = lstNode(i)
      objNode.Checked = blnChecked

      'add the children to check
      For Each objChild As TreeNode In objNode.ChildNodes
        objChild.Checked = blnChecked
        lstNode.Add(objChild)
      Next

      i = i + 1
    End While

    'update data
    Dim lst As List(Of Standard3.UserLocation) = New List(Of Standard3.UserLocation)()
    Dim obj As Standard3.UserLocation = (From itm As Standard3.UserLocation In lstLocation Where itm.Code = e.Node.Value Select itm).First()
    lst.Add(obj)
    i = 0

    While i < lst.Count
      obj = lst(i)
      obj.Location_Value = IIf(blnChecked, GeneralManager.GetYesCode, "")

      Dim child As List(Of Standard3.UserLocation) = (From itm As Standard3.UserLocation In lstLocation Where itm.Parent_ID = obj.Code Select itm).ToList()
      lst.AddRange(child)

      i = i + 1
    End While

  End Sub

  Protected Sub treAccess_TreeNodePopulate(sender As Object, e As TreeNodeEventArgs)
    Dim tvUserLocation As TreeView
    If (frmUser.CurrentMode = FormViewMode.Edit) Then
      tvUserLocation = CType(frmUser.FindControl("tvUserLocationUpdate"), TreeView)
    Else
      tvUserLocation = CType(frmUser.FindControl("tvUserLocation"), TreeView)
    End If
    CreateNode(e.Node, e.Node.Value, tvUserLocation)
  End Sub

  Protected Sub treAccess_TreeNodeCollapsed(sender As Object, e As TreeNodeEventArgs)
    ViewState.Remove("currentNodeLocation")
  End Sub

  Protected Sub treAccess_TreeNodeExpanded(sender As Object, e As TreeNodeEventArgs)
    ViewState("currentNodeLocation") = e.Node.Value
  End Sub


#End Region



#Region "User Company Grid"

  Protected Sub ddlCompanyAll_SelectedIndexChanged()
    Dim ddlCompanyAll As DropDownList = CType(frmUser.FindControl("ddlCompanyAll"), DropDownList)
    Dim trUserCompanyAll As HtmlControl = CType(frmUser.FindControl("trUserCompanyAll"), HtmlControl)
    Dim trUserCompany As HtmlControl = CType(frmUser.FindControl("trUserCompany"), HtmlControl)

    If ddlCompanyAll.SelectedValue = GeneralManager.GetYesCode Then
      trUserCompany.Visible = False
      Dim objList As List(Of Standard3.UserCompany) = ViewState("UserCompanyDetail")
      objList = New List(Of Standard3.UserCompany)()
      objList.Add(New Standard3.UserCompany) 'insert empty row
      ViewState("UserCompanyDetail") = objList

    Else
      trUserCompany.Visible = True
    End If

  End Sub

  Protected Sub RefreshDetailCompany(Optional ByVal rEditIndex As Integer = -1)
    Dim gvw As GridView = frmUser.FindControl("trUserCompany").FindControl("gvwUserCompany")
    If rEditIndex = -2 Then rEditIndex = ViewState("UserCompanyDetail").Count - 1
    gvw.EditIndex = rEditIndex
    gvw.DataSource = ViewState("UserCompanyDetail")
    gvw.DataBind()
  End Sub

  Protected Sub btnDetailAddNewCompany_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailCompany(-2)
  End Sub

  Protected Sub btnDetailEditCompany_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailCompany(Val(CType(sender, Button).CommandArgument))
  End Sub

  Protected Sub btnDetailDeleteCompany_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

    Dim objList As List(Of Standard3.UserCompany) = ViewState("UserCompanyDetail")
    objList.RemoveAt(intRowIndex)

    Call RefreshDetailCompany()
  End Sub

  Protected Sub SaveDetailCompany(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
    Dim ddlUserCompany As DropDownList = CType(rObjRow.FindControl("ddlUserCompany"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(rObjRow.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(rObjRow.FindControl("txtActiveUntil"), TextBox)

    Dim objList As List(Of Standard3.UserCompany) = ViewState("UserCompanyDetail")
    Dim objDetail As Standard3.UserCompany = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

    objDetail.Code = ddlUserCompany.SelectedValue
    objDetail.Description = ddlUserCompany.SelectedItem.Text
    objDetail.Active_From = txtActiveFrom.Text
    objDetail.Active_Until = txtActiveUntil.Text

    If rBlnAddNew Then 'add empty item for new record
      objList.Add(New Standard3.UserCompany())
    End If

    Call RefreshDetailCompany()
  End Sub

  Protected Sub btnDetailAddCompany_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserCompany").FindControl("gvwUserCompany")
    Call SaveDetailCompany(gvw.Rows(gvw.EditIndex), True)
  End Sub

  Protected Sub btnDetailUpdateCompany_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trUserCompany").FindControl("gvwUserCompany")
    Call SaveDetailCompany(gvw.Rows(gvw.EditIndex), False)
  End Sub

  Protected Sub btnDetailCancelCompany_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDetailCompany()
  End Sub

  Protected Sub gvwUserCompany_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

    Dim gvw As GridView = CType(sender, GridView)
    Dim intLastRowIndex = gvw.DataSource.Count - 1
    Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
    Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
    Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)
    Dim objItem As Standard3.UserCompany = CType(e.Row.DataItem, Standard3.UserCompany)

    e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

    If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
      Dim btnAdd As Button = CType(e.Row.FindControl("btnAdd"), Button)
      Dim btnUpdate As Button = CType(e.Row.FindControl("btnUpdate"), Button)
      btnAdd.Visible = blnEditLastRow
      btnUpdate.Visible = Not blnEditLastRow
    Else 'static row
      Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
      Dim btnDelete As Button = CType(e.Row.FindControl("btnDelete"), Button)
      btnEdit.CommandArgument = e.Row.RowIndex.ToString()
      btnEdit.Visible = Not blnOnlyOneRecord
      btnDelete.CommandArgument = e.Row.RowIndex.ToString()
      btnDelete.Visible = Not blnOnlyOneRecord
    End If

  End Sub

  Protected Sub ddlCompanyAll_DataBound(sender As Object, e As EventArgs)
    Dim ddl As DropDownList = CType(sender, DropDownList)
    Dim t As String = Request.Params("t")

    If frmUser.CurrentMode = FormViewMode.Edit Then
      Dim hdn As HiddenField = CType(ddl.Parent.FindControl("hdn" & ddl.ID), HiddenField)
      If hdn Is Nothing Then
        If ddl.Items.Count > 0 Then
          If Not ddl.Items.FindByValue(GeneralManager.GetNoCode) Is Nothing Then
            ddl.Items.FindByValue(GeneralManager.GetNoCode).Selected = True
          End If
        End If
      Else
        If ddl.Items.Count > 0 Then
          If Not ddl.Items.FindByValue(hdn.Value) Is Nothing Then
            ddl.Items.FindByValue(hdn.Value).Selected = True
          Else
            ddl.Items.Add(New ListItem(hdn.Value, hdn.Value))
            ddl.SelectedIndex = ddl.Items.Count - 1
          End If
        Else
          ddl.Items.Add(New ListItem(hdn.Value, hdn.Value))
          ddl.SelectedIndex = ddl.Items.Count - 1
        End If
      End If

    Else
      If ddl.Items.Count > 0 Then
        If Not ddl.Items.FindByValue(GeneralManager.GetNoCode) Is Nothing Then
          ddl.Items.FindByValue(GeneralManager.GetNoCode).Selected = True
        End If
      End If
    End If
  End Sub


  Protected Function GetUserCompanies() As List(Of Standard3.UserCompany)
    Dim lst As List(Of Standard3.UserCompany) = ViewState("UserCompanyDetail")
    If lst.Count > 0 Then lst = lst.GetRange(0, lst.Count - 1)
    Return lst
  End Function

#End Region


  Protected Sub ddl_DataBound(sender As Object, e As EventArgs)
    Dim ddl As DropDownList = CType(sender, DropDownList)
    Dim t As String = Request.Params("t")

    If frmUser.CurrentMode = FormViewMode.Edit Then
      Dim hdn As HiddenField = CType(ddl.Parent.FindControl("hdn" & ddl.ID), HiddenField)
      If hdn Is Nothing Then
        GeneralManager.AddBlankDropDown(ddl, ddl.SelectedValue)
      Else
        Try
          GeneralManager.AddBlankDropDown(ddl, hdn.Value)
        Catch ex As Exception
          ddl.Items.Add(New ListItem(hdn.Value, hdn.Value))
          ddl.SelectedIndex = ddl.Items.Count - 1
        End Try
      End If

    Else
      GeneralManager.AddBlankDropDown(ddl, String.Empty)
    End If
  End Sub





End Class


