Imports System.IO
Imports System.Collections.Generic
Imports System.Linq

Partial Class ICTSUserEntry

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
          'dtsCopyUserList.DataBind()
          lstCopyUser.DataBind()
        End If
        StandardLockingManager.SetEnableDisableMenu(Me.Master, False)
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
      Dim lblUserID As Label = CType(frmUser.FindControl("lblUserID"), Label)
      Dim lblUserName As Label = CType(frmUser.FindControl("lblUserName"), Label)
      Dim lblEmail As Label = CType(frmUser.FindControl("lblEmail"), Label)
      Dim lblEmployeeID As Label = CType(frmUser.FindControl("lblEmployeeID"), Label)
      Dim lblStatus As Label = CType(frmUser.FindControl("lblStatus"), Label)
      Dim lblDescription As Label = CType(frmUser.FindControl("lblDescription"), Label)
      Dim lblActiveFrom As Label = CType(frmUser.FindControl("lblActiveFrom"), Label)
      Dim lblActiveUntil As Label = CType(frmUser.FindControl("lblActiveUntil"), Label)
      Dim lblPhoneNo As Label = CType(frmUser.FindControl("lblPhoneNo"), Label)
      Dim lblMobile As Label = CType(frmUser.FindControl("lblMobile"), Label)
      Dim lblUserType As Label = CType(frmUser.FindControl("trUserType").FindControl("lblUserType"), Label)
      Dim lblDepartment As Label = CType(frmUser.FindControl("lblDepartment"), Label)
      Dim lblDepartmentGroup As Label = CType(frmUser.FindControl("lblDepartmentGroup"), Label)
      Dim lblSupervisor As Label = CType(frmUser.FindControl("lblSupervisor"), Label)
            Dim lblUserGroup As Label = CType(frmUser.FindControl("trUserGrp").FindControl("lblUserGroup"), Label)
            Dim lblInsuredEntity As Label = CType(frmUser.FindControl("trInsuredEntity").FindControl("lblInsuredEntity"), Label)
      Dim lblClassOfInsurance As Label = CType(frmUser.FindControl("trClassOfInsurance").FindControl("lblClassOfInsurance"), Label)
      Dim lblUserDepartment As Label = CType(frmUser.FindControl("lblUserDepartment"), Label)
      Dim lblEffectiveDate As Label = CType(frmUser.FindControl("lblEffectiveDate"), Label)
      Dim lblRemarks As Label = CType(frmUser.FindControl("lblRemarks"), Label)

      Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
      Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
      Dim btnCloseUser As Button = CType(frmUser.FindControl("btnCloseUser"), Button)
      Dim btnHelp As Button = CType(frmUser.FindControl("btnHelp"), Button)

      Dim rfvUserName As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserName"), RequiredFieldValidator)
      Dim rfvUserType As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserType"), RequiredFieldValidator)
      Dim rfvDepartment As RequiredFieldValidator = CType(frmUser.FindControl("rfvDepartment"), RequiredFieldValidator)
      Dim rfvEmail As RequiredFieldValidator = CType(frmUser.FindControl("rfvEmail"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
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

      If btnSaveUser IsNot Nothing Then btnSaveUser.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSaveUser, Nothing) + ";")

      lblUserID.Text = Resources.ICTSCaption.UserID
      lblUserName.Text = Resources.ICTSCaption.UserName
      lblEmail.Text = Resources.ICTSCaption.Email
      lblEmployeeID.Text = Resources.ICTSCaption.EmployeeID
      lblPhoneNo.Text = Resources.ICTSCaption.PhoneNo
      lblMobile.Text = Resources.ICTSCaption.MobileNo
      lblStatus.Text = Resources.Caption.Status
      lblDescription.Text = Resources.ICTSCaption.Description
      lblUserType.Text = Resources.ICTSCaption.UserType
      'lblDepartment.Text = Resources.ICTSCaption.Department
      'lblSupervisor.Text = Resources.ICTSCaption.Supervisor
      'lblDepartmentGroup.Text = Resources.ICTSCaption.DepartmentGroup
      lblUserGroup.Text = Resources.ICTSCaption.UserGroup
      lblClassOfInsurance.Text = Resources.ICTSCaption.ClassOfInsurance
      'lblInsuredEntity.Text = Resources.ICTSCaption.InsuredEntity
      lblActiveFrom.Text = Resources.ICTSCaption.ActiveFrom
      lblActiveUntil.Text = Resources.ICTSCaption.ActiveUntil
      lblUserDepartment.Text = Resources.ICTSCaption.UserDepartment
      If lblEffectiveDate IsNot Nothing Then lblEffectiveDate.Text = Resources.Caption.RequestEffectiveDate
      If lblRemarks IsNot Nothing Then lblRemarks.Text = Resources.Caption.ReasonForSystemAccessRequest

      btnSaveUser.Text = Resources.Caption.ButtonSaveAsDraft
      btnCloseUser.Text = Resources.Caption.ButtonClose
      btnSubmit.Text = Resources.Caption.ButtonSubmit
      btnHelp.Text = Resources.Caption.ButtonHelp

      If btnSubmit IsNot Nothing Then btnSubmit.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSubmit, Nothing) + ";")

      rfvUserName.ErrorMessage = Resources.ICTSMessage.UserNameRequired
      rfvEmail.ErrorMessage = Resources.ICTSMessage.EmailRequired
      revEmail.ErrorMessage = Resources.ICTSMessage.InvalidEmail
      rfvUserType.ErrorMessage = Resources.ICTSMessage.UserTypeRequired
      revRemarks.ErrorMessage = Resources.Message.InvalidRemarks
      'rfvDepartment.ErrorMessage = Resources.ICTSMessage.DepartmentRequired
      cvActiveFrom.ErrorMessage = Resources.ICTSMessage.InvalidActiveFrom
      cvActiveUntil.ErrorMessage = Resources.ICTSMessage.InvalidActiveUntil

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
        Dim lblSameAccess As Label = CType(frmUser.FindControl("lblSameAccess"), Label)

        '--- Set Language
        rfvUserID.ErrorMessage = Resources.ICTSMessage.UserIDRequired
        revUserID.ErrorMessage = Resources.ICTSMessage.InvalidUserID
        lblAuto.Text = Resources.Caption.AutoNum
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
    Dim lstUserGroup As New List(Of ICTS.UserGroup)
    Dim lstDepartment As New List(Of ICTS.Department)
    Dim lstDepartmentGroup As New List(Of ICTS.DepartmentGroup)
    Dim lstInsuredEntity As New List(Of ICTS.InsuredEntity)
    Dim lstLocation As New List(Of ICTS.Location)

    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim cexActiveFrom As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveFrom"), AjaxControlToolkit.CalendarExtender)
    Dim cexActiveUntil As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveUntil"), AjaxControlToolkit.CalendarExtender)
    Dim cexEffectiveDate As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexEffectiveDate"), AjaxControlToolkit.CalendarExtender)
    cexEffectiveDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexActiveFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
        cexActiveUntil.Format = GeneralManager.GetDateTimeEntryFormatConfig

        Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)

        If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim objUser As ICTS = CType(frmUser.DataItem(), ICTS)

      lstUserGroup = objUser.UserGroupList
      lstDepartment = objUser.DepartmentList
      lstDepartmentGroup = objUser.DepartmentGroupList
      lstInsuredEntity = objUser.InsuredEntityList
      lstLocation = objUser.LocationList

      'ddlDepartment_SelectedIndexChanged(Nothing, Nothing)
      ddlUserType_SelectedIndexChanged(Nothing, Nothing)

      SetClassesOfInsurance(objUser.ClassOfInsuranceList)
      'SetDepartmentGroups(objUser.DepartmentGroupList)

      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

      SetLimitedAdminAccess()
      If txtEffectiveDate.Text = "" Then
        txtEffectiveDate.Text = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
        txtEffectiveTime.Text = "09:00"
      End If
      Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
      Dim udcRequestStatus As controls_RequestStatus = CType(frmUser.FindControl("udcRequestStatus"), controls_RequestStatus)
      udcRequestStatus.Request_SysNo = txtRequestID.Text
      udcRequestStatus.Request_Category = "SYSTEM"

            If String.IsNullOrEmpty(txtActiveUntil.Text.ToString()) Then
                Dim trActiveFromUntil As HtmlTableRow = CType(frmUser.FindControl("trActiveFromUntil"), HtmlTableRow)
                trActiveFromUntil.Attributes.Add("style", "display:none")
            End If
        Else '--- NEW

      lstUserGroup = New List(Of ICTS.UserGroup)()

      '--- Control Declarations
      Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
      Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
      Dim lblAuto As Label = CType(frmUser.FindControl("lblAuto"), Label)
      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
      Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
      Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
      Dim revEmployeeID As RegularExpressionValidator = CType(frmUser.FindControl("revEmployeeID"), RegularExpressionValidator)
      Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)
      Dim txtOrgStructDept As HiddenField = CType(frmUser.FindControl("txtOrgStructDept"), HiddenField)

      '--- Set expression
      revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
      revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig


      If (GeneralManager.GetIsAutoNumberUserHeadConfig) Then
        txtUserID.CssClass = "cssTextBoxReadOnly"
        txtUserID.ReadOnly = True
        rfvUserID.Enabled = False
        lblAuto.Visible = True
      End If

      Dim objMessage As New MessageObject
      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
      txtCompanyCode.Value = ICTSManager.GetCurrentCompanyCode(Request.QueryString("t"), objMessage)
      If Not Page.IsPostBack Then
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

    'lstUserGroup.Add(New ICTS.UserGroup) 'insert empty row
    ViewState("UserGroupDetail") = lstUserGroup
    ' Call RefreshDetail()
    Call gvwUserGroupSelected_Bind()
    Call gvwUserGroup_Bind()

    ViewState("DeptGroupDetail") = lstDepartmentGroup

    lstDepartment.Add(New ICTS.Department) 'insert empty row
    ViewState("DeptDetail") = lstDepartment
    Call RefreshDeptDetail()

    ViewState("LocationDetail") = lstLocation

    lstInsuredEntity.Add(New ICTS.InsuredEntity)
    ViewState("InsuredEntityDetail") = lstInsuredEntity
    Call BindInsuredEntityDetail()

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmUser_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUser.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim ddlDepartment As DropDownList = CType(frmUser.FindControl("ddlDepartment"), DropDownList)
    Dim ddlSupervisor As DropDownList = CType(frmUser.FindControl("ddlSupervisor"), DropDownList)
    Dim ddlUserType As DropDownList = CType(frmUser.FindControl("trUserType").FindControl("ddlUserType"), DropDownList)
    Dim objMessage As MessageObject = New MessageObject()

    If GetUserGroups().Count() < 1 Then
      ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.UserGroupRequired, "Please select User Group information"), "W")
      e.Cancel = True
    End If

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = ICTSDB.GetCurrentCompanyCode(Request.QueryString("t"), objMessage) 'GeneralManager.GetCurrentCompanyCode
    e.Values("Status") = lstStatusCode.SelectedValue
    e.Values("System_Code") = Request.QueryString("t")
    'If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
    e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
    'Else
    'e.Values("Source_Table_Type") = ""
    'End If

    'e.Values("Department_Code") = ddlDepartment.SelectedValue
    'e.Values("Supervisor_ID") = ddlSupervisor.SelectedValue
    e.Values("UserType_Code") = ddlUserType.SelectedValue
    e.Values("UserGroupList") = GetUserGroups()
    e.Values("ClassOfInsuranceList") = GetClassesOfInsurance()
    e.Values("InsuredEntityList") = GetInsuredEntities()
    e.Values("LocationList") = GetLocations()
    e.Values("DepartmentList") = GetDepartments()
    e.Values("DepartmentGroupList") = GetDepartmentGroups()

    Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)

    If lstCopyUser.SelectedValue <> "" Then
      Dim objCopyUser As ICTS = ICTSManager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
      e.Values("UserType_Code") = objCopyUser.UserType_Code
      e.Values("UserGroupList") = objCopyUser.UserGroupList
      e.Values("ClassOfInsuranceList") = objCopyUser.ClassOfInsuranceList
      e.Values("InsuredEntityList") = objCopyUser.InsuredEntityList
      e.Values("LocationList") = objCopyUser.LocationList
      'e.Values("DepartmentGroupList") = objCopyUser.DepartmentGroupList
    End If
  End Sub

  Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUser.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    'Dim ddlDepartment As DropDownList = CType(frmUser.FindControl("ddlDepartment"), DropDownList)
    'Dim ddlSupervisor As DropDownList = CType(frmUser.FindControl("ddlSupervisor"), DropDownList)
    Dim ddlUserType As DropDownList = CType(frmUser.FindControl("trUserType").FindControl("ddlUserType"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Status") = lstStatusCode.SelectedValue
    e.NewValues("System_Code") = Request.QueryString("t")
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.NewValues("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.NewValues("Source_Table_Type") = ""
    End If

    'e.NewValues("Department_Code") = ddlDepartment.SelectedValue
    'e.NewValues("Supervisor_ID") = ddlSupervisor.SelectedValue
    e.NewValues("UserType_Code") = ddlUserType.SelectedValue
    e.NewValues("UserGroupList") = GetUserGroups()
    e.NewValues("ClassOfInsuranceList") = GetClassesOfInsurance()
    e.NewValues("DepartmentGroupList") = GetDepartmentGroups()
    e.NewValues("InsuredEntityList") = GetInsuredEntities()
    e.NewValues("LocationList") = GetLocations()
    e.NewValues("DepartmentList") = GetDepartments()
    e.NewValues("DepartmentGroupList") = GetDepartmentGroups()

  End Sub

  Protected Sub frmUser_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmUser.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmUser.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("System_Code") = Request.QueryString("t")
    e.Keys("Company_Code") = txtCompanyCode.Value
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
          ApprovalManager.TransferICTSUsers(objSystemAccess, "", objMessage)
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
          ApprovalManager.TransferICTSUsers(objSystemAccess, "", objMessage)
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

  Protected Sub dtsInsuredEntityList_Selecting(ByVal sender As Object, ByVal e As ObjectDataSourceSelectingEventArgs) Handles dtsInsuredEntityList.Selecting
    e.InputParameters("rStrFilterValue") = GeneralManager.GetUAMSiteName()
  End Sub

  'Protected Sub dtsLocationList_Selecting(ByVal sender As Object, ByVal e As ObjectDataSourceSelectingEventArgs) Handles dtsLocationList.Selecting
  '  e.InputParameters("rStrFilterValue") = GeneralManager.GetUAMSiteName()
  'End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseUser_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewUser_Click()
    Response.Redirect("ICTSUserEntry.aspx?t=" & Request.QueryString("t"))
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

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    Response.Redirect("StandardUserAudit.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnCopyProfile_Click()

    'Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    'Response.Redirect("StandardUserCopyProfile.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnReactivateUser_Click()

    Dim objMessage As MessageObject = Nothing
    Dim objUser As ICTS = New ICTS()
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    objUser = ICTSManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)

    objUser.System_Code = Request.QueryString("t")
    objUser.User_ID = txtUserID.Text
    objUser.Status = GeneralManager.GetStatusActive
    objUser.Company_Code = ICTSManager.GetCurrentCompanyCode(Request.QueryString("t"), objMessage)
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
    'objMessage = ICTSUserManager.UpdateUserStatus(objUser)
    objMessage = ICTSManager.InsertUpdateUser(objUser)

    If (objMessage.MsgCode = "") Then '--- Check For Error    
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      Dim strTransType As String = String.Empty
      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If
      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferICTSUsers(objSystemAccess, "", objMessage)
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
    Dim objUser As ICTS = New ICTS()
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim ddlUserType As DropDownList = CType(frmUser.FindControl("trUserType").FindControl("ddlUserType"), DropDownList)
    Dim ddlSupervisor As DropDownList = CType(frmUser.FindControl("ddlSupervisor"), DropDownList)
    Dim ddlDepartment As DropDownList = CType(frmUser.FindControl("ddlDepartment"), DropDownList)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    If Request.QueryString("sourceTable") <> GeneralManager.GetTemporaryTable Then
      Dim objUserTemp As ICTS = New ICTS()
      objUserTemp = ICTSManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
      If Not objUserTemp Is Nothing Then
        If objUserTemp.User_ID <> "" Then
          ShowPopupMessage(Resources.Message.DuplicationRecordTemp, "W")
          Exit Sub
        End If
      End If
    End If
    objUser.System_Code = Request.QueryString("t")
    objUser.User_ID = txtUserID.Text
    objUser.User_Name = txtUserName.Text
    objUser.Email = txtEmail.Text
    objUser.Employee_ID = txtEmployeeID.Text
    objUser.Phone_No = txtPhoneNo.Text
    objUser.UserType_Code = ddlUserType.SelectedValue
    'objUser.Department_Code = ddlDepartment.SelectedValue
    'objUser.Supervisor_ID = ddlSupervisor.SelectedValue
    objUser.Active_From = txtActiveFrom.Text
    objUser.Active_Until = txtActiveUntil.Text
    objUser.Status = GeneralManager.GetStatusInactive
    objUser.Company_Code = ICTSManager.GetCurrentCompanyCode(Request.QueryString("t"), objMessage)
    objUser.Section_ID = UserManager.GetUserObjectProperty().Section_ID
    If txtEffectiveDate.Text <> "" Then
      objUser.Effective_Date = txtEffectiveDate.Text
      objUser.Effective_Time = txtEffectiveTime.Text
    Else
      objUser.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objUser.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
    objUser.Request_Remarks = txtRemarks.Text
    objMessage = ICTSManager.DeleteUser(objUser, False)

    If (objMessage.MsgCode = "") Then '--- Check For Error      
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferICTSUsers(objSystemAccess, "", objMessage)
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
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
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
    Dim objUser As ICTS = New ICTS()
    objUser.System_Code = Request.QueryString("t")
    objUser.User_ID = txtUserID.Text
    objUser.User_Name = txtUserName.Text
    objUser.Email = txtEmail.Text
    objUser.Employee_ID = txtEmployeeID.Text
    objUser.Phone_No = txtPhoneNo.Text
    objUser.Active_From = txtActiveFrom.Text
    objUser.Active_Until = txtActiveUntil.Text
    objUser.Status = lstStatusCode.SelectedValue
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
    ' objMessage = ICTSManager.AcknowledgeUser(objUser)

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
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobile As TextBox = CType(frmUser.FindControl("txtMobile"), TextBox)
    Dim txtDescription As TextBox = CType(frmUser.FindControl("txtDescription"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim ddlUserType As DropDownList = CType(frmUser.FindControl("trUserType").FindControl("ddlUserType"), DropDownList)
    Dim ddlDepartment As DropDownList = CType(frmUser.FindControl("ddlDepartment"), DropDownList)
    Dim ddlSupervisor As DropDownList = CType(frmUser.FindControl("ddlSupervisor"), DropDownList)
    Dim objUser As ICTS = New ICTS()
    Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
    Dim rfvUserType As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserType"), RequiredFieldValidator)
    Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

    'Dim rfvDepartment As RequiredFieldValidator = CType(frmUser.FindControl("rfvDepartment"), RequiredFieldValidator)
    Dim lstDept As List(Of ICTS.Department) = GetDepartments()
    If cvEffectiveDate.IsValid = False Or rfvUserType.IsValid = False Then
      Exit Sub
    End If

    If revRemarks.IsValid = False Then
      Exit Sub
    End If

    If lstDept.Count = 0 Then
      ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.UserDepartmentRequired, "Please select Department information"), "W")
      Exit Sub
    End If

    If GetUserGroups().Count() < 1 Then
      ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.UserGroupRequired, "Please select User Group information"), "W")
      Exit Sub
    End If
        txtActiveUntil.Text = ""
    If CheckDataChanged(objMessage) Then

      objUser.System_Code = Request.QueryString("t")
      objUser.User_ID = txtUserID.Text
      objUser.User_Name = txtUserName.Text
      objUser.Email = txtEmail.Text
      objUser.Employee_ID = txtEmployeeID.Text
      objUser.Phone_No = txtPhoneNo.Text
      objUser.Mobile = txtMobile.Text
      objUser.Description = txtDescription.Text
      objUser.UserType_Code = ddlUserType.SelectedValue
        'objUser.Department_Code = ddlDepartment.SelectedValue
        'objUser.Supervisor_ID = ddlSupervisor.SelectedValue
      objUser.Active_From = txtActiveFrom.Text
      objUser.Active_Until = ""'txtActiveUntil.Text
      objUser.Status = lstStatusCode.SelectedValue
      objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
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

      objUser.UserGroupList = GetUserGroups()
      objUser.InsuredEntityList = GetInsuredEntities()
      objUser.LocationList = GetLocations()
      objUser.ClassOfInsuranceList = GetClassesOfInsurance()
      objUser.DepartmentGroupList = GetDepartmentGroups()
      objUser.DepartmentList = lstDept

      objMessage = ICTSManager.SubmitUser(objUser)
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
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=ICTS_APPROVALFORM" & "&t=" & Request.QueryString("t") & "&para1=" & txtUserID.Text & "&para2=" & txtRequestID.Text & "&para3=" & strPreviousRequestID & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

  Protected Sub btnAccessRights_Click()
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Response.Redirect("StandardAccessControlEntry.aspx?id=" & txtUserID.Text & "&pv1=U&t=" & Request.QueryString("t") & "&sourceTable=" & Request.QueryString("sourceTable") & strTransType)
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
    Dim pnlPhoneNo As Panel = CType(frmUser.FindControl("pnlPhoneNo"), Panel)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)

    Dim objEmployee As Employee

    Dim strUserID As String = ""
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
          If objEmployee IsNot Nothing Then
            txtPhoneNo.Text = objEmployee.Ext_Number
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
      Response.Redirect("ICTSUserBrowse.aspx?t=" & Request.QueryString("t"))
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
    Response.Redirect("ICTSUserEntry.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType)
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

        '  Dim btnDetailAddNew As Button = CType(frmUser.FindControl("btnDetailAddNew"), Button)
        Dim btnAddUserGrp As Button = CType(frmUser.FindControl("btnAddUserGrp"), Button)
        Dim btnAddDepartment As Button = CType(frmUser.FindControl("btnAddDepartment"), Button)
    Dim btnInsuredEntityAddNew As Button = CType(frmUser.FindControl("btnInsuredEntityAddNew"), Button)
    Dim gvwDepartment As GridView = CType(frmUser.FindControl("trDepartment").FindControl("gvwDepartment"), GridView)
        'Dim gvwDetail As GridView = CType(frmUser.FindControl("trUserGrp").FindControl("gvwDetail"), GridView)
        Dim gvwInsuredEntity As GridView = CType(frmUser.FindControl("trInsuredEntity").FindControl("gvwInsuredEntity"), GridView)
    Dim chkClassOfInsurance As CheckBoxList = CType(frmUser.FindControl("chkClassOfInsurance"), CheckBoxList)
    Dim divClassOfInsurance As HtmlContainerControl = CType(frmUser.FindControl("divClassOfInsurance"), HtmlContainerControl)

    divClassOfInsurance.Visible = rBlnValue
        btnAddUserGrp.Enabled = rBlnValue
        btnAddDepartment.Enabled = rBlnValue
    btnInsuredEntityAddNew.Enabled = rBlnValue
    gvwDepartment.Enabled = rBlnValue
        'gvwDetail.Enabled = rBlnValue
        gvwInsuredEntity.Enabled = rBlnValue
    chkClassOfInsurance.Enabled = rBlnValue
        btnAddUserGrp.CssClass = IIf(btnAddUserGrp.Enabled, "cssButton", "cssButtonDisabled")

        Dim gvwUserGroupSelected As GridView = CType(frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected"), GridView)
        gvwUserGroupSelected.Enabled = rBlnValue

        For i = 0 To gvwUserGroupSelected.Rows.Count - 1
            Dim btnUserGroupSelectedDelete As Button = CType(gvwUserGroupSelected.Rows(i).Cells(2).FindControl("btnUserGroupSelectedDelete"), Button)

            btnUserGroupSelectedDelete.Enabled = rBlnValue
            btnUserGroupSelectedDelete.CssClass = IIf(btnUserGroupSelectedDelete.Enabled, "cssButton", "cssButtonDisabled")
        Next


        btnAddDepartment.CssClass = IIf(btnAddDepartment.Enabled, "cssButton", "cssButtonDisabled")
    btnInsuredEntityAddNew.CssClass = IIf(btnInsuredEntityAddNew.Enabled, "cssButton", "cssButtonDisabled")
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
    StandardLockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    StandardLockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
        CheckRestriction_EditMode_AllButton()

        Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
        Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)

        txtActiveFrom.Attributes.Add("BackupColor", txtActiveFrom.BackColor.Name)
        txtActiveFrom.BackColor = Drawing.Color.LightGray
        txtActiveFrom.Attributes.Add("BackupReadOnly", txtActiveFrom.ReadOnly)
        txtActiveFrom.ReadOnly = True

        txtActiveUntil.Attributes.Add("BackupColor", txtActiveFrom.BackColor.Name)
        txtActiveUntil.BackColor = Drawing.Color.LightGray
        txtActiveUntil.Attributes.Add("BackupReadOnly", txtActiveFrom.ReadOnly)
        txtActiveUntil.ReadOnly = True

        Dim cexActiveFrom As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveFrom"), AjaxControlToolkit.CalendarExtender)
        cexActiveFrom.Enabled = False

        Dim cexActiveUntil As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveUntil"), AjaxControlToolkit.CalendarExtender)
        cexActiveUntil.Enabled = False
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
    btnAccessRight.Visible = Not rBlnTempTable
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
    Dim objUser As ICTS = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobile As TextBox = CType(frmUser.FindControl("txtMobile"), TextBox)
    Dim txtDescription As TextBox = CType(frmUser.FindControl("txtDescription"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim ddlUserType As DropDownList = CType(frmUser.FindControl("ddlUserType"), DropDownList)
    Dim ddlDepartment As DropDownList = CType(frmUser.FindControl("ddlDepartment"), DropDownList)
    Dim ddlSupervisor As DropDownList = CType(frmUser.FindControl("ddlSupervisor"), DropDownList)

    Dim lblUserNameValueChanged As Label = CType(frmUser.FindControl("lblUserNameValueChanged"), Label)
    Dim lblEmailValueChanged As Label = CType(frmUser.FindControl("lblEmailValueChanged"), Label)
    Dim lblDescriptionValueChanged As Label = CType(frmUser.FindControl("lblDescriptionValueChanged"), Label)
    Dim lblActiveFromValueChanged As Label = CType(frmUser.FindControl("lblActiveFromValueChanged"), Label)
    Dim lblActiveUntilValueChanged As Label = CType(frmUser.FindControl("lblActiveUntilValueChanged"), Label)
    Dim lblStatusValueChanged As Label = CType(frmUser.FindControl("lblStatusValueChanged"), Label)
    Dim lblEmployeeIDValueChanged As Label = CType(frmUser.FindControl("lblEmployeeIDValueChanged"), Label)
    Dim lblEffectiveDateValueChanged As Label = CType(frmUser.FindControl("lblEffectiveDateValueChanged"), Label)
    Dim lblPhoneNoValueChanged As Label = CType(frmUser.FindControl("lblPhoneNoValueChanged"), Label)
    Dim lblMobileValueChanged As Label = CType(frmUser.FindControl("lblMobileValueChanged"), Label)
    Dim lblUserTypeValueChanged As Label = CType(frmUser.FindControl("trUserType").FindControl("lblUserTypeValueChanged"), Label)
    Dim lblDepartmentValueChanged As Label = CType(frmUser.FindControl("lblDepartmentValueChanged"), Label)
    Dim lblSupervisorValueChanged As Label = CType(frmUser.FindControl("lblSupervisorValueChanged"), Label)

    Dim objApproval As Approval
    objUser = ICTSManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)
    objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Text, objMessage)
    If objUser IsNot Nothing Then
      If Not objApproval Is Nothing Then
        If objApproval.Request_Type = GeneralManager.GetRequestNew Then
          lblUserNameValueChanged.CssClass = "cssLabelOK"
          lblEmailValueChanged.CssClass = "cssLabelOK"
          lblSupervisorValueChanged.CssClass = "cssLabelOK"
          lblDepartmentValueChanged.CssClass = "cssLabelOK"
          lblUserTypeValueChanged.CssClass = "cssLabelOK"
          lblMobileValueChanged.CssClass = "cssLabelOK"
          lblDescriptionValueChanged.CssClass = "cssLabelOK"
          lblPhoneNoValueChanged.CssClass = "cssLabelOK"
          lblStatusValueChanged.CssClass = "cssLabelOK"
          lblActiveFromValueChanged.CssClass = "cssLabelOK"
          lblActiveUntilValueChanged.CssClass = "cssLabelOK"
          lblEmployeeIDValueChanged.CssClass = "cssLabelOK"
        Else
          lblUserNameValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.User_Name
          lblEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Email
          lblPhoneNoValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Phone_No
          lblMobileValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Mobile
          If lstStatusCode.Items.FindByValue(objUser.Status) Is Nothing Then
            lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
          Else
            lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstStatusCode.Items.FindByValue(objUser.Status).Text
          End If
          lblActiveFromValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Active_From
          lblActiveUntilValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Active_Until
          lblEmployeeIDValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Employee_ID
          lblUserTypeValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.UserType_Desc
          'lblSupervisorValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Supervisor_ID
          'lblDepartmentValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Department_Desc
          lblDescriptionValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Description
        End If
      End If

      If objUser.User_Name <> txtUserName.Text Then
        lblUserNameValueChanged.Visible = True
      End If
      If objUser.Email <> txtEmail.Text Then
        lblEmailValueChanged.Visible = True
      End If
      If objUser.Phone_No <> txtPhoneNo.Text Then
        lblPhoneNoValueChanged.Visible = True
      End If
      If objUser.Mobile <> txtMobile.Text Then
        lblMobileValueChanged.Visible = True
      End If
      If objUser.Status <> lstStatusCode.SelectedValue Then
        lblStatusValueChanged.Visible = True
      End If
      If objUser.Description <> txtDescription.Text Then
        lblDescriptionValueChanged.Visible = True
      End If
      If objUser.Active_From <> txtActiveFrom.Text Then
        lblActiveFromValueChanged.Visible = True
      End If
      If objUser.Active_Until <> txtActiveUntil.Text Then
        lblActiveUntilValueChanged.Visible = True
      End If
      If txtEmployeeID.Text <> objUser.Employee_ID Then
        lblEmployeeIDValueChanged.Visible = True
      End If
      If txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> "" Then
        lblEffectiveDateValueChanged.Visible = True
      End If
      If objUser.UserType_Code <> ddlUserType.SelectedValue Then
        lblUserTypeValueChanged.Visible = True
      End If
      'If objUser.Supervisor_ID <> ddlSupervisor.SelectedValue Then
      '  lblSupervisorValueChanged.Visible = True
      'End If
      'If objUser.Department_Code <> ddlDepartment.SelectedValue Then
      '  lblDepartmentValueChanged.Visible = True
      'End If
    Else
      If txtUserName.Text <> "" Then lblUserNameValueChanged.Visible = True
      If txtEmail.Text <> "" Then lblEmailValueChanged.Visible = True
      If txtMobile.Text <> "" Then lblMobileValueChanged.Visible = True
      If txtDescription.Text <> "" Then lblDescriptionValueChanged.Visible = True
      lblStatusValueChanged.Visible = True
      If txtActiveFrom.Text <> "" Then lblActiveFromValueChanged.Visible = True
      If txtActiveUntil.Text <> "" Then lblActiveUntilValueChanged.Visible = True
      If txtEmployeeID.Text <> "" Then
        lblEmployeeIDValueChanged.Visible = True
      End If
      If txtPhoneNo.Text <> "" Then
        lblPhoneNoValueChanged.Visible = True
      End If
      If txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> "" Then
        lblEffectiveDateValueChanged.Visible = True
      End If
      'If ddlDepartment.SelectedValue <> "" Then lblDepartmentValueChanged.Visible = True
      'If ddlSupervisor.SelectedValue <> "" Then lblSupervisorValueChanged.Visible = True
      If ddlUserType.SelectedValue <> "" Then lblUserTypeValueChanged.Visible = True
      If objApproval.Request_Type = GeneralManager.GetRequestNew Then
        lblUserNameValueChanged.CssClass = "cssLabelOK"
        lblEmailValueChanged.CssClass = "cssLabelOK"
        'lblSupervisorValueChanged.CssClass = "cssLabelOK"
        'lblDepartmentValueChanged.CssClass = "cssLabelOK"
        lblUserTypeValueChanged.CssClass = "cssLabelOK"
        lblMobileValueChanged.CssClass = "cssLabelOK"
        lblDescriptionValueChanged.CssClass = "cssLabelOK"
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
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
    Dim blnLimitedAdmin As Boolean = False
    Dim blnAllModules As Boolean = False
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject

    If StandardUserManager.GetUserGroup(Request.QueryString("t"), "", txtUserID.Text, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Then
      blnLimitedAdmin = True
    End If
    If StandardUserManager.GetUserGroup(Request.QueryString("t"), "", txtUserID.Text, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Then
      blnAllModules = True
    End If
    If StandardUserManager.GetUserGroup(Request.QueryString("t"), "", txtUserID.Text, "MANAGER", objMessage) IsNot Nothing Then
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
        If btnResetPassword IsNot Nothing And txtUserID.Text <> GeneralManager.GetCurrentUserID Then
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
    ddlUserType_SelectedIndexChanged(Nothing, Nothing)

        'Dim trUserGroup As HtmlControl = CType(frmUser.FindControl("trUserGroup"), HtmlControl)
        'trUserGroup.Visible = Not IsCopyUser()

        Dim trUserType As HtmlControl = CType(frmUser.FindControl("trUserType"), HtmlControl)
    'trUserType.Visible = Not IsCopyUser()

    Dim objMessage As MessageObject = New MessageObject
    Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
    'Dim ddlDepartment As DropDownList = CType(frmUser.FindControl("ddlDepartment"), DropDownList)
    'Dim chkDepartmentGroup As CheckBoxList = CType(frmUser.FindControl("chkDepartmentGroup"), CheckBoxList)

    Dim objCopyUser As ICTS = ICTSManager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
    If objCopyUser IsNot Nothing Then
      'ddlDepartment.SelectedValue = objCopyUser.Department_Code
      'ddlDepartment_SelectedIndexChanged(ddlDepartment, Nothing)

      objCopyUser.DepartmentGroupList.Add(New ICTS.DepartmentGroup)
      ViewState("DeptGroupDetail") = objCopyUser.DepartmentGroupList
      'SetDepartmentGroups()

      objCopyUser.DepartmentList.Add(New ICTS.Department)
      ViewState("DeptDetail") = objCopyUser.DepartmentList

      objCopyUser.UserGroupList.Add(New ICTS.UserGroup())
      ViewState("UserGroupDetail") = objCopyUser.UserGroupList

      ViewState("LocationDetail") = objCopyUser.LocationList

      objCopyUser.InsuredEntityList.Add(New ICTS.InsuredEntity())
      ViewState("InsuredEntityDetail") = objCopyUser.InsuredEntityList

      gvwUserGroupSelected_Bind()
      RefreshDeptDetail()

      Dim ddlUserType As DropDownList = CType(frmUser.FindControl("trUserType").FindControl("ddlUserType"), DropDownList)
      ddlUserType.SelectedValue = objCopyUser.UserType_Code
      ddlUserType_SelectedIndexChanged(Nothing, Nothing)

      SetClassesOfInsurance(objCopyUser.ClassOfInsuranceList)
      BindInsuredEntityDetail()

    End If

    'Dim ddlSupervisor As DropDownList = CType(frmUser.FindControl("ddlSupervisor"), DropDownList)
    'If objCopyUser IsNot Nothing Then
    '  If ddlSupervisor.Items.FindByValue(objCopyUser.Supervisor_ID) IsNot Nothing Then ddlSupervisor.SelectedValue = objCopyUser.Supervisor_ID
    'End If
  End Sub

  Private Sub SaveInitialData()
    'For change validation
    If Not IsPostBack Then
      Dim coll As New NameValueCollection
      coll.Add("User_Name", DataBinder.Eval(frmUser.DataItem, "User_Name"))
      coll.Add("Email", DataBinder.Eval(frmUser.DataItem, "Email"))
      coll.Add("UserType_Code", DataBinder.Eval(frmUser.DataItem, "UserType_Code"))
      coll.Add("Description", DataBinder.Eval(frmUser.DataItem, "Description"))
      coll.Add("Phone_No", DataBinder.Eval(frmUser.DataItem, "Phone_No"))
      coll.Add("Mobile", DataBinder.Eval(frmUser.DataItem, "Mobile"))
      coll.Add("Request_Remarks", DataBinder.Eval(frmUser.DataItem, "Request_Remarks"))
      coll.Add("Active_From", DataBinder.Eval(frmUser.DataItem, "Active_From"))
      coll.Add("Active_Until", DataBinder.Eval(frmUser.DataItem, "Active_Until"))
      coll.Add("Effective_Date", DataBinder.Eval(frmUser.DataItem, "Effective_Date"))
      coll.Add("Effective_Time", DataBinder.Eval(frmUser.DataItem, "Effective_Time"))
      coll.Add("User_Role", String.Empty)
      coll.Add("Department", String.Empty)
      coll.Add("Department_Group", String.Empty)
      coll.Add("InsuredEntityList", String.Empty)
      coll.Add("ClassofInsuranceList", String.Empty)
      Dim objUser As ICTS = CType(frmUser.DataItem(), ICTS)
      If objUser IsNot Nothing Then
        If objUser.UserGroupList IsNot Nothing Then coll.Add("User_Role", String.Join(",", (From obj As ICTS.UserGroup In objUser.UserGroupList Select obj.Code).ToList()))
        If objUser.DepartmentList IsNot Nothing Then coll.Add("Department", String.Join(",", (From obj As ICTS.Department In objUser.DepartmentList Select obj.Department_Code).ToList()))
        If objUser.DepartmentGroupList IsNot Nothing Then coll.Add("Department_Group", String.Join(",", (From obj As ICTS.DepartmentGroup In objUser.DepartmentGroupList Select obj.Code).ToList()))
        If objUser.InsuredEntityList IsNot Nothing Then coll.Add("InsuredEntityList", String.Join(",", (From obj As ICTS.InsuredEntity In objUser.InsuredEntityList Select obj.Code).ToList()))
        If objUser.ClassOfInsuranceList IsNot Nothing Then coll.Add("ClassofInsuranceList", String.Join(",", (From obj As ICTS.ClassOfInsurance In objUser.ClassOfInsuranceList Select obj.Code).ToList()))
      Else
        coll.Add("User_Role", String.Empty)
        coll.Add("Department", String.Empty)
        coll.Add("Department_Group", String.Empty)
        coll.Add("InsuredEntityList", String.Empty)
        coll.Add("ClassofInsuranceList", String.Empty)
      End If
      OldData = coll
    End If
  End Sub

  Private Function CheckDataChanged(ByRef rObjMessage As MessageObject) As Boolean
    Dim blnChangedData As Boolean = False
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobile As TextBox = CType(frmUser.FindControl("txtMobile"), TextBox)
    Dim ddlUserType As DropDownList = CType(frmUser.FindControl("trUserType").FindControl("ddlUserType"), DropDownList)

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
          String.Compare(OldData("Phone_No"), txtPhoneNo.Text, True) <> 0 Or _
          String.Compare(OldData("Mobile"), txtMobile.Text, True) <> 0 Or _
          String.Compare(OldData("UserType_Code"), ddlUserType.SelectedValue, True) <> 0 Or _
          String.Compare(OldData("Request_Remarks"), txtRemarks.Text, True) <> 0 Then
          blnChangedData = True
        End If
        'Active Date
        If Not blnChangedData Then
          If OldData("Active_From") <> "" And txtActiveUntil.Text <> "" Then
            Dim dtExistingActiveDate As Date = DateTime.Parse(OldData("Active_From") & " " & OldData("Active_Until"))
            Dim dtRequestedActiveDate As Date = DateTime.Parse(txtActiveFrom.Text & " " & txtActiveUntil.Text)
            blnChangedData = DateTime.Compare(dtRequestedActiveDate, dtRequestedActiveDate) > 0
          Else
            If String.Compare(OldData("Active_From"), txtActiveFrom.Text, True) <> 0 Or _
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
            blnChangedData = DateTime.Compare(dtRequestedEffectiveDate, dtExistingEffectiveDate) <> 0
          End If
        End If
        'Role
        If Not blnChangedData Then
          Dim oldUserRole As List(Of String) = OldData("User_Role").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldUserRole.Count <> GetUserGroups().Count Then
            blnChangedData = True
          Else
            For Each obj As ICTS.UserGroup In GetUserGroups()
              If oldUserRole.IndexOf(obj.Code) = -1 Then
                blnChangedData = True
                Exit For
              End If
            Next
          End If
        End If
        'Department
        If Not blnChangedData Then
          Dim oldDepartment As List(Of String) = OldData("Department").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldDepartment.Count <> GetDepartments().Count Then
            blnChangedData = True
          Else
            For Each obj As ICTS.Department In GetDepartments()
              If oldDepartment.IndexOf(obj.Department_Code) = -1 Then
                blnChangedData = True
                Exit For
              End If
            Next
          End If
        End If
        'Department Group
        If Not blnChangedData Then
          Dim oldDeptGroup As List(Of String) = OldData("Department_Group").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldDeptGroup.Count <> GetDepartmentGroups().Count Then
            blnChangedData = True
          Else
            For Each obj As ICTS.DepartmentGroup In GetDepartmentGroups()
              If oldDeptGroup.IndexOf(obj.Code) = -1 Then
                blnChangedData = True
                Exit For
              End If
            Next
          End If
        End If
        If Not blnChangedData Then
          If ddlUserType.SelectedValue = "REP" Or ddlUserType.SelectedValue = "SPV" Then
            'check insured entity if reporter,supervisor
            Dim oldInsuredEntity As List(Of String) = OldData("InsuredEntityList").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
            If oldInsuredEntity.Count <> GetInsuredEntities().Count Then blnChangedData = True
          Else
            'check class of insurance if handler,claim manager, hod, claim head
            Dim oldClassINS As List(Of String) = OldData("ClassofInsuranceList").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
            If oldClassINS.Count <> GetClassesOfInsurance().Count Then blnChangedData = True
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

  Protected Sub ddlUserType_SelectedIndexChanged(sender As Object, e As EventArgs)
    Dim ddl As DropDownList = CType(frmUser.FindControl("trUserType").FindControl("ddlUserType"), DropDownList)
    frmUser.FindControl("trInsuredEntity").Visible = {"REP", "RSV"}.Contains(ddl.SelectedValue.ToUpper()) 'And Not IsCopyUser()
    frmUser.FindControl("trClassOfInsurance").Visible = Not {"REP", "RSV"}.Contains(ddl.SelectedValue.ToUpper())

    'Dim rfvSupervisor As RequiredFieldValidator = CType(frmUser.FindControl("rfvSupervisor"), RequiredFieldValidator)
    'Dim ddlSupervisor As DropDownList = CType(frmUser.FindControl("ddlSupervisor"), DropDownList)
    'rfvSupervisor.Enabled = ddl.SelectedValue = "REP"
    'ddlSupervisor.CssClass = IIf(rfvSupervisor.Enabled, "cssDropdownMandatory", "cssDropdown")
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

    Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim objMessage As MessageObject = Nothing

    Call StandardLockingManager.ExtendLockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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

      objLocking = StandardLockingManager.GetLocking(Request.QueryString("t"), strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call StandardLockingManager.LockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

      Else '--- Reactivate previous locked-record
        If (objLocking.Using_Previous_Session = "Y") Then
          Call SetEnableLockUnlockButton(True)
          If HttpContext.Current.Session("gSessionLogin").LockedStarting_Time = "" Then
            '--- Reactivate previous session
            Call StandardLockingManager.ReactivatePreviousLockRecord(Request.QueryString("t"), objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
          Else
            '--- Continue previous session
            Call StandardLockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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

      Call StandardLockingManager.UnlockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)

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

    If lstStatusCode.SelectedValue <> GeneralManager.GetStatusActive Then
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
    If txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingHODApproval Or _
     txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingAccountApproval Or _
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
        Dim objUser As ICTS
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        objUser = ICTSManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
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
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim txtApprovalStatus As HiddenField = CType(frmUser.FindControl("txtApprovalStatus"), HiddenField)

    If (UserManager.GetIsRestrictedAccess("SDUH007", True)) Or _
      (txtRequestID IsNot Nothing AndAlso Request("sourceTable") = GeneralManager.GetTemporaryTable AndAlso String.IsNullOrEmpty(txtRequestID.Text)) Or _
      (txtApprovalStatus IsNot Nothing AndAlso Request("sourceTable") = GeneralManager.GetTemporaryTable AndAlso txtApprovalStatus.Value = GeneralManager.GetRequestStatusCompleted) Then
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
    'Protected Sub RefreshDetail(Optional ByVal rEditIndex As Integer = -1)
    '  Dim gvw As GridView = frmUser.FindControl("trUserGroup").FindControl("gvwDetail")
    '  If rEditIndex = -2 Then rEditIndex = ViewState("UserGroupDetail").Count - 1
    '  gvw.EditIndex = rEditIndex
    '  gvw.DataSource = ViewState("UserGroupDetail")
    '  gvw.DataBind()
    'End Sub

    'Protected Sub btnDetailAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '      Call RefreshDetail(-2)
    '  End Sub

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
        Dim txtActiveFrom_gvwUserGroup As TextBox = CType(e.Row.FindControl("txtActiveFrom_gvwUserGroup"), TextBox)
        Dim txtActiveUntil_gvwUserGroup As TextBox = CType(e.Row.FindControl("txtActiveUntil_gvwUserGroup"), TextBox)
        'Dim imgActiveFrom_gvwUserGroup As Image = CType(e.Row.FindControl("imgActiveFrom_gvwUserGroup"), Image)
        'Dim imgActiveUntil_gvwUserGroup As Image = CType(e.Row.FindControl("imgActiveUntil_gvwUserGroup"), Image)
        Dim objList As List(Of ICTS.UserGroup) = ViewState("UserGroupDetail")

        gvw.EditIndex = 2
        'gvw.EditIndex = 2
        '  gvw.EditIndex = 3
        If (objList IsNot Nothing) Then
            For Each g As ICTS.UserGroup In objList

                If (txtCode_gvwUserGroup.Value = g.Code) Then
                    'e.Row.Visible = False
                    e.Row.Enabled = False
                    CType(e.Row.Cells(0).FindControl("chkSelect"), CheckBox).Checked = True

                    txtActiveFrom_gvwUserGroup.Text = g.Active_From
                    txtActiveUntil_gvwUserGroup.Text = g.Active_Until
                    'imgActiveFrom_gvwUserGroup.Visible = False
                    'imgActiveUntil_gvwUserGroup.Visible = False
                End If

            Next
        End If

    End Sub

  Protected Sub btnUserGroupOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim objList As New List(Of ICTS.UserGroup)
        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")


        For i = 0 To gvw.Rows.Count - 1

            Dim chkSelect As CheckBox = CType(gvw.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim txtCode_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtCode_gvwUserGroup"), HiddenField)
            Dim txtDescription_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtDescription_gvwUserGroup"), HiddenField)
            Dim txtRemark_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtRemark_gvwUserGroup"), HiddenField)

            Dim txtActiveFrom_gvwUserGroup As TextBox = CType(gvw.Rows(i).Cells(2).FindControl("txtActiveFrom_gvwUserGroup"), TextBox)
            Dim txtActiveUntil_gvwUserGroup As TextBox = CType(gvw.Rows(i).Cells(3).FindControl("txtActiveUntil_gvwUserGroup"), TextBox)

            If chkSelect.Checked = True Then

                Dim objGrp As New ICTS.UserGroup

                objGrp.Code = txtCode_gvwUserGroup.Value
                objGrp.Description = txtDescription_gvwUserGroup.Value
                objGrp.Remark = txtRemark_gvwUserGroup.Value
                objGrp.Active_From = txtActiveFrom_gvwUserGroup.Text
                objGrp.Active_Until = txtActiveUntil_gvwUserGroup.Text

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

        Dim bolActiveFrom As Boolean = False
        Dim bolActiveUntil As Boolean = False

        Dim objList As List(Of ICTS.UserGroup) = ViewState("UserGroupDetail")
        If (objList IsNot Nothing) Then
            For Each g As ICTS.UserGroup In objList

                If Not String.IsNullOrEmpty(g.Active_From) Then
                    bolActiveFrom = True
                End If

                If Not String.IsNullOrEmpty(g.Active_Until) Then
                    bolActiveUntil = True
                End If
            Next
        End If

        gvw.Columns(2).Visible = bolActiveFrom
        gvw.Columns(3).Visible = bolActiveUntil
    End Sub

  Protected Sub gvwUserGroup_Bind()
        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")
        gvw.DataBind()
    End Sub

  Protected Sub btnUserGroupSelectedDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim intRowIndex = CType(CType(sender, Control).NamingContainer, GridViewRow).RowIndex
        Dim objList As List(Of ICTS.UserGroup) = ViewState("UserGroupDetail")
        objList.RemoveAt(intRowIndex)

        ViewState("UserGroupDetail") = objList

        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")
        gvw.DataBind()

        Call gvwUserGroupSelected_Bind()
    End Sub

    'Protected Sub btnDetailEdit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '  Call RefreshDetail(Val(CType(sender, Button).CommandArgument))
    'End Sub

    'Protected Sub btnDetailDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '  Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

    '  Dim objList As List(Of ICTS.UserGroup) = ViewState("UserGroupDetail")
    '  objList.RemoveAt(intRowIndex)

    '  Call RefreshDetail()
    'End Sub

    '  Protected Sub SaveDetail(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
    '  Dim ddlUserGroup As DropDownList = CType(rObjRow.FindControl("ddlUserGroup"), DropDownList)
    '  Dim txtActiveFrom As TextBox = CType(rObjRow.FindControl("txtActiveFrom"), TextBox)
    '  Dim txtActiveUntil As TextBox = CType(rObjRow.FindControl("txtActiveUntil"), TextBox)

    '  Dim objList As List(Of ICTS.UserGroup) = ViewState("UserGroupDetail")
    '  Dim objDetail As ICTS.UserGroup = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

    '  objDetail.Code = ddlUserGroup.SelectedValue
    '  objDetail.Description = ddlUserGroup.SelectedItem.Text
    '  objDetail.Active_From = txtActiveFrom.Text
    '  objDetail.Active_Until = txtActiveUntil.Text

    '  If rBlnAddNew Then 'add empty item for new record
    '    objList.Add(New ICTS.UserGroup())
    '  End If

    '  Call gvwUserGroupSelected_Bind()
    'End Sub

    'Protected Sub btnDetailAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '  If Not IsValid Then Return

    '  Dim gvw As GridView = frmUser.FindControl("trUserGroup").FindControl("gvwDetail")
    '  Call SaveDetail(gvw.Rows(gvw.EditIndex), True)
    'End Sub

    '  Protected Sub btnDetailUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '  If Not IsValid Then Return

    '  Dim gvw As GridView = frmUser.FindControl("trUserGroup").FindControl("gvwDetail")
    '  Call SaveDetail(gvw.Rows(gvw.EditIndex), False)
    'End Sub

    '  Protected Sub btnDetailCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '  Call RefreshDetail()
    'End Sub

    Protected Sub gvwDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

    Dim gvw As GridView = CType(sender, GridView)
    Dim intLastRowIndex = gvw.DataSource.Count - 1
    Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
    Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
    Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)
    Dim objItem As ICTS.UserGroup = CType(e.Row.DataItem, ICTS.UserGroup)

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
    Dim gvw As GridView = CType(frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected"), GridView)

    Dim strButtonIDs As String() = {"btnDeptAdd", "btnDeptUpdate", "btnDeptEdit", "btnDeptDelete"}
    Dim gvwDepartment As GridView = CType(frmUser.FindControl("trDepartment").FindControl("gvwDepartment"), GridView)

    Dim strInsuredEntityButtonIDs As String() = {"btnInsuredEntityAdd", "btnInsuredEntityUpdate", "btnInsuredEntityEdit", "btnInsuredEntityDelete"}
    Dim gvwInsuredEntity As GridView = CType(frmUser.FindControl("trInsuredEntity").FindControl("gvwInsuredEntity"), GridView)

    For Each row As GridViewRow In gvw.Rows
      For Each strID As String In strIDs
        Dim btn As Button = CType(row.FindControl(strID), Button)

        If Not IsNothing(btn) Then
          btn.Enabled = gvw.Enabled
          btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
        End If
      Next
    Next

    For Each row As GridViewRow In gvwDepartment.Rows
      For Each strID As String In strButtonIDs
        Dim btn As Button = CType(row.FindControl(strID), Button)

        If Not IsNothing(btn) Then
          btn.Enabled = gvwDepartment.Enabled
          btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
         End If
      Next
    Next

    For Each row As GridViewRow In gvwInsuredEntity.Rows
      For Each strID As String In strInsuredEntityButtonIDs
        Dim btn As Button = CType(row.FindControl(strID), Button)

            If Not IsNothing(btn) Then
                btn.Enabled = gvwInsuredEntity.Enabled
                btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
            End If
        Next
    Next
  End Sub

  Protected Function GetUserGroups() As List(Of ICTS.UserGroup)
    Dim lst As List(Of ICTS.UserGroup) = ViewState("UserGroupDetail")
        '   lst = lst.GetRange(0, lst.Count - 1)
        Return lst
  End Function

  Protected Sub rfvUserGroup2_ServerValidate(source As Object, args As ServerValidateEventArgs)
    Dim lst As List(Of ICTS.UserGroup) = ViewState("UserGroupDetail")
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

#End Region

#Region "User Department Detail Grid"

  Protected Sub RefreshDeptDetail(Optional ByVal rEditIndex As Integer = -1)
    Dim gvw As GridView = frmUser.FindControl("trDepartment").FindControl("gvwDepartment")
    If rEditIndex = -2 Then rEditIndex = ViewState("DeptDetail").Count - 1
    gvw.EditIndex = rEditIndex
    gvw.DataSource = ViewState("DeptDetail")
    gvw.DataBind()
  End Sub

  Protected Sub btnAddDepartment_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDeptDetail(-2)
  End Sub

  Protected Sub btnDeptEdit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDeptDetail(Val(CType(sender, Button).CommandArgument))
  End Sub

  Protected Sub btnDeptDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

    '---remove department 
    Dim objList As List(Of ICTS.Department) = ViewState("DeptDetail")
    Dim objDept As ICTS.Department = objList(intRowIndex)
    objList.RemoveAt(intRowIndex)

    '---remove department group
    Dim lstExisting As List(Of ICTS.DepartmentGroup) = ViewState("DeptGroupDetail")
    lstExisting.RemoveAll(Function(k) k.Department_Code = objDept.Department_Code)

    Call RefreshDeptDetail()
  End Sub

  Protected Sub SaveDeptDetail(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
    Dim ddlDepartment As DropDownList = CType(rObjRow.FindControl("ddlDepartment"), DropDownList)
    Dim ddlSupervisor As DropDownList = CType(rObjRow.FindControl("ddlSupervisor"), DropDownList)
    Dim chkDepartmentGroup As CheckBoxList = CType(rObjRow.FindControl("chkDepartmentGroup"), CheckBoxList)

    Dim objList As List(Of ICTS.Department) = ViewState("DeptDetail")
    Dim objDetail As ICTS.Department = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

    Dim lstSelected As New List(Of ICTS.DepartmentGroup)
    Dim lstExisting As List(Of ICTS.DepartmentGroup) = ViewState("DeptGroupDetail")

    For Each item As ListItem In chkDepartmentGroup.Items
      Dim count As Integer = (From obj As ICTS.DepartmentGroup In lstExisting Where obj.Code = item.Value Select obj).ToList().Count
      If item.Selected Then
        If count = 0 Then
          Dim objDeptGroup As New ICTS.DepartmentGroup
          objDeptGroup.Department_Code = ddlDepartment.SelectedValue
          objDeptGroup.Code = item.Value
          objDeptGroup.Description = item.Text
          lstSelected.Add(objDeptGroup)
        End If
      Else
        If count > 0 Then
          lstExisting.RemoveAll(Function(k) k.Code = item.Value)
        End If
      End If
    Next

    lstExisting.AddRange(lstSelected)
    ViewState("DeptGroupDetail") = lstExisting

    objDetail.Department_Code = ddlDepartment.SelectedValue
    objDetail.Department_Desc = ddlDepartment.SelectedItem.Text
    objDetail.Supervisor_ID = ddlSupervisor.SelectedValue
    objDetail.Supervisor_Name = ddlSupervisor.SelectedItem.Text

    If rBlnAddNew Then 'add empty item for new record
      objList.Add(New ICTS.Department())
    End If

    Call RefreshDeptDetail()
  End Sub

  Protected Sub btnDeptAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trDepartment").FindControl("gvwDepartment")
    Call SaveDeptDetail(gvw.Rows(gvw.EditIndex), True)
  End Sub

  Protected Sub btnDeptUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trDepartment").FindControl("gvwDepartment")
    Call SaveDeptDetail(gvw.Rows(gvw.EditIndex), False)
  End Sub

  Protected Sub btnDeptCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call RefreshDeptDetail()
  End Sub

    Protected Sub gvwDepartment_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub
        Dim gvw As GridView = CType(sender, GridView)
        Dim intLastRowIndex = gvw.DataSource.Count - 1
        Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
        Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
        Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)
        Dim objItem As ICTS.Department = CType(e.Row.DataItem, ICTS.Department)

        Dim ddlDepartment As DropDownList = CType(e.Row.FindControl("ddlDepartment"), DropDownList)
        Dim ddlSupervisor As DropDownList = CType(e.Row.FindControl("ddlSupervisor"), DropDownList)
        Dim ddlUserType As DropDownList = CType(frmUser.FindControl("trUserType").FindControl("ddlUserType"), DropDownList)

        Dim strDepartmentCode As String = DataBinder.Eval(e.Row.DataItem, "Department_Code").ToString()
        Dim strSupervisorId As String = ""

        Dim rfvSupervisor As RequiredFieldValidator = CType(e.Row.FindControl("rfvSupervisor"), RequiredFieldValidator)
        If rfvSupervisor IsNot Nothing Then rfvSupervisor.Enabled = ddlUserType.SelectedValue = "REP"
        If ddlSupervisor IsNot Nothing Then ddlSupervisor.CssClass = IIf(rfvSupervisor.Enabled, "cssDropdownMandatory", "cssDropdown")

        e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

        If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
            Dim btnDeptAdd As Button = CType(e.Row.FindControl("btnDeptAdd"), Button)
            Dim btnDeptUpdate As Button = CType(e.Row.FindControl("btnDeptUpdate"), Button)
            Dim chk As CheckBoxList = CType(e.Row.FindControl("chkDepartmentGroup"), CheckBoxList)

            btnDeptAdd.Visible = blnEditLastRow
            btnDeptUpdate.Visible = Not blnEditLastRow

            ddlDepartment.SelectedIndex = ddlDepartment.Items.IndexOf(ddlDepartment.Items.FindByValue(strDepartmentCode))

            strSupervisorId = DataBinder.Eval(e.Row.DataItem, "Supervisor_ID").ToString()
            If Not String.IsNullOrEmpty(strDepartmentCode) Then
                dtsSupervisorList.SelectParameters("rStrDepartmentCode").DefaultValue = strDepartmentCode
                ddlSupervisor.DataBind()

                dtsDepartmentGroupList.SelectParameters("rStrFilterValue").DefaultValue = strDepartmentCode
                chk.DataBind()
            End If
            ddlSupervisor.SelectedIndex = ddlSupervisor.Items.IndexOf(ddlSupervisor.Items.FindByValue(strSupervisorId))
            SetDepartmentGroups(chk)

        Else 'static row
            Dim btnDeptEdit As Button = CType(e.Row.FindControl("btnDeptEdit"), Button)
            Dim btnDeptDelete As Button = CType(e.Row.FindControl("btnDeptDelete"), Button)
            btnDeptEdit.CommandArgument = e.Row.RowIndex.ToString()
            btnDeptEdit.Visible = Not blnOnlyOneRecord
            btnDeptDelete.CommandArgument = e.Row.RowIndex.ToString()
            btnDeptDelete.Visible = Not blnOnlyOneRecord
        End If

        Dim lblDeptGroupDesc As Label = CType(e.Row.FindControl("lblDeptGroupDesc"), Label)
        Dim lstDeptGroup As List(Of ICTS.DepartmentGroup) = ViewState("DeptGroupDetail")
        If lblDeptGroupDesc IsNot Nothing And lstDeptGroup IsNot Nothing Then
            Dim strNames As String = ""
            Dim i As Integer = 1
            If lstDeptGroup.Count > 0 Then
                For Each obj As ICTS.DepartmentGroup In lstDeptGroup
                    If obj.Department_Code = strDepartmentCode Then
                        strNames &= i & "." & obj.Description & "<br>"
                        i = i + 1
                    End If
                Next
            End If
            lblDeptGroupDesc.Text = strNames
        End If
    End Sub

    'Protected Overrides Sub OnPreRender(e As EventArgs)
    '  MyBase.OnPreRender(e)

    '  Dim strIDs As String() = {"btnAdd", "btnUpdate", "btnEdit", "btnDelete"}
    '  Dim gvw As GridView = CType(frmUser.FindControl("trUserGroup").FindControl("gvwDetail"), GridView)

    '  For Each row As GridViewRow In gvw.Rows
    '    For Each strID As String In strIDs
    '      Dim btn As Button = CType(row.FindControl(strID), Button)

    '      If Not IsNothing(btn) Then
    '        btn.Enabled = gvw.Enabled
    '        btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
    '      End If
    '    Next
    '  Next
    'End Sub

    Protected Sub ddlDepartment_DataBound(sender As Object, e As EventArgs)

  End Sub

  Protected Sub ddlDepartment_SelectedIndexChanged(sender As Object, e As EventArgs)
    Dim ddlDepartment As DropDownList = CType(sender, DropDownList)
    Dim row As GridViewRow = CType(ddlDepartment.NamingContainer, GridViewRow)
    Dim strDeptCode As String = ddlDepartment.SelectedValue
    Dim blnFound As Boolean = False

    If Not String.IsNullOrEmpty(strDeptCode) Then
      Dim lstExisting As List(Of ICTS.Department) = GetDepartments()
      blnFound = (From obj As ICTS.Department In lstExisting Where obj.Department_Code = strDeptCode Select obj).Any
    End If
    If blnFound Then
      ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.DepartmentDuplicate, "Department information already exist"), "W")
      ddlDepartment.SelectedIndex = 0
      strDeptCode = ""
    End If

    If strDeptCode = "" Then strDeptCode = "-"
    dtsDepartmentGroupList.SelectParameters("rStrFilterValue").DefaultValue = strDeptCode
    dtsSupervisorList.SelectParameters("rStrDepartmentCode").DefaultValue = strDeptCode
    row.FindControl("ddlSupervisor").DataBind()
    row.FindControl("chkDepartmentGroup").DataBind()

  End Sub

  Protected Function GetDepartments() As List(Of ICTS.Department)
    Dim lst As List(Of ICTS.Department) = ViewState("DeptDetail")
    lst = lst.GetRange(0, lst.Count - 1)
    Return lst
  End Function

  Protected Function GetDepartmentGroups() As List(Of ICTS.DepartmentGroup)
    Dim lst As List(Of ICTS.DepartmentGroup) = ViewState("DeptGroupDetail")
    Return lst
  End Function

  Protected Sub SetDepartmentGroups(ByRef chk As CheckBoxList)
    Dim lst As List(Of ICTS.DepartmentGroup) = ViewState("DeptGroupDetail")
    'Dim chk As CheckBoxList = CType(frmUser.FindControl("chkDepartmentGroup"), CheckBoxList)
    For Each item As ListItem In chk.Items
      item.Selected = False
    Next
    For Each selItem As ICTS.DepartmentGroup In lst
      For Each item As ListItem In chk.Items
        If item.Value.ToUpper() = selItem.Code.ToUpper() Then
          item.Selected = True
          Exit For
        End If
      Next
    Next
  End Sub

#End Region

#Region "Insured Entity Grid"

  Protected Function GetInsuredEntities() As List(Of ICTS.InsuredEntity)
    Dim lst As List(Of ICTS.InsuredEntity) = ViewState("InsuredEntityDetail")
    lst = lst.GetRange(0, lst.Count - 1)
    Return lst

  End Function

  Protected Function GetLocations() As List(Of ICTS.Location)
    Dim lst As List(Of ICTS.Location) = ViewState("LocationDetail")
    Return lst
  End Function

  Protected Sub SetLocation(ByVal chk As CheckBoxList, ByVal rStrInsuredEntityCode As String)
    If ViewState("LocationDetail") Is Nothing Then Exit Sub

    Dim lstLocation As List(Of ICTS.Location) = ViewState("LocationDetail")
    For Each item As ListItem In chk.Items
      item.Selected = False
    Next
    For Each selItem As ICTS.Location In lstLocation
      For Each item As ListItem In chk.Items
        item.Selected = (From x In lstLocation Where x.Code = item.Value).Any
      Next
    Next

  End Sub

  Protected Sub BindInsuredEntityDetail(Optional ByVal rEditIndex As Integer = -1)
    Dim gvw As GridView = frmUser.FindControl("trInsuredEntity").FindControl("gvwInsuredEntity")
    If rEditIndex = -2 Then rEditIndex = ViewState("InsuredEntityDetail").Count - 1
    gvw.EditIndex = rEditIndex
    gvw.DataSource = ViewState("InsuredEntityDetail")
    gvw.DataBind()
  End Sub

  Protected Sub BindLocation(ByVal row As GridViewRow)
    Dim strInsuredEntityCode As String = ""
    If row.DataItem IsNot Nothing Then
      strInsuredEntityCode = CType(row.DataItem, ICTS.InsuredEntity).Code
    Else
      Dim lstInsuredEntity As DropDownList = CType(row.FindControl("lstInsuredEntity"), DropDownList)
      strInsuredEntityCode = lstInsuredEntity.SelectedValue
    End If
    Dim chk As CheckBoxList = CType(row.FindControl("chkLocationList"), CheckBoxList)
    Dim ds As DataSet = ICTSManager.GetMasterList(Request.QueryString("t"), "Master_InsuredEntity_Detail", "InsuredEntity_Code", strInsuredEntityCode)
    chk.DataSource = ds.Tables(0)
    chk.DataValueField = "Code"
    chk.DataTextField = "Description"
    chk.DataBind()
    SetLocation(chk, strInsuredEntityCode)
  End Sub

  Protected Sub SaveInsuredEntityDetail(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
    Dim lstInsuredEntity As DropDownList = CType(rObjRow.FindControl("lstInsuredEntity"), DropDownList)
    Dim chkLocationList As CheckBoxList = CType(rObjRow.FindControl("chkLocationList"), CheckBoxList)

    Dim objList As List(Of ICTS.InsuredEntity) = ViewState("InsuredEntityDetail")
    Dim objDetail As ICTS.InsuredEntity = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

    Dim lstSelected As New List(Of ICTS.Location)
    Dim lstExisting As List(Of ICTS.Location) = ViewState("LocationDetail")

    Dim bolItemSelected As Boolean = False

    For Each item As ListItem In chkLocationList.Items
        If item.Selected Then
            bolItemSelected = True
        End If
    Next

    If bolItemSelected = False Then
        ShowPopupMessage("Must select at least one location", "W")
        Return
    End If

    For Each item As ListItem In chkLocationList.Items
      Dim count As Integer = (From obj As ICTS.Location In lstExisting Where obj.Code = item.Value Select obj).ToList().Count
      If item.Selected Then
        If count = 0 Then
          Dim objLocation As New ICTS.Location
          objLocation.InsuredEntity_Code = lstInsuredEntity.SelectedValue
          objLocation.Code = item.Value
          objLocation.Description = item.Text
          lstSelected.Add(objLocation)
        End If
      Else
        If count > 0 Then
                lstExisting.RemoveAll(Function(k) k.Code = item.Value)
        End If
      End If
    Next

    lstExisting.AddRange(lstSelected)
    ViewState("LocationDetail") = lstExisting

    objDetail.Code = lstInsuredEntity.SelectedValue
    objDetail.Description = lstInsuredEntity.SelectedItem.Text

    If rBlnAddNew Then 'add empty item for new record
      objList.Add(New ICTS.InsuredEntity())
    End If

    Call BindInsuredEntityDetail()
  End Sub

  Protected Sub lstInsuredEntity_SelectedIndexChanged(sender As Object, e As EventArgs)
    Dim lstInsuredEntity As DropDownList = CType(sender, DropDownList)
    Dim row As GridViewRow = CType(lstInsuredEntity.NamingContainer, GridViewRow)
    Dim strCode As String = lstInsuredEntity.SelectedValue
    Dim blnFound As Boolean = False

    If Not String.IsNullOrEmpty(strCode) Then
      Dim lstExisting As List(Of ICTS.InsuredEntity) = ViewState("InsuredEntityDetail")
      blnFound = (From obj As ICTS.InsuredEntity In lstExisting Where obj.Code = strCode Select obj).Any
    End If
    If blnFound Then
      ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.ICTSMessage.InsuredEntityDuplicate, "Insured Enity information already exist"), "W")
      lstInsuredEntity.SelectedIndex = 0
      strCode = ""
    End If

    If strCode = "" Then
      strCode = "-"
    Else
      BindLocation(row)
    End If
  End Sub

  Protected Sub btnInsuredEntityAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BindInsuredEntityDetail(-2)
  End Sub

  Protected Sub btnInsuredEntityEdit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BindInsuredEntityDetail(Val(CType(sender, Button).CommandArgument))
  End Sub

  Protected Sub btnInsuredEntityDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

    '---remove insured entity
    Dim objList As List(Of ICTS.InsuredEntity) = ViewState("InsuredEntityDetail")
    Dim objInsuredEntity As ICTS.InsuredEntity = objList(intRowIndex)
    objList.RemoveAt(intRowIndex)

    '---remove location
    Dim lstExisting As List(Of ICTS.Location) = ViewState("LocationDetail")
    lstExisting.RemoveAll(Function(k) k.InsuredEntity_Code = objInsuredEntity.Code)

    Call BindInsuredEntityDetail()

  End Sub

  Protected Sub btnInsuredEntityAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trInsuredEntity").FindControl("gvwInsuredEntity")
    Call SaveInsuredEntityDetail(gvw.Rows(gvw.EditIndex), True)
  End Sub

  Protected Sub btnInsuredEntityUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not IsValid Then Return

    Dim gvw As GridView = frmUser.FindControl("trInsuredEntity").FindControl("gvwInsuredEntity")
    Call SaveInsuredEntityDetail(gvw.Rows(gvw.EditIndex), False)
  End Sub

  Protected Sub btnInsuredEntityCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BindInsuredEntityDetail()
  End Sub

  Protected Sub gvwInsuredEntity_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

    Dim gvw As GridView = CType(sender, GridView)
    Dim intLastRowIndex = gvw.DataSource.Count - 1
    Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
    Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
    Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)
    Dim objItem As ICTS.InsuredEntity = CType(e.Row.DataItem, ICTS.InsuredEntity)

    Dim lstInsuredEntity As DropDownList = CType(e.Row.FindControl("lstInsuredEntity"), DropDownList)
    Dim strInsuredEntityCode As String = CType(e.Row.DataItem, ICTS.InsuredEntity).Code

    e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

    If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
      Dim btnInsuredEntityAdd As Button = CType(e.Row.FindControl("btnInsuredEntityAdd"), Button)
      Dim btnInsuredEntityUpdate As Button = CType(e.Row.FindControl("btnInsuredEntityUpdate"), Button)
      Dim chk As CheckBoxList = CType(e.Row.FindControl("chkLocationList"), CheckBoxList)

      btnInsuredEntityAdd.Visible = blnEditLastRow
      btnInsuredEntityUpdate.Visible = Not blnEditLastRow

      lstInsuredEntity.SelectedIndex = lstInsuredEntity.Items.IndexOf(lstInsuredEntity.Items.FindByValue(strInsuredEntityCode))

      BindLocation(e.Row)

    Else 'static row
      Dim btnInsuredEntityEdit As Button = CType(e.Row.FindControl("btnInsuredEntityEdit"), Button)
      Dim btnInsuredEntityDelete As Button = CType(e.Row.FindControl("btnInsuredEntityDelete"), Button)
      btnInsuredEntityEdit.CommandArgument = e.Row.RowIndex.ToString()
      btnInsuredEntityEdit.Visible = Not blnOnlyOneRecord
      btnInsuredEntityDelete.CommandArgument = e.Row.RowIndex.ToString()
      btnInsuredEntityDelete.Visible = Not blnOnlyOneRecord
    End If

    Dim lblLocationList As Label = CType(e.Row.FindControl("lblLocationList"), Label)
    Dim lstLocation As List(Of ICTS.Location) = ViewState("LocationDetail")
    If lblLocationList IsNot Nothing And lstLocation IsNot Nothing Then
      Dim strNames As String = ""
      Dim Query = (From obj In lstLocation Where obj.InsuredEntity_Code = strInsuredEntityCode Select obj.Description).Select(Function(Description, Index) New With {Index, Description})
      For Each location In Query
        strNames &= location.Index + 1 & "." & location.Description & "<br>"
      Next
      lblLocationList.Text = strNames
    End If

  End Sub

#End Region

#Region "Class of Insurance"

    Protected Function GetClassesOfInsurance() As List(Of ICTS.ClassOfInsurance)
    Dim lst As List(Of ICTS.ClassOfInsurance) = New List(Of ICTS.ClassOfInsurance)()
    Dim tr As HtmlControl = CType(frmUser.FindControl("trClassOfInsurance"), HtmlControl)
    If Not tr.Visible Then Return lst

    Dim chk As CheckBoxList = CType(tr.FindControl("chkClassOfInsurance"), CheckBoxList)
    For Each item As ListItem In chk.Items
      If item.Selected Then
        Dim obj As ICTS.ClassOfInsurance = New ICTS.ClassOfInsurance()
        obj.Code = item.Value
        obj.Description = item.Text
        lst.Add(obj)
      End If
    Next
    Return lst
  End Function

  Protected Sub SetClassesOfInsurance(ByVal lst As List(Of ICTS.ClassOfInsurance))
    Dim chk As CheckBoxList = CType(frmUser.FindControl("trClassOfInsurance").FindControl("chkClassOfInsurance"), CheckBoxList)
    For Each item As ListItem In chk.Items
      item.Selected = False
    Next
    For Each selItem As ICTS.ClassOfInsurance In lst
      For Each item As ListItem In chk.Items
        If item.Value.ToUpper() = selItem.Code.ToUpper() Then
          item.Selected = True
          Exit For
        End If
      Next
    Next
  End Sub

#End Region

  
  
  

  

  

  

  
 

End Class


