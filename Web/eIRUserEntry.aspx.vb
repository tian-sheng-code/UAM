Partial Class eIRUserEntry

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

                StandardLockingManager.SetEnableDisableMenu(Me.Master, False)
            End If
            If (frmUser.DefaultMode = FormViewMode.Edit) And (frmUser.DataItemCount = 0) Then
                GeneralManager.RedirectToErrorPage()
            End If

        End If
        ShowHideAdditionalColumn()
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
            Dim lblEmailAuthentication As Label = CType(frmUser.FindControl("lblEmailAuthentication"), Label)
            Dim lblEmployeeID As Label = CType(frmUser.FindControl("lblEmployeeID"), Label)
            Dim lblStatus As Label = CType(frmUser.FindControl("lblStatus"), Label)
            Dim lblActiveFrom As Label = CType(frmUser.FindControl("lblActiveFrom"), Label)
            Dim lblActiveUntil As Label = CType(frmUser.FindControl("lblActiveUntil"), Label)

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

            lblUserID.Text = "User ID"
            lblUserName.Text = "User Name"
            lblEmail.Text = "Email"
            lblEmailAuthentication.Text = "Email Authentication"
            lblEmployeeID.Text = "Employee ID"


            lblStatus.Text = Resources.Caption.Status


            lblActiveFrom.Text = "Active From"
            lblActiveUntil.Text = "Active To"
            If lblEffectiveDate IsNot Nothing Then lblEffectiveDate.Text = Resources.Caption.RequestEffectiveDate
            If lblRemarks IsNot Nothing Then lblRemarks.Text = Resources.Caption.ReasonForSystemAccessRequest


            btnSaveUser.Text = Resources.Caption.ButtonSaveAsDraft
            btnCloseUser.Text = Resources.Caption.ButtonClose
            btnSubmit.Text = Resources.Caption.ButtonSubmit
            btnHelp.Text = Resources.Caption.ButtonHelp

            If btnSubmit IsNot Nothing Then btnSubmit.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSubmit, Nothing) + ";")

            rfvUserName.ErrorMessage = Resources.Standard2Message.UserNameRequired
            rfvEmail.ErrorMessage = Resources.Standard2Message.EmailRequired
            revEmail.ErrorMessage = Resources.Standard2Message.InvalidEmail
            revRemarks.ErrorMessage = Resources.Message.InvalidRemarks
            cvActiveFrom.ErrorMessage = Resources.Standard2Message.InvalidActiveFrom
            cvActiveUntil.ErrorMessage = Resources.Standard2Message.InvalidActiveUntil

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
                rfvUserID.ErrorMessage = Resources.Standard2Message.UserIDRequired
                revUserID.ErrorMessage = Resources.Standard2Message.InvalidUserID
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


        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim cexActiveFrom As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveFrom"), AjaxControlToolkit.CalendarExtender)
        Dim cexActiveUntil As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveUntil"), AjaxControlToolkit.CalendarExtender)
        Dim cexEffectiveDate As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexEffectiveDate"), AjaxControlToolkit.CalendarExtender)
        cexEffectiveDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
        cexActiveFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
        cexActiveUntil.Format = GeneralManager.GetDateTimeEntryFormatConfig

        Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)

        Dim objUser As eIR = New eIR()

        ViewState("ExisingUser") = Nothing
        ViewState("CurrUser") = Nothing
        ViewState("Curr_Roles") = Nothing
        ViewState("Curr_Company") = Nothing
        ViewState("Exising_Roles") = Nothing
        ViewState("Exising_Company") = Nothing
        ViewState("Exising_objUser") = Nothing

        If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT

            objUser = CType(frmUser.DataItem(), eIR)

            ViewState("Exising_objUser") = objUser


            ViewState("ExisingUser") = objUser.EmployeeAccess
                ViewState("CurrUser") = objUser.EmployeeAccess
                ViewState("Curr_Roles") = objUser.EmployeeAccess.AssignedRoles
                ViewState("Curr_Company") = objUser.EmployeeAccess.AssignedCompanies
                ViewState("Exising_Roles") = objUser.EmployeeAccess.AssignedRoles
                ViewState("Exising_Company") = objUser.EmployeeAccess.AssignedCompanies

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

                '--- Control Declarations
                Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
            Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
            Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
            Dim lblAuto As Label = CType(frmUser.FindControl("lblAuto"), Label)
            Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
            Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
            Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
            Dim revEmployeeID As RegularExpressionValidator = CType(frmUser.FindControl("revEmployeeID"), RegularExpressionValidator)
            Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)

            '--- Set expression
            revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
            revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
            revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

            'If (GeneralManager.GetIsAutoNumberUserHeadConfig) Then
            '  txtUserID.CssClass = "cssTextBoxReadOnly"
            '  txtUserID.ReadOnly = True
            '  rfvUserID.Enabled = False
            '  lblAuto.Visible = True
            'End If

            Dim objMessage As New MessageObject
            Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
            txtCompanyCode.Value = Standard2Manager.GetCurrentCompanyCode(Request.QueryString("t"), objMessage)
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

                    txtEmployeeID.Text = objEmployee.Employee_ID
                    txtLoginUserID.Text = objEmployee.Employee_ID
                    txtUserName.Text = objEmployee.Employee_Name
                    txtEmail.Text = objEmployee.Email

                    gppUser.SelectedCode = objEmployee.Employee_ID
                    gppUser.SelectedDescription = objEmployee.Employee_Name
                    If lstEmployeeEmail.Count > 0 Then
                        gppUser.SelectedEmail = lstEmployeeEmail.Item(0).Email
                    End If

                    txtSelectedUserID_OnValueChanged()
                    gppUser.Button_Visible = False

                End If
            End If
        End If
        If GeneralManager.GetEditUserInfo = "FALSE" Then

            txtLoginUserID.ReadOnly = True
            txtLoginUserID.CssClass = "cssTextBoxReadOnly"
            txtUserName.ReadOnly = True
            txtUserName.CssClass = "cssTextBoxReadOnly"
            txtEmail.ReadOnly = True
            txtEmail.CssClass = "cssTextBoxReadOnly"
        End If


        ShowHideAdditionalColumn()

        'Default selected companies when new 
        If (frmUser.CurrentMode <> FormViewMode.Edit) Then

        End If



        Call gvwUserGroupSelected_Bind()
        Call gvwUserCompanySelected_Bind()
        Call gvwUserGroup_Bind()
        Call gvwUserCompany_Bind()
        Call ddlEmpployeeEmail_Bind()
        Call other_Bind()




    End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

    Protected Sub frmUser_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUser.ItemInserting

        Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim objMessage As MessageObject = New MessageObject()

        If GetUserGroups().Count() < 1 Then
            ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.Standard2Message.UserGroupRequired, "Please select User Role information"), "W")
            e.Cancel = True
        End If



        txtSaveNew.Value = e.CommandArgument

        e.Values("Action") = "INSERT"
        e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
        e.Values("Status") = lstStatusCode.SelectedValue
        e.Values("System_Code") = Request.QueryString("t")
        'If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
        e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
        'Else
        'e.Values("Source_Table_Type") = ""
        'End If



        e.Values("UserGroupList") = GetUserGroups()




    End Sub

    Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUser.ItemUpdating

        Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)



        txtSaveNew.Value = e.CommandArgument

        e.NewValues("Action") = "UPDATE"
        e.NewValues("Status") = lstStatusCode.SelectedValue
        e.NewValues("System_Code") = Request.QueryString("t")
        If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
            e.NewValues("Source_Table_Type") = GeneralManager.GetTemporaryTable
        Else
            e.NewValues("Source_Table_Type") = ""
        End If


        e.NewValues("UserGroupList") = GetUserGroups()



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
                    ApprovalManager.TransferStandard2Users(objSystemAccess, "", objMessage)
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
                    ApprovalManager.TransferStandard2Users(objSystemAccess, "", objMessage)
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
        Response.Redirect("eIRUserEntry.aspx?t=" & Request.QueryString("t"))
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

        'Dim objMessage As MessageObject = Nothing
        'Dim objUser As eIR = New eIR()
        'Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        'Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        'Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        'Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        'Dim dteEffective As Date = Date.Now
        'objUser = eIRManager.GetUser(Request.QueryString("t"), txtUserID.Value, "", objMessage)

        'If Not (objUser.EmployeeAccess Is Nothing) Then
        '    objUser.System_Code = Request.QueryString("t")
        '    objUser.User_ID = txtUserID.Value
        '    objUser.Status = GeneralManager.GetStatusActive
        '    objUser.Company_Code = Standard2Manager.GetCurrentCompanyCode(Request.QueryString("t"), objMessage)
        '    If txtEffectiveDate.Text <> "" Then
        '        objUser.Effective_Date = txtEffectiveDate.Text
        '        objUser.Effective_Time = txtEffectiveTime.Text
        '    Else
        '        objUser.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
        '        objUser.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
        '    End If
        '    objUser.LastUpdated_By = GeneralManager.GetCurrentUserID
        '    'objUser.Action = "UPDATE"
        '    objUser.Action = GeneralManager.GetRequestReactivate
        '    objUser.Request_Remarks = "Reactive user"
        '    objUser.Remark = "Reactive user"
        '    objUser.EmployeeAccess.bitStatus = True


        '    'objMessage = eIRManager.SubmitUser(objUser)
        'Else
        '    Call ShowPopupMessage("Reactive user eror! User profile not found.", "W")
        'End If


        'If (objMessage.MsgCode = "") Then '--- Check For Error  

        '    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        '    Dim strTransType As String = String.Empty
        '    If Request.QueryString("type") IsNot Nothing Then
        '        strTransType = "&type=" & Request.QueryString("type")
        '    End If
        '    If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
        '    If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        '        'objMessage = eIRManager.SubmitUser(objUser)
        '        objUser.EmployeeAccess.bitStatus = False
        '        eIRManager.DeleteUser(objUser, objSystemAccess, True, "", txtEffectiveDate.Text, txtEffectiveTime.Text)

        '        ApprovalManager.TransferEIRsysUsers(objSystemAccess, "", objMessage)
        '        ReloadPage("")
        '    Else
        '        'eIRDB.InsertUpdateUser(objUser, objMessage)
        '        'ReloadPage(GeneralManager.GetTemporaryTable)
        '        ReloadPage_reactive(GeneralManager.GetTemporaryTable)
        '    End If
        'Else
        '    Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        'End If

        btnSubmit_Click()

    End Sub



    Protected Sub btnDeleteUser_Click()
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
        Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim ddlEmailAuthentication As DropDownList = frmUser.FindControl("pnlEmailAuthentication").FindControl("ddlEmailAuthentication")
        Dim ddlDefaultCompany As DropDownList = frmUser.FindControl("pnlDefaultCompany").FindControl("ddlDefaultCompany")

        Dim objUser As eIR = New eIR()
        Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

        objUser = ViewState("Exising_objUser")

        objUser.EmployeeAccess.bitStatus = False

        objUser.System_Code = Request.QueryString("t")
        objUser.User_ID = txtLoginUserID.Text
        objUser.User_Login_ID = txtLoginUserID.Text
        objUser.User_Name = txtUserName.Text
        objUser.Email = txtEmail.Text
        objUser.Employee_ID = txtEmployeeID.Text
        objUser.Active_From = txtActiveFrom.Text
        objUser.Active_Until = txtActiveUntil.Text
        objUser.Status = "I"



        If txtEffectiveDate.Text <> "" Then
            objUser.Effective_Date = txtEffectiveDate.Text
            objUser.Effective_Time = txtEffectiveTime.Text
        Else
            objUser.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            objUser.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
        End If

        If txtRequestID IsNot Nothing Then objUser.Request_ID = txtRequestID.Text
        objUser.Request_Remarks = txtRemarks.Text

        objUser.Request_Type = GeneralManager.GetRequestDisable
        objUser.Action = GeneralManager.GetRequestDisable
        objUser.Source_Table_Type = GeneralManager.GetTemporaryTable


        'objUser.UserGroupList = GetUserGroups()
        Dim objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        Dim EmployeeAccess As New EmployeeAccess()
        EmployeeAccess.StaffId = objUser.User_ID
        objUser.Requester_By = GeneralManager.GetCurrentUserID

        objMessage = eIRManager.SubmitUser(objUser)

        If Not (objMessage Is Nothing) Then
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
        End If


    End Sub

    Protected Sub btnResetPassword_Click()


    End Sub

    Protected Sub btnAcknowledge_Click()
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)

        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
        Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
        Dim objUser As Standard2 = New Standard2()
        objUser.System_Code = Request.QueryString("t")
        objUser.User_ID = txtUserID.Value
        objUser.User_Name = txtUserName.Text
        objUser.Email = txtEmail.Text
        objUser.Employee_ID = txtEmployeeID.Text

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
        ' objMessage = Standard2Manager.AcknowledgeUser(objUser)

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
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
        Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim ddlEmailAuthentication As DropDownList = frmUser.FindControl("pnlEmailAuthentication").FindControl("ddlEmailAuthentication")
        Dim ddlDefaultCompany As DropDownList = frmUser.FindControl("pnlDefaultCompany").FindControl("ddlDefaultCompany")

        Dim objUser As eIR = New eIR()
        Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

        Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
        If cvEffectiveDate.IsValid = False Then
            Exit Sub
        End If

        If revRemarks.IsValid = False Then
            Exit Sub
        End If



        Dim objList_eIRRoles As List(Of eIRRoles) = ViewState("Curr_Roles")
        Dim objList_eIRCompany As List(Of eIRCompany) = ViewState("Curr_Company")

        If (objList_eIRRoles Is Nothing Or objList_eIRRoles.Count < 1) Then
            ShowPopupMessage("Please select User Group information", "W")
            Exit Sub
        End If

        If (objList_eIRCompany Is Nothing Or objList_eIRCompany.Count < 1) Then
            ShowPopupMessage("Please select User Company information", "W")
            Exit Sub
        End If

        objUser.EmployeeAccess = New EIRUserProfile()

        objUser.EmployeeAccess.bitStatus = True
        objUser.EmployeeAccess.defaultCompanyCode = ddlDefaultCompany.SelectedValue
        objUser.EmployeeAccess.Email = txtEmail.Text
        objUser.EmployeeAccess.EmailAuth = ddlEmailAuthentication.SelectedValue
        objUser.EmployeeAccess.EmployeeID = txtEmployeeID.Text
        objUser.EmployeeAccess.EmployeeName = txtUserName.Text

        objUser.EmployeeAccess.AssignedRoles = objList_eIRRoles
        objUser.EmployeeAccess.AssignedCompanies = objList_eIRCompany


        objUser.System_Code = Request.QueryString("t")
        objUser.User_ID = txtLoginUserID.Text
        objUser.User_Login_ID = txtLoginUserID.Text
        objUser.User_Name = txtUserName.Text
        objUser.Email = txtEmail.Text
        'objUser.Email_Authentication = txtEmailAuthentication.Text
        objUser.Employee_ID = txtEmployeeID.Text
        objUser.Active_From = txtActiveFrom.Text
        objUser.Active_Until = txtActiveUntil.Text
        objUser.Status = "A"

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
            objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
            If txtRequestType.Value = GeneralManager.GetRequestNew Then
                objUser.Action = "INSERT"
                objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            Else
                objUser.Action = "UPDATE"
            End If
        End If

        Dim isReactive = Request.QueryString("isReactive")
        If Not (isReactive Is Nothing) Then
            If (String.IsNullOrEmpty(objUser.Request_Remarks)) Then
                objUser.Request_Remarks = "Reactive user"
            End If
            objUser.Action = GeneralManager.GetRequestReactivate
            objUser.Remark = "Reactive user"
        End If

        'objUser.UserGroupList = GetUserGroups()
        Dim objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        Dim EmployeeAccess As New EmployeeAccess()
        EmployeeAccess.StaffId = objUser.User_ID
        objUser.Requester_By = GeneralManager.GetCurrentUserID

        objMessage = eIRManager.SubmitUser(objUser)

        If Not (objMessage Is Nothing) Then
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
        Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=STANDARD2_APPROVALFORM" & "&t=" & Request.QueryString("t") & "&para1=" & txtUserID.Value & "&para2=" & txtRequestID.Text & "&para3=" & strPreviousRequestID & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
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
        Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim hdnddlEmailAuthentication As HiddenField = CType(frmUser.FindControl("hdnddlEmailAuthentication"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)

        Dim objEmployee As Employee

        Dim strUserID As String = ""
        Dim objMessage As MessageObject = New MessageObject
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        If objSystemAccess IsNot Nothing Then

            txtLoginUserID.Text = txtSelectedUserID.Value
            objEmployee = EmployeeManager.GetEmployee(txtSelectedUserID.Value, objMessage)

            txtUserName.Text = objEmployee.Employee_Name
            txtEmail.Text = objEmployee.Email
            hdnddlEmailAuthentication.Value = objEmployee.Email
            txtEmployeeID.Text = objEmployee.Employee_ID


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
                    hdnddlEmailAuthentication.Value = gppUser.SelectedEmail
                    txtEmployeeID.Text = gppUser.SelectedCode
                    objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)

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

        Dim objMessage As MessageObject = New MessageObject
        If Request.QueryString("type") Is Nothing Then
            Response.Redirect("eIRUserBrowse.aspx?t=" & Request.QueryString("t"))
        Else
            If Request.QueryString("type") = "N" Or Request.QueryString("type") = "E" Then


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
        Dim strTransType As String = String.Empty
        If Request.QueryString("type") IsNot Nothing Then
            strTransType = "&type=" & Request.QueryString("type")
        End If
        Response.Redirect("eIRUserEntry.aspx?id=" & txtUserID.Value & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType)
    End Sub

    Private Sub ReloadPage_reactive(ByVal rStrSourceTable As String)
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim strTransType As String = String.Empty
        If Request.QueryString("type") IsNot Nothing Then
            strTransType = "&type=" & Request.QueryString("type")
        End If
        Response.Redirect("eIRUserEntry.aspx?id=" & txtUserID.Value & "&t=" & Request.QueryString("t") & "&sourceTable=" &  strTransType & "&isReactive=1")
        'Response.Redirect("eIRUserEntry.aspx?id=" & txtUserID.Value & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType & "&isReactive=1")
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



        Dim btnAddUserGrp As Button = CType(frmUser.FindControl("btnAddUserGrp"), Button)
        btnAddUserGrp.Enabled = rBlnValue
        btnAddUserGrp.CssClass = IIf(btnAddUserGrp.Enabled, "cssButton", "cssButtonDisabled")

        Dim btnAddUserCompany As Button = CType(frmUser.FindControl("btnAddUserCompany"), Button)
        btnAddUserCompany.Enabled = rBlnValue
        btnAddUserCompany.CssClass = IIf(btnAddUserCompany.Enabled, "cssButton", "cssButtonDisabled")

        Dim gvwUserGroupSelected As GridView = CType(frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected"), GridView)
        gvwUserGroupSelected.Enabled = rBlnValue

        Dim gvwUserCompanySelected As GridView = CType(frmUser.FindControl("trUserCompany").FindControl("gvwUserCompanySelected"), GridView)
        gvwUserCompanySelected.Enabled = rBlnValue

        For i = 0 To gvwUserGroupSelected.Rows.Count - 1
            Dim btnUserGroupSelectedDelete As Button = CType(gvwUserGroupSelected.Rows(i).Cells(2).FindControl("btnUserGroupSelectedDelete"), Button)

            btnUserGroupSelectedDelete.Enabled = rBlnValue
            btnUserGroupSelectedDelete.CssClass = IIf(btnUserGroupSelectedDelete.Enabled, "cssButton", "cssButtonDisabled")
        Next

        For i = 0 To gvwUserCompanySelected.Rows.Count - 1
            Dim btnUserCompanySelectedDelete As Button = CType(gvwUserCompanySelected.Rows(i).Cells(2).FindControl("btnUserCompanySelectedDelete"), Button)

            btnUserCompanySelectedDelete.Enabled = rBlnValue
            btnUserCompanySelectedDelete.CssClass = IIf(btnUserCompanySelectedDelete.Enabled, "cssButton", "cssButtonDisabled")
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
        StandardLockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
        StandardLockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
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
        Dim objUser As Standard2 = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)


        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
        Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)

        Dim lblUserNameValueChanged As Label = CType(frmUser.FindControl("lblUserNameValueChanged"), Label)
        Dim lblEmailValueChanged As Label = CType(frmUser.FindControl("lblEmailValueChanged"), Label)
        Dim lblEmailAuthenticationValueChanged As Label = CType(frmUser.FindControl("lblEmailAuthenticationValueChanged"), Label)

        Dim lblActiveFromValueChanged As Label = CType(frmUser.FindControl("lblActiveFromValueChanged"), Label)
        Dim lblActiveUntilValueChanged As Label = CType(frmUser.FindControl("lblActiveUntilValueChanged"), Label)
        Dim lblStatusValueChanged As Label = CType(frmUser.FindControl("lblStatusValueChanged"), Label)
        Dim lblEmployeeIDValueChanged As Label = CType(frmUser.FindControl("lblEmployeeIDValueChanged"), Label)
        Dim lblEffectiveDateValueChanged As Label = CType(frmUser.FindControl("lblEffectiveDateValueChanged"), Label)



        Dim objApproval As Approval
        objUser = Standard2Manager.GetUser(Request.QueryString("t"), "", txtUserID.Value, objMessage)
        objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Value, objMessage)
        If objUser IsNot Nothing Then
            If Not objApproval Is Nothing Then
                If objApproval.Request_Type = GeneralManager.GetRequestNew Then
                    lblUserNameValueChanged.CssClass = "cssLabelOK"
                    lblEmailValueChanged.CssClass = "cssLabelOK"
                    lblEmailAuthenticationValueChanged.CssClass = "cssLabelOK"
                    lblStatusValueChanged.CssClass = "cssLabelOK"
                    lblActiveFromValueChanged.CssClass = "cssLabelOK"
                    lblActiveUntilValueChanged.CssClass = "cssLabelOK"
                    lblEmployeeIDValueChanged.CssClass = "cssLabelOK"
                Else
                    lblUserNameValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.User_Name
                    lblEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Email
                    lblEmailAuthenticationValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Email_Authentication

                    If lstStatusCode.Items.FindByValue(objUser.Status) Is Nothing Then
                        lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
                    Else
                        lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstStatusCode.Items.FindByValue(objUser.Status).Text
                    End If
                    lblActiveFromValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Active_From
                    lblActiveUntilValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Active_Until
                    lblEmployeeIDValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Employee_ID

                End If
            End If

            lblUserNameValueChanged.Visible = objUser.User_Name <> txtUserName.Text
            lblEmailValueChanged.Visible = objUser.Email <> txtEmail.Text
            lblEmailAuthenticationValueChanged.Visible = objUser.Email_Authentication <> txtEmailAuthentication.Text


            lblStatusValueChanged.Visible = objUser.Status <> lstStatusCode.SelectedValue
            lblActiveFromValueChanged.Visible = objUser.Active_From <> txtActiveFrom.Text
            lblActiveUntilValueChanged.Visible = objUser.Active_Until <> txtActiveUntil.Text
            lblEmployeeIDValueChanged.Visible = txtEmployeeID.Text <> objUser.Employee_ID
            lblEffectiveDateValueChanged.Visible = txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> ""

        Else
            lblUserNameValueChanged.Visible = txtUserName.Text <> ""
            lblEmailValueChanged.Visible = txtEmail.Text <> ""
            lblEmailAuthenticationValueChanged.Visible = txtEmailAuthentication.Text <> ""


            lblStatusValueChanged.Visible = True
            lblActiveFromValueChanged.Visible = txtActiveFrom.Text <> ""
            lblActiveUntilValueChanged.Visible = txtActiveUntil.Text <> ""
            lblEmployeeIDValueChanged.Visible = txtEmployeeID.Text <> ""
            lblEffectiveDateValueChanged.Visible = txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> ""


            If objApproval.Request_Type = GeneralManager.GetRequestNew Then
                lblUserNameValueChanged.CssClass = "cssLabelOK"
                lblEmailValueChanged.CssClass = "cssLabelOK"
                lblEmailAuthenticationValueChanged.CssClass = "cssLabelOK"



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



    Private Sub ShowHideAdditionalColumn()

        Dim objMessage As MessageObject = New MessageObject()
        Dim strSystemCode = Request.QueryString("t")

        'Dim pnlEmailAuthentication As Panel = CType(frmUser.FindControl("pnlEmailAuthentication"), Panel)


        Dim objOptionalField As Standard2 = Standard2Manager.GetOptionalFieldStatus(strSystemCode, objMessage)
        'pnlEmailAuthentication.Visible = objOptionalField.Email_Authentication_Exists


    End Sub

    Private Sub SaveInitialData()
        'For change validation
        If Not IsPostBack Then


        End If
    End Sub

    Private Function CheckDataChanged(ByRef rObjMessage As MessageObject) As Boolean

        If Not (Request.QueryString("eid") = "") Then
            'new request
            Return True
        End If


        If Not (ViewState("ExisingUser") Is Nothing) And Not (ViewState("CurrUser") Is Nothing) Then



            Dim roleChange = EMSDB.TrackChange_EmployeeProjectAccessInfoDTO(ViewState("ExisingUser"), ViewState("CurrUser"))

            If Not (roleChange) Then
                Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)

                If Not (txtRemarks.Text = "") Then
                    Return True
                Else
                    Return False
                End If

            Else
                Return roleChange
            End If


        End If

        Return False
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
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim objMessage As MessageObject = Nothing

        Call StandardLockingManager.ExtendLockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
            Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
            Dim strLockedMessage As String = ""


            Dim strSessionID As String = UserManager.GetUserObjectProperty().Section_ID
            Dim strRecordID As String = txtUserID.Value

            objLocking = StandardLockingManager.GetLocking(Request.QueryString("t"), strSessionID, strRecordID, objMessage)

            If (objLocking Is Nothing) Then '--- Lock the record
                Call SetEnableLockUnlockButton(True)
                ' Call StandardLockingManager.LockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

            Else '--- Reactivate previous locked-record
                If (objLocking.Using_Previous_Session = "Y") Then
                    Call SetEnableLockUnlockButton(True)
                    'If HttpContext.Current.Session("gSessionLogin").LockedStarting_Time = "" Then
                    '  '--- Reactivate previous session
                    '  Call StandardLockingManager.ReactivatePreviousLockRecord(Request.QueryString("t"), objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
                    'Else
                    '  '--- Continue previous session
                    '  Call StandardLockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
                    'End If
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

        'Dim objMessage As MessageObject = Nothing

        'Try

        '  Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
        '  Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)

        '  Call StandardLockingManager.UnlockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)

        'Catch ex As Exception

        '  Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        'End Try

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
                Dim objUser As New eIR
                Dim objMessage As MessageObject = Nothing
                Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
                objUser = eIRManager.GetUser(Request.QueryString("t"), txtUserID.Value, GeneralManager.GetTemporaryTable, objMessage)
                If objUser.EmployeeAccess IsNot Nothing Then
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


        Dim isReactive = Request.QueryString("isReactive")
        If Not (isReactive Is Nothing) Then
            btnDeleteUser.Visible = False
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

    Protected Sub gvwUserCompanySelected_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim btnAdd As Button = CType(frmUser.FindControl("btnAddUserCompany"), Button)
        Dim btnDelete As Button = CType(e.Row.Cells(2).FindControl("btnUserCompanySelectedDelete"), Button)
        If (btnAdd.Enabled = True) Then
            btnDelete.Enabled = True
            btnDelete.CssClass = "cssButton"
        Else
            btnDelete.Enabled = False
            btnDelete.CssClass = "cssButtonDisabled"
        End If
    End Sub

    Protected Sub gvwUserGroup_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim gvw As GridView = CType(sender, GridView)
        Dim txtCode_gvwUserGroup As HiddenField = CType(e.Row.FindControl("txtCode_gvwUserGroup"), HiddenField)

        Dim objList As List(Of eIRRoles) = ViewState("Curr_Roles")

        If (objList IsNot Nothing) Then
            For Each g As eIRRoles In objList

                If (txtCode_gvwUserGroup.Value = g.Id) Then
                    'e.Row.Visible = False
                    e.Row.Enabled = False
                    CType(e.Row.Cells(0).FindControl("chkSelect"), CheckBox).Checked = True
                End If

            Next
        End If


    End Sub

    Protected Sub gvwUserCompany_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim gvw As GridView = CType(sender, GridView)
        Dim code As HiddenField = CType(e.Row.FindControl("txtCode_gvwUserCompany"), HiddenField)

        Dim objList As List(Of eIRCompany) = ViewState("Curr_Company")

        If (objList IsNot Nothing) Then
            For Each g As eIRCompany In objList

                If (code.Value = g.Company_Code) Then
                    'e.Row.Visible = False
                    e.Row.Enabled = False
                    CType(e.Row.Cells(0).FindControl("chkSelect"), CheckBox).Checked = True
                End If

            Next
        End If


    End Sub
    Protected Sub btnUserGroupOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim objList As New List(Of eIRRoles)
        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")


        For i = 0 To gvw.Rows.Count - 1

            Dim chkSelect As CheckBox = CType(gvw.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim txtCode_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtCode_gvwUserGroup"), HiddenField)
            Dim txtDescription_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtDescription_gvwUserGroup"), HiddenField)
            Dim txtRemark_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtRemark_gvwUserGroup"), HiddenField)

            If chkSelect.Checked = True Then

                Dim objGrp As New eIRRoles

                objGrp.Id = txtCode_gvwUserGroup.Value
                objGrp.Name = txtDescription_gvwUserGroup.Value
                objGrp.RoleDescription = txtRemark_gvwUserGroup.Value

                objList.Add(objGrp)

            End If
        Next

        If (objList.Count > 0) Then

            ViewState("Curr_Roles") = objList

        End If

        gvw.DataBind()

        Call gvwUserGroupSelected_Bind()
    End Sub

    Protected Sub btnUserCompanyOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim objList As New List(Of eIRCompany)
        Dim gvw As GridView = frmUser.FindControl("trUserCompany").FindControl("gvwUserCompany")


        For i = 0 To gvw.Rows.Count - 1

            Dim chkSelect As CheckBox = CType(gvw.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim txtCode_gvwUserCompany As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtCode_gvwUserCompany"), HiddenField)
            Dim txtName_gvwUserCompany As HiddenField = CType(gvw.Rows(i).Cells(2).FindControl("txtName_gvwUserCompany"), HiddenField)

            If chkSelect.Checked = True Then

                Dim objGrp As New eIRCompany

                objGrp.Company_Code = txtCode_gvwUserCompany.Value
                objGrp.Company_Name = txtName_gvwUserCompany.Value

                objList.Add(objGrp)

            End If
        Next

        If (objList.Count > 0) Then

            ViewState("Curr_Company") = objList

        End If

        gvw.DataBind()

        Call gvwUserCompanySelected_Bind()
    End Sub

    Protected Sub gvwUserGroupSelected_Bind()
        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected")
        gvw.DataSource = ViewState("Curr_Roles")
        gvw.DataBind()
    End Sub

    Protected Sub gvwUserCompanySelected_Bind()
        Dim gvw As GridView = frmUser.FindControl("trUserCompany").FindControl("gvwUserCompanySelected")
        gvw.DataSource = ViewState("Curr_Company")
        gvw.DataBind()
    End Sub

    Protected Sub gvwUserGroup_Bind()
        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")
        gvw.DataBind()
    End Sub

    Protected Sub gvwUserCompany_Bind()
        Dim gvw As GridView = frmUser.FindControl("trUserCompany").FindControl("gvwUserCompany")
        gvw.DataBind()
    End Sub

    Protected Sub ddlEmpployeeEmail_Bind()
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim ddl As DropDownList = frmUser.FindControl("pnlEmailAuthentication").FindControl("ddlEmailAuthentication")
        Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, Nothing, "")
        ddl.DataSource = lstEmployeeEmail
        ddl.DataBind()

        GeneralManager.AddBlankDropDown(ddl, String.Empty)
    End Sub

    Protected Sub other_Bind()
        If Not (ViewState("CurrUser") Is Nothing) Then
            Dim EmployeeAccess As EIRUserProfile = ViewState("CurrUser")

            Dim ddlDefaultCompany As DropDownList = frmUser.FindControl("pnlDefaultCompany").FindControl("ddlDefaultCompany")
            Dim ddlEmailAuthentication As DropDownList = frmUser.FindControl("pnlEmailAuthentication").FindControl("ddlEmailAuthentication")

            If Not (String.IsNullOrEmpty(EmployeeAccess.defaultCompanyCode)) Then
                ddlDefaultCompany.SelectedValue = EmployeeAccess.defaultCompanyCode
            End If

            If Not (String.IsNullOrEmpty(EmployeeAccess.EmailAuth)) Then
                ddlEmailAuthentication.SelectedValue = EmployeeAccess.EmailAuth
            End If

        End If


    End Sub




    Protected Sub btnUserGroupSelectedDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim intRowIndex = CType(CType(sender, Control).NamingContainer, GridViewRow).RowIndex
        Dim objList As List(Of eIRRoles) = ViewState("Curr_Roles")
        objList.RemoveAt(intRowIndex)

        ViewState("Curr_Roles") = objList

        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")
        gvw.DataBind()

        Call gvwUserGroupSelected_Bind()
    End Sub

    Protected Sub btnUserCompanySelectedDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim intRowIndex = CType(CType(sender, Control).NamingContainer, GridViewRow).RowIndex
        Dim objList As List(Of eIRCompany) = ViewState("Curr_Company")
        objList.RemoveAt(intRowIndex)

        ViewState("Curr_Company") = objList

        Dim gvw As GridView = frmUser.FindControl("trUserCompany").FindControl("gvwUserCompany")
        gvw.DataBind()

        Call gvwUserCompanySelected_Bind()
    End Sub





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




    Protected Function GetUserGroups() As List(Of Standard2.UserGroup)
        Dim lst As List(Of Standard2.UserGroup) = ViewState("UserGroupDetail")
        'lst = lst.GetRange(0, lst.Count - 1)
        Return lst
    End Function



End Class