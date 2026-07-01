Imports System.IO
Imports System.Collections.Generic
Partial Class HDPTechnicianEntry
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
      Dim lblActive As Label = CType(frmUser.FindControl("lblActive"), Label)
      Dim lblPhoneNo As Label = CType(frmUser.FindControl("lblPhoneNo"), Label)
      Dim lblMobileNo As Label = CType(frmUser.FindControl("lblMobileNo"), Label)
      Dim lblDepartment As Label = CType(frmUser.FindControl("lblDepartment"), Label)
      'Dim lblSubDepartment As Label = CType(frmUser.FindControl("lblSubDepartment"), Label)
      Dim lblJobTitle As Label = CType(frmUser.FindControl("lblJobTitle"), Label)
      Dim lblLocation As Label = CType(frmUser.FindControl("lblLocation"), Label)
      Dim lblDefaultGroup As Label = CType(frmUser.FindControl("lblDefaultGroup"), Label)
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
      Dim rfvDefaultGroup As RequiredFieldValidator = CType(frmUser.FindControl("rfvDefaultGroup"), RequiredFieldValidator)
      Dim cvDefaultGroup As CustomValidator = CType(frmUser.FindControl("cvDefaultGroup"), CustomValidator)
      Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
      Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
      Dim pnlDefaultGroup As Panel = CType(frmUser.FindControl("pnlDefaultGroup"), Panel)
      Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

      '--- Set Language

      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      Dim txtSystemDesc As TextBox = CType(frmUser.FindControl("txtSystemDesc"), TextBox)
      Dim txtSystemCompanyName As TextBox = CType(frmUser.FindControl("txtSystemCompanyName"), TextBox)
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.HDPCaption.ScreenTechnicianBrowse & " > " & objSystemAccess.System_Description & " " & Resources.HDPCaption.ScreenTechnicianEntry
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.HDPCaption.ScreenTechnicianEntry

      If btnSaveUser IsNot Nothing Then btnSaveUser.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSaveUser, Nothing) + ";")

      lblUserID.Text = Resources.Caption.UserID
      lblUserName.Text = Resources.Caption.UserName

      lblEmail.Text = Resources.Caption.Email
      lblEmployeeID.Text = Resources.Caption.EmployeeID
      lblActive.Text = Resources.Caption.Active
      lblPhoneNo.Text = Resources.HDPCaption.PhoneNo
      lblMobileNo.Text = Resources.HDPCaption.MobileNo

      lblDepartment.Text = Resources.HDPCaption.Department
      'lblSubDepartment.Text = Resources.HDPCaption.SubDepartment
      lblJobTitle.Text = Resources.HDPCaption.JobTitle
      lblLocation.Text = Resources.HDPCaption.Location
      lblDefaultGroup.Text = Resources.HDPCaption.DefaultGroup
      If lblEffectiveDate IsNot Nothing Then lblEffectiveDate.Text = Resources.Caption.RequestEffectiveDate
            If lblRemarks IsNot Nothing Then lblRemarks.Text = Resources.Caption.ReasonForSystemAccessRequest

            btnSaveUser.Text = Resources.Caption.ButtonSaveAsDraft
      btnSaveNewUser.Text = Resources.Caption.ButtonSaveNew
      btnCloseUser.Text = Resources.Caption.ButtonClose
      btnSubmit.Text = Resources.Caption.ButtonSubmit
      btnHelp.Text = Resources.Caption.ButtonHelp

      If btnSubmit IsNot Nothing Then btnSubmit.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSubmit, Nothing) + ";")

      rfvUserName.ErrorMessage = Resources.Message.UserNameRequired
      rfvEmail.ErrorMessage = Resources.Message.EmailRequired
      revEmail.ErrorMessage = Resources.Message.RegularExpressionValidatorEmail
      revRemarks.ErrorMessage = Resources.Message.InvalidRemarks

      txtCompanyCode.Value = GeneralManager.GetCurrentCompanyCode
      If objSystemAccess.System_Description.Contains("Travel") Then
        pnlDefaultGroup.Visible = False
        rfvDefaultGroup.Enabled = False
        cvDefaultGroup.Enabled = False
      End If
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
        Dim btnResetDoneOK As Button = CType(frmUser.FindControl("btnResetDoneOK"), Button)
        Dim btnReactivateUserOK As Button = CType(frmUser.FindControl("btnReactivateUserOK"), Button)
        Dim btnReactivateUserCancel As Button = CType(frmUser.FindControl("btnReactivateUserCancel"), Button)
        Dim lblDeleteUserTitle As Label = CType(frmUser.FindControl("lblDeleteUserTitle"), Label)
        Dim lblResetPasswordTitle As Label = CType(frmUser.FindControl("lblResetPasswordTitle"), Label)
        Dim lblResetPasswordDoneTitle As Label = CType(frmUser.FindControl("lblResetPasswordDoneTitle"), Label)
        Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)
        Dim lblReactivateUserTitle As Label = CType(frmUser.FindControl("lblReactivateUserTitle"), Label)
        Dim lblWarningResetPasswordTitle As Label = CType(frmUser.FindControl("lblWarningResetPasswordTitle"), Label)
        Dim litDeleteUserConfirmation As Literal = CType(frmUser.FindControl("litDeleteUserConfirmation"), Literal)
        Dim litResetPasswordConfirmation As Literal = CType(frmUser.FindControl("litResetPasswordConfirmation"), Literal)
        Dim litResetPasswordDone As Literal = CType(frmUser.FindControl("litResetPasswordDone"), Literal)
        Dim litReactivateUserConfirmation As Literal = CType(frmUser.FindControl("litReactivateUserConfirmation"), Literal)
        Dim litWarningResetPassword As Literal = CType(frmUser.FindControl("litWarningResetPassword"), Literal)

        Dim lblTechnicianRole As Label = CType(frmUser.FindControl("lblTechnicianRole"), Label)
        Dim lblTechnicianGroup As Label = CType(frmUser.FindControl("lblTechnicianGroup"), Label)
        Dim pnlTechnicianGroup As Panel = CType(frmUser.FindControl("pnlTechnicianGroup"), Panel)
        If objSystemAccess.System_Description.Contains("Travel") Then
          pnlTechnicianGroup.Visible = False
        End If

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

        lblTechnicianRole.Text = Resources.HDPCaption.Role
        lblTechnicianGroup.Text = Resources.HDPCaption.Group
      Else '--- NEW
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

      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

      Dim ctrHDPTechnicianGroupBrowse As HDPTechnicianGroupBrowse = CType(frmUser.FindControl("ctrHDPTechnicianGroupBrowse"), HDPTechnicianGroupBrowse)
      ctrHDPTechnicianGroupBrowse.System_Code = Request.QueryString("t")
      ctrHDPTechnicianGroupBrowse.User_ID = Request.QueryString("id")
      ctrHDPTechnicianGroupBrowse.Source_Table = Request.QueryString("sourceTable")
      ctrHDPTechnicianGroupBrowse.BindGridViewDB()

    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()

      Dim ctrHDPTechnicianGroupBrowse As HDPTechnicianGroupBrowse = CType(frmUser.FindControl("ctrHDPTechnicianGroupBrowse"), HDPTechnicianGroupBrowse)
      ctrHDPTechnicianGroupBrowse.System_Code = Request.QueryString("t")
      ctrHDPTechnicianGroupBrowse.Lock_Mode = True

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

      Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
      'Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)

      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

      '--- Set expression
      revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig

      SetLimitedAdminAccess()

      '-- set button in view mode if it's
      If Not IsPostBack Then
        'Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)
        'If (blnEditMode) Then
        '  btnLockModeUser_Click()
        'End If
      End If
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
      ' Dim revADAccount As RegularExpressionValidator = CType(frmUser.FindControl("revADAccount"), RegularExpressionValidator)
      Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)
      Dim txtOrgStructDept As HiddenField = CType(frmUser.FindControl("txtOrgStructDept"), HiddenField)
      Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
      Dim chkActive As CheckBox = CType(frmUser.FindControl("chkActive"), CheckBox)

      '--- Set expression
      revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
      revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      'revADAccount.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

      chkActive.Checked = True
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
    ' Dim txtADAccount As TextBox = CType(frmUser.FindControl("txtADAccount"), TextBox)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    ' Dim lstSubDepartment As DropDownList = CType(frmUser.FindControl("lstSubDepartment"), DropDownList)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    Dim lstDefaultGroup As DropDownList = CType(frmUser.FindControl("lstDefaultGroup"), DropDownList)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim objMessage As MessageObject = New MessageObject()
    'If UserManager.ValidateActiveDirectoryUser(txtUserID.Text, objMessage) = False Then
    '  If objMessage.MsgCode <> "" Then
    '    Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    '  Else
    '    Call ShowPopupMessage(Resources.HDPMessage.InvalidUserID, "E")
    '  End If
    '  e.Cancel = True
    '  Exit Sub
    'End If
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

    If objSystemAccess IsNot Nothing Then
      If objSystemAccess.UserID_Format = "2" Then
        If HDPManager.GetTechnicianIDByEmployeeID(Request.QueryString("t"), txtEmployeeID.Text, objMessage) <> 0 Then
          Call ShowPopupMessage(Resources.Message.DuplicationRecordUser, "E")
          e.Cancel = True
          Exit Sub
        End If
      Else
      End If
    End If
    If HDPManager.GetTechnicianIDByLoginID(Request.QueryString("t"), txtUserID.Text, objMessage) <> 0 Then
      Call ShowPopupMessage(Resources.Message.DuplicationRecordUser, "E")
      e.Cancel = True
      Exit Sub
    End If
    If objSystemAccess.UserID_Format = "2" Then
      'No need to check requester for "Travel"
    Else
      If HDPManager.GetUserIDByLoginID(Request.QueryString("t"), txtUserID.Text, objMessage) <> 0 Then
        Call ShowPopupMessage(Resources.Message.DuplicationRecordUser, "E")
        e.Cancel = True
        Exit Sub
      End If
    End If

    Dim ctrHDPTechnicianGroupBrowse As HDPTechnicianGroupBrowse = CType(frmUser.FindControl("ctrHDPTechnicianGroupBrowse"), HDPTechnicianGroupBrowse)
    If ctrHDPTechnicianGroupBrowse.Count() = 0 Then
      Call ShowPopupMessage(Resources.Message.RoleRequired, "E")
      e.Cancel = True
      Exit Sub
    End If

    '--- Save User Roles
    ctrHDPTechnicianGroupBrowse.Source_Table = GeneralManager.GetTemporaryTable
    ctrHDPTechnicianGroupBrowse.User_ID = txtUserID.Text
    ctrHDPTechnicianGroupBrowse.SaveUserRoles()


    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("System_Code") = Request.QueryString("t")
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
    If lstDepartment.SelectedValue <> "" Then
      e.Values("Department_ID") = lstDepartment.SelectedValue
    End If
    'If lstSubDepartment.SelectedValue <> "" Then
    '  e.Values("SubDepartment_ID") = lstSubDepartment.SelectedValue
    'End If
    If lstLocation.SelectedValue <> "" Then
      e.Values("Location_ID") = lstLocation.SelectedValue
    End If
    If lstDefaultGroup.SelectedValue <> "" Then
      e.Values("Group_ID") = lstDefaultGroup.SelectedValue
    End If

  End Sub

  Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUser.ItemUpdating
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    'Dim lstSubDepartment As DropDownList = CType(frmUser.FindControl("lstSubDepartment"), DropDownList)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    Dim lstDefaultGroup As DropDownList = CType(frmUser.FindControl("lstDefaultGroup"), DropDownList)

    Dim ctrHDPTechnicianGroupBrowse As HDPTechnicianGroupBrowse = CType(frmUser.FindControl("ctrHDPTechnicianGroupBrowse"), HDPTechnicianGroupBrowse)
    If ctrHDPTechnicianGroupBrowse.Count() = 0 Then
      Call ShowPopupMessage(Resources.Message.RoleRequired, "E")
      e.Cancel = True
      Exit Sub
    End If

    '--- Save User Roles
    ctrHDPTechnicianGroupBrowse.Source_Table = GeneralManager.GetTemporaryTable
    ctrHDPTechnicianGroupBrowse.User_ID = txtUserID.Text
    ctrHDPTechnicianGroupBrowse.SaveUserRoles()



    txtSaveNew.Value = e.CommandArgument
     
    e.NewValues("Action") = "UPDATE"
    e.NewValues("System_Code") = Request.QueryString("t")
    e.NewValues("Company_Code") = GeneralManager.GetCurrentCompanyCode
    If lstDepartment.SelectedValue <> "" Then
      e.NewValues("Department_ID") = lstDepartment.SelectedValue
    End If
    'If lstSubDepartment.SelectedValue <> "" Then
    '  e.NewValues("SubDepartment_ID") = lstSubDepartment.SelectedValue
    'End If
    If lstLocation.SelectedValue <> "" Then
      e.NewValues("Location_ID") = lstLocation.SelectedValue
    End If
    If lstDefaultGroup.SelectedValue <> "" Then
      e.NewValues("Group_ID") = lstDefaultGroup.SelectedValue
    End If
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
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    e.Keys("Action") = "DELETE"
    e.Keys("System_Code") = Request.QueryString("t")
    e.Keys("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Keys("User_ID") = txtUserIDO.Value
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
      'Dim txtADAccount As TextBox = CType(frmUser.FindControl("txtADAccount"), TextBox)
      Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
      Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
      Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
      Dim dteEffective As Date = Date.Now
      Dim objMessage As MessageObject = Nothing
      Dim rStrUserID As String = e.ReturnValue.ReturnKey
      Dim strTransType As String = String.Empty
      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If

      Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
      If lstCopyUser.SelectedValue <> "" Then

        Dim lstTechnicianRole As List(Of HDP) = New List(Of HDP)
        Dim objTechnicianRole As HDP
        Dim lstTechnicianGroup As List(Of HDP) = New List(Of HDP)
        Dim objTechnicianGroup As HDP
        lstTechnicianRole = HDPManager.GetTechnicianRoles(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage, "")
        lstTechnicianGroup = HDPManager.GetTechnicianGroups(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage, "")

        For i = 0 To lstTechnicianRole.Count - 1
          objTechnicianRole = lstTechnicianRole(i)
          objTechnicianRole = HDPManager.GetTechnicianRole(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objTechnicianRole.Role_ID, objMessage)
          objTechnicianRole.Source_Table_Type = GeneralManager.GetTemporaryTable
          objTechnicianRole.Action = "INSERT"
          objTechnicianRole.User_ID = rStrUserID
          HDPDB.InsertTechnicianRole(objTechnicianRole, objMessage)
          If (objMessage.MsgCode <> "") Then
            If (objMessage.MsgType = "W") Then '--- Duplication of Record
              Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            Else '--- Other Errors
              Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            End If
          End If
        Next

        For i = 0 To lstTechnicianGroup.Count - 1
          objTechnicianGroup = lstTechnicianGroup(i)
          objTechnicianGroup = HDPManager.GetTechnicianGroup(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objTechnicianGroup.Group_ID, objMessage)
          objTechnicianGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
          objTechnicianGroup.Action = "INSERT"
          objTechnicianGroup.User_ID = rStrUserID
          HDPDB.InsertTechnicianGroup(objTechnicianGroup, objMessage)
          If (objMessage.MsgCode <> "") Then
            If (objMessage.MsgType = "W") Then '--- Duplication of Record
              Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            Else '--- Other Errors
              Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            End If
          End If
        Next


      End If


    


      'Save ApprovalForm
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, "T" & rStrUserID, objMessage)
      Dim objRequest As SystemAccess = Nothing
      objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, txtEmployeeID.Text, "", "T", objMessage)
      If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, objSystemUser.Approval_Form, objRequest.Request_ID, txtEmployeeID.Text, rStrUserID)
      'End Save ApprovalForm


      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUser_Click()
      Else
        'Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
        If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
          'ApprovalManager.TransferEffectiveUser(True, objMessage)
          ApprovalManager.TransferHDPUsers(objSystemAccess, "", objMessage)
          rStrUserID = HDPManager.GetTechnicianIDByLoginID(Request.QueryString("t"), txtUserID.Text, objMessage)
          Response.Redirect("HDPTechnicianEntry.aspx?id=" & rStrUserID & "&t=" & Request.QueryString("t") & "&sourceTable=" & strTransType)
          'BackToRequestList()
        Else
          Response.Redirect("HDPTechnicianEntry.aspx?id=" & rStrUserID & "&t=" & Request.QueryString("t") & "&sourceTable=" & GeneralManager.GetTemporaryTable & strTransType)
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
      Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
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
          ApprovalManager.TransferHDPUsers(objSystemAccess, "", objMessage)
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
    Response.Redirect("HDPTechnicianEntry.aspx?t=" & Request.QueryString("t"))
  End Sub

  Protected Sub btnAddNewTechnicianRole_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Response.Redirect("HDPTechnicianRoleEntry.aspx?t=" & Request.QueryString("t") & "&uid=" & txtUserIDO.Value & "&sourceTable=" & Request.QueryString("sourceTable") & strTransType)
  End Sub

  Protected Sub btnAddNewTechnicianGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Response.Redirect("HDPTechnicianGroupEntry.aspx?t=" & Request.QueryString("t") & "&uid=" & txtUserIDO.Value & "&sourceTable=" & Request.QueryString("sourceTable") & strTransType)
  End Sub

  Protected Sub btnLockModeUser_Click()
    Dim ctrHDPTechnicianGroupBrowse As HDPTechnicianGroupBrowse = CType(frmUser.FindControl("ctrHDPTechnicianGroupBrowse"), HDPTechnicianGroupBrowse)
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)

    If btnLockModeUser Is Nothing Then Exit Sub

    If (btnLockModeUser.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewUserButton()
      Call CheckRestriction_EditMode_AuditUserButton()
      Call CheckRestriction_EditMode_PrintUserButton()

      ctrHDPTechnicianGroupBrowse.Lock_Mode = False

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

      ctrHDPTechnicianGroupBrowse.Lock_Mode = True
    End If

  End Sub

  Protected Sub btnAuditUser_Click()

    'Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    'Response.Redirect("HDPUserAudit.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

  End Sub



  Protected Sub btnSaveUser_Click()
    'frmUser.UpdateItem(True)
    Dim objMessage As MessageObject = New MessageObject
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    'Dim txtADAccount As TextBox = CType(frmUser.FindControl("txtADAccount"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim chkActive As CheckBox = CType(frmUser.FindControl("chkActive"), CheckBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    'Dim lstSubDepartment As DropDownList = CType(frmUser.FindControl("lstSubDepartment"), DropDownList)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    Dim lstDefaultGroup As DropDownList = CType(frmUser.FindControl("lstDefaultGroup"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    Dim objHDP As HDP = New HDP()
    Dim strTransType As String = String.Empty
    Dim txtRequestType As HiddenField = CType(frmUser.FindControl("txtRequestType"), HiddenField)

    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Dim cvDefaultGroup As CustomValidator = CType(frmUser.FindControl("cvDefaultGroup"), CustomValidator)
    Dim cvLocation As CustomValidator = CType(frmUser.FindControl("cvLocation"), CustomValidator)
    Dim cvDepartment As CustomValidator = CType(frmUser.FindControl("cvDepartment"), CustomValidator)

    If cvDefaultGroup.IsValid = False Or cvLocation.IsValid = False Or cvDepartment.IsValid = False Then
      Exit Sub
    End If



    objHDP.System_Code = Request.QueryString("t")
    If txtUserIDO IsNot Nothing Then
      objHDP.User_ID = txtUserIDO.Value
    Else
      'objHDP.User_ID = txtUserID.Text
      Randomize()
      objHDP.User_ID = Int((10000000 * Rnd()) + 99000).ToString
    End If

    objHDP.User_Login_ID = txtUserID.Text
    objHDP.User_Name = txtUserName.Text
    objHDP.Email = txtEmail.Text
    objHDP.Employee_ID = txtEmployeeID.Text
    objHDP.Status_User = chkActive.Checked
    objHDP.Contact_No = txtPhoneNo.Text
    objHDP.Mobile_No = txtMobileNo.Text
    If txtRequestType Is Nothing Then
      objHDP.Action = "INSERT"
    Else
      If txtRequestType.Value = GeneralManager.GetRequestNew Or txtRequestType.Value = "" Then
        objHDP.Action = "INSERT"
      Else
        objHDP.Action = "UPDATE"
      End If
    End If

    If lstDepartment.SelectedValue <> "" Then objHDP.Department_ID = lstDepartment.SelectedValue
    'If lstSubDepartment.SelectedValue <> "" Then objHDP.SubDepartment_ID = lstSubDepartment.SelectedValue
    objHDP.Job_Title = txtJobTitle.Text
    If lstLocation.SelectedValue <> "" Then objHDP.Location_ID = lstLocation.SelectedValue
    If lstDefaultGroup.SelectedValue <> "" Then objHDP.Group_ID = lstDefaultGroup.SelectedValue

    objHDP.Company_Code = GeneralManager.GetCurrentCompanyCode
    If txtEffectiveDate.Text <> "" Then
      objHDP.Effective_Date = txtEffectiveDate.Text
      objHDP.Effective_Time = txtEffectiveTime.Text
    Else
      objHDP.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objHDP.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If


    Dim rStrUserID As String = txtUserID.Text
    Dim rStrSearchUserID As String = txtUserID.Text

    

    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
    objHDP.Request_Remarks = txtRemarks.Text
    objMessage = HDPManager.InsertUpdateTechnician(objHDP)

    Dim ctrHDPTechnicianGroupBrowse As HDPTechnicianGroupBrowse = CType(frmUser.FindControl("ctrHDPTechnicianGroupBrowse"), HDPTechnicianGroupBrowse)
    '--- Save User Roles
    ctrHDPTechnicianGroupBrowse.Source_Table = GeneralManager.GetTemporaryTable
    ctrHDPTechnicianGroupBrowse.User_ID = objHDP.User_ID
    ctrHDPTechnicianGroupBrowse.SaveUserRoles()

    If (objMessage.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)

      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUser_Click()
      Else
        btnLockModeUser_Click()
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
        If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
          'ApprovalManager.TransferEffectiveUser(True, objMessage)
          ApprovalManager.TransferHDPUsers(objSystemAccess, "", objMessage)
          'rStrSearchUserID = HDPManager.GetTechnicianIDByLoginID(Request.QueryString("t"), txtUserID.Text, objMessage)
          If rStrSearchUserID <> rStrUserID Then rStrUserID = rStrSearchUserID
          'Response.Redirect("HDPTechnicianEntry.aspx?id=" & rStrUserID & "&t=" & Request.QueryString("t") & "&sourceTable=" & strTransType)
          BackToRequestList()
        Else
          'Response.Redirect("HDPTechnicianEntry.aspx?id=" & rStrUserID & "&t=" & Request.QueryString("t") & "&sourceTable=" & GeneralManager.GetTemporaryTable & strTransType)
          BackToRequestList()
        End If
      End If
    Else
      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    End If
  End Sub

  Protected Sub btnReactivateUser_Click()
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim chkActive As CheckBox = CType(frmUser.FindControl("chkActive"), CheckBox)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    Dim objHDP As HDP = New HDP()
    objHDP = HDPManager.GetTechnician(Request.QueryString("t"), "", txtUserIDO.Value, objMessage)
    objHDP.System_Code = Request.QueryString("t")
    objHDP.User_ID = txtUserIDO.Value
    objHDP.User_Login_ID = txtUserID.Text
    objHDP.Status_User = True
    objHDP.Company_Code = GeneralManager.GetCurrentCompanyCode
    If txtEffectiveDate.Text <> "" Then
      objHDP.Effective_Date = txtEffectiveDate.Text
      objHDP.Effective_Time = txtEffectiveTime.Text
    Else
      objHDP.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objHDP.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objHDP.Request_Remarks = txtRemarks.Text
    objMessage = HDPManager.ReactivateTechnician(objHDP)

    If (objMessage.MsgCode = "") Then '--- Check For Error
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      Dim strTransType As String = String.Empty
      If Request.QueryString("type") IsNot Nothing Then
        strTransType = "&type=" & Request.QueryString("type")
      End If
      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferHDPUsers(objSystemAccess, "", objMessage)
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
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Response.Redirect("HDPTechnicianCopyProfile.aspx?id=" & txtUserIDO.Value & "&t=" & Request.QueryString("t"))

  End Sub

  Protected Sub btnDeleteUser_Click()
    Dim objMessage As MessageObject = Nothing
    DeactivateUserAccount()
  End Sub

  Protected Sub btnResetPassword_Click()

    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim strPassword As String = HDPManager.ResetTechnicianPassword(Request.QueryString("t"), "", txtUserIDO.Value, objMessage, True)

    If (objMessage.MsgCode <> "") Then
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If


    Dim mpeResetDone As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("mpeResetDone"), AjaxControlToolkit.ModalPopupExtender)
    mpeResetDone.Show()

  End Sub

  Protected Sub btnAcknowledge_Click()
    Dim objMessage As MessageObject = Nothing
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    'Dim txtADAccount As TextBox = CType(frmUser.FindControl("txtADAccount"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim chkActive As CheckBox = CType(frmUser.FindControl("chkActive"), CheckBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    'Dim lstSubDepartment As DropDownList = CType(frmUser.FindControl("lstSubDepartment"), DropDownList)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    Dim lstDefaultGroup As DropDownList = CType(frmUser.FindControl("lstDefaultGroup"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim objHDP As HDP = New HDP
    objHDP.System_Code = Request.QueryString("t")
    objHDP.User_ID = txtUserIDO.Value
    objHDP.User_Login_ID = txtUserID.Text
    objHDP.User_Name = txtUserName.Text
    objHDP.Email = txtEmail.Text
    objHDP.Employee_ID = txtEmployeeID.Text
    objHDP.Status_User = chkActive.Checked
    objHDP.Contact_No = txtPhoneNo.Text
    objHDP.Mobile_No = txtMobileNo.Text
    If lstDepartment.SelectedValue <> "" Then objHDP.Department_ID = lstDepartment.SelectedValue
    'If lstSubDepartment.SelectedValue <> "" Then objHDP.SubDepartment_ID = lstSubDepartment.SelectedValue
    objHDP.Job_Title = txtJobTitle.Text
    If lstLocation.SelectedValue <> "" Then objHDP.Location_ID = lstLocation.SelectedValue
    If lstDefaultGroup.SelectedValue <> "" Then objHDP.Group_ID = lstDefaultGroup.SelectedValue
    objHDP.Company_Code = GeneralManager.GetCurrentCompanyCode
    objHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
    If txtEffectiveDate.Text <> "" Then
      objHDP.Effective_Date = txtEffectiveDate.Text
      objHDP.Effective_Time = txtEffectiveTime.Text
    Else
      objHDP.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objHDP.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objHDP.Request_ID = txtRequestID.Text
    'objMessage = HDPManager.AcknowledgeTechnician(objHDP)

    If (objMessage.MsgCode = "") Then '--- Check For Error      
      ReloadPage(GeneralManager.GetTemporaryTable)
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    End If
  End Sub

  Protected Sub btnSubmit_Click()

    Dim objMessage As MessageObject = Nothing
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    'Dim txtADAccount As TextBox = CType(frmUser.FindControl("txtADAccount"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim chkActive As CheckBox = CType(frmUser.FindControl("chkActive"), CheckBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    'Dim lstSubDepartment As DropDownList = CType(frmUser.FindControl("lstSubDepartment"), DropDownList)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    Dim lstDefaultGroup As DropDownList = CType(frmUser.FindControl("lstDefaultGroup"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim gvwTechnicianRoleBrowse As GridView = CType(frmUser.FindControl("gvwTechnicianRoleBrowse"), GridView)
    Dim gvwTechnicianGroupBrowse As GridView = CType(frmUser.FindControl("gvwTechnicianGroupBrowse"), GridView)
    Dim pnlTechnicianGroup As Panel = CType(frmUser.FindControl("pnlTechnicianGroup"), Panel)

    Dim objHDP As HDP = New HDP()

    Dim cvDefaultGroup As CustomValidator = CType(frmUser.FindControl("cvDefaultGroup"), CustomValidator)
    Dim cvLocation As CustomValidator = CType(frmUser.FindControl("cvLocation"), CustomValidator)
    Dim cvDepartment As CustomValidator = CType(frmUser.FindControl("cvDepartment"), CustomValidator)

    Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

    If cvDefaultGroup.IsValid = False Or cvLocation.IsValid = False Or cvDepartment.IsValid = False Then
      Exit Sub
    End If

    Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
    If cvEffectiveDate.IsValid = False Then
      Exit Sub
    End If

    If revRemarks.IsValid = False Then
      Exit Sub
    End If

    Dim ctrHDPTechnicianGroupBrowse As HDPTechnicianGroupBrowse = CType(frmUser.FindControl("ctrHDPTechnicianGroupBrowse"), HDPTechnicianGroupBrowse)
    If ctrHDPTechnicianGroupBrowse.Count() = 0 Then
      Call ShowPopupMessage(Resources.Message.RoleRequired, "E")
      Exit Sub
    End If

    'If pnlTechnicianGroup.Visible = True Then
    '  If gvwTechnicianGroupBrowse IsNot Nothing And gvwTechnicianRoleBrowse IsNot Nothing Then
    '    If gvwTechnicianGroupBrowse.Rows.Count = 0 Then
    '      ShowPopupMessage(Resources.HDPMessage.GroupRequired, "W")
    '      Return
    '    ElseIf gvwTechnicianRoleBrowse.Rows.Count = 0 Then
    '      ShowPopupMessage(Resources.HDPMessage.RoleRequired, "W")
    '      Return
    '    End If
    '  End If
    'Else
    '  If gvwTechnicianRoleBrowse IsNot Nothing Then
    '    If gvwTechnicianRoleBrowse.Rows.Count = 0 Then
    '      ShowPopupMessage(Resources.ExternalMessage.DatabaseRequired, "W")
    '      Return
    '    End If
    '  End If
    'End If

    If CheckDataChanged(objMessage) Then


      objHDP.Is_Technician = True
      objHDP.System_Code = Request.QueryString("t")
      If txtUserIDO IsNot Nothing Then
        objHDP.User_ID = txtUserIDO.Value
      Else
        'dummy User ID for temp table
        'objHDP.User_ID = "0"
        Randomize()
        objHDP.User_ID = Int((10000000 * Rnd()) + 99000).ToString
      End If
      objHDP.User_Login_ID = txtUserID.Text
      objHDP.User_Name = txtUserName.Text
      objHDP.Email = txtEmail.Text
      objHDP.Employee_ID = txtEmployeeID.Text
      objHDP.Status_User = chkActive.Checked
      objHDP.Contact_No = txtPhoneNo.Text
      objHDP.Mobile_No = txtMobileNo.Text
      If lstDepartment.SelectedValue <> "" Then objHDP.Department_ID = lstDepartment.SelectedValue
      'If lstSubDepartment.SelectedValue <> "" Then objHDP.SubDepartment_ID = lstSubDepartment.SelectedValue
      objHDP.Job_Title = txtJobTitle.Text
      If lstLocation.SelectedValue <> "" Then objHDP.Location_ID = lstLocation.SelectedValue
      If lstDefaultGroup.SelectedValue <> "" Then objHDP.Group_ID = lstDefaultGroup.SelectedValue

      objHDP.Company_Code = GeneralManager.GetCurrentCompanyCode
      objHDP.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
        objHDP.Source_Table_Type = Request.QueryString("sourceTable")
      Else
        objHDP.Source_Table_Type = ""
      End If
      If txtEffectiveDate.Text <> "" Then
        objHDP.Effective_Date = txtEffectiveDate.Text
        objHDP.Effective_Time = txtEffectiveTime.Text
      Else
        objHDP.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
        objHDP.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
      End If
      If txtRequestID IsNot Nothing Then objHDP.Request_ID = txtRequestID.Text
      objHDP.Request_Remarks = txtRemarks.Text
      Dim txtRequestType As HiddenField = CType(frmUser.FindControl("txtRequestType"), HiddenField)
      If txtRequestType Is Nothing Then
        objHDP.Action = "INSERT"
      Else
        If txtRequestType.Value = GeneralManager.GetRequestNew Then
          objHDP.Action = "INSERT"
        Else
          objHDP.Action = "UPDATE"
        End If
      End If

      'Technician Role
      'Dim rStrUserID As String = objMessage.ReturnKey

       
      objMessage = HDPManager.InsertUpdateTechnician(objHDP)

      '--- Save User Roles
      ctrHDPTechnicianGroupBrowse.Source_Table = GeneralManager.GetTemporaryTable
      ctrHDPTechnicianGroupBrowse.User_ID = objHDP.User_ID
      ctrHDPTechnicianGroupBrowse.SaveUserRoles()


      objMessage = HDPManager.SubmitTechnician(objHDP)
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

    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
    Dim objMessage As MessageObject = New MessageObject
    Dim objPreviousRequest As SystemAccess = SystemAccessManager.GetPreviousRequest(Request.QueryString("t"), txtEmployeeID.Text, "", objMessage)
    Dim strPreviousRequestID As String = ""
    If objPreviousRequest IsNot Nothing Then strPreviousRequestID = objPreviousRequest.Request_ID
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=HDPT_APPROVALFORM" & "&t=" & Request.QueryString("t") & "&para1=" & txtUserIDO.Value & "&para2=" & txtRequestID.Text & "&para3=" & strPreviousRequestID & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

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
    'Dim txtADAccount As TextBox = CType(frmUser.FindControl("txtADAccount"), TextBox)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
    Dim strUserID As String = ""
    Dim objMessage As MessageObject = New MessageObject
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
    If objSystemAccess IsNot Nothing Then
      If gppUser IsNot Nothing Then
        If gppUser.SelectedDescription <> "" Then 
          'Select Case objSystemAccess.UserID_Format
          '  Case "1"
          '    txtUserID.Text = txtSelectedUserID.Value
          '  Case "2"
          '    If gppUser.SelectedEmail.Contains("@") Then
          '      strUserID = gppUser.SelectedEmail
          '      strUserID = strUserID.Substring(0, strUserID.IndexOf("@"))
          '      'If strUserID.Length > 12 Then strUserID = strUserID.Substring(0, 12)
          '    End If
          '    txtUserID.Text = strUserID
          '  Case Else
          '    txtUserID.Text = txtSelectedUserID.Value
          'End Select


          txtUserName.Text = gppUser.SelectedDescription
          txtEmail.Text = gppUser.SelectedEmail
          txtEmployeeID.Text = gppUser.SelectedCode
          txtUserID.Text = txtEmail.Text.Substring(0, txtEmail.Text.IndexOf("@"))

          If gppUser.SelectedEmail.Contains("@") Then
            strUserID = gppUser.SelectedEmail
            strUserID = strUserID.Substring(0, strUserID.IndexOf("@"))
            'If strUserID.Length > 12 Then strUserID = strUserID.Substring(0, 12)
          End If
          'txtADAccount.Text = strUserID

          Dim objEmployee As Employee = EmployeeManager.GetEmployee(gppUser.SelectedCode, objMessage)
          If objEmployee IsNot Nothing Then
            txtJobTitle.Text = objEmployee.Designation
            txtPhoneNo.Text = objEmployee.Ext_Number
          End If

          'Dim objUser As User
          'Dim intDepartmentID As Integer = 1
          'objUser = UserManager.GetActiveDirectoryUser(strUserID, objMessage)
          'If objUser.Employee_ID <> "" Then
          '  txtPhoneNo.Text = objUser.Section_ID
          '  intDepartmentID = HDPManager.GetDepartmentCode(Request.QueryString("t"), objUser.Group_Desc, objMessage)
          '  If Not lstDepartment.Items.FindByValue(intDepartmentID) Is Nothing Then
          '    lstDepartment.SelectedValue = intDepartmentID
          '  End If
          '  txtJobTitle.Text = objUser.Section_Desc
          'End If

        End If
      End If
    End If
  End Sub


  Protected Sub lstDepartment_DropDownCode_DataBound()

    'Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)

    'If (lstDepartment.Items(0).Value <> "") Then
    '  lstDepartment.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    'Else
    '  lstDepartment.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    'End If

  End Sub

  Protected Sub lstSubDepartment_DropDownCode_DataBound()

    'Dim lstSubDepartment As DropDownList = CType(frmUser.FindControl("lstSubDepartment"), DropDownList)

    'If (lstSubDepartment.Items(0).Value <> "") Then
    '  lstSubDepartment.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    'Else
    '  lstSubDepartment.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    'End If

  End Sub

  Protected Sub lstLocation_DropDownCode_DataBound()

    'Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)

    'If (lstLocation.Items(0).Value <> "") Then
    '  lstLocation.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    'Else
    '  lstLocation.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    'End If

  End Sub

  Protected Sub lstDefaultGroup_DropDownCode_DataBound()

    'Dim lstDefaultGroup As DropDownList = CType(frmUser.FindControl("lstDefaultGroup"), DropDownList)

    'If (lstDefaultGroup.Items(0).Value <> "") Then
    '  lstDefaultGroup.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    'Else
    '  lstDefaultGroup.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    'End If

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
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    Dim lstDefaultGroup As DropDownList = CType(frmUser.FindControl("lstDefaultGroup"), DropDownList)
    Dim ctrHDPTechnicianGroupBrowse As HDPTechnicianGroupBrowse = CType(frmUser.FindControl("ctrHDPTechnicianGroupBrowse"), HDPTechnicianGroupBrowse)
    If lstCopyUser.SelectedValue = "" Then
      lstDepartment.SelectedIndex = 0
      txtJobTitle.Text = String.Empty
      lstLocation.SelectedIndex = 0
      lstDefaultGroup.SelectedIndex = 0
      ctrHDPTechnicianGroupBrowse.System_Code = Request.QueryString("t")
      ctrHDPTechnicianGroupBrowse.User_ID = Request.QueryString("id")
      ctrHDPTechnicianGroupBrowse.Source_Table = Request.QueryString("sourceTable")
      ctrHDPTechnicianGroupBrowse.BindGridViewDB()
      ctrHDPTechnicianGroupBrowse.Lock_Mode = True
    Else
      Dim objMessage As MessageObject = New MessageObject
      Dim objHDP As HDP = HDPManager.GetTechnician(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
      If Not objHDP Is Nothing Then
        If lstDepartment.Items.FindByValue(objHDP.Department_ID) IsNot Nothing Then lstDepartment.SelectedValue = objHDP.Department_ID
        txtJobTitle.Text = String.Empty
        If lstLocation.Items.FindByValue(objHDP.Location_ID) IsNot Nothing Then lstLocation.SelectedValue = objHDP.Location_ID
        If lstDefaultGroup.Items.FindByValue(objHDP.Group_ID) IsNot Nothing Then lstDefaultGroup.SelectedValue = objHDP.Group_ID

        ctrHDPTechnicianGroupBrowse.System_Code = Request.QueryString("t")
        ctrHDPTechnicianGroupBrowse.User_ID = lstCopyUser.SelectedValue
        ctrHDPTechnicianGroupBrowse.Source_Table = Request.QueryString("sourceTable")
        ctrHDPTechnicianGroupBrowse.BindGridViewDB()
        ctrHDPTechnicianGroupBrowse.User_ID = Request.QueryString("id")
        ctrHDPTechnicianGroupBrowse.Lock_Mode = True
      End If
    End If
    SetLimitedAdminAccess()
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

  Protected Sub cvDefaultGroup_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim lstDefaultGroup As DropDownList = CType(frmUser.FindControl("lstDefaultGroup"), DropDownList)
    args.IsValid = False
    If Not lstDefaultGroup.SelectedItem Is Nothing Then
      If Not lstDefaultGroup.SelectedItem.Text.Contains("--") Then
        args.IsValid = True
      End If
    End If
  End Sub

  Protected Sub cvLocation_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    args.IsValid = False
    If Not lstLocation.SelectedItem Is Nothing Then
      If Not lstLocation.SelectedItem.Text.Contains("--") Then
        args.IsValid = True
      End If
    End If
  End Sub

  Protected Sub cvDepartment_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    args.IsValid = False
    If Not lstDepartment.SelectedItem Is Nothing Then
      If Not lstDepartment.SelectedItem.Text.Contains("--") Then
        args.IsValid = True
      End If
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
      Response.Redirect("HDPTechnicianBrowse.aspx?t=" & Request.QueryString("t"))
    Else
      If Request.QueryString("type") = "N" Then
        If txtOrgStructDept.Value = "" Then
          Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
          txtOrgStructDept.Value = objEmployee.OrgStruct_Code & objEmployee.Department_Code
        End If
        'Response.Redirect("SystemUserBrowse.aspx?type=N&eid=" & txtEmployeeID.Text & "&d=" & txtOrgStructDept.Value)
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
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim strUserID As String = ""
    Dim strTransType As String = String.Empty
    Dim objMessage As MessageObject = New MessageObject
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    If txtUserIDO Is Nothing Then
      strUserID = HDPManager.GetTechnicianIDByEmployeeID(Request.QueryString("t"), txtEmployeeID.Text, objMessage)
    Else
      strUserID = txtUserIDO.Value
    End If
    Response.Redirect("HDPTechnicianEntry.aspx?id=" & strUserID & "&t=" & Request.QueryString("t") & "&sourceTable=" & GeneralManager.GetTemporaryTable & strTransType)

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
    Dim btnAddNewTechnicianRole As Button = CType(frmUser.FindControl("btnAddNewTechnicianRole"), Button)
    Dim btnAddNewTechnicianGroup As Button = CType(frmUser.FindControl("btnAddNewTechnicianGroup"), Button)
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
    btnAddNewTechnicianRole.Enabled = rBlnValue
    btnAddNewTechnicianGroup.Enabled = rBlnValue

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
    btnAddNewTechnicianRole.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewTechnicianGroup.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")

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
    Dim objHDP As HDP = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    'Dim txtADAccount As TextBox = CType(frmUser.FindControl("txtADAccount"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim chkActive As CheckBox = CType(frmUser.FindControl("chkActive"), CheckBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    'Dim lstSubDepartment As DropDownList = CType(frmUser.FindControl("lstSubDepartment"), DropDownList)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    Dim lstDefaultGroup As DropDownList = CType(frmUser.FindControl("lstDefaultGroup"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)


    Dim lblUserNameValueChanged As Label = CType(frmUser.FindControl("lblUserNameValueChanged"), Label)
    Dim lblEmailValueChanged As Label = CType(frmUser.FindControl("lblEmailValueChanged"), Label)
    Dim lblActiveValueChanged As Label = CType(frmUser.FindControl("lblActiveValueChanged"), Label)
    Dim lblPhoneNoValueChanged As Label = CType(frmUser.FindControl("lblPhoneNoValueChanged"), Label)
    Dim lblMobileNoValueChanged As Label = CType(frmUser.FindControl("lblMobileNoValueChanged"), Label)
    Dim lblDepartmentValueChanged As Label = CType(frmUser.FindControl("lblDepartmentValueChanged"), Label)
    'Dim lblSubDepartmentValueChanged As Label = CType(frmUser.FindControl("lblSubDepartmentValueChanged"), Label)
    Dim lblJobTitleValueChanged As Label = CType(frmUser.FindControl("lblJobTitleValueChanged"), Label)
    Dim lblLocationValueChanged As Label = CType(frmUser.FindControl("lblLocationValueChanged"), Label)
    Dim lblDefaultGroupValueChanged As Label = CType(frmUser.FindControl("lblDefaultGroupValueChanged"), Label)
    Dim lblEmployeeIDValueChanged As Label = CType(frmUser.FindControl("lblEmployeeIDValueChanged"), Label)
    Dim lblEffectiveDateValueChanged As Label = CType(frmUser.FindControl("lblEffectiveDateValueChanged"), Label)
    Dim lblTechnicianRoleValueChanged As Label = CType(frmUser.FindControl("lblTechnicianRoleValueChanged"), Label)
    Dim lblTechnicianGroupValueChanged As Label = CType(frmUser.FindControl("lblTechnicianGroupValueChanged"), Label)
    'Dim lblADAccountValueChanged As Label = CType(frmUser.FindControl("lblADAccountValueChanged"), Label)
    Dim objApproval As Approval

    Dim lstTechnicianRoleLive As List(Of HDP) = New List(Of HDP)
    Dim lstTechnicianRoleTemp As List(Of HDP) = New List(Of HDP)

    Dim lstTechnicianGroupLive As List(Of HDP) = New List(Of HDP)
    Dim lstTechnicianGroupTemp As List(Of HDP) = New List(Of HDP)

    Dim i As Integer = 0
    lstTechnicianRoleLive = HDPManager.GetTechnicianRoles(Request.QueryString("t"), "", txtUserIDO.Value, objMessage, "")
    lstTechnicianRoleTemp = HDPManager.GetTechnicianRoles(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserIDO.Value, objMessage, "")

    lstTechnicianGroupLive = HDPManager.GetTechnicianGroups(Request.QueryString("t"), "", txtUserIDO.Value, objMessage, "")
    lstTechnicianGroupTemp = HDPManager.GetTechnicianGroups(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserIDO.Value, objMessage, "")

    objHDP = HDPManager.GetTechnician(Request.QueryString("t"), "", txtUserIDO.Value, objMessage)

    objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), "T" & txtUserIDO.Value, objMessage)
    If Not objApproval Is Nothing Then
      If objApproval.Request_Type = GeneralManager.GetRequestNew Then
        lblUserNameValueChanged.CssClass = "cssLabelOK"
        lblEmailValueChanged.CssClass = "cssLabelOK"
        lblEmployeeIDValueChanged.CssClass = "cssLabelOK"
        lblActiveValueChanged.CssClass = "cssLabelOK"
        lblPhoneNoValueChanged.CssClass = "cssLabelOK"
        lblMobileNoValueChanged.CssClass = "cssLabelOK"
        lblDepartmentValueChanged.CssClass = "cssLabelOK"
        'lblSubDepartmentValueChanged.CssClass = "cssLabelOK"
        lblJobTitleValueChanged.CssClass = "cssLabelOK"
        lblLocationValueChanged.CssClass = "cssLabelOK"
        lblDefaultGroupValueChanged.CssClass = "cssLabelOK"

        lblTechnicianRoleValueChanged.CssClass = "cssLabelOK"
        lblTechnicianGroupValueChanged.CssClass = "cssLabelOK"
      Else
        lblUserNameValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objHDP.User_Name
       lblEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objHDP.Email
        lblEmployeeIDValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objHDP.Employee_ID
        lblActiveValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objHDP.Status_User
        lblPhoneNoValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objHDP.Contact_No
        lblMobileNoValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objHDP.Mobile_No

        If lstDepartment.Items.FindByValue(objHDP.Department_ID) Is Nothing Then
          lblDepartmentValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
        Else
          lblDepartmentValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstDepartment.Items.FindByValue(objHDP.Department_ID).Text.Trim
        End If
        'If lstSubDepartment.Items.FindByValue(objHDP.SubDepartment_ID) Is Nothing Then
        '  lblSubDepartmentValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
        'Else
        '  lblSubDepartmentValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstSubDepartment.Items.FindByValue(objHDP.SubDepartment_ID).Text.Trim
        'End If
        lblJobTitleValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objHDP.Job_Title
        If lstLocation.Items.FindByValue(objHDP.Location_ID) Is Nothing Then
          lblLocationValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
        Else
          lblLocationValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstLocation.Items.FindByValue(objHDP.Location_ID).Text.Trim
        End If
        If lstDefaultGroup.Items.FindByValue(objHDP.Group_ID) Is Nothing Then
          lblDefaultGroupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
        Else
          lblDefaultGroupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstDefaultGroup.Items.FindByValue(objHDP.Group_ID).Text.Trim
        End If

        lblTechnicianRoleValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
        For i = 0 To lstTechnicianRoleLive.Count - 1
          lblTechnicianRoleValueChanged.ToolTip = lblTechnicianRoleValueChanged.ToolTip & vbCrLf & lstTechnicianRoleLive.Item(i).Role_Name
        Next

        lblTechnicianGroupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
        For i = 0 To lstTechnicianGroupLive.Count - 1
          lblTechnicianGroupValueChanged.ToolTip = lblTechnicianGroupValueChanged.ToolTip & vbCrLf & lstTechnicianGroupLive.Item(i).Group_Name
        Next
      End If
    End If

    If objHDP.User_Name <> txtUserName.Text Then
      lblUserNameValueChanged.Visible = True
    End If
    If objHDP.Email <> txtEmail.Text Then
      lblEmailValueChanged.Visible = True
    End If
    If objHDP.Employee_ID <> txtEmployeeID.Text Then
      lblEmployeeIDValueChanged.Visible = True
    End If
    If txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> "" Then
      lblEffectiveDateValueChanged.Visible = True
    End If
    If objHDP.Status_User <> chkActive.Checked Then
      lblActiveValueChanged.Visible = True
    End If
    If objHDP.Contact_No.Trim <> txtPhoneNo.Text.Trim Then
      lblPhoneNoValueChanged.Visible = True
    End If
    If objHDP.Mobile_No.Trim <> txtMobileNo.Text.Trim Then
      lblMobileNoValueChanged.Visible = True
    End If
    If lstDepartment.SelectedValue <> "" Then
      If objHDP.Department_ID <> lstDepartment.SelectedValue Then
        lblDepartmentValueChanged.Visible = True
      End If
    End If
    'If lstSubDepartment.SelectedValue <> "" Then
    '  If objHDP.SubDepartment_ID <> lstSubDepartment.SelectedValue Then
    '    lblSubDepartmentValueChanged.Visible = True
    '  End If
    'End If
    If objHDP.Job_Title.Trim <> txtJobTitle.Text.Trim Then
      lblJobTitleValueChanged.Visible = True
    End If
    If lstLocation.SelectedValue <> "" Then
      If objHDP.Location_ID <> lstLocation.SelectedValue Then
        lblLocationValueChanged.Visible = True
      End If
    End If
    If lstDefaultGroup.SelectedValue <> "" Then
      If objHDP.Group_ID <> lstDefaultGroup.SelectedValue Then
        lblDefaultGroupValueChanged.Visible = True
      End If
    End If


    If lstTechnicianRoleTemp.Count <> lstTechnicianRoleLive.Count Then
      lblTechnicianRoleValueChanged.Visible = True
    Else
      For i = 0 To lstTechnicianRoleLive.Count - 1
        If lstTechnicianRoleLive.Item(i).Role_ID <> lstTechnicianRoleTemp.Item(i).Role_ID Then
          lblTechnicianRoleValueChanged.Visible = True
        End If
      Next
    End If

    If lstTechnicianGroupTemp.Count <> lstTechnicianGroupLive.Count Then
      lblTechnicianGroupValueChanged.Visible = True
    Else
      For i = 0 To lstTechnicianGroupLive.Count - 1
        If lstTechnicianGroupLive.Item(i).Group_ID <> lstTechnicianGroupTemp.Item(i).Group_ID Then
          lblTechnicianGroupValueChanged.Visible = True
        End If
      Next
    End If

  End Sub

  Protected Sub gvwTechnicianRoleBrowse_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType = DataControlRowType.DataRow Then
      If Request.QueryString("sb") IsNot Nothing Then
        If Request.QueryString("sb") = "false" Then
          e.Row.Enabled = False
        End If
      End If
      If Request.QueryString("type") IsNot Nothing Then
        Dim hlCode As HyperLink = CType(e.Row.Cells(0).Controls(0), HyperLink)
        Dim hlDescription As HyperLink = CType(e.Row.Cells(1).Controls(0), HyperLink)
        hlCode.NavigateUrl = hlCode.NavigateUrl & "&type=" & Request.QueryString("type")
        hlDescription.NavigateUrl = hlDescription.NavigateUrl & "&type=" & Request.QueryString("type")
      End If
    End If
  End Sub

  Protected Sub gvwTechnicianRoleBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs)
    Dim gvwTechnicianRoleBrowse As GridView = CType(sender, GridView)
    Dim strDirection As String
    Dim i As Integer
    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwTechnicianRoleBrowse.Columns.Count - 1
      gvwTechnicianRoleBrowse.Columns(i).HeaderText = gvwTechnicianRoleBrowse.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next
    
    Select Case e.SortExpression
      Case "Role_Name"
        gvwTechnicianRoleBrowse.Columns(0).HeaderText = gvwTechnicianRoleBrowse.Columns(0).HeaderText + strDirection
      Case Else
        gvwTechnicianRoleBrowse.Columns(1).HeaderText = gvwTechnicianRoleBrowse.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub gvwTechnicianGroupBrowse_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
    If e.Row.RowType = DataControlRowType.DataRow Then
      If Request.QueryString("sb") IsNot Nothing Then
        If Request.QueryString("sb") = "false" Then
          e.Row.Enabled = False
        End If
      End If
      If Request.QueryString("type") IsNot Nothing Then
        Dim hlCode As HyperLink = CType(e.Row.Cells(0).Controls(0), HyperLink)
        Dim hlDescription As HyperLink = CType(e.Row.Cells(1).Controls(0), HyperLink)
        hlCode.NavigateUrl = hlCode.NavigateUrl & "&type=" & Request.QueryString("type")
        hlDescription.NavigateUrl = hlDescription.NavigateUrl & "&type=" & Request.QueryString("type")
      End If
    End If
  End Sub

  Protected Sub gvwTechnicianGroupBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs)
    Dim gvwTechnicianRoleBrowse As GridView = CType(sender, GridView)
    Dim strDirection As String
    Dim i As Integer
    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwTechnicianRoleBrowse.Columns.Count - 1
      gvwTechnicianRoleBrowse.Columns(i).HeaderText = gvwTechnicianRoleBrowse.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Group_Name"
        gvwTechnicianRoleBrowse.Columns(0).HeaderText = gvwTechnicianRoleBrowse.Columns(0).HeaderText + strDirection
      Case Else
        gvwTechnicianRoleBrowse.Columns(1).HeaderText = gvwTechnicianRoleBrowse.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUserGroupBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsTechnicianRoleBrowse.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub DeactivateUserAccount()
    Dim objMessage As MessageObject = Nothing
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    'Dim txtADAccount As TextBox = CType(frmUser.FindControl("txtADAccount"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim chkActive As CheckBox = CType(frmUser.FindControl("chkActive"), CheckBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    'Dim lstSubDepartment As DropDownList = CType(frmUser.FindControl("lstSubDepartment"), DropDownList)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    Dim lstDefaultGroup As DropDownList = CType(frmUser.FindControl("lstDefaultGroup"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim dteEffective As Date = Date.Now
    Dim objHDP As HDP = New HDP()
    If Request.QueryString("sourceTable") <> GeneralManager.GetTemporaryTable Then
      Dim objHDPTemp As HDP = New HDP()
      objHDPTemp = HDPManager.GetTechnician(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserIDO.Value, objMessage)
      If Not objHDPTemp Is Nothing Then
        If objHDPTemp.User_ID <> 0 Then
          ShowPopupMessage(Resources.Message.DuplicationRecordTemp, "W")
          Exit Sub
        End If
      End If
    End If
    objHDP.System_Code = Request.QueryString("t")
    objHDP.User_ID = txtUserIDO.Value
    objHDP.User_Login_ID = txtUserID.Text
    objHDP.User_Name = txtUserName.Text
    objHDP.Email = txtEmail.Text
    objHDP.Employee_ID = txtEmployeeID.Text
    objHDP.Status_User = chkActive.Checked
    objHDP.Contact_No = txtPhoneNo.Text
    objHDP.Mobile_No = txtMobileNo.Text
    If lstDepartment.SelectedValue <> "" Then objHDP.Department_ID = lstDepartment.SelectedValue
    'If lstSubDepartment.SelectedValue <> "" Then objHDP.SubDepartment_ID = lstSubDepartment.SelectedValue
    objHDP.Job_Title = txtJobTitle.Text
    If lstLocation.SelectedValue <> "" Then objHDP.Location_ID = lstLocation.SelectedValue
    If lstDefaultGroup.SelectedValue <> "" Then objHDP.Group_ID = lstDefaultGroup.SelectedValue
    objHDP.Status_User = False
    objHDP.Company_Code = GeneralManager.GetCurrentCompanyCode
    objHDP.Section_ID = UserManager.GetUserObjectProperty().Section_ID
    If txtEffectiveDate.Text <> "" Then
      objHDP.Effective_Date = txtEffectiveDate.Text
      objHDP.Effective_Time = txtEffectiveTime.Text
    Else
      objHDP.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objHDP.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
    objHDP.Request_Remarks = txtRemarks.Text
    objMessage = HDPManager.DeleteTechnician(objHDP, False)

    If (objMessage.MsgCode = "") Then '--- Check For Error    

      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferHDPUsers(objSystemAccess, "", objMessage)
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

  Protected Sub SetLimitedAdminAccess()
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
    Dim objHDP As HDP = New HDP
    Dim i As Integer
    ''If Current User is Limited Admin, Should not be able to create/edit/reset password LimitedAdmin or Admin
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject
    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    If objUser IsNot Nothing Then
      Dim lstRole As List(Of HDP) = HDPManager.GetTechnicianRoles(Request.QueryString("t"), "", txtUserIDO.Value, objMessage, "")
      For i = 0 To lstRole.Count - 1
        objHDP = lstRole(i)
        If objHDP.Role_Name.Contains("SDAdmin") Or objHDP.Role_Name.Contains("LimitedAdmin") Then
          If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
          'btnLockModeUser.CssClass = "cssButtonDisabled"
          btnLockModeUser.Visible = False

          ''Check for Admin/LimitedAdmin profile should not be used for Copy Profile
          btnCopyProfile.Visible = False
          ' btnCopyProfile.CssClass = "cssButtonMidDisabled"
        End If
      Next
    End If
  End Sub

  Private Sub SaveInitialData()
    'For change validation
    If Not IsPostBack Then
      Dim coll As New NameValueCollection
      Dim ctrHDPTechnicianGroupBrowse As HDPTechnicianGroupBrowse = CType(frmUser.FindControl("ctrHDPTechnicianGroupBrowse"), HDPTechnicianGroupBrowse)

      coll.Add("User_Name", DataBinder.Eval(frmUser.DataItem, "User_Name"))
      coll.Add("Email", DataBinder.Eval(frmUser.DataItem, "Email"))
      coll.Add("Contact_No", DataBinder.Eval(frmUser.DataItem, "Contact_No"))
      coll.Add("Mobile_No", DataBinder.Eval(frmUser.DataItem, "Mobile_No"))
      coll.Add("Department_ID", DataBinder.Eval(frmUser.DataItem, "Department_ID"))
      coll.Add("Job_Title", DataBinder.Eval(frmUser.DataItem, "Job_Title"))
      coll.Add("Location_ID", DataBinder.Eval(frmUser.DataItem, "Location_ID"))
      coll.Add("Request_Remarks", DataBinder.Eval(frmUser.DataItem, "Request_Remarks"))
      coll.Add("Effective_Date", DataBinder.Eval(frmUser.DataItem, "Effective_Date"))
      coll.Add("Effective_Time", DataBinder.Eval(frmUser.DataItem, "Effective_Time"))
      If ctrHDPTechnicianGroupBrowse.GetTechnicianRoles() IsNot Nothing Then
        coll.Add("User_Role", String.Join(",", (From obj As HDP In ctrHDPTechnicianGroupBrowse.GetTechnicianRoles() Select obj.Role_ID).ToList()))
      Else
        coll.Add("User_Role", String.Empty)
      End If
      OldData = coll
    End If
  End Sub

  Private Function CheckDataChanged(ByRef rObjMessage As MessageObject) As Boolean
    Dim blnChangedData As Boolean = False
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
    Dim ctrHDPTechnicianGroupBrowse As HDPTechnicianGroupBrowse = CType(frmUser.FindControl("ctrHDPTechnicianGroupBrowse"), HDPTechnicianGroupBrowse)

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
          String.Compare(OldData("Contact_No"), txtPhoneNo.Text, True) <> 0 Or _
          String.Compare(OldData("Mobile_No"), txtMobileNo.Text, True) <> 0 Or _
          String.Compare(OldData("Department_ID"), lstDepartment.SelectedValue, True) <> 0 Or _
          String.Compare(OldData("Job_Title"), txtJobTitle.Text, True) <> 0 Or _
          String.Compare(OldData("Location_ID"), lstLocation.SelectedValue, True) <> 0 Or _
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
        'Role
        If Not blnChangedData Then
          Dim oldUserRole As List(Of String) = OldData("User_Role").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
          If oldUserRole.Count <> ctrHDPTechnicianGroupBrowse.GetTechnicianRoles().Count Then
            blnChangedData = True
          Else
            For Each obj In ctrHDPTechnicianGroupBrowse.GetTechnicianRoles()
              If oldUserRole.IndexOf(obj.Role_ID) = -1 Then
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
    Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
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
    Dim chkActive As CheckBox = CType(frmUser.FindControl("chkActive"), CheckBox)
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
    Dim gvwTechnicianRoleBrowse As GridView = CType(frmUser.FindControl("gvwTechnicianRoleBrowse"), GridView)
    Dim gvwTechnicianGroupBrowse As GridView = CType(frmUser.FindControl("gvwTechnicianGroupBrowse"), GridView)
    Dim pnlTechnicianGroup As Panel = CType(frmUser.FindControl("pnlTechnicianGroup"), Panel)

    If chkActive.Checked = False Then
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
      ' btnLockModeUser.CssClass = "cssButtonDisabled"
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
      btnAcknowledge.CssClass = "cssButtonMidDisabled"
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
    'If pnlTechnicianGroup.Visible = True Then
    '  If gvwTechnicianGroupBrowse IsNot Nothing And gvwTechnicianRoleBrowse IsNot Nothing Then
    '    If gvwTechnicianGroupBrowse.Rows.Count = 0 Or gvwTechnicianRoleBrowse.Rows.Count = 0 Then
    '      btnPrintUser.Enabled = False
    '      btnPrintUser.CssClass = "cssButtonDisabled"
    '      btnSubmit.Enabled = False
    '      btnSubmit.CssClass = "cssButtonDisabled"
    '    End If
    '  End If
    'Else
    '  If gvwTechnicianRoleBrowse IsNot Nothing Then
    '    If gvwTechnicianRoleBrowse.Rows.Count = 0 Then
    '      btnPrintUser.Enabled = False
    '      btnPrintUser.CssClass = "cssButtonDisabled"
    '      btnSubmit.Enabled = False
    '      btnSubmit.CssClass = "cssButtonDisabled"
    '    End If
    '  End If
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
        Dim objHDP As HDP
        Dim objMessage As MessageObject = Nothing
        Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        objHDP = HDPManager.GetTechnician(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserIDO.Value, objMessage)
        If objHDP.User_Login_ID <> "" Then
          If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
          btnLockModeUser.Visible = False
          'btnLockModeUser.CssClass = "cssButtonDisabled"
          btnReactivateUser.Visible = False
          'btnReactivateUser.CssClass = "cssButtonMidDisabled"
          btnSubmit.Visible = False
          ' btnSubmit.CssClass = "cssButtonDisabled"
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

    Call UserManager.GetIsRestrictedAccess("HDUH002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("HDUH003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserButton()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH007", True)) Then
      btnLockModeUser.Visible = False
      'btnLockModeUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH005", True)) Then
      btnSaveUser.Visible = False
      'btnSaveUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH004", True)) Or (UserManager.GetIsRestrictedAccess("HDUH005", True)) Then
      btnSaveNewUser.Visible = False
      'btnSaveNewUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserButton()

    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH006", True)) Then
      btnDeleteUser.Visible = False
      'btnDeleteUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserButton()

    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH004", True)) Then
      btnAddNewUser.Visible = False
      'btnAddNewUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserButton()

    'Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("HDUH008", True)) Then
    '  btnAuditUser.Enabled = False
    '  btnAuditUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintUserButton()

    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH009", True)) Then
      btnPrintUser.Visible = False
      'btnPrintUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_ResetPasswordUserButton()

    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH010", True)) Then
      btnResetPassword.Visible = False
      'btnResetPassword.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_UserPasswordAccess()

    'Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)

    'If (UserManager.GetIsRestrictedAccess("HDUH011", True)) Then
    '  lblUserPassword.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_ReactivateUserButton()

    Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH013", True)) Then
      btnReactivateUser.Visible = False
      'btnReactivateUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SubmitUserButton()

    Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH014", True)) Then
      btnSubmit.Visible = False
      'btnSubmit.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_CopyProfileButton()

    Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH015", True)) Then
      btnCopyProfile.Visible = False
      'btnCopyProfile.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

#End Region
End Class

