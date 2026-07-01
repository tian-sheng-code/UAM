Imports System.IO
Imports System.Collections.Generic

Partial Class IFUNDUserEntry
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
            If (btnLockModeUser.CommandArgument = "Edit") And btnLockModeUser.Visible = True Then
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

        Call SetVisibleButton_gvwUserRolePrivSelected(False)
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
      Dim lblLimitedAdmin As Label = CType(frmUser.FindControl("lblLimitedAdmin"), Label)
      Dim lblAdminRole As Label = CType(frmUser.FindControl("lblAdminRole"), Label)
      Dim lblUserRole As Label = CType(frmUser.FindControl("lblUserRole"), Label)
      Dim lblStatus As Label = CType(frmUser.FindControl("lblStatus"), Label)
      Dim lblFD As Label = CType(frmUser.FindControl("lblFD"), Label)
      Dim lblContract As Label = CType(frmUser.FindControl("lblContract"), Label)
      Dim lblContractAdmin As Label = CType(frmUser.FindControl("lblContractAdmin"), Label)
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
      Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)
      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)

      '--- Set Language
      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = objSystemAccess.System_Description
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry

      If btnSaveUser IsNot Nothing Then btnSaveUser.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSaveUser, Nothing) + ";")

      lblUserID.Text = Resources.Caption.UserID
      lblUserName.Text = Resources.Caption.UserName
      lblEmail.Text = Resources.Caption.Email
      lblEmployeeID.Text = Resources.Caption.EmployeeID
      lblStatus.Text = Resources.Caption.Status
      lblAdminRole.Text = Resources.IFUNDCaption.AdminRole
      lblLimitedAdmin.Text = Resources.IFUNDCaption.LimitedAdmin
      lblUserRole.Text = Resources.IFUNDCaption.UserRole
      lblFD.Text = Resources.IFUNDCaption.InvolveInFDLoad
      lblContract.Text = Resources.IFUNDCaption.InvolveInContract
      lblContractAdmin.Text = Resources.IFUNDCaption.ContractAdmin
      If lblEffectiveDate IsNot Nothing Then lblEffectiveDate.Text = Resources.Caption.RequestEffectiveDate
      If lblRemarks IsNot Nothing Then lblRemarks.Text = Resources.Caption.Remarks

      btnSaveUser.Text = Resources.Caption.ButtonSaveAsDraft
      btnSaveNewUser.Text = Resources.Caption.ButtonSaveNew
      btnSubmit.Text = Resources.Caption.ButtonSubmit
      btnHelp.Text = Resources.Caption.ButtonHelp

      If btnSubmit IsNot Nothing Then btnSubmit.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSubmit, Nothing) + ";")

      rfvUserName.ErrorMessage = Resources.Message.UserNameRequired
      rfvEmail.ErrorMessage = Resources.Message.EmailRequired
      revEmail.ErrorMessage = Resources.Message.RegularExpressionValidatorEmail
      revRemarks.ErrorMessage = Resources.Message.InvalidRemarks

      txtCompanyCode.Value = GeneralManager.GetCurrentCompanyCode
      If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT
        btnCloseUser.Text = Resources.Caption.ButtonClose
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
        'Dim lblDeleteGroupTitle As Label = CType(frmUser.FindControl("lblDeleteGroupTitle"), Label)
        Dim litDeleteUserConfirmation As Literal = CType(frmUser.FindControl("litDeleteUserConfirmation"), Literal)
        Dim litResetPasswordConfirmation As Literal = CType(frmUser.FindControl("litResetPasswordConfirmation"), Literal)
        Dim litResetPasswordDone As Literal = CType(frmUser.FindControl("litResetPasswordDone"), Literal)
        Dim litReactivateUserConfirmation As Literal = CType(frmUser.FindControl("litReactivateUserConfirmation"), Literal)
        'Dim litDeleteGroup As Literal = CType(frmUser.FindControl("litDeleteGroup"), Literal)

        'Dim lblRelatedCompany As Label = CType(frmUser.FindControl("lblRelatedCompany"), Label)
        'Dim lblGroup As Label = CType(frmUser.FindControl("lblGroup"), Label)
        'Dim lblCompany As Label = CType(frmUser.FindControl("lblCompany"), Label)
        'Dim lblRelatedCompanyGroup As Label = CType(frmUser.FindControl("lblRelatedCompanyGroup"), Label)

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
        'lblDeleteGroupTitle.Text = Resources.Caption.Confirmation

        If Request.QueryString("sourceTable") = "" Then
          litDeleteUserConfirmation.Text = Resources.Message.InactiveConfirmation
        Else
          litDeleteUserConfirmation.Text = Resources.Message.DeleteConfirmation
        End If
        litResetPasswordConfirmation.Text = Resources.Message.ResetPasswordConfirmation
        litResetPasswordDone.Text = Resources.Message.ResetPasswordCompletion
        litReactivateUserConfirmation.Text = Resources.Message.ReactivateUserConfirmation
        'litDeleteGroup.Text = Resources.IFUNDMessage.DeleteCompanyConfirmation

        'lblRelatedCompany.Text = Resources.IFUNDCaption.RelatedCompanySetting
        'lblGroup.Text = Resources.IFUNDCaption.AvailableCompanyGroup
        'lblCompany.Text = Resources.IFUNDCaption.CompanyList
        'lblRelatedCompanyGroup.Text = Resources.IFUNDCaption.SelectedCompanyGroup

      Else '--- NEW
        Dim lblSameAccess As Label = CType(frmUser.FindControl("lblSameAccess"), Label)
        Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
        Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)

        btnCloseUser.Text = Resources.Caption.ButtonClose
        lblSameAccess.Text = Resources.Caption.SameAccessAs
        rfvUserID.ErrorMessage = Resources.Message.UserIDRequired
        revUserID.ErrorMessage = Resources.Message.RegularExpressionValidatorURL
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

      Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)
      ctrIfundCompanyBrowse.System_Code = Request.QueryString("t")
      ctrIfundCompanyBrowse.Lock_Mode = True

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

      Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)
      ctrIfundCompanyBrowse.System_Code = Request.QueryString("t")
      ctrIfundCompanyBrowse.User_ID = Request.QueryString("id")
      ctrIfundCompanyBrowse.Source_Table = Request.QueryString("sourceTable")
      ctrIfundCompanyBrowse.BindGridViewDB()

     

    Else '--- NEW

      '--- Control Declarations
      Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
      Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
      Dim revEmployeeID As RegularExpressionValidator = CType(frmUser.FindControl("revEmployeeID"), RegularExpressionValidator)
      Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
      Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)
      Dim txtOrgStructDept As HiddenField = CType(frmUser.FindControl("txtOrgStructDept"), HiddenField)

      '--- Set expression
      revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
      revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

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

    '--- set popup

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
        Dim lstUserRole As DropDownList = CType(frmUser.FindControl("lstUserRole"), DropDownList)
        txtSaveNew.Value = e.CommandArgument
    Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)

        'If ctrIfundCompanyBrowse.Count() < 1 Then
        '  ShowPopupMessage("Please select User Company", "W")
        '  e.Cancel = True
        '  Exit Sub
        'End If


        If ctrIfundCompanyBrowse.validateCompany <= 0 Then
            ShowPopupMessage("Please select User Company", "W")
            e.Cancel = True
            Exit Sub
        End If

        e.Values("Action") = "INSERT"
    e.Values("System_Code") = Request.QueryString("t")
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    If lstStatusCode.SelectedValue = GeneralManager.GetStatusActive Then
      e.Values("Status_User") = GeneralManager.GetUserStatusActive
    ElseIf lstStatusCode.SelectedValue = GeneralManager.GetStatusInactive Then
      e.Values("Status_User") = GeneralManager.GetUserStatusInactive
    End If
        'e.Values("User_Role") = lstUserRole.SelectedValue
        'If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then

        e.Values("User_Role") = getSelectedRole()

        If (String.IsNullOrEmpty(e.Values("User_Role"))) Then
            ShowPopupMessage("Please select User Role", "W")
            e.Cancel = True
            Exit Sub
        End If

        Dim ls_priv As New List(Of String)

        ls_priv.Add("Admin_Check")
        ls_priv.Add("Limited_Admin")
        ls_priv.Add("FD_Check")
        ls_priv.Add("Contract_Check")
        ls_priv.Add("ContractAdmin_Check")


        Dim gvwUserRolePrivSelected As GridView = CType(frmUser.FindControl("gvwUserRolePrivSelected"), GridView)

        For Each priv As String In ls_priv
            e.Values(priv) = False
            For i = 0 To gvwUserRolePrivSelected.Rows.Count - 1
                Dim hdFieldName_gvwUserRolePrivSelected As HiddenField = CType(gvwUserRolePrivSelected.Rows(i).Cells(0).FindControl("hdFieldName_gvwUserRolePrivSelected"), HiddenField)

                Dim p = priv.Replace("_", "")

                If (p = hdFieldName_gvwUserRolePrivSelected.Value) Then
                    e.Values(priv) = True
                    Exit For
                End If
            Next
        Next

        e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
    'Else
    'e.Values("Source_Table_Type") = ""
    'End If
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    'Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)
    ctrIfundCompanyBrowse.Source_Table = GeneralManager.GetTemporaryTable
    ctrIfundCompanyBrowse.User_ID = txtUserID.Text
    ctrIfundCompanyBrowse.SaveUserCompany()
  End Sub

  Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUser.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim lstUserRole As DropDownList = CType(frmUser.FindControl("lstUserRole"), DropDownList)
    txtSaveNew.Value = e.CommandArgument

    Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)

        If ctrIfundCompanyBrowse.validateCompany <= 0 Then
            ShowPopupMessage("Please select User Company", "W")
            e.Cancel = True
            Exit Sub
        End If

        '    If ctrIfundCompanyBrowse.Count() < 1 Then
        '  ShowPopupMessage("Please select User Company", "W")
        '  e.Cancel = True
        '  Exit Sub
        'End If

        e.NewValues("Action") = "UPDATE"
    e.NewValues("System_Code") = Request.QueryString("t")
    e.NewValues("Company_Code") = GeneralManager.GetCurrentCompanyCode
    If lstStatusCode.SelectedValue = GeneralManager.GetStatusActive Then
      e.NewValues("Status_User") = GeneralManager.GetUserStatusActive
    ElseIf lstStatusCode.SelectedValue = GeneralManager.GetStatusInactive Then
      e.NewValues("Status_User") = GeneralManager.GetUserStatusInactive
    End If
        'e.NewValues("User_Role") = lstUserRole.SelectedValue


        e.NewValues("User_Role") = getSelectedRole()
        If (String.IsNullOrEmpty(e.NewValues("User_Role"))) Then
            ShowPopupMessage("Please select User Role", "W")
            e.Cancel = True
            Exit Sub
        End If

        Dim ls_priv As New List(Of String)

        ls_priv.Add("Admin_Check")
        ls_priv.Add("Limited_Admin")
        ls_priv.Add("FD_Check")
        ls_priv.Add("Contract_Check")
        ls_priv.Add("ContractAdmin_Check")


        Dim gvwUserRolePrivSelected As GridView = CType(frmUser.FindControl("gvwUserRolePrivSelected"), GridView)

        For Each priv As String In ls_priv
            e.NewValues(priv) = False
            For i = 0 To gvwUserRolePrivSelected.Rows.Count - 1
                Dim hdFieldName_gvwUserRolePrivSelected As HiddenField = CType(gvwUserRolePrivSelected.Rows(i).Cells(0).FindControl("hdFieldName_gvwUserRolePrivSelected"), HiddenField)

                Dim p = priv.Replace("_", "")

                If (p = hdFieldName_gvwUserRolePrivSelected.Value) Then
                    e.NewValues(priv) = True
                    Exit For
                End If
            Next
        Next

        If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.NewValues("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.NewValues("Source_Table_Type") = ""
    End If

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    'Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)
    ctrIfundCompanyBrowse.Source_Table = GeneralManager.GetTemporaryTable
    ctrIfundCompanyBrowse.User_ID = txtUserID.Text
    ctrIfundCompanyBrowse.SaveUserCompany()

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
      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
      Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
      Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
      Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
      Dim dteEffective As Date = Date.Now
      Dim objMessage As MessageObject = Nothing
      Dim strTransType As String = String.Empty



      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If
      'Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
      'Dim lstIFUND As List(Of IFUND) = New List(Of IFUND)
      'If lstCopyUser.SelectedValue <> "" Then
      '  lstIFUND = IFUNDManager.GetGroupLinkCompUsers(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
      '  For Each objIFUND In lstIFUND
      '    objIFUND.User_ID = txtUserID.Text
      '    objIFUND.Action = "INSERT"
      '    objMessage = IFUNDManager.InsertUserGroupLinkComp(objIFUND)
      '    If (objMessage.MsgCode <> "") Then
      '      If (objMessage.MsgType = "W") Then '--- Duplication of Record
      '        Call ShowPopupMessage(Resources.IFUNDMessage.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      '      Else '--- Other Errors
      '        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      '      End If
      '    End If
      '  Next
      'End If


      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUser_Click()
      Else
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

        If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
        If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
          'ApprovalManager.TransferEffectiveUser(True, objMessage)
          ApprovalManager.TransferIFUNDUsers(objSystemAccess, "", objMessage)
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

      'Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)
      'ctrIfundCompanyBrowse.BindGridViewDB()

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
          ApprovalManager.TransferIFUNDUsers(objSystemAccess, "", objMessage)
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

    Protected Sub gvwUserRole_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)

    End Sub

    Protected Sub gvwUserRoleSelected_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)

    End Sub

    Protected Sub gvwUserRolePriv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)

    End Sub

    Protected Sub gvwUserRolePrivSelected_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)

        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

    End Sub





    Private Function getGvwUserRolePriv() As GridView
        Dim gv As GridView = CType(frmUser.FindControl("gvwUserRolePriv"), GridView)
        If (gv Is Nothing) Then
            gv = CType(frmUser.FindControl("gvwUserRolePriv1"), GridView)
        End If

        Return gv
    End Function


    Protected Sub btnUserRolePrivOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)


        Dim gv As GridView = getGvwUserRolePriv()
        Dim userrole As New List(Of String)

        For i = 0 To gv.Rows.Count - 1

            Dim chkSelect As CheckBox = CType(gv.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim txtRoleID As HiddenField = CType(gv.Rows(i).Cells(1).FindControl("hdRoleID_gvwUserRolePriv"), HiddenField)


            If chkSelect.Checked = True Then
                userrole.Add(txtRoleID.Value)
            End If
        Next

        BindgvwUserRolePrivSelected(userrole)

    End Sub

    Protected Sub chkgvwUserRolePriv_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim udpUserRolePriv As UpdatePanel = CType(frmUser.FindControl("udpUserRolePriv"), UpdatePanel)

        checkParentRolePriv()

    End Sub


    Protected Sub btnUserRolePrivSelectedDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim SelectedID As HiddenField = CType(sender.Parent.FindControl("hdRoleID_gvwUserRolePrivSelected"), HiddenField)

        Dim gv As GridView = CType(frmUser.FindControl("gvwUserRolePrivSelected"), GridView)
        Dim userrole As New List(Of String)

        For i = 0 To gv.Rows.Count - 1

            Dim txtRoleID As HiddenField = CType(gv.Rows(i).Cells(0).FindControl("hdRoleID_gvwUserRolePrivSelected"), HiddenField)
            Dim parentID As HiddenField = CType(gv.Rows(i).Cells(0).FindControl("hdParentRoleID_gvwUserRolePrivSelected"), HiddenField)

            If (SelectedID.Value = txtRoleID.Value) Then
            ElseIf (SelectedID.Value = parentID.Value) Then

            Else
                userrole.Add(txtRoleID.Value)
            End If

        Next

        BindgvwUserRolePrivSelected(userrole)

        checkParentRolePriv()

    End Sub

    Protected Sub btnCloseUser_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewUser_Click()
    Response.Redirect("IFUNDUserEntry.aspx?t=" & Request.QueryString("t"))
  End Sub

  Protected Sub btnLockModeUser_Click()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)

    If (btnLockModeUser.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewUserButton()
      Call CheckRestriction_EditMode_AuditUserButton()
      Call CheckRestriction_EditMode_PrintUserButton()
      ctrIfundCompanyBrowse.Lock_Mode = False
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
      ctrIfundCompanyBrowse.Lock_Mode = True
    End If

        checkParentRolePriv()

    End Sub

  Protected Sub btnAuditUser_Click()

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Response.Redirect("IFUNDUserAudit.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnReactivateUser_Click()

    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    Dim objIFUND As IFUND = New IFUND()
    objIFUND = IFUNDManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)
    objIFUND.System_Code = Request.QueryString("t")
    objIFUND.User_ID = txtUserID.Text
    objIFUND.Status_User = lstStatusCode.SelectedValue
    objIFUND.Company_Code = GeneralManager.GetCurrentCompanyCode
    If txtEffectiveDate.Text <> "" Then
      objIFUND.Effective_Date = txtEffectiveDate.Text
      objIFUND.Effective_Time = txtEffectiveTime.Text
    Else
      objIFUND.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objIFUND.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objIFUND.Request_Remarks = txtRemarks.Text
    objMessage = IFUNDManager.ReactivateUser(objIFUND)

    If (objMessage.MsgCode = "") Then '--- Check For Error    


      Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)
      ctrIfundCompanyBrowse.Source_Table = GeneralManager.GetTemporaryTable
      ctrIfundCompanyBrowse.User_ID = txtUserID.Text
      ctrIfundCompanyBrowse.SaveUserCompany()

      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      Dim strTransType As String = String.Empty
      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If
      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferIFUNDUsers(objSystemAccess, "", objMessage)
        ReloadPage("")
      Else
        ReloadPage(GeneralManager.GetTemporaryTable)
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    End If

  End Sub

  Protected Sub btnCopyProfile_Click()

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    Response.Redirect("IFUNDUserCopyProfile.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnDeleteUser_Click()
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim lstUserRole As DropDownList = CType(frmUser.FindControl("lstUserRole"), DropDownList)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim chkAdminRole As CheckBox = CType(frmUser.FindControl("chkAdminRole"), CheckBox)
    Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
    Dim chkFD As CheckBox = CType(frmUser.FindControl("chkFD"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
    Dim chkContractAdmin As CheckBox = CType(frmUser.FindControl("chkContractAdmin"), CheckBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    Dim objIFUND As IFUND = New IFUND()
    If Request.QueryString("sourceTable") <> GeneralManager.GetTemporaryTable Then
      Dim objIFUNDTemp As IFUND = New IFUND()
      objIFUNDTemp = IFUNDManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
      If Not objIFUNDTemp Is Nothing Then
        If objIFUNDTemp.User_ID <> "" Then
          ShowPopupMessage(Resources.Message.DuplicationRecordTemp, "W")
          Exit Sub
        End If
      End If
    End If
    objIFUND.System_Code = Request.QueryString("t")
    objIFUND.User_ID = txtUserID.Text
    objIFUND.User_Name = txtUserName.Text
    objIFUND.Email = txtEmail.Text
    objIFUND.Employee_ID = txtEmployeeID.Text
    objIFUND.User_Role = lstUserRole.SelectedValue
    objIFUND.Status_User = lstStatusCode.SelectedValue
    objIFUND.Admin_Check = chkAdminRole.Checked
    objIFUND.Limited_Admin = chkLimitedAdmin.Checked
    objIFUND.FD_Check = chkFD.Checked
    objIFUND.Contract_Check = chkContract.Checked
    objIFUND.ContractAdmin_Check = chkContractAdmin.Checked
    objIFUND.Company_Code = GeneralManager.GetCurrentCompanyCode
    objIFUND.Section_ID = UserManager.GetUserObjectProperty().Section_ID
    If txtEffectiveDate.Text <> "" Then
      objIFUND.Effective_Date = txtEffectiveDate.Text
      objIFUND.Effective_Time = txtEffectiveTime.Text
    Else
      objIFUND.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objIFUND.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
    objIFUND.Request_Remarks = txtRemarks.Text
    objMessage = IFUNDManager.DeleteUser(objIFUND, False)

    If (objMessage.MsgCode = "") Then '--- Check For Error      
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferIFUNDUsers(objSystemAccess, "", objMessage)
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
    Dim strPassword As String = IFUNDManager.ResetUserPassword(Request.QueryString("t"), "", txtUserID.Text, objMessage, True)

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
    Dim lstUserRole As DropDownList = CType(frmUser.FindControl("lstUserRole"), DropDownList)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim chkAdminRole As CheckBox = CType(frmUser.FindControl("chkAdminRole"), CheckBox)
    Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
    Dim chkFD As CheckBox = CType(frmUser.FindControl("chkFD"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
    Dim chkContractAdmin As CheckBox = CType(frmUser.FindControl("chkContractAdmin"), CheckBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim objIFUND As IFUND = New IFUND
    objIFUND.System_Code = Request.QueryString("t")
    objIFUND.User_ID = txtUserID.Text
    objIFUND.User_Name = txtUserName.Text
    objIFUND.Email = txtEmail.Text
    objIFUND.Employee_ID = txtEmployeeID.Text
    objIFUND.User_Role = lstUserRole.SelectedValue
    objIFUND.Status_User = lstStatusCode.SelectedValue
    objIFUND.Admin_Check = chkAdminRole.Checked
    objIFUND.Limited_Admin = chkLimitedAdmin.Checked
    objIFUND.FD_Check = chkFD.Checked
    objIFUND.Contract_Check = chkContract.Checked
    objIFUND.ContractAdmin_Check = chkContractAdmin.Checked
    objIFUND.Company_Code = GeneralManager.GetCurrentCompanyCode
    objIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
    If txtEffectiveDate.Text <> "" Then
      objIFUND.Effective_Date = txtEffectiveDate.Text
      objIFUND.Effective_Time = txtEffectiveTime.Text
    Else
      objIFUND.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objIFUND.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objIFUND.Request_ID = txtRequestID.Text
    ' objMessage = IFUNDManager.AcknowledgeUser(objIFUND)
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
    Dim lstUserRole As DropDownList = CType(frmUser.FindControl("lstUserRole"), DropDownList)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim chkAdminRole As CheckBox = CType(frmUser.FindControl("chkAdminRole"), CheckBox)
    Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
    Dim chkFD As CheckBox = CType(frmUser.FindControl("chkFD"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
    Dim chkContractAdmin As CheckBox = CType(frmUser.FindControl("chkContractAdmin"), CheckBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim objIFUND As IFUND = New IFUND()
    Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)
    Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)


    Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
    If cvEffectiveDate.IsValid = False Then
      Exit Sub
    End If

    If revRemarks.IsValid = False Then
      Exit Sub
    End If

        If chkLimitedAdmin.Checked = False And ctrIfundCompanyBrowse.validateCompany <= 0 Then
            ShowPopupMessage(Resources.Message.CompanyRequired, "W")
            Return
        End If





        If Not Page.IsValid Then Exit Sub

    If CheckDataChanged(objMessage) Then

      ctrIfundCompanyBrowse.Source_Table = GeneralManager.GetTemporaryTable
      ctrIfundCompanyBrowse.User_ID = txtUserID.Text
      ctrIfundCompanyBrowse.SaveUserCompany()

      objIFUND.System_Code = Request.QueryString("t")
      objIFUND.User_ID = txtUserID.Text
      objIFUND.User_Name = txtUserName.Text
      objIFUND.Email = txtEmail.Text
      objIFUND.Employee_ID = txtEmployeeID.Text
            'objIFUND.User_Role = lstUserRole.SelectedValue


            objIFUND.User_Role = getSelectedRole()
            If (String.IsNullOrEmpty(objIFUND.User_Role)) Then
                ShowPopupMessage("Please select User Role", "W")
                Return
            End If




            objIFUND.Admin_Check = False
            objIFUND.Limited_Admin = False
            objIFUND.FD_Check = False
            objIFUND.Contract_Check = False
            objIFUND.ContractAdmin_Check = False

            Dim gvwUserRolePrivSelected As GridView = CType(frmUser.FindControl("gvwUserRolePrivSelected"), GridView)

            For i = 0 To gvwUserRolePrivSelected.Rows.Count - 1
                Dim hdFieldName_gvwUserRolePrivSelected As HiddenField = CType(gvwUserRolePrivSelected.Rows(i).Cells(0).FindControl("hdFieldName_gvwUserRolePrivSelected"), HiddenField)

                Select Case hdFieldName_gvwUserRolePrivSelected.Value
                    Case "AdminCheck"
                        objIFUND.Admin_Check = True
                    Case "LimitedAdmin"
                        objIFUND.Limited_Admin = True
                    Case "FDCheck"
                        objIFUND.FD_Check = True
                    Case "ContractCheck"
                        objIFUND.Contract_Check = True
                    Case "ContractAdminCheck"
                        objIFUND.ContractAdmin_Check = True
                End Select

            Next


            If lstStatusCode.SelectedValue = GeneralManager.GetStatusActive Then
        objIFUND.Status_User = GeneralManager.GetUserStatusActive
      ElseIf lstStatusCode.SelectedValue = GeneralManager.GetStatusInactive Then
        objIFUND.Status_User = GeneralManager.GetUserStatusInactive
      End If

            objIFUND.Company_Code = GeneralManager.GetCurrentCompanyCode
      objIFUND.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
        objIFUND.Source_Table_Type = Request.QueryString("sourceTable")
      Else
        objIFUND.Source_Table_Type = ""
      End If
      If txtEffectiveDate.Text <> "" Then
        objIFUND.Effective_Date = txtEffectiveDate.Text
        objIFUND.Effective_Time = txtEffectiveTime.Text
      Else
        objIFUND.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
        objIFUND.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
      End If
      If txtRequestID IsNot Nothing Then objIFUND.Request_ID = txtRequestID.Text
      objIFUND.Request_Remarks = txtRemarks.Text
      Dim txtRequestType As HiddenField = CType(frmUser.FindControl("txtRequestType"), HiddenField)
      If txtRequestType Is Nothing Then
        objIFUND.Action = "INSERT"
      Else
        If txtRequestType.Value = GeneralManager.GetRequestNew Then
          objIFUND.Action = "INSERT"
        Else
          objIFUND.Action = "UPDATE"
        End If
      End If

      objMessage = IFUNDManager.SubmitUser(objIFUND)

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
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=IFUND_APPROVALFORM" & "&t=" & Request.QueryString("t") & "&para1=" & txtUserID.Text & "&para2=" & txtRequestID.Text & "&para3=" & strPreviousRequestID & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

  Protected Sub chkLimitedAdmin_CheckedChanged()
    SetLimitedAdminAccess()
  End Sub

  Protected Sub chkAdminRole_CheckedChanged()
    SetLimitedAdminAccess()
  End Sub

  Protected Sub chkContract_CheckedChanged()
    SetContractAccess()
  End Sub

  Protected Sub lstStatusCode_DropDownCode_DataBound()

    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)

    If (lstStatusCode.Items(0).Value <> "") Then
      lstStatusCode.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    Else
      lstStatusCode.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    End If

  End Sub

  Protected Sub lstStatusCode_DropDownCode_PreRender()

    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)

    If (lstStatusCode.Items(0).Value <> "") Then
      lstStatusCode.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    Else
      lstStatusCode.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    End If

  End Sub

  Protected Sub lstGroupName_DropDownCode_DataBound()

    Dim lstGroupName As DropDownList = CType(frmUser.FindControl("lstGroupName"), DropDownList)

    If (lstGroupName.Items(0).Value <> "") Then
      lstGroupName.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    Else
      lstGroupName.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    End If

  End Sub

  Protected Sub lstGroupName_DropDownCode_PreRender()

    Dim lstGroupName As DropDownList = CType(frmUser.FindControl("lstGroupName"), DropDownList)

    If (lstGroupName.Items(0).Value <> "") Then
      lstGroupName.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    Else
      lstGroupName.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    End If

  End Sub

  Protected Sub lstGroupName_SelectedIndexChanged()
    Dim lstGroupName As DropDownList = CType(frmUser.FindControl("lstGroupName"), DropDownList)
    Dim lstGroupCompanyName As ListBox = CType(frmUser.FindControl("lstGroupCompanyName"), ListBox)
    txtSelectedGroupID.Value = lstGroupName.SelectedValue
    lstGroupCompanyName.DataBind()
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
    Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)
    Dim chkAdminRole As CheckBox = CType(frmUser.FindControl("chkAdminRole"), CheckBox)
    Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
    Dim chkFD As CheckBox = CType(frmUser.FindControl("chkFD"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
    Dim chkContractAdmin As CheckBox = CType(frmUser.FindControl("chkContractAdmin"), CheckBox)
    Dim lstUserRole As DropDownList = CType(frmUser.FindControl("lstUserRole"), DropDownList)
    ctrIfundCompanyBrowse.BindGridview(New List(Of IFUND))
    If lstCopyUser.SelectedValue = "" Then
      ctrIfundCompanyBrowse.System_Code = Request.QueryString("t")
      ctrIfundCompanyBrowse.User_ID = Request.QueryString("id")
      ctrIfundCompanyBrowse.Source_Table = Request.QueryString("sourceTable")
      ctrIfundCompanyBrowse.BindGridViewDB()
      ctrIfundCompanyBrowse.Lock_Mode = True
      chkAdminRole.Checked = False
      chkLimitedAdmin.Checked = False
      chkFD.Checked = False
      chkContract.Checked = False
      chkContractAdmin.Checked = False
      lstUserRole.SelectedValue = 1
    Else
      ctrIfundCompanyBrowse.System_Code = Request.QueryString("t")
      ctrIfundCompanyBrowse.User_ID = lstCopyUser.SelectedValue
      ctrIfundCompanyBrowse.Source_Table = Request.QueryString("sourceTable")
      ctrIfundCompanyBrowse.BindGridViewDB()
      ctrIfundCompanyBrowse.User_ID = Request.QueryString("id")
      ctrIfundCompanyBrowse.Lock_Mode = True
      Dim objMessage As MessageObject = New MessageObject
      Dim objIFUND As IFUND = IFUNDManager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
      If Not objIFUND Is Nothing Then
        chkAdminRole.Checked = objIFUND.Admin_Check
        chkLimitedAdmin.Checked = objIFUND.Limited_Admin
        chkFD.Checked = objIFUND.FD_Check
        chkContract.Checked = objIFUND.Contract_Check
        chkContractAdmin.Checked = objIFUND.ContractAdmin_Check
                lstUserRole.SelectedValue = objIFUND.User_Role

                BindgvwUserRoleSelected(objIFUND.User_Role)


                If Not String.IsNullOrEmpty(objIFUND.Privilege) Then
                    BindgvwUserRolePrivSelected(objIFUND.Privilege.Split(",").ToList())
                End If

                checkParentRolePriv()

            End If
    End If
    SetLimitedAdminAccess()
  End Sub

  'Protected Sub btnAddCompany_Click(ByVal sender As Object, ByVal e As System.EventArgs)
  '  Dim lstCompanyUser As ListBox = CType(frmUser.FindControl("lstCompanyUser"), ListBox)
  '  Dim lstGroupName As DropDownList = CType(frmUser.FindControl("lstGroupName"), DropDownList)
  '  If lstGroupName.SelectedValue = "" Then
  '    Call ShowPopupMessage(Resources.Message.SelectObject, "I")
  '    Return
  '  End If
  '  'Dim i As Integer
  '  'For i = 0 To lstCompanyUser.Items.Count - 1
  '  '  If lstGroupName.SelectedValue = lstCompanyUser.Items(i).Value Then
  '  '    Call ShowPopupMessage(Resources.Message.DuplicationRecordUserGroup, "I")
  '  '    Return
  '  '  End If
  '  'Next
  '  Dim objMessage As MessageObject = Nothing
  '  Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
  '  Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
  '  Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
  '  Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
  '  Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
  '  Dim lstUserRole As DropDownList = CType(frmUser.FindControl("lstUserRole"), DropDownList)
  '  Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
  '  Dim chkAdminRole As CheckBox = CType(frmUser.FindControl("chkAdminRole"), CheckBox)
  '  Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
  '  Dim chkFD As CheckBox = CType(frmUser.FindControl("chkFD"), CheckBox)
  '  Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
  '  Dim chkContractAdmin As CheckBox = CType(frmUser.FindControl("chkContractAdmin"), CheckBox)
  '  Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
  '  Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
  '  Dim dteEffective As Date = Date.Now
  '  Dim objIFUND As IFUND = New IFUND()
  '  objIFUND.System_Code = Request.QueryString("t")
  '  objIFUND.Group_ID = lstGroupName.SelectedValue
  '  objIFUND.User_ID = txtUserID.Text
  '  objIFUND.User_Name = txtUserName.Text
  '  objIFUND.Email = txtEmail.Text
  '  objIFUND.Employee_ID = txtEmployeeID.Text
  '  objIFUND.User_Role = lstUserRole.SelectedValue
  '  objIFUND.Status_User = lstStatusCode.SelectedValue
  '  objIFUND.Admin_Check = chkAdminRole.Checked
  '  objIFUND.Limited_Admin = chkLimitedAdmin.Checked
  '  objIFUND.FD_Check = chkFD.Checked
  '  objIFUND.Contract_Check = chkContract.Checked
  '  objIFUND.ContractAdmin_Check = chkContractAdmin.Checked
  '  objIFUND.Company_Code = GeneralManager.GetCurrentCompanyCode
  '  If txtEffectiveDate.Text <> "" Then
  '    objIFUND.Effective_Date = txtEffectiveDate.Text
  '    objIFUND.Effective_Time = txtEffectiveTime.Text
  '  Else
  '    objIFUND.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
  '    objIFUND.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
  '  End If
  '  objIFUND.Action = "UPDATE"
  '  If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
  '  objMessage = IFUNDManager.InsertUserGroupLinkComp(objIFUND)


  '  If (objMessage.MsgCode = "") Then '--- Check For Error      
  '    'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
  '    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
  '      lstCompanyUser.DataBind()
  '    Else
  '      Dim strTransType As String = String.Empty
  '      If Request.QueryString("type") IsNot Nothing Then
  '        strTransType = "&type=" & Request.QueryString("type")
  '      End If
  '      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
  '      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
  '        ApprovalManager.TransferEffectiveUser(False, objMessage)
  '        ReloadPage("")
  '      Else
  '        ReloadPage(GeneralManager.GetTemporaryTable)
  '      End If
  '    End If
  '  Else
  '    If (objMessage.MsgType = "W") Then '--- Duplication of Record
  '      Call ShowPopupMessage(Resources.IFUNDMessage.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
  '    Else '--- Other Errors
  '      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
  '    End If
  '  End If

  'End Sub

  'Protected Sub btnDeleteCompany_Click()

  '  Dim lstCompanyUser As ListBox = CType(frmUser.FindControl("lstCompanyUser"), ListBox)
  '  If lstCompanyUser.SelectedIndex = -1 Then
  '    Call ShowPopupMessage(Resources.Message.SelectObject, "I")
  '    Return
  '  End If

  '  Dim objMessage As MessageObject = Nothing
  '  Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
  '  Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
  '  Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
  '  Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
  '  Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
  '  Dim lstUserRole As DropDownList = CType(frmUser.FindControl("lstUserRole"), DropDownList)
  '  Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
  '  Dim chkAdminRole As CheckBox = CType(frmUser.FindControl("chkAdminRole"), CheckBox)
  '  Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
  '  Dim chkFD As CheckBox = CType(frmUser.FindControl("chkFD"), CheckBox)
  '  Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
  '  Dim chkContractAdmin As CheckBox = CType(frmUser.FindControl("chkContractAdmin"), CheckBox)
  '  Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
  '  Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
  '  Dim dteEffective As Date = Date.Now
  '  Dim objIFUND As IFUND = New IFUND()
  '  objIFUND.System_Code = Request.QueryString("t")
  '  objIFUND.Group_ID = lstCompanyUser.SelectedValue
  '  objIFUND.User_ID = txtUserID.Text
  '  objIFUND.User_Name = txtUserName.Text
  '  objIFUND.Email = txtEmail.Text
  '  objIFUND.Employee_ID = txtEmployeeID.Text
  '  objIFUND.User_Role = lstUserRole.SelectedValue
  '  objIFUND.Status_User = lstStatusCode.SelectedValue
  '  objIFUND.Admin_Check = chkAdminRole.Checked
  '  objIFUND.Limited_Admin = chkLimitedAdmin.Checked
  '  objIFUND.FD_Check = chkFD.Checked
  '  objIFUND.Contract_Check = chkContract.Checked
  '  objIFUND.ContractAdmin_Check = chkContractAdmin.Checked
  '  objIFUND.Company_Code = GeneralManager.GetCurrentCompanyCode
  '  If txtEffectiveDate.Text <> "" Then
  '    objIFUND.Effective_Date = txtEffectiveDate.Text
  '    objIFUND.Effective_Time = txtEffectiveTime.Text
  '  Else
  '    objIFUND.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
  '    objIFUND.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
  '  End If
  '  objIFUND.Action = "UPDATE"
  '  If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
  '  objMessage = IFUNDManager.DeleteUserGroupLinkComp(objIFUND)

  '  If (objMessage.MsgCode = "") Then '--- Check For Error      
  '    'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
  '    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
  '      lstCompanyUser.DataBind()
  '    Else
  '      Dim strTransType As String = String.Empty
  '      If Request.QueryString("type") IsNot Nothing Then
  '        strTransType = "&type=" & Request.QueryString("type")
  '      End If
  '      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
  '      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
  '        ApprovalManager.TransferEffectiveUser(False, objMessage)
  '        ReloadPage("")
  '      Else
  '        ReloadPage(GeneralManager.GetTemporaryTable)
  '      End If
  '    End If
  '  Else
  '    Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
  '  End If

  'End Sub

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

  Protected Sub lstStatusCode_DataBound(sender As Object, e As EventArgs)
    Dim lstStatusCode As DropDownList = DirectCast(sender, DropDownList)
    lstStatusCode.SelectedIndex = lstStatusCode.Items.IndexOf(lstStatusCode.Items.FindByText(DataBinder.Eval(frmUser.DataItem, "Status_User")))
  End Sub

  Protected Sub lstUserRole_DataBound(sender As Object, e As EventArgs)
    Dim lstUserRole As DropDownList = DirectCast(sender, DropDownList)
    lstUserRole.SelectedIndex = lstUserRole.Items.IndexOf(lstUserRole.Items.FindByValue(DataBinder.Eval(frmUser.DataItem, "User_Role")))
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
      Response.Redirect("IFUNDUserBrowse.aspx?t=" & Request.QueryString("t"))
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
    Response.Redirect("IFUNDUserEntry.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType)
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
        Dim btnUserRolePrivAdd As Button = CType(frmUser.FindControl("btnUserRolePrivAdd"), Button)
        Dim btnUserRoleAdd As Button = CType(frmUser.FindControl("btnUserRoleAdd"), Button)
        Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
    'Dim pnlRelatedCompany As Panel = CType(frmUser.FindControl("pnlRelatedCompany"), Panel)
    Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)
        Dim pnlEffectiveDate As Panel = CType(frmUser.FindControl("pnlEffectiveDate"), Panel)

        pnlEffectiveDate.Visible = rBlnValue
    btnSaveUser.Visible = rBlnValue
    btnSaveNewUser.Visible = rBlnValue
    btnDeleteUser.Visible = rBlnValue
    btnAddNewUser.Visible = Not rBlnValue
    btnAuditUser.Visible = Not rBlnValue
    btnPrintUser.Visible = Not rBlnValue
    btnCloseUser.Visible = Not rBlnValue
    'pnlRelatedCompany.Enabled = rBlnValue
    btnCopyProfile.Visible = Not rBlnValue
        btnSubmit.Visible = rBlnValue
        btnUserRolePrivAdd.Visible = rBlnValue
        'btnUserRoleAdd.Visible = rBlnValue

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
    LockingManager.SetEnableDisableObjectOnForm(ctrIfundCompanyBrowse, True)
        CheckRestriction_EditMode_AllButton()

        SetVisibleButton_gvwUserRolePrivSelected(rBlnValue)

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
    Dim txtApprovalStatus As HiddenField = CType(frmUser.FindControl("txtApprovalStatus"), HiddenField)
    Dim pnlApproval As Panel = CType(frmUser.FindControl("pnlApproval"), Panel)

    If rBlnTempTable = True Then
      If txtApprovalStatus.Value = "" Then
        pnlApproval.Visible = False

      Else
        pnlApproval.Visible = True
      End If
      pnlEffectiveDate.Visible = rBlnTempTable
    Else
      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)
      pnlEffectiveDate.Visible = blnEditMode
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
    Dim objIFUND As IFUND = Nothing
    Dim lstIFUND As List(Of IFUND) = New List(Of IFUND)
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim lstUserRole As DropDownList = CType(frmUser.FindControl("lstUserRole"), DropDownList)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    Dim chkAdminRole As CheckBox = CType(frmUser.FindControl("chkAdminRole"), CheckBox)
    Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
    Dim chkFD As CheckBox = CType(frmUser.FindControl("chkFD"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
    Dim chkContractAdmin As CheckBox = CType(frmUser.FindControl("chkContractAdmin"), CheckBox)
    'Dim lstCompanyUser As ListBox = CType(frmUser.FindControl("lstCompanyUser"), ListBox)

    Dim lblUserNameValueChanged As Label = CType(frmUser.FindControl("lblUserNameValueChanged"), Label)
    Dim lblEmailValueChanged As Label = CType(frmUser.FindControl("lblEmailValueChanged"), Label)
    Dim lblStatusValueChanged As Label = CType(frmUser.FindControl("lblStatusValueChanged"), Label)
    Dim lblLimitedAdminValueChanged As Label = CType(frmUser.FindControl("lblLimitedAdminValueChanged"), Label)
    Dim lblAdminRoleValueChanged As Label = CType(frmUser.FindControl("lblAdminRoleValueChanged"), Label)
    Dim lblUserRoleValueChanged As Label = CType(frmUser.FindControl("lblUserRoleValueChanged"), Label)
    Dim lblFDValueChanged As Label = CType(frmUser.FindControl("lblFDValueChanged"), Label)
    Dim lblContractValueChanged As Label = CType(frmUser.FindControl("lblContractValueChanged"), Label)
    Dim lblContractAdminValueChanged As Label = CType(frmUser.FindControl("lblContractAdminValueChanged"), Label)
    'Dim lblRelatedCompanyGroupValueChanged As Label = CType(frmUser.FindControl("lblRelatedCompanyGroupValueChanged"), Label)
    Dim lblEmployeeIDValueChanged As Label = CType(frmUser.FindControl("lblEmployeeIDValueChanged"), Label)
    Dim lblEffectiveDateValueChanged As Label = CType(frmUser.FindControl("lblEffectiveDateValueChanged"), Label)
    Dim objApproval As Approval

    objIFUND = IFUNDManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)
    lstIFUND = IFUNDManager.GetGroupLinkCompUsers(Request.QueryString("t"), "", txtUserID.Text, objMessage)

    objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Text, objMessage)
    If Not objApproval Is Nothing Then
      If objApproval.Request_Type = GeneralManager.GetRequestNew Then
        lblUserNameValueChanged.CssClass = "cssLabelOK"
        lblEmailValueChanged.CssClass = "cssLabelOK"
        lblStatusValueChanged.CssClass = "cssLabelOK"
        lblUserRoleValueChanged.CssClass = "cssLabelOK"
        lblAdminRoleValueChanged.CssClass = "cssLabelOK"
        lblLimitedAdminValueChanged.CssClass = "cssLabelOK"
        lblFDValueChanged.CssClass = "cssLabelOK"
        lblContractValueChanged.CssClass = "cssLabelOK"
        lblContractAdminValueChanged.CssClass = "cssLabelOK"
        lblEmployeeIDValueChanged.CssClass = "cssLabelOK"
        'lblRelatedCompanyGroupValueChanged.CssClass = "cssLabelOK"
      Else

        lblUserNameValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objIFUND.User_Name
        lblEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objIFUND.Email
        If lstStatusCode.Items.FindByValue(objIFUND.Status_User) Is Nothing Then
          lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
        Else
          lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstStatusCode.Items.FindByValue(objIFUND.Status_User).Text
        End If
        If lstUserRole.Items.FindByValue(objIFUND.User_Role) Is Nothing Then
          lblUserRoleValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
        Else
          lblUserRoleValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstUserRole.Items.FindByValue(objIFUND.User_Role).Text
        End If
        lblAdminRoleValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objIFUND.Admin_Check
        lblLimitedAdminValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objIFUND.Limited_Admin
        lblFDValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objIFUND.FD_Check
        lblContractValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objIFUND.Contract_Check
        lblContractAdminValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objIFUND.ContractAdmin_Check
        lblEmployeeIDValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objIFUND.Employee_ID
        'lblRelatedCompanyGroupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
        'For i = 0 To lstIFUND.Count - 1
        '  'lblRelatedCompanyGroupValueChanged.ToolTip = lblRelatedCompanyGroupValueChanged.ToolTip & vbCrLf & lstIFUND.Item(i).Group_Name
        'Next

      End If
    End If


    If objIFUND.User_Name <> txtUserName.Text Then
      lblUserNameValueChanged.Visible = True
    End If
    If objIFUND.Email <> txtEmail.Text Then
      lblEmailValueChanged.Visible = True
    End If
    If objIFUND.Status_User <> lstStatusCode.SelectedValue Then
      lblStatusValueChanged.Visible = True
    End If
    If objIFUND.User_Role <> lstUserRole.SelectedValue Then
      lblUserRoleValueChanged.Visible = True
    End If
    If objIFUND.Admin_Check <> chkAdminRole.Checked Then
      lblAdminRoleValueChanged.Visible = True
    End If
    If objIFUND.Limited_Admin <> chkLimitedAdmin.Checked Then
      lblLimitedAdminValueChanged.Visible = True
    End If
    If objIFUND.FD_Check <> chkFD.Checked Then
      lblFDValueChanged.Visible = True
    End If
    If objIFUND.Contract_Check <> chkContract.Checked Then
      lblContractValueChanged.Visible = True
    End If
    If objIFUND.ContractAdmin_Check <> chkContractAdmin.Checked Then
      lblContractAdminValueChanged.Visible = True
    End If
    If txtEmployeeID.Text <> objIFUND.Employee_ID Then
      lblEmployeeIDValueChanged.Visible = True
    End If
    If txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> "" Then
      lblEffectiveDateValueChanged.Visible = True
    End If

    'If lstIFUND.Count <> lstCompanyUser.Items.Count Then
    '  lblRelatedCompanyGroupValueChanged.Visible = True
    'Else
    '  For i = 0 To lstIFUND.Count - 1
    '    If lstIFUND.Item(i).Group_ID <> lstCompanyUser.Items(i).Value Then
    '      lblRelatedCompanyGroupValueChanged.Visible = True
    '    End If
    '  Next

    'End If
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)

    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)

  End Sub

  Protected Sub SetContractAccess()

    Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
    Dim chkContractAdmin As CheckBox = CType(frmUser.FindControl("chkContractAdmin"), CheckBox)

    If chkContract.Checked = True Then
      chkContractAdmin.Enabled = True
    Else
      chkContractAdmin.Enabled = False
      chkContractAdmin.Checked = False
    End If
  End Sub

  Protected Sub SetLimitedAdminAccess()
        Return
        Dim blnValue As Boolean
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
    Dim chkAdminRole As CheckBox = CType(frmUser.FindControl("chkAdminRole"), CheckBox)
    Dim chkFD As CheckBox = CType(frmUser.FindControl("chkFD"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
    Dim chkContractAdmin As CheckBox = CType(frmUser.FindControl("chkContractAdmin"), CheckBox)
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
    Dim pnlAdminSetup As Panel = CType(frmUser.FindControl("pnlAdminSetup"), Panel)
    Dim pnlLimitedAdminSetup As Panel = CType(frmUser.FindControl("pnlLimitedAdminSetup"), Panel)
    Dim pnlSetting As Panel = CType(frmUser.FindControl("pnlSetting"), Panel)
    'Dim pnlRelatedCompany As Panel = CType(frmUser.FindControl("pnlRelatedCompany"), Panel)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)

    blnValue = chkLimitedAdmin.Checked

    'hide company setting if selected user type is limited admin
    ctrIfundCompanyBrowse.Visible = Not chkLimitedAdmin.Checked
    If chkLimitedAdmin.Checked Then ctrIfundCompanyBrowse.RemoveCompany()

    If btnLockModeUser IsNot Nothing Then
      If btnLockModeUser.CommandArgument = "View" Then
        pnlAdminSetup.Enabled = Not blnValue
        pnlSetting.Enabled = Not blnValue
        'If pnlRelatedCompany IsNot Nothing Then
        '  pnlRelatedCompany.Enabled = Not blnValue
        'End If
        If blnValue = True Then
          chkFD.Checked = False
          chkContract.Checked = False
          chkContractAdmin.Checked = False
        End If
      End If
    Else
      pnlAdminSetup.Enabled = Not blnValue
      pnlSetting.Enabled = Not blnValue
      'If pnlRelatedCompany IsNot Nothing Then

      '  pnlRelatedCompany.Enabled = Not blnValue

      'End If
      If blnValue = True Then
        chkFD.Checked = False
        chkContract.Checked = False
        chkContractAdmin.Checked = False
      End If
    End If

    blnValue = chkAdminRole.Checked
    If btnLockModeUser IsNot Nothing Then
      If btnLockModeUser.CommandArgument = "View" Then
        pnlLimitedAdminSetup.Enabled = Not blnValue
      End If
    Else
      pnlLimitedAdminSetup.Enabled = Not blnValue
    End If

    'If Current User is Limited Admin, Should not be able to create/edit LimitedAdmin or Admin
    'If Current User is Limited Admin, should not be able to reset password for OtherLimitedAdmin or Admin
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject
    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    If objUser IsNot Nothing Then
      pnlLimitedAdminSetup.Enabled = False
      pnlAdminSetup.Enabled = False
      If (chkAdminRole.Checked = True Or chkLimitedAdmin.Checked = True) And btnLockModeUser IsNot Nothing Then
        If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
        'btnLockModeUser.CssClass = "cssButtonDisabled"
        btnLockModeUser.Visible = False
        If btnResetPassword IsNot Nothing And txtUserID.Text <> GeneralManager.GetCurrentUserID Then
          'btnResetPassword.CssClass = "cssButtonMidDisabled"
          btnResetPassword.Visible = False
        End If
      End If

      'Check for Admin/LimitedAdmin profile should not be used for Copy Profile
      If (chkAdminRole.Checked = True Or chkLimitedAdmin.Checked = True) And btnCopyProfile IsNot Nothing Then
        btnCopyProfile.Visible = False
        'btnCopyProfile.CssClass = "cssButtonMidDisabled"
      End If

    End If

  End Sub

    Public Sub BindgvwUserRoleSelected(userrole As Integer)

        If userrole = 0 Then
            userrole = 999
        End If


        Dim gvwUserRoleSelected As GridView = CType(frmUser.FindControl("gvwUserRoleSelected"), GridView)


        For i = 0 To gvwUserRoleSelected.Rows.Count - 1
            Dim chkSelect As CheckBox = CType(gvwUserRoleSelected.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim hdRoleID_gvwUserRoleSelected As HiddenField = CType(gvwUserRoleSelected.Rows(i).Cells(1).FindControl("hdRoleID_gvwUserRoleSelected"), HiddenField)
            If hdRoleID_gvwUserRoleSelected.Value = userrole Then
                chkSelect.Checked = True
            Else
                chkSelect.Checked = False

            End If
        Next


    End Sub
    Public Sub SetVisibleButton_gvwUserRolePrivSelected(rbvalue As Boolean)


        Dim gv As GridView = CType(frmUser.FindControl("gvwUserRolePrivSelected"), GridView)


        For i = 0 To gv.Rows.Count - 1


            Dim btnUserRolePrivSelectedDelete As Button = CType(gv.Rows(i).Cells(2).FindControl("btnUserRolePrivSelectedDelete"), Button)

            btnUserRolePrivSelectedDelete.Visible = rbvalue

        Next


    End Sub
    Public Sub BindgvwUserRolePrivSelected(userrole As List(Of String))

        ViewState("UserRolePriv") = ""
        Dim strUserRolePriv = "0"
        If (userrole.Count > 0) Then
            strUserRolePriv = String.Join(",", userrole)
            ViewState("UserRolePriv") = strUserRolePriv
        End If
        Dim gvwUserRolePrivSelected As GridView = CType(frmUser.FindControl("gvwUserRolePrivSelected"), GridView)
        gvwUserRolePrivSelected.DataSource = IFUNDManager.GetRolePrivList(Request.QueryString("t"), strUserRolePriv)
        gvwUserRolePrivSelected.DataBind()




        Dim gvwUserRolePriv As GridView = getGvwUserRolePriv()


        For i = 0 To gvwUserRolePriv.Rows.Count - 1

            Dim chkSelect As CheckBox = CType(gvwUserRolePriv.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim hdRoleID_gvwUserRolePriv As HiddenField = CType(gvwUserRolePriv.Rows(i).Cells(1).FindControl("hdRoleID_gvwUserRolePriv"), HiddenField)
            Dim parentId As HiddenField = CType(gvwUserRolePriv.Rows(i).Cells(1).FindControl("hdParentRoleID_gvwUserRolePriv"), HiddenField)


            chkSelect.Checked = False
            chkSelect.Enabled = True

            For Each obj In userrole
                If hdRoleID_gvwUserRolePriv.Value = obj Then
                    chkSelect.Checked = True
                    chkSelect.Enabled = False
                    Exit For
                Else
                    chkSelect.Checked = False
                    chkSelect.Enabled = True
                End If
            Next

        Next

        checkParentRolePriv()

    End Sub

    Private Function getSelectedRole() As String

        Dim gvwUserRoleSelected As GridView = CType(frmUser.FindControl("gvwUserRoleSelected"), GridView)


        For i = 0 To gvwUserRoleSelected.Rows.Count - 1
            Dim chkSelect As CheckBox = CType(gvwUserRoleSelected.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim hdRoleID_gvwUserRoleSelected As HiddenField = CType(gvwUserRoleSelected.Rows(i).Cells(1).FindControl("hdRoleID_gvwUserRoleSelected"), HiddenField)
            If (chkSelect.Checked) Then
                Return hdRoleID_gvwUserRoleSelected.Value
                Exit For
            End If
        Next

        Return ""

    End Function

    Public Sub checkParentRolePriv()


        Dim gv As GridView = getGvwUserRolePriv()

        For i = 0 To gv.Rows.Count - 1
            'parent
            Dim ck_parent As CheckBox = CType(gv.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim roleID As HiddenField = CType(gv.Rows(i).Cells(1).FindControl("hdRoleID_gvwUserRolePriv"), HiddenField)

            For g = 0 To gv.Rows.Count - 1

                Dim ck As CheckBox = CType(gv.Rows(g).Cells(0).FindControl("chkSelect"), CheckBox)
                Dim parentID As HiddenField = CType(gv.Rows(g).Cells(1).FindControl("hdParentRoleID_gvwUserRolePriv"), HiddenField)

                If (roleID.Value = parentID.Value) Then
                    If (ck_parent.Checked) Then

                        If (ck.Enabled = False And ck.Checked = True) Then
                        Else
                            ck.Enabled = True
                        End If
                    Else
                        ck.Enabled = False
                        ck.Checked = False
                    End If

                End If
            Next



        Next


    End Sub


    Private Sub SaveInitialData()
        'For change validation
        If Not IsPostBack Then



            Dim coll As New NameValueCollection
            Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)
            coll.Add("User_Name", DataBinder.Eval(frmUser.DataItem, "User_Name"))
            coll.Add("Email", DataBinder.Eval(frmUser.DataItem, "Email"))
            coll.Add("Request_Remarks", DataBinder.Eval(frmUser.DataItem, "Request_Remarks"))
            coll.Add("Effective_Date", DataBinder.Eval(frmUser.DataItem, "Effective_Date"))
            coll.Add("Effective_Time", DataBinder.Eval(frmUser.DataItem, "Effective_Time"))
            coll.Add("User_Role", DataBinder.Eval(frmUser.DataItem, "User_Role"))
            coll.Add("Admin_Check", DataBinder.Eval(frmUser.DataItem, "Admin_Check"))
            coll.Add("Limited_Admin", DataBinder.Eval(frmUser.DataItem, "Limited_Admin"))
            coll.Add("FD_Check", DataBinder.Eval(frmUser.DataItem, "FD_Check"))
            coll.Add("Contract_Check", DataBinder.Eval(frmUser.DataItem, "Contract_Check"))
            coll.Add("ContractAdmin_Check", DataBinder.Eval(frmUser.DataItem, "ContractAdmin_Check"))
            coll.Add("Company_Setting", String.Empty)
            If ctrIfundCompanyBrowse.GetCompanyList() IsNot Nothing Then
                coll.Add("Company_Setting", String.Join(",", (From obj As IFUND In ctrIfundCompanyBrowse.GetCompanyList() Select obj.Group_ID).ToList()))
            Else
                coll.Add("Company_Setting", String.Empty)
            End If
            coll.Add("Privilege", DataBinder.Eval(frmUser.DataItem, "Privilege"))
            OldData = coll
        End If

        Dim strUserRole As String = DataBinder.Eval(frmUser.DataItem, "Privilege")
        If Not String.IsNullOrEmpty(strUserRole) Then
            BindgvwUserRolePrivSelected(strUserRole.Split(",").ToList())
        End If


        BindgvwUserRoleSelected(DataBinder.Eval(frmUser.DataItem, "User_Role"))

        checkParentRolePriv()

    End Sub

  Private Function CheckDataChanged(ByRef rObjMessage As MessageObject) As Boolean

    Dim blnChangedData As Boolean = False
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim lstUserRole As DropDownList = CType(frmUser.FindControl("lstUserRole"), DropDownList)
    Dim chkAdminRole As CheckBox = CType(frmUser.FindControl("chkAdminRole"), CheckBox)
    Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
    Dim chkFD As CheckBox = CType(frmUser.FindControl("chkFD"), CheckBox)
    Dim chkContract As CheckBox = CType(frmUser.FindControl("chkContract"), CheckBox)
    Dim chkContractAdmin As CheckBox = CType(frmUser.FindControl("chkContractAdmin"), CheckBox)
    Dim ctrIfundCompanyBrowse As IfundCompanyBrowse = CType(frmUser.FindControl("ctrIfundCompanyBrowse"), IfundCompanyBrowse)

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
          String.Compare(OldData("Request_Remarks"), txtRemarks.Text, True) <> 0 Or
          String.Compare(OldData("User_Role"), getSelectedRole(), True) <> 0 Or
          String.Compare(OldData("Privilege"), ViewState("UserRolePriv"), True) <> 0 Or
          CBool(OldData("Admin_Check")) <> chkAdminRole.Checked Or
          CBool(OldData("Limited_Admin")) <> chkLimitedAdmin.Checked Or
          CBool(OldData("FD_Check")) <> chkFD.Checked Or
          CBool(OldData("Contract_Check")) <> chkContract.Checked Or
          CBool(OldData("ContractAdmin_Check")) <> chkContractAdmin.Checked Then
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
        'Company Setting
        If Not blnChangedData And ctrIfundCompanyBrowse.GetCompanyList() IsNot Nothing Then
          Dim oldCompanySetting As List(Of String) = OldData("Company_Setting").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldCompanySetting.Count <> ctrIfundCompanyBrowse.GetCompanyList().Count Then
            blnChangedData = True
          Else
            For Each obj In ctrIfundCompanyBrowse.GetCompanyList()
              If oldCompanySetting.IndexOf(obj.Group_ID) = -1 Then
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
    'Dim pnlRelatedCompany As Panel = CType(frmUser.FindControl("pnlRelatedCompany"), Panel)
    Dim pnlAdminSetup As Panel = CType(frmUser.FindControl("pnlAdminSetup"), Panel)
    Dim pnlLimitedAdminSetup As Panel = CType(frmUser.FindControl("pnlLimitedAdminSetup"), Panel)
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
        ' btnReactivateUser.CssClass = "cssButtonMidDisabled"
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
        'pnlRelatedCompany.Enabled = False
        pnlAdminSetup.Enabled = False
        pnlLimitedAdminSetup.Enabled = False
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
      'btnLockModeUser.CssClass = "cssButton"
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
      btnLockModeUser.Enabled = False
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
        ' btnLockModeUser.CssClass = "cssButtonDisabled"
        btnReactivateUser.Visible = False
        'btnReactivateUser.CssClass = "cssButtonMidDisabled"
        btnSubmit.Visible = False
        'btnSubmit.CssClass = "cssButtonDisabled"
        btnAcknowledge.Visible = False
        'btnAcknowledge.CssClass = "cssButtonMidDisabled"
        btnPrintUser.Visible = False
        ' btnPrintUser.CssClass = "cssButtonDisabled"
      Else
        Dim objIFUND As IFUND
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        objIFUND = IFUNDManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
        If objIFUND.User_ID <> "" Then
          If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
          btnLockModeUser.Visible = False
          'btnLockModeUser.CssClass = "cssButtonDisabled"
          btnReactivateUser.Visible = False
          'btnReactivateUser.CssClass = "cssButtonMidDisabled"
          btnSubmit.Visible = False
          'btnSubmit.CssClass = "cssButtonDisabled"
          btnAcknowledge.Visible = False
          ' btnAcknowledge.CssClass = "cssButtonMidDisabled"
          btnPrintUser.Visible = False
          'btnPrintUser.CssClass = "cssButtonDisabled"
        Else
          btnLockModeUser.Visible = True
          If btnLockModeUser.CommandArgument = "View" Then
            btnSubmit.Visible = True
            ' btnSubmit.CssClass = "cssButton"
          Else
            btnSubmit.Visible = False
            'btnSubmit.CssClass = "cssButtonDisabled"
          End If
        End If
      End If
    End If
  End Sub

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IFUH002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IFUH003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserButton()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)

    If (UserManager.GetIsRestrictedAccess("IFUH007", True)) Then
      btnLockModeUser.Visible = False
      'btnLockModeUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)

    If (UserManager.GetIsRestrictedAccess("IFUH005", True)) Then
      btnSaveUser.Visible = False
      'btnSaveUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("IFUH004", True)) Or (UserManager.GetIsRestrictedAccess("IFUH005", True)) Then
      btnSaveNewUser.Visible = False
      'btnSaveNewUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserButton()

    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)

    If (UserManager.GetIsRestrictedAccess("IFUH006", True)) Then
      btnDeleteUser.Visible = False
      'btnDeleteUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserButton()

    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("IFUH004", True)) Then
      btnAddNewUser.Visible = False
      ' btnAddNewUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserButton()

    'Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("IFUH008", True)) Then
    '  btnAuditUser.Enabled = False
    '  btnAuditUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintUserButton()

    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)

    If (UserManager.GetIsRestrictedAccess("IFUH009", True)) Then
      btnPrintUser.Visible = False
      'btnPrintUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_ResetPasswordUserButton()

    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)

    If (UserManager.GetIsRestrictedAccess("IFUH010", True)) Then
      btnResetPassword.Visible = False
      'btnResetPassword.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_UserPasswordAccess()

    'Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)

    'If (UserManager.GetIsRestrictedAccess("IFUH011", True)) Then
    '  lblUserPassword.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_ReactivateUserButton()

    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)

    If (UserManager.GetIsRestrictedAccess("IFUH013", True)) Then
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SubmitUserButton()

    Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)

    If (UserManager.GetIsRestrictedAccess("IFUH014", True)) Then
      btnSubmit.Visible = False
      'btnSubmit.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_CopyProfileButton()

    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)

    If (UserManager.GetIsRestrictedAccess("IFUH015", True)) Then
      btnCopyProfile.Visible = False
      ' btnCopyProfile.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

#End Region

End Class
