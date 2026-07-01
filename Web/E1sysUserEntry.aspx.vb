

'Imports System.Threading

Public Class E1sysUserEntry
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

                ViewState("FormMode") = "_Edit"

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

                ViewState("FormMode") = ""

                frmUser.DefaultMode = FormViewMode.Insert
                If Request.QueryString("type") IsNot Nothing Then
                    'Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
                    'dtsCopyUserList.SelectParameters("rStrRequesterID").DefaultValue = GeneralManager.GetCurrentUserID
                    'lstCopyUser.DataBind()
                End If

                StandardLockingManager.SetEnableDisableMenu(Me.Master, False)
            End If
            If (frmUser.DefaultMode = FormViewMode.Edit) And (frmUser.DataItemCount = 0) Then
                GeneralManager.RedirectToErrorPage()
            End If

        End If
        'ShowHideAdditionalColumn()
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
        'Call SetAutoCompleteData()

    End Sub

    Private Sub SetUserInterfaceLanguage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures all texts are properly set in proper language.            ---
        '-----------------------------------------------------------------------------------------

        If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

            Dim ucBrokerCard As Card = Nothing

            '--- Control Declarations
            Dim lblUserID As Label = CType(frmUser.FindControl("lblUserID"), Label)
            Dim lblUserName As Label = CType(frmUser.FindControl("lblUserName"), Label)
            Dim lblEmail As Label = CType(frmUser.FindControl("lblEmail"), Label)
            Dim lblEmailAuthentication As Label = CType(frmUser.FindControl("lblEmailAuthentication"), Label)
            Dim lblEmployeeID As Label = CType(frmUser.FindControl("lblEmployeeID"), Label)
            Dim lblStatus As Label = CType(frmUser.FindControl("lblStatus"), Label)
            Dim lblActiveFrom As Label = CType(frmUser.FindControl("lblActiveFrom"), Label)
            Dim lblActiveUntil As Label = CType(frmUser.FindControl("lblActiveUntil"), Label)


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

            Dim hsE1ProjectCode As HiddenField = CType(frmUser.FindControl("hsE1ProjectCode"), HiddenField)
            hsE1ProjectCode.Value = objSystemAccess.EMS_Project_Code

            If btnSaveUser IsNot Nothing Then btnSaveUser.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSaveUser, Nothing) + ";")

            lblUserID.Text = Resources.ExternalCaption.UserID
            lblUserName.Text = Resources.ExternalCaption.UserName
            lblEmail.Text = Resources.ExternalCaption.Email
            lblEmailAuthentication.Text = Resources.ExternalCaption.EmailAuthentication
            lblEmployeeID.Text = Resources.ExternalCaption.EmployeeID
            lblStatus.Text = Resources.Caption.Status


            lblActiveFrom.Text = Resources.ExternalCaption.ActiveFrom
            lblActiveUntil.Text = Resources.ExternalCaption.ActiveUntil
            If lblEffectiveDate IsNot Nothing Then lblEffectiveDate.Text = Resources.Caption.RequestEffectiveDate
            'If lblRemarks IsNot Nothing Then lblRemarks.Text = Resources.Caption.Remarks

            'lblSameAccess.Text = Resources.ExternalCaption.SameAccess
            btnSaveUser.Text = Resources.Caption.ButtonSaveAsDraft
            btnCloseUser.Text = Resources.Caption.ButtonClose
            btnSubmit.Text = Resources.Caption.ButtonSubmit
            btnHelp.Text = Resources.Caption.ButtonHelp

            If btnSubmit IsNot Nothing Then btnSubmit.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSubmit, Nothing) + ";")

            rfvUserName.ErrorMessage = Resources.NCTSMessage.UserNameRequired
            rfvEmail.ErrorMessage = Resources.NCTSMessage.EmailRequired
            revEmail.ErrorMessage = Resources.NCTSMessage.InvalidEmail
            'revEmailAuthentication.ErrorMessage = Resources.NCTSMessage.InvalidEmail
            revRemarks.ErrorMessage = Resources.Message.InvalidRemarks
            cvActiveFrom.ErrorMessage = Resources.NCTSMessage.InvalidActiveFrom
            cvActiveUntil.ErrorMessage = Resources.NCTSMessage.InvalidActiveUntil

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
                rfvUserID.ErrorMessage = Resources.NCTSMessage.UserIDRequired
                revUserID.ErrorMessage = Resources.NCTSMessage.InvalidUserID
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



        ViewState("ExisingUser") = Nothing 'initial get from API
        ViewState("CurrUser") = Nothing 'current selected user profile 
        ViewState("ModRole") = Nothing 'current selected role in modal pop up


        Call GetUser()

        If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT


            Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)

            ''prevent user cannot see edit button
            'SetLimitedAdminAccess()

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
            Dim revEmailAuthentication As RegularExpressionValidator = CType(frmUser.FindControl("revEmailAuthentication"), RegularExpressionValidator)
            Dim lblAuto As Label = CType(frmUser.FindControl("lblAuto"), Label)
            Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
            Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
            Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
            Dim revEmployeeID As RegularExpressionValidator = CType(frmUser.FindControl("revEmployeeID"), RegularExpressionValidator)
            Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)
            Dim txtOrgStructDept As HiddenField = CType(frmUser.FindControl("txtOrgStructDept"), HiddenField)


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

            Dim objMessage As New MessageObject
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

        SaveInitialData()

        'lstUserGroup.Add(New NCTS.UserGroup) 'insert empty row
        'ViewState("UserGroupDetail") = lstUserGroup
        ShowHideAdditionalColumn()


        'Call gvwUserGroupSelected_Bind()
        Call gvwUserGroup_Bind()
        Call GetIndividualRoles()
        Call MasterUserRole_Bind()





    End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

    Protected Sub frmUser_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUser.ItemInserting

        Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)

        Dim objMessage As MessageObject = New MessageObject()


        If GetUserGroups() Is Nothing OrElse GetUserGroups().Count() < 1 Then
            ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.NCTSMessage.UserGroupRequired, "Please select User Group information"), "W")
            e.Cancel = True
        End If

        txtSaveNew.Value = e.CommandArgument

        e.Values("Action") = "INSERT"
        'e.Values("Status") = lstStatusCode.SelectedValue
        e.Values("Status") = GeneralManager.GetStatusActive
        e.Values("System_Code") = Request.QueryString("t")
        'If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
        e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
        'Else
        'e.Values("Source_Table_Type") = ""
        'End If




        e.Values("UserGroupList") = GetUserGroups()


        ' Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)

        'If lstCopyUser.SelectedValue <> "" Then
        '  Dim objCopyUser As NCTS = NCTSManager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
        '  e.Values("UserGroupList") = objCopyUser.UserGroupList
        'End If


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
                    ApprovalManager.TransferNCTSUsers(objSystemAccess, "", objMessage)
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
                    ApprovalManager.TransferNCTSUsers(objSystemAccess, "", objMessage)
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
        Response.Redirect("E1sysUserEntry.aspx?t=" & Request.QueryString("t"))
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
        Dim objUser As EMS = New EMS()
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim dteEffective As Date = Date.Now

        objUser = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, Request.QueryString("t"), "", txtUserID.Value, objMessage)

        objUser.System_Code = Request.QueryString("t")
        objUser.User_ID = txtUserID.Value
        objUser.Status = GeneralManager.GetStatusActive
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

        EMSDB.InsertUpdateUser(objUser, objMessage)

        If (objMessage.MsgCode = "") Then '--- Check For Error    
            Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
            Dim strTransType As String = String.Empty
            If Request.QueryString("type") IsNot Nothing Then
                strTransType = "&type=" & Request.QueryString("type")
            End If
            If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
            If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
                'ApprovalManager.TransferEffectiveUser(True, objMessage)
                ApprovalManager.TransferNCTSUsers(objSystemAccess, "", objMessage)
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
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

        Dim objUser As EMS = New EMS()
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim dteEffective As Date = Date.Now

        objSystemAccess.Action = "UPDATE"
        objSystemAccess.User_ID_Value = txtUserID.Value

        Dim Effective_Date As String
        Dim Effective_Time As String
        If txtEffectiveDate.Text <> "" Then
            Effective_Date = txtEffectiveDate.Text
            Effective_Time = txtEffectiveTime.Text
        Else
            Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
        End If

        objMessage = SystemAccessManager.UpdateSystemAccess(objSystemAccess, Effective_Date, Effective_Time)


        If (objMessage.MsgCode = "") Then '--- Check For Error      

            If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
            If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 Then
                ApprovalManager.TransferE1sysUsers(objSystemAccess, "", objMessage)
                If Not (objMessage.MsgCode = "") Then
                    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" + GeneralManager.GetUAMSiteName + "] Err: Disable User Access TransferEffectiveUser: " + "[" + Request.QueryString("t").Trim + "]", "")
                End If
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
        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
        Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
        Dim objUser As EMS = New EMS()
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
        ' objMessage = NCTSManager.AcknowledgeUser(objUser)

        If (objMessage.MsgCode = "") Then '--- Check For Error      
            ReloadPage(GeneralManager.GetTemporaryTable)
        Else
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        End If
    End Sub
    Protected Sub btnConfirmSubmitOK_Click()

        If Not (ViewState("objUser_submit") Is Nothing) Then
            Dim objMessage = EMSManager.SubmitUser(ViewState("objUser_submit"))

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

        End If


    End Sub
    Protected Sub btnSubmit_Click()


        If Not IsValid() Then Exit Sub

        Try

            Dim objMessage As MessageObject = Nothing
            Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
            Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
            Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
            Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
            Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)
            Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
            Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
            Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
            Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
            Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
            Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
            Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
            Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)



            Dim objUser As EMS = New EMS()
            Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

            Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
            If cvEffectiveDate.IsValid = False Then
                Exit Sub
            End If

            If revRemarks.IsValid = False Then
                Exit Sub
            End If


            If GetUserGroups() Is Nothing OrElse GetUserGroups().Count() < 1 Then
                ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.NCTSMessage.UserGroupRequired, "Please select User Group information"), "W")
                Exit Sub
            End If




            If CheckDataChanged(objMessage) Then

                objUser.EmployeeProjectAccessInfoDTO = ViewState("CurrUser")



                objUser.System_Code = Request.QueryString("t")
                objUser.User_ID = txtLoginUserID.Text
                objUser.User_Login_ID = txtLoginUserID.Text
                objUser.User_Name = txtUserName.Text
                objUser.Email = txtEmail.Text
                'objUser.Email_Authentication = txtEmailAuthentication.Text
                objUser.Employee_ID = txtEmployeeID.Text
                objUser.Active_From = txtActiveFrom.Text
                objUser.Active_Until = txtActiveUntil.Text
                objUser.Status = lstStatusCode.SelectedValue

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

                'objUser.UserGroupList = GetUserGroups()
                Dim objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
                Dim EmployeeAccess As New EmployeeAccess()
                EmployeeAccess.StaffId = objUser.User_ID
                EmployeeAccess.ProjectCode = objSystemAccess.EMS_Project_Code
                EmployeeAccess.AccessValue = objUser.EmployeeProjectAccessInfoDTO.ListAccessValue
                objUser.EmployeeAccess = EmployeeAccess
                objUser.Requester_By = GeneralManager.GetCurrentUserID

                'If Not objSystemAccess.Summary.Contains("BUValidation_Off") Then
                Dim strValidation_BU = Validation_BU(objUser.EmployeeProjectAccessInfoDTO.ListAccessValue)
                If Not (String.IsNullOrEmpty(strValidation_BU)) Then
                    Call ShowPopupMessage(strValidation_BU, "W")
                    Return
                End If
                'End If

                Dim E1ValidationRuleURL = getE1ValidationRuleURL()
                If Not (String.IsNullOrEmpty(E1ValidationRuleURL)) Then
                    'use E1 validation rule
                    Dim validaton_status = EMSManager.getE1validationStatus(objSystemAccess, E1ValidationRuleURL, objUser.EmployeeAccess, objMessage)

                    If Not (validaton_status Is Nothing) Then
                        If (validaton_status.Status = "F") Then
                            Call ShowPopupMessage(String.Join("<br/>", validaton_status.Remarks), "W")
                            Return
                        ElseIf (validaton_status.Status = "W") Then

                            ViewState("objUser_submit") = objUser

                            Dim litConfirmSubmit As Literal = CType(frmUser.FindControl("litConfirmSubmit"), Literal)
                            litConfirmSubmit.Text = String.Join("<br/>", validaton_status.Remarks)
                            Dim mpeConfirmBankACStatus As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("mpeConfirmSubmit"), AjaxControlToolkit.ModalPopupExtender)
                            mpeConfirmBankACStatus.Show()
                            Return
                        End If
                    End If
                End If


                objMessage = EMSManager.SubmitUser(objUser)
            Else
                Call ShowPopupMessage("No data has been changed", "I")
            End If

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

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary(), "[" + GeneralManager.GetUAMSiteName + "] E1SysUserEntry btnSubmit_Click", ex.ToString())

        End Try



    End Sub


    Protected Sub btnPrintUser_Click()

        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
        Dim objMessage As MessageObject = New MessageObject
        Dim objPreviousRequest As SystemAccess = SystemAccessManager.GetPreviousRequest(Request.QueryString("t"), txtEmployeeID.Text, "", objMessage)
        Dim strPreviousRequestID As String = ""
        If objPreviousRequest IsNot Nothing Then strPreviousRequestID = objPreviousRequest.Request_ID
        Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=E1SystemApprovalForm" & "&t=" & Request.QueryString("t") & "&para1=" & txtUserID.Value & "&para2=" & txtRequestID.Text & "&para3=" & strPreviousRequestID & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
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
        Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)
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
            txtEmailAuthentication.Text = objEmployee.Email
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
                    txtEmailAuthentication.Text = gppUser.SelectedEmail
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
        Dim txtOrgStructDept As HiddenField = CType(frmUser.FindControl("txtOrgStructDept"), HiddenField)
        Dim objMessage As MessageObject = New MessageObject
        If Request.QueryString("type") Is Nothing Then
            Response.Redirect("E1sysUserBrowse.aspx?t=" & Request.QueryString("t"))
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
        'Response.Redirect("ApprovalList.aspx?StatusType=P")

        Try
            Response.Redirect("ApprovalList.aspx?StatusType=P", False)
        Catch ex As Threading.ThreadAbortException
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary(), "[" + GeneralManager.GetUAMSiteName + "] BackToRequestList", ex.ToString())
        End Try


        HttpContext.Current.ApplicationInstance.CompleteRequest()
    End Sub

    Private Sub ReloadPage(ByVal rStrSourceTable As String)
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim strTransType As String = String.Empty
        If Request.QueryString("type") IsNot Nothing Then
            strTransType = "&type=" & Request.QueryString("type")
        End If
        Response.Redirect("E1sysUserEntry.aspx?id=" & txtUserID.Value & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType)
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


        Dim gvwUserGroupSelected As GridView = CType(frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected"), GridView)
        gvwUserGroupSelected.Enabled = rBlnValue

        For i = 0 To gvwUserGroupSelected.Rows.Count - 1

            Dim btnUserGroupSelectedDelete As Button = CType(gvwUserGroupSelected.Rows(i).Cells(4).FindControl("btnUserGroupSelectedDelete"), Button)
            Dim lblDescription_gvwUserGroupSelected As LinkButton = CType(gvwUserGroupSelected.Rows(i).Cells(0).FindControl("lblDescription_gvwUserGroupSelected"), LinkButton)

            lblDescription_gvwUserGroupSelected.Enabled = rBlnValue
            btnUserGroupSelectedDelete.Enabled = rBlnValue
            btnUserGroupSelectedDelete.CssClass = IIf(btnUserGroupSelectedDelete.Enabled, "cssButton", "cssButtonDisabled")

        Next

        'Dim gvwDivisionAccess As GridView = CType(frmUser.FindControl("trDivisionAccess").FindControl("gvwDivisionAccess"), GridView)
        'gvwDivisionAccess.Enabled = rBlnValue

        'For i = 0 To gvwDivisionAccess.Rows.Count - 1

        '    Dim ddlDivisionAccess As DropDownList = CType(gvwDivisionAccess.Rows(i).Cells(1).FindControl("ddlDivisionAccess"), DropDownList)

        '    ddlDivisionAccess.Enabled = rBlnValue
        '    ddlDivisionAccess.CssClass = IIf(ddlDivisionAccess.Enabled, "cssDropdownMandatory", "aspNetDisabled cssDropdownMandatory")

        'Next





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
        Dim objUser As EMS = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)
        Dim txtReplacementEmail As TextBox = CType(frmUser.FindControl("txtReplacementEmail"), TextBox)
        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
        Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)

        Dim lblUserNameValueChanged As Label = CType(frmUser.FindControl("lblUserNameValueChanged"), Label)
        Dim lblEmailValueChanged As Label = CType(frmUser.FindControl("lblEmailValueChanged"), Label)
        Dim lblEmailAuthenticationValueChanged As Label = CType(frmUser.FindControl("lblEmailAuthenticationValueChanged"), Label)
        Dim lblReplacementEmailValueChanged As Label = CType(frmUser.FindControl("lblReplacementEmailValueChanged"), Label)

        Dim lblActiveFromValueChanged As Label = CType(frmUser.FindControl("lblActiveFromValueChanged"), Label)
        Dim lblActiveUntilValueChanged As Label = CType(frmUser.FindControl("lblActiveUntilValueChanged"), Label)
        Dim lblStatusValueChanged As Label = CType(frmUser.FindControl("lblStatusValueChanged"), Label)
        Dim lblEmployeeIDValueChanged As Label = CType(frmUser.FindControl("lblEmployeeIDValueChanged"), Label)
        Dim lblEffectiveDateValueChanged As Label = CType(frmUser.FindControl("lblEffectiveDateValueChanged"), Label)

        Dim objApproval As Approval

        objUser = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, Request.QueryString("t"), "", txtEmployeeID.Text, objMessage)

        objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Value, objMessage)
        If objUser IsNot Nothing Then
            If Not objApproval Is Nothing Then
                If objApproval.Request_Type = GeneralManager.GetRequestNew Then
                    lblUserNameValueChanged.CssClass = "cssLabelOK"
                    lblEmailValueChanged.CssClass = "cssLabelOK"
                    lblEmailAuthenticationValueChanged.CssClass = "cssLabelOK"
                    lblReplacementEmailValueChanged.CssClass = "cssLabelOK"

                    lblStatusValueChanged.CssClass = "cssLabelOK"
                    lblActiveFromValueChanged.CssClass = "cssLabelOK"
                    lblActiveUntilValueChanged.CssClass = "cssLabelOK"
                    lblEmployeeIDValueChanged.CssClass = "cssLabelOK"
                Else
                    lblUserNameValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.User_Name
                    lblEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Email
                    lblEmailAuthenticationValueChanged.ToolTip = ""
                    lblReplacementEmailValueChanged.ToolTip = ""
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
            lblEmailAuthenticationValueChanged.Visible = False
            lblReplacementEmailValueChanged.Visible = False
            lblStatusValueChanged.Visible = objUser.Status <> lstStatusCode.SelectedValue
            lblActiveFromValueChanged.Visible = objUser.Active_From <> txtActiveFrom.Text
            lblActiveUntilValueChanged.Visible = objUser.Active_Until <> txtActiveUntil.Text
            lblEmployeeIDValueChanged.Visible = txtEmployeeID.Text <> objUser.Employee_ID
            lblEffectiveDateValueChanged.Visible = txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> ""

        Else
            lblUserNameValueChanged.Visible = txtUserName.Text <> ""
            lblEmailValueChanged.Visible = txtEmail.Text <> ""
            lblEmailAuthenticationValueChanged.Visible = txtEmailAuthentication.Text <> ""
            lblReplacementEmailValueChanged.Visible = txtReplacementEmail.Text <> ""
            lblStatusValueChanged.Visible = True
            lblActiveFromValueChanged.Visible = txtActiveFrom.Text <> ""
            lblActiveUntilValueChanged.Visible = txtActiveUntil.Text <> ""
            lblEmployeeIDValueChanged.Visible = txtEmployeeID.Text <> ""
            lblEffectiveDateValueChanged.Visible = txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> ""


            If objApproval.Request_Type = GeneralManager.GetRequestNew Then
                lblUserNameValueChanged.CssClass = "cssLabelOK"
                lblEmailValueChanged.CssClass = "cssLabelOK"
                lblEmailAuthenticationValueChanged.CssClass = "cssLabelOK"
                lblReplacementEmailValueChanged.CssClass = "cssLabelOK"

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
                If btnLockModeUser.CommandArgument = "View" Then
                    btnLockModeUser_Click()
                End If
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

    'Protected Sub lstCopyUser_DropDownCode_DataBound()

    '    Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
    '    If lstCopyUser.Items.Count > 0 Then
    '        If (lstCopyUser.Items(0).Value <> "") Then
    '            lstCopyUser.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    '        Else
    '            lstCopyUser.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    '        End If
    '    Else
    '        lstCopyUser.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    '    End If


    'End Sub


    'Protected Function IsCopyUser() As Boolean
    '    Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
    '    If lstCopyUser Is Nothing Then Return False
    '    Return lstCopyUser.SelectedIndex > 0
    'End Function





    'Protected Function IsCopyUser() As Boolean
    '    Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)
    '    If lstCopyUser Is Nothing Then Return False
    '    Return lstCopyUser.SelectedIndex > 0
    'End Function

    'Protected Sub lstCopyUser_SelectedIndexChanged()
    '    'Dim trUserGroup As HtmlControl = CType(frmUser.FindControl("trUserGroup"), HtmlControl)
    '    ''trUserGroup.Visible = Not IsCopyUser()

    '    'Dim trUserType As HtmlControl = CType(frmUser.FindControl("trUserType"), HtmlControl)
    '    ''trUserType.Visible = Not IsCopyUser()

    '    'Dim objMessage As MessageObject = New MessageObject
    '    'Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)

    '    'Dim objCopyUser As NCTS = NCTSManager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
    '    'If objCopyUser IsNot Nothing Then

    '    '    objCopyUser.UserGroupList.Add(New NCTS.UserGroup())
    '    '    ViewState("UserGroupDetail") = objCopyUser.UserGroupList

    '    '    RefreshDetail()
    '    'End If

    'End Sub

    Private Sub ShowHideAdditionalColumn()

        Dim objMessage As MessageObject = New MessageObject()
        Dim strSystemCode = Request.QueryString("t")


        'Dim objOptionalField As NCTS = NCTSManager.GetOptionalFieldStatus(strSystemCode, objMessage)

        'Dim pnlEmailAuthentication As Panel = CType(frmUser.FindControl("pnlEmailAuthentication"), Panel)
        'pnlEmailAuthentication.Visible = objOptionalField.Email_Authentication_Exists





    End Sub

    Private Sub SaveInitialData()
        'For change validation
        'If Not IsPostBack Then

        '    Dim objUser As EMS = CType(frmUser.DataItem(), EMS)
        '    Dim coll As New NameValueCollection
        '    coll.Add("User_Name", DataBinder.Eval(frmUser.DataItem, "User_Name"))
        '    coll.Add("Email", DataBinder.Eval(frmUser.DataItem, "Email"))
        '    coll.Add("Email_Authentication", DataBinder.Eval(frmUser.DataItem, "Email_Authentication"))
        '    coll.Add("Employee_Location", DataBinder.Eval(frmUser.DataItem, "Employee_Location"))
        '    coll.Add("Request_Remarks", DataBinder.Eval(frmUser.DataItem, "Request_Remarks"))
        '    coll.Add("Active_From", DataBinder.Eval(frmUser.DataItem, "Active_From"))
        '    coll.Add("Active_Until", DataBinder.Eval(frmUser.DataItem, "Active_Until"))
        '    coll.Add("Effective_Date", DataBinder.Eval(frmUser.DataItem, "Effective_Date"))
        '    coll.Add("Effective_Time", DataBinder.Eval(frmUser.DataItem, "Effective_Time"))
        '    coll.Add("Read_Division_Option", DataBinder.Eval(frmUser.DataItem, "Read_Division_Option"))
        '    coll.Add("Read_Division_Code", DataBinder.Eval(frmUser.DataItem, "Read_Division_Code"))
        '    coll.Add("Write_Division_Option", DataBinder.Eval(frmUser.DataItem, "Write_Division_Option"))
        '    coll.Add("Write_Division_Code", DataBinder.Eval(frmUser.DataItem, "Write_Division_Code"))

        '    coll.Add("User_Role", String.Empty)
        '    If objUser IsNot Nothing Then
        '        coll.Add("User_Role", String.Join(",", (From obj As NCTS.UserGroup In objUser.UserGroupList Select obj.Code).ToList()))



        '    Else
        '        coll.Add("User_Role", String.Empty)
        '    End If
        '    OldData = coll
        'End If
    End Sub

    Private Function CheckDataChanged(ByRef rObjMessage As MessageObject) As Boolean

        If Not (ViewState("ExisingUser") Is Nothing) And Not (ViewState("CurrUser") Is Nothing) Then

            If Not (Request.QueryString("eid") = "") Then
                'new request
                Return True
            End If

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


        'If (ls.Count > 0) Then
        '    ViewState("ExisingUser") = ls(0)

        '    If (ViewState("CurrUser") Is Nothing) Then
        '        ViewState("CurrUser") = ViewState("ExisingUser")

        '        gvwUserGroupSelected_Bind()
        '    End If



        'End If

        'Dim blnChangedData As Boolean = False
        'Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        'Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        'Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)
        'Dim txtReplacementEmail As TextBox = CType(frmUser.FindControl("txtReplacementEmail"), TextBox)

        'Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
        'Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
        'Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        'Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        'Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)

        'If frmUser.CurrentMode = FormViewMode.Insert Then 'new 
        '    blnChangedData = True
        'Else
        '    'modify request
        '    Dim txtApprovalStatus As HiddenField = CType(frmUser.FindControl("txtApprovalStatus"), HiddenField)
        '    If txtApprovalStatus.Value = GeneralManager.GetRequestStatusNew Then 'save as draft request
        '        blnChangedData = True
        '    Else
        '        If String.Compare(OldData("User_Name"), txtUserName.Text, True) <> 0 Or
        '   String.Compare(OldData("Email"), txtEmail.Text, True) <> 0 Or
        '   String.Compare(OldData("Email_Authentication"), txtEmailAuthentication.Text, True) <> 0 Or
        '    String.Compare(OldData("ReplacementEmail"), txtReplacementEmail.Text, True) <> 0 Or
        '   String.Compare(OldData("Request_Remarks"), txtRemarks.Text, True) <> 0 Then
        '            blnChangedData = True
        '        End If
        '        'Active Date
        '        If Not blnChangedData Then
        '            If OldData("Active_From") <> "" Then
        '                Dim dtExistingActiveDate As Date = DateTime.Parse(OldData("Active_From") & " " & OldData("Active_Until"))
        '                Dim dtRequestedActiveDate As Date = DateTime.Parse(txtActiveFrom.Text & " " & txtActiveUntil.Text)
        '                blnChangedData = DateTime.Compare(dtRequestedActiveDate, dtRequestedActiveDate) > 0
        '            Else
        '                If String.Compare(OldData("Active_From"), txtActiveFrom.Text, True) <> 0 Or
        '       String.Compare(OldData("Active_Until"), txtActiveUntil.Text, True) <> 0 Then
        '                    blnChangedData = True
        '                End If
        '            End If
        '        End If
        '        'Effective Date
        '        If Not blnChangedData Then
        '            If OldData("Effective_Date") <> "" Then
        '                Dim dtExistingEffectiveDate As Date = DateTime.Parse(OldData("Effective_Date") & " " & OldData("Effective_Time"))
        '                Dim dtRequestedEffectiveDate As Date = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
        '                blnChangedData = DateTime.Compare(dtExistingEffectiveDate, dtRequestedEffectiveDate) > 0
        '            End If
        '        End If

        '        'Role
        '        If Not blnChangedData Then
        '            Dim oldUserRole As List(Of String) = OldData("User_Role").Split(New Char() {","}, StringSplitOptions.RemoveEmptyEntries).ToList()
        '            If oldUserRole.Count <> GetUserGroups().Count Then
        '                blnChangedData = True
        '            Else
        '                For Each obj As NCTS.UserGroup In GetUserGroups()
        '                    If oldUserRole.IndexOf(obj.Code) = -1 Then
        '                        blnChangedData = True
        '                        Exit For
        '                    End If
        '                Next
        '            End If
        '        End If
        '        ''end of role checking


        '    End If
        'End If
        'If Not blnChangedData Then
        '    rObjMessage = New MessageObject
        '    rObjMessage.MsgCode = "NoChangesFound"
        '    rObjMessage.MsgType = "E"
        '    Return False
        'Else
        '    Return True
        'End If
    End Function


#End Region

#Region "Locking & Timers"

    Protected Sub tmrSessionExpiration_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '-----------------------------------------------------------------------------------------
        '---  1. This section is triggered when session expiration timer is up.                 ---
        '-----------------------------------------------------------------------------------------
        Dim popShowSessionExpirationPopup As ShowPopup = CType(frmUser.FindControl("popShowSessionExpirationPopup"), ShowPopup)
        Dim popShowSessionExtensionPopup As ShowPopup = CType(frmUser.FindControl("popShowSessionExtensionPopup"), ShowPopup)
        Dim tmrSessionExpiration As UI.Timer = CType(frmUser.FindControl("tmrSessionExpiration"), UI.Timer)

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
        Dim tmrSessionExtension As UI.Timer = TryCast(frmUser.FindControl("tmrSessionExtension"), UI.Timer)

        If tmrSessionExtension IsNot Nothing Then
            tmrSessionExtension.Enabled = False
            popShowSessionExtensionPopup.Show(Resources.Message.SessionExtension, "C")
        End If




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
        Dim tmrSessionExpiration As UI.Timer = CType(frmUser.FindControl("tmrSessionExpiration"), UI.Timer)
        Dim txtStartSessionExpiration As HiddenField = CType(frmUser.FindControl("txtStartSessionExpiration"), HiddenField)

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
                Dim objUser As EMS
                Dim objMessage As MessageObject = Nothing
                Dim UserID As String = ""
                'Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)

                If Request.QueryString("id") IsNot Nothing Then
                    UserID = Request.QueryString("id")
                Else
                    UserID = Request.QueryString("eid")
                End If

                objUser = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, Request.QueryString("t"), GeneralManager.GetTemporaryTable, UserID, objMessage)


                If Not String.IsNullOrEmpty(objUser.Status) Then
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

    Protected Sub gvCompany_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)

        e.Row.Cells(2).Visible = True

        Dim hsE1ProjectCode As HiddenField = CType(frmUser.FindControl("hsE1ProjectCode"), HiddenField)
        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))

        Dim Selected_Role = getMasterUserRole_ByName(lsUserRole.SelectedValue, "Name")

        If Not (Selected_Role Is Nothing) Then
            If Not (Selected_Role.AuthoriserCustomValue.isDeptVisible) Then
                e.Row.Cells(2).Visible = False
            End If
        End If

        'If Not (hsE1ProjectCode.Value.ToUpper().Trim() = "SAPB1" Or hsE1ProjectCode.Value.ToUpper().Trim() = "SAPCOA") Then
        '    e.Row.Cells(2).Visible = True
        'Else
        '    e.Row.Cells(2).Visible = False
        'End If

    End Sub

    Protected Sub gvwUserGroupSelected_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim btnAddUserGrp As Button = CType(frmUser.FindControl("btnAddUserGrp"), Button)

            Dim btnUserGroupSelectedDelete As Button = CType(e.Row.Cells(4).FindControl("btnUserGroupSelectedDelete"), Button)
            Dim lblDescription_gvwUserGroupSelected As LinkButton = CType(e.Row.Cells(0).FindControl("lblDescription_gvwUserGroupSelected"), LinkButton)

            If (btnAddUserGrp.Enabled = True) Then
                lblDescription_gvwUserGroupSelected.Enabled = True
                btnUserGroupSelectedDelete.Enabled = True
                btnUserGroupSelectedDelete.CssClass = "cssButton"
            Else
                lblDescription_gvwUserGroupSelected.Enabled = False
                btnUserGroupSelectedDelete.Enabled = False
                btnUserGroupSelectedDelete.CssClass = "cssButtonDisabled"
            End If

        End If


        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim em As New EmployeeProjectAccessInfoDTO



            If Not (ViewState("CurrUser") Is Nothing) Then

                Dim lblDescription_gvwUserGroupSelected As LinkButton = CType(e.Row.Cells(0).FindControl("lblDescription_gvwUserGroupSelected"), LinkButton)
                Dim lblDept_gvwUserGroupSelected As Label = CType(e.Row.Cells(1).FindControl("lblDept_gvwUserGroupSelected"), Label)
                Dim lblCustom1_gvwUserGroupSelected As Label = CType(e.Row.Cells(2).FindControl("lblCustom1_gvwUserGroupSelected"), Label)
                Dim lblCustom2_gvwUserGroupSelected As Label = CType(e.Row.Cells(3).FindControl("lblCustom2_gvwUserGroupSelected"), Label)

                Dim roleCode = lblDescription_gvwUserGroupSelected.Text.Replace("&shy;", "")

                Dim Master_Role = getMasterUserRole_ByName(roleCode, "Code")

                em = ViewState("CurrUser")

                If Not (em.ListAccessValue Is Nothing) Then

                    For Each AccessValueDTO As AccessValueDTO In em.ListAccessValue

                        If (AccessValueDTO.RoleCode = roleCode) Then

                            If Not (AccessValueDTO.E1BuDept Is Nothing) Then
                                Dim lsCompany = New List(Of String)
                                For Each AccessValueBuDeptDTO As AccessValueBuDeptDTO In AccessValueDTO.E1BuDept
                                    Dim company = AccessValueBuDeptDTO.Bu

                                    Dim buDesc As New EligibleBuDeptList
                                    If (Master_Role IsNot Nothing) Then

                                        buDesc = Master_Role.AuthoriserCustomValue.EligibleBuDeptList.Where(Function(x) x.BuCode = AccessValueBuDeptDTO.Bu).SingleOrDefault()
                                        If Not (buDesc Is Nothing) Then
                                            company = buDesc.BuName
                                        End If
                                    Else
                                        buDesc = Nothing

                                    End If



                                    Dim str = company

                                    Dim dept = String.Join(", ", AccessValueBuDeptDTO.Dept)

                                    If (dept.Count > 0) Then
                                        If (dept.Contains("*")) Then
                                            dept = "All Departments"
                                        Else

                                            If Not (buDesc Is Nothing) Then
                                                dept = String.Join(", ",
                                                    From d In buDesc.DepartmentList
                                                    Where AccessValueBuDeptDTO.Dept.Contains(d.Code)
                                                    Select d.Name)
                                            Else
                                                dept = String.Join(", ", AccessValueBuDeptDTO.Dept)
                                            End If

                                        End If

                                        str = str + "<br />(" + dept + ")"

                                    End If

                                    lsCompany.Add(str)
                                Next

                                lblDept_gvwUserGroupSelected.Text = String.Join("<br /><br /> ", lsCompany)

                            End If


                            GetIndividualRoles()

                            Dim ls_IndividualRole As New APIResp(Of ProjectIndividualRole)
                            ls_IndividualRole = ViewState("IndividualRoles")

                            If Not (AccessValueDTO.AuthorisationCodeIndividualRoles Is Nothing) Then
                                Dim ls_r As New List(Of String)

                                For Each s As ProjectIndividualRole In ls_IndividualRole.dataSet
                                    If (AccessValueDTO.AuthorisationCodeIndividualRoles.Any(Function(x) x = s.Code)) Then
                                        ls_r.Add(s.Name)
                                    End If
                                Next

                                lblCustom1_gvwUserGroupSelected.Text = String.Join(", ", ls_r)
                            End If

                            If Not (AccessValueDTO.AuthoriserCodeIndividualRoles Is Nothing) Then
                                Dim ls_r As New List(Of String)

                                For Each s As ProjectIndividualRole In ls_IndividualRole.dataSet
                                    If (AccessValueDTO.AuthoriserCodeIndividualRoles.Any(Function(x) x = s.Code)) Then
                                        ls_r.Add(s.Name)
                                    End If
                                Next

                                lblCustom2_gvwUserGroupSelected.Text = String.Join(", ", ls_r)
                            End If


                            If Not (Master_Role Is Nothing) Then

                                If Not (Master_Role.AuthoriserCustomValue.IsBuDeptVisible) Then
                                    lblDept_gvwUserGroupSelected.Text = "Not Applicable"
                                End If

                                If Not (Master_Role.AuthorisationCustomValue.IsRoleVisible) Then
                                    lblCustom1_gvwUserGroupSelected.Text = "Not Applicable"
                                End If

                                If Not (Master_Role.AuthoriserCustomValue.IsRoleVisible) Then
                                    lblCustom2_gvwUserGroupSelected.Text = "Not Applicable"
                                End If

                            End If

                            Exit For

                        End If



                    Next

                End If

            End If
        End If


        getMasterUserRole()

        Dim lsMasterRole As List(Of AuthCodeSectionSetupDTO) = ViewState("MasterUserRole")


        If (lsMasterRole.Any(Function(x) x.AuthoriserCustomValue.IsBuDeptVisible)) Then
            e.Row.Cells(1).Visible = True
        Else
            e.Row.Cells(1).Visible = False
        End If

        If (lsMasterRole.Any(Function(x) x.AuthorisationCustomValue.IsRoleVisible)) Then
            e.Row.Cells(2).Visible = True
            If e.Row.RowType = DataControlRowType.Header Then
                e.Row.Cells(2).Text = lsMasterRole.Where(Function(x) x.AuthorisationCustomValue.IsRoleVisible = True).Select(Function(x) x.AuthorisationCustomValue.RoleLabelText).FirstOrDefault
            End If

        Else
            e.Row.Cells(2).Visible = False
        End If

        If (lsMasterRole.Any(Function(x) x.AuthoriserCustomValue.IsRoleVisible)) Then
            e.Row.Cells(3).Visible = True
            If e.Row.RowType = DataControlRowType.Header Then
                e.Row.Cells(3).Text = lsMasterRole.Where(Function(x) x.AuthoriserCustomValue.IsRoleVisible = True).Select(Function(x) x.AuthoriserCustomValue.RoleLabelText).FirstOrDefault
            End If

        Else
            e.Row.Cells(3).Visible = False
        End If




        'If Not (ViewState("AuthorisationCodeLabelText") Is Nothing) And Not (ViewState("AuthorisationCodeLabelText") = "") Then
        '    If (e.Row.RowType = DataControlRowType.Header) Then
        '        e.Row.Cells(2).Text = ViewState("AuthorisationCodeLabelText")
        '    End If
        '    e.Row.Cells(2).Visible = True


        'Else
        '    e.Row.Cells(2).Visible = False
        'End If

        'If Not (ViewState("AuthoriserCodeLabelText") Is Nothing) And Not (ViewState("AuthoriserCodeLabelText") = "") Then
        '    If (e.Row.RowType = DataControlRowType.Header) Then
        '        e.Row.Cells(3).Text = ViewState("AuthoriserCodeLabelText")
        '    End If
        '    e.Row.Cells(3).Visible = True
        'Else
        '    e.Row.Cells(3).Visible = False
        'End If










    End Sub

    Protected Sub btnUserGroupCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))
        lsUserRole.SelectedIndex = 0
        lsUserRole_SelectedIndexChanged()

        ViewState("ModRole") = Nothing

    End Sub
    Protected Sub btnUserGroupOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        ModRole_Assign()

        If Not (ViewState("ModRole") Is Nothing) Then

            Dim mpeUserGroup As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("trUserGrp").FindControl("mpeUserGroup"), AjaxControlToolkit.ModalPopupExtender)
            Dim lblValidation As Label = frmUser.FindControl("trUserGrp").FindControl("lblValidation" + ViewState("FormMode"))

            Dim AccessValueDTO As New AccessValueDTO
            AccessValueDTO = ViewState("ModRole")

            Dim Master_Role = getMasterUserRole_ByName(AccessValueDTO.RoleName, "Name")

            If (Master_Role.AuthorisationCustomValue.IsRoleVisible = True) And (Master_Role.AuthorisationCustomValue.IsRoleRequired = True) And (AccessValueDTO.AuthorisationCodeIndividualRoles.Count < 1) Then

                lblValidation.Text = "No record selected in " + Master_Role.AuthorisationCustomValue.RoleLabelText
                lblValidation.Style.Add("color", "red")
                mpeUserGroup.Show()

                Return
            End If

            If (Master_Role.AuthoriserCustomValue.IsRoleVisible = True) And (Master_Role.AuthoriserCustomValue.IsRoleRequired = True) And (AccessValueDTO.AuthoriserCodeIndividualRoles.Count < 1) Then



                lblValidation.Text = "No record selected in " + Master_Role.AuthoriserCustomValue.RoleLabelText
                lblValidation.Style.Add("color", "red")
                mpeUserGroup.Show()

                Return
            End If



            If (Master_Role.AuthoriserCustomValue.IsBuDeptVisible = True) And (AccessValueDTO.E1BuDept.Count < 1) Then

                lblValidation.Text = "No record selected in Business Unit"
                lblValidation.Style.Add("color", "red")
                mpeUserGroup.Show()

                Return
            End If



            If Not (ViewState("CurrUser") Is Nothing) Then
                Dim EmployeeProjectAccessInfoDTO As New EmployeeProjectAccessInfoDTO

                EmployeeProjectAccessInfoDTO = ViewState("CurrUser")

                If (EmployeeProjectAccessInfoDTO.ListAccessValue Is Nothing) Then
                    Dim ListAccessValue As New List(Of AccessValueDTO)
                    EmployeeProjectAccessInfoDTO.ListAccessValue = ListAccessValue
                End If

                Dim hsE1ProjectCode As HiddenField = CType(frmUser.FindControl("hsE1ProjectCode"), HiddenField)

                'If (hsE1ProjectCode.Value.ToUpper().Trim() = "SAPB1" Or hsE1ProjectCode.Value.ToUpper().Trim() = "SAPCOA") Then
                '    Dim chkCompany = EmployeeProjectAccessInfoDTO.ListAccessValue.Where(Function(x) x.RoleName <> AccessValueDTO.RoleName).ToList()
                '    For Each p As AccessValueDTO In chkCompany

                '        Dim Items = p.E1BuDept.Select(Function(x) x.Bu).Intersect(AccessValueDTO.E1BuDept.Select(Function(x) x.Bu)).ToList()
                '        If (Items.Count > 0) Then
                '            lblValidation.Text = "Selected Company already been assigned to other role"
                '            lblValidation.Style.Add("color", "red")
                '            mpeUserGroup.Show()
                '            Return
                '        End If
                '    Next
                'End If

                EmployeeProjectAccessInfoDTO.ListAccessValue.RemoveAll(Function(x) x.RoleName = AccessValueDTO.RoleName)
                EmployeeProjectAccessInfoDTO.ListAccessValue.Add(AccessValueDTO)

                gvwUserGroupSelected_Bind()

                Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))
                lsUserRole.SelectedIndex = 0
                lsUserRole_SelectedIndexChanged()

                ViewState("ModRole") = Nothing

            End If




            lblValidation.Text = ""

            Return

        Else


        End If











    End Sub

    Protected Sub gvwUserGroupSelected_Bind()

        If Not (ViewState("CurrUser") Is Nothing) Then

            Dim EmployeeProjectAccessInfoDTO As New EmployeeProjectAccessInfoDTO
            EmployeeProjectAccessInfoDTO = ViewState("CurrUser")

            Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected")
            gvw.DataSource = EmployeeProjectAccessInfoDTO.ListAccessValue
            gvw.DataBind()
        End If


    End Sub

    Protected Sub GetUser()

        Dim ls As New EMS


        Dim rObjMessage = New MessageObject()

        Dim userID = Request.QueryString("id")
        If (String.IsNullOrEmpty(userID)) Then
            userID = Request.QueryString("eid")
        End If


        ls = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, Request.QueryString("t"), "", userID, rObjMessage)



        If (String.IsNullOrEmpty(ls.Status)) Then
            ls = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, Request.QueryString("t"), GeneralManager.GetTemporaryTable, userID, rObjMessage)
        End If


        If (ls.EmployeeProjectAccessInfoDTO Is Nothing Or frmUser.CurrentMode = FormViewMode.Insert) Then
            ''New User
            ViewState("CurrUser") = New EmployeeProjectAccessInfoDTO()
            ViewState("ExisingUser") = New EmployeeProjectAccessInfoDTO()
            Return
        End If

        If Not (String.IsNullOrEmpty(ls.Status)) Then

            If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT
                Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)

                If (ls.EmployeeProjectAccessInfoDTO.WFS_StatusCode = EMS.WFS_StatusCode_Active) Then
                    lstStatusCode.SelectedValue = "A"
                Else
                    lstStatusCode.SelectedValue = "I"
                End If
            End If


            ViewState("ExisingUser") = ls.EmployeeProjectAccessInfoDTO

            If (ViewState("CurrUser") Is Nothing) Then
                ViewState("CurrUser") = ViewState("ExisingUser")

                gvwUserGroupSelected_Bind()
            End If



        End If




    End Sub


    Protected Sub GetIndividualRoles()

        If (ViewState("IndividualRoles") Is Nothing) Then
            Dim rObjMessage = New MessageObject()

            Dim rtn As New APIResp(Of ProjectIndividualRole)
            rtn = EMSManager.GetIndividualRoles(Request.QueryString("t"), rObjMessage)

            If Not (rtn Is Nothing) Then
                ViewState("IndividualRoles") = rtn
            End If

        End If

    End Sub

    Protected Sub Bind_gvAuth(tpid As String, gvid As String)

        Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl(tpid).FindControl(gvid)


        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))


        If (String.IsNullOrEmpty(lsUserRole.SelectedValue)) Then
            Return
        End If

        Dim Master_Role = getMasterUserRole_ByName(lsUserRole.SelectedValue, "Name")

        If Not (ViewState("IndividualRoles") Is Nothing) Then
            Dim IndividualRoles As APIResp(Of ProjectIndividualRole) = ViewState("IndividualRoles")
            Dim rtn As New List(Of ProjectIndividualRole)


            If Not (Master_Role Is Nothing) Then
                For Each p As ProjectIndividualRole In IndividualRoles.dataSet.ToList()
                    If (gvid.Contains("gvAuthorisation")) Then
                        If (Master_Role.AuthorisationCustomValue.RoleAllowedValue.Any(Function(x) x = p.Code Or x = "*")) Then
                            rtn.Add(p)
                        End If
                    Else
                        If (Master_Role.AuthoriserCustomValue.RoleAllowedValue.Any(Function(x) x = p.Code Or x = "*")) Then
                            rtn.Add(p)
                        End If
                    End If
                Next
            End If

            If rtn Is Nothing Then
                gv.DataSourceID = Nothing
                gv.DataBind()
            Else
                gv.DataSource = rtn
                gv.DataBind()
            End If



        End If

    End Sub


    Protected Sub GetApplicationLabelText()

        '        Public Property AuthorisationCodeLabelText As String
        'Public Property AuthoriserCodeLabelText As String
        If (ViewState("AuthorisationCodeLabelText") Is Nothing) Then

            ViewState("AuthorisationCodeLabelText") = ""
            ViewState("AuthoriserCodeLabelText") = ""

            Dim rObjMessage = New MessageObject()
            Dim rtn As New APIResp(Of ApplicationLabelText)
            rtn = EMSManager.GetApplicationLabelText(Request.QueryString("t"), rObjMessage)


            If Not (rtn Is Nothing) Then
                ViewState("AuthorisationCodeLabelText") = rtn.dataSet(0).AuthorisationCodeLabelText
                ViewState("AuthoriserCodeLabelText") = rtn.dataSet(0).AuthoriserCodeLabelText
            End If

        End If

        'Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected")

        'Dim tpCustom1 As AjaxControlToolkit.TabPanel = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom1" + ViewState("FormMode"))
        'If (ViewState("AuthorisationCodeLabelText") = "") Then
        '    tpCustom1.Visible = False
        'Else
        '    tpCustom1.HeaderText = ViewState("AuthorisationCodeLabelText")
        '    Bind_gvAuth("tpCustom1" + ViewState("FormMode"), "gvAuthorisation" + ViewState("FormMode"))

        'End If


        'Dim tpCustom2 As AjaxControlToolkit.TabPanel = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom2" + ViewState("FormMode"))
        'If (ViewState("AuthoriserCodeLabelText") = "") Then
        '    tpCustom2.Visible = False
        'Else
        '    tpCustom2.HeaderText = ViewState("AuthoriserCodeLabelText")
        '    Bind_gvAuth("tpCustom2" + ViewState("FormMode"), "gvAuthoriser" + ViewState("FormMode"))
        'End If



    End Sub

    Protected Function getMasterUserRole_ByName(value As String, type As String) As AuthCodeSectionSetupDTO

        Dim rtn As New AuthCodeSectionSetupDTO

        Dim Master_Role As New List(Of AuthCodeSectionSetupDTO)

        getMasterUserRole()

        Master_Role = ViewState("MasterUserRole")

        If (type = "Code") Then
            rtn = Master_Role.Where(Function(x) x.RoleCode = value).SingleOrDefault
        Else
            rtn = Master_Role.Where(Function(x) x.RoleName = value).SingleOrDefault
        End If


        Return rtn

    End Function

    Protected Sub getMasterUserRole()

        If (ViewState("MasterUserRole") Is Nothing) Then
            Dim rObjMessage = New MessageObject()
            Dim rtn = EMSManager.GetRoles(Request.QueryString("t"), rObjMessage)
            If (rtn.Count > 0) Then
                ViewState("MasterUserRole") = rtn
            End If
        End If

    End Sub
    Protected Sub MasterUserRole_Bind()
        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))

        If (ViewState("MasterUserRole") Is Nothing) Then
            getMasterUserRole()
        End If

        lsUserRole.DataSource = ViewState("MasterUserRole")
        lsUserRole.DataBind()
    End Sub

    Protected Sub lsUserRole_SelectedIndexChanged()

        'Dim overlay As HtmlControl = CType(frmUser.FindControl("Load"), HtmlControl)
        'overlay.Visible = True
        Try
            lsUserRole_dtBound()

            Dim lblValidation As Label = frmUser.FindControl("trUserGrp").FindControl("lblValidation" + ViewState("FormMode"))
            lblValidation.Text = ""


        Catch ex As Exception

        End Try

        Dim udp As UpdatePanel = frmUser.FindControl("trUserGrp").FindControl("udpUserGrp")
        ScriptManager.RegisterStartupScript(udp, udp.GetType, "hideOverlay", "overlay('hide');", True)





    End Sub

    Protected Sub lsUserRole_DataBound()

        lsUserRole_dtBound()

    End Sub

    Protected Sub lsUserRole_dtBound()

        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))

        Dim txtUserRoleDesc As TextBox = frmUser.FindControl("trUserGrp").FindControl("txtUserRoleDesc" + ViewState("FormMode"))
        Dim lblValidation As Label = frmUser.FindControl("trUserGrp").FindControl("lblValidation" + ViewState("FormMode"))

        Dim tpContainer As AjaxControlToolkit.TabContainer = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode"))
        Dim tpCustom1 As AjaxControlToolkit.TabPanel = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom1" + ViewState("FormMode"))
        Dim tpCustom2 As AjaxControlToolkit.TabPanel = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom2" + ViewState("FormMode"))
        Dim tpCompany As AjaxControlToolkit.TabPanel = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode"))

        If (String.IsNullOrEmpty(lsUserRole.SelectedValue)) Then
            Return
        End If

        Dim Master_Role = getMasterUserRole_ByName(lsUserRole.SelectedValue, "Name")


        txtUserRoleDesc.Text = Master_Role.RoleDesc
        lblValidation.Text = ""

        If (Master_Role.AuthoriserCustomValue.IsBuDeptVisible) Then
            tpCompany.Visible = True
            tpCompany.HeaderText = "Company/Department"
            gvCompany_Bind(Master_Role)
        Else
            tpCompany.Visible = False
        End If

        If (Master_Role.AuthorisationCustomValue.IsRoleVisible) Then
            tpCustom1.Visible = True
            tpCustom1.HeaderText = Master_Role.AuthorisationCustomValue.RoleLabelText
            Bind_gvAuth("tpCustom1" + ViewState("FormMode"), "gvAuthorisation" + ViewState("FormMode"))
        Else
            tpCustom1.Visible = False

        End If

        If (Master_Role.AuthoriserCustomValue.IsRoleVisible) Then
            tpCustom2.Visible = True
            tpCustom2.HeaderText = Master_Role.AuthoriserCustomValue.RoleLabelText
            Bind_gvAuth("tpCustom2" + ViewState("FormMode"), "gvAuthoriser" + ViewState("FormMode"))
        Else
            tpCustom2.Visible = False
        End If


        If (tpCompany.Visible) Then
            tpContainer.ActiveTab = tpCompany
        ElseIf (tpCompany.Visible = False) And (tpCustom1.Visible = True) Then
            tpContainer.ActiveTab = tpCustom1
        ElseIf (tpCompany.Visible = False) And (tpCustom1.Visible = False) And (tpCustom2.Visible = True) Then
            tpContainer.ActiveTab = tpCustom2
        End If
        'GetApplicationLabelText()

        ViewState("ModRole") = Nothing 'clear it when userrole data bind of change

    End Sub

    Protected Sub gvCompany_Bind(role_selected As AuthCodeSectionSetupDTO)
        Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvCompany" + ViewState("FormMode"))
        Dim rObjMessage = New MessageObject()
        Dim hsE1ProjectCode As HiddenField = CType(frmUser.FindControl("hsE1ProjectCode"), HiddenField)
        Dim rtn As New List(Of SystemAccess)

        If Not (role_selected.AuthoriserCustomValue.EligibleBuDeptList Is Nothing) And role_selected.AuthoriserCustomValue.EligibleBuDeptList.Count > 0 Then
            For Each bu In role_selected.AuthoriserCustomValue.EligibleBuDeptList
                Dim sy As New SystemAccess
                sy.OrgStruct_Code = bu.BuCode
                sy.OrgStruct_Desc = bu.BuName
                rtn.Add(sy)
            Next
            'ElseIf (hsE1ProjectCode.Value.ToUpper().Trim() = "SAPB1" Or hsE1ProjectCode.Value.ToUpper().Trim() = "SAPCOA") Then
            '    rtn = EMSDB.GetSAPCoA_Company(Request.QueryString("t"), rObjMessage)
        Else
            rtn = SystemAccessManager.GetSystemCompanys(Request.QueryString("t"), rObjMessage, "")
        End If

        If Not (rtn Is Nothing) Then
            gv.DataSource = rtn
            gv.DataBind()

        End If

    End Sub

    Protected Sub gvCompany_DataBound()

        Dim hsE1ProjectCode As HiddenField = CType(frmUser.FindControl("hsE1ProjectCode"), HiddenField)
        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))

        Dim Selected_Role = getMasterUserRole_ByName(lsUserRole.SelectedValue, "Name")

        Dim gvDept As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvDept" + ViewState("FormMode"))
        gvDept.DataSource = New List(Of SystemAccess)
        gvDept.DataBind()

        If Not (Selected_Role Is Nothing) Then
            If (Selected_Role.AuthoriserCustomValue.isDeptVisible) Then
                Dim lsOrgStruct_Code As New List(Of String)
                gvDept_Bind(lsOrgStruct_Code, Nothing)
            End If
        End If


        'If Not (hsE1ProjectCode.Value.ToUpper().Trim() = "SAPB1" Or hsE1ProjectCode.Value.ToUpper().Trim() = "SAPCOA") Then
        'Dim lsOrgStruct_Code As New List(Of String)
        'gvDept_Bind(lsOrgStruct_Code)
        'End If

    End Sub

    Protected Sub gvDept_Bind(lsOrgStruct_Code As List(Of String), role_selected As AuthCodeSectionSetupDTO)

        Dim rtn As New List(Of SystemAccess)
        Dim rObjMessage = New MessageObject()
        Dim gvDept As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvDept" + ViewState("FormMode"))


        If Not (role_selected Is Nothing) Then
            If lsOrgStruct_Code.Count > 0 Then

                If Not (role_selected.AuthoriserCustomValue.EligibleBuDeptList Is Nothing) And (role_selected.AuthoriserCustomValue.EligibleBuDeptList.Count > 0) Then
                    For Each OrgStruct_Code In lsOrgStruct_Code
                        OrgStruct_Code = OrgStruct_Code.Replace("'", "")
                        Dim EligibleBuDeptList = role_selected.AuthoriserCustomValue.EligibleBuDeptList.Where(Function(x) x.BuCode = OrgStruct_Code).SingleOrDefault()
                        If Not (EligibleBuDeptList Is Nothing) Then

                            For Each dept In EligibleBuDeptList.DepartmentList
                                Dim objSystemAccess = New SystemAccess()
                                objSystemAccess.System_Code = Request.QueryString("t")
                                objSystemAccess.Company_Code = GeneralManager.GetCurrentCompanyCode

                                objSystemAccess.OrgStruct_Code = EligibleBuDeptList.BuCode
                                objSystemAccess.OrgStruct_Desc = EligibleBuDeptList.BuName

                                objSystemAccess.Department_Code = dept.Code
                                objSystemAccess.Department_Desc = dept.Name

                                rtn.Add(objSystemAccess)
                            Next

                        End If
                    Next
                Else
                    rtn = SystemAccessManager.GetSystemDepts(Request.QueryString("t"), lsOrgStruct_Code, rObjMessage, "")
                End If

            End If
        End If



        gvDept.DataSource = rtn
        gvDept.DataBind()



    End Sub
    Protected Sub gvAuthoriser_DataBound()

        Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom2" + ViewState("FormMode")).FindControl("gvAuthoriser" + ViewState("FormMode"))
        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))


        If (String.IsNullOrEmpty(lsUserRole.SelectedValue)) Then
            Return
        End If

        Dim Master_Role = getMasterUserRole_ByName(lsUserRole.SelectedValue, "Name")

        If Not (Master_Role Is Nothing) Then

            For i = 0 To gv.Rows.Count - 1
                Dim chk As CheckBox = CType(gv.Rows(i).Cells(0).FindControl("chk_gvAuthoriser"), CheckBox)
                Dim hdCode As HiddenField = CType(gv.Rows(i).Cells(1).FindControl("hdCode_gvAuthoriser"), HiddenField)

                If (Master_Role.AuthoriserCustomValue.RoleDefaultValue.Any(Function(x) x = hdCode.Value)) Then
                    chk.Checked = True
                End If

            Next

        End If

    End Sub

    Protected Sub gvAuthorisation_DataBound()

        Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom1" + ViewState("FormMode")).FindControl("gvAuthorisation" + ViewState("FormMode"))
        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))


        If (String.IsNullOrEmpty(lsUserRole.SelectedValue)) Then
            Return
        End If

        Dim Master_Role = getMasterUserRole_ByName(lsUserRole.SelectedValue, "Name")

        If Not (Master_Role Is Nothing) Then

            For i = 0 To gv.Rows.Count - 1
                Dim chk As CheckBox = CType(gv.Rows(i).Cells(0).FindControl("chk_gvAuthorisation"), CheckBox)
                Dim hdCode As HiddenField = CType(gv.Rows(i).Cells(1).FindControl("hdCode_gvAuthorisation"), HiddenField)

                If (Master_Role.AuthorisationCustomValue.RoleDefaultValue.Any(Function(x) x = hdCode.Value)) Then
                    chk.Checked = True
                End If

            Next

        End If





    End Sub



    Protected Sub chkCompany_Check(sender As Object, e As EventArgs)

        Try

            Dim objList = New AccessValueDTO

            If Not (ViewState("ModRole") Is Nothing) Then
                objList = ViewState("ModRole")
            End If



            Dim lsOrgStruct_Code As New List(Of String)

            Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvCompany" + ViewState("FormMode"))
            Dim gvDept As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvDept" + ViewState("FormMode"))

            For i = 0 To gv.Rows.Count - 1

                Dim chkSelect As CheckBox = CType(gv.Rows(i).Cells(0).FindControl("chkCompany"), CheckBox)
                Dim hdOrgStruct_Code_gvCompany As HiddenField = CType(gv.Rows(i).Cells(1).FindControl("hdOrgStruct_Code_gvCompany"), HiddenField)


                If chkSelect.Checked = True Then

                    lsOrgStruct_Code.Add("'" + hdOrgStruct_Code_gvCompany.Value + "'")
                Else

                    ModRole_RemovebyCompany(hdOrgStruct_Code_gvCompany.Value)

                End If

            Next


            Dim hsE1ProjectCode As HiddenField = CType(frmUser.FindControl("hsE1ProjectCode"), HiddenField)
            Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))

            Dim Selected_Role = getMasterUserRole_ByName(lsUserRole.SelectedValue, "Name")

            If Not (Selected_Role Is Nothing) Then
                If (Selected_Role.AuthoriserCustomValue.isDeptVisible) Then
                    gvDept_Bind(lsOrgStruct_Code, Selected_Role)
                End If
            End If


            'If Not (hsE1ProjectCode.Value.ToUpper().Trim() = "SAPB1" Or hsE1ProjectCode.Value.ToUpper().Trim() = "SAPCOA") Then
            '    gvDept_Bind(lsOrgStruct_Code)
            'End If


        Catch ex As Exception
            Dim x = ex.ToString
        End Try

        Dim udp As UpdatePanel = frmUser.FindControl("trUserGrp").FindControl("udpUserGrp")
        ScriptManager.RegisterStartupScript(udp, udp.GetType, "hideOverlay", "overlay('hide');", True)


    End Sub

    Protected Sub chkAll_gvAuthoriser_Check(sender As Object, e As EventArgs)

        Dim chk As CheckBox = CType(sender, CheckBox)

        Dim gvAuthoriser As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom2" + ViewState("FormMode")).FindControl("gvAuthoriser" + ViewState("FormMode"))
        For i = 0 To gvAuthoriser.Rows.Count - 1
            Dim chk_gvAuthoriser As CheckBox = CType(gvAuthoriser.Rows(i).Cells(0).FindControl("chk_gvAuthoriser"), CheckBox)

            If (chk.Checked) Then
                chk_gvAuthoriser.Checked = True
            Else
                chk_gvAuthoriser.Checked = False
            End If
        Next

        ModRole_Assign()

    End Sub

    Protected Sub chkAll_gvAuthorisation_Check(sender As Object, e As EventArgs)

        Dim chk As CheckBox = CType(sender, CheckBox)
        Dim gvAuthorisation As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom1" + ViewState("FormMode")).FindControl("gvAuthorisation" + ViewState("FormMode"))

        For i = 0 To gvAuthorisation.Rows.Count - 1
            Dim chk_gvAuthorisation As CheckBox = CType(gvAuthorisation.Rows(i).Cells(0).FindControl("chk_gvAuthorisation"), CheckBox)

            If (chk.Checked) Then
                chk_gvAuthorisation.Checked = True
            Else
                chk_gvAuthorisation.Checked = False
            End If

        Next

        ModRole_Assign()

    End Sub
    Protected Sub chkAllDept_Check(sender As Object, e As EventArgs)

        Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvCompany" + ViewState("FormMode"))

        Dim chkAllDept_Check As CheckBox = CType(sender, CheckBox)

        Dim idx As Integer = CType(chkAllDept_Check.Parent.Parent, GridViewRow).RowIndex

        Dim cb As CheckBox = CType(gv.Rows(idx).Cells(0).FindControl("chkCompany"), CheckBox)
        Dim hdOrgStruct_Code_gvCompany As HiddenField = CType(gv.Rows(idx).Cells(1).FindControl("hdOrgStruct_Code_gvCompany"), HiddenField)

        Dim gvDept As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvDept" + ViewState("FormMode"))


        If (chkAllDept_Check.Checked) Then
            If Not (cb.Checked) Then
                cb.Checked = True
                chkCompany_Check(Nothing, Nothing)
            End If

            For y = 0 To gvDept.Rows.Count - 1
                Dim chkDept As CheckBox = CType(gvDept.Rows(y).Cells(0).FindControl("chkDept"), CheckBox)
                Dim hdDept_Code_gvDept As HiddenField = CType(gvDept.Rows(y).Cells(2).FindControl("hdDept_Code_gvDept"), HiddenField)
                Dim hdOrgStruct_Code_gvDept As HiddenField = CType(gvDept.Rows(y).Cells(1).FindControl("hdOrgStruct_Code_gvDept"), HiddenField)

                If (hdOrgStruct_Code_gvDept.Value = hdOrgStruct_Code_gvCompany.Value) Then
                    chkDept.Checked = True
                End If

            Next

            ModRole_Assign()


        Else
            cb.Checked = False
            chkCompany_Check(Nothing, Nothing)

        End If

        Dim udp As UpdatePanel = frmUser.FindControl("trUserGrp").FindControl("udpUserGrp")
        ScriptManager.RegisterStartupScript(udp, udp.GetType, "hideOverlay", "overlay('hide');", True)

    End Sub

    Protected Sub chk_gvAuthorisation_Check(sender As Object, e As EventArgs)

        Dim chk As CheckBox = CType(sender, CheckBox)
        Dim idx As Integer = CType(chk.Parent.Parent, GridViewRow).RowIndex

        Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom1" + ViewState("FormMode")).FindControl("gvAuthorisation" + ViewState("FormMode"))
        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))

        Dim chkAll As CheckBox = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom1" + ViewState("FormMode")).FindControl("chkAll_gvAuthorisation" + ViewState("FormMode"))

        If Not (chk.Checked) Then ' unchecked
            chkAll.Checked = False
        Else 'checked

            If (String.IsNullOrEmpty(lsUserRole.SelectedValue)) Then
                Return
            End If

            Dim Master_Role = getMasterUserRole_ByName(lsUserRole.SelectedValue, "Name")

            'for single selection
            If Not (Master_Role Is Nothing) Then

                If Not (Master_Role.AuthorisationCustomValue.IsRoleAllowMultiple) Then
                    For i = 0 To gv.Rows.Count - 1
                        If (i <> idx) Then
                            Dim chkBox As CheckBox = CType(gv.Rows(i).Cells(0).FindControl("chk_gvAuthorisation"), CheckBox)
                            chkBox.Checked = False
                        End If
                    Next
                End If


            End If

        End If


        ModRole_Assign()
    End Sub

    Protected Sub chk_gvAuthoriser_Check(sender As Object, e As EventArgs)
        Dim chk As CheckBox = CType(sender, CheckBox)
        Dim idx As Integer = CType(chk.Parent.Parent, GridViewRow).RowIndex

        Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom2" + ViewState("FormMode")).FindControl("gvAuthoriser" + ViewState("FormMode"))
        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))

        Dim chkAll As CheckBox = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom2" + ViewState("FormMode")).FindControl("chkAll_gvAuthoriser" + ViewState("FormMode"))

        If Not (chk.Checked) Then ' unchecked
            chkAll.Checked = False
        Else 'checked

            If (String.IsNullOrEmpty(lsUserRole.SelectedValue)) Then
                Return
            End If

            Dim Master_Role = getMasterUserRole_ByName(lsUserRole.SelectedValue, "Name")

            'for single selection
            If Not (Master_Role Is Nothing) Then

                If Not (Master_Role.AuthoriserCustomValue.IsRoleAllowMultiple) Then
                    For i = 0 To gv.Rows.Count - 1
                        If (i <> idx) Then
                            Dim chkBox As CheckBox = CType(gv.Rows(i).Cells(0).FindControl("chk_gvAuthoriser"), CheckBox)
                            chkBox.Checked = False
                        End If
                    Next
                End If


            End If

        End If


        ModRole_Assign()
    End Sub

    Protected Sub gvDept_DataBound()

        Try

            Dim objList = New AccessValueDTO

            If Not (ViewState("ModRole") Is Nothing) Then
                objList = ViewState("ModRole")
            End If

            Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))
            Dim gvDept As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvDept" + ViewState("FormMode"))

            For y = 0 To gvDept.Rows.Count - 1

                Dim chkDept As CheckBox = CType(gvDept.Rows(y).Cells(0).FindControl("chkDept"), CheckBox)
                Dim hdOrgStruct_Code_gvDept As HiddenField = CType(gvDept.Rows(y).Cells(1).FindControl("hdOrgStruct_Code_gvDept"), HiddenField)
                Dim hdDept_Code_gvDept As HiddenField = CType(gvDept.Rows(y).Cells(2).FindControl("hdDept_Code_gvDept"), HiddenField)


                Dim ls = (From q In objList.E1BuDept Select q Where q.Bu = hdOrgStruct_Code_gvDept.Value And q.Dept.Any(Function(x) x = hdDept_Code_gvDept.Value Or x.Contains("*"))).ToList

                If (ls.Count > 0) Then
                    chkDept.Checked = True
                End If

            Next



        Catch ex As Exception
            Dim g = ex.ToString()
        End Try


    End Sub

    Protected Sub chkDept_Check(sender As Object, e As EventArgs)

        Dim chk As CheckBox = CType(sender, CheckBox)
        Dim idx As Integer = CType(chk.Parent.Parent, GridViewRow).RowIndex

        Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvCompany" + ViewState("FormMode"))
        Dim gvDept As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvDept" + ViewState("FormMode"))

        Dim hdOrgStruct_Code_gvDept As HiddenField = CType(gvDept.Rows(idx).Cells(1).FindControl("hdOrgStruct_Code_gvDept"), HiddenField)

        If Not (chk.Checked) Then

            For i = 0 To gv.Rows.Count - 1

                Dim hdOrgStruct_Code_gvCompany As HiddenField = CType(gv.Rows(i).Cells(1).FindControl("hdOrgStruct_Code_gvCompany"), HiddenField)
                Dim chkAllDept As CheckBox = CType(gv.Rows(i).Cells(2).FindControl("chkAllDept"), CheckBox)

                If (hdOrgStruct_Code_gvDept.Value = hdOrgStruct_Code_gvCompany.Value) Then
                    chkAllDept.Checked = False
                End If


            Next
        End If

        ModRole_Assign()

    End Sub

    Protected Sub gvwUserGroup_Bind()
        'Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")
        'gvw.DataBind()
    End Sub


    Protected Sub ModRole_RemovebyCompany(company As String)

        If Not (ViewState("ModRole") Is Nothing) Then
            Dim objList = New AccessValueDTO
            objList = ViewState("ModRole")

            Dim ls = (From q In objList.E1BuDept Select q Where q.Bu = company).ToList

            If (ls.Count > 0) Then

                For Each AccessValueBuDeptDTO As AccessValueBuDeptDTO In objList.E1BuDept.ToList
                    If (AccessValueBuDeptDTO.Bu = company) Then
                        objList.BuDept.Remove(AccessValueBuDeptDTO)
                        objList.E1BuDept.Remove(AccessValueBuDeptDTO)
                    End If
                Next

                ViewState("ModRole") = objList
            End If

        End If

    End Sub

    Protected Sub ModRole_Assign()

        Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))
        Dim hsE1ProjectCode As HiddenField = CType(frmUser.FindControl("hsE1ProjectCode"), HiddenField)


        Dim AccessValueDTO As New AccessValueDTO
        AccessValueDTO.RoleName = lsUserRole.SelectedValue 'assign role
        AccessValueDTO.RoleCode = lsUserRole.SelectedItem.Text
        AccessValueDTO.BuDept = New List(Of AccessValueBuDeptDTO)
        AccessValueDTO.E1BuDept = New List(Of AccessValueBuDeptDTO)
        AccessValueDTO.AuthorisationCodeIndividualRoles = New List(Of String)
        AccessValueDTO.AuthoriserCodeIndividualRoles = New List(Of String)

        Dim Master_Role = getMasterUserRole_ByName(lsUserRole.SelectedValue, "Name")

        Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvCompany" + ViewState("FormMode"))
        For i = 0 To gv.Rows.Count - 1

            Dim AccessValueBuDeptDTO As New AccessValueBuDeptDTO
            AccessValueBuDeptDTO.Dept = New List(Of String)

            Dim chkCompany As CheckBox = CType(gv.Rows(i).Cells(0).FindControl("chkCompany"), CheckBox)
            Dim hdOrgStruct_Code_gvCompany As HiddenField = CType(gv.Rows(i).Cells(1).FindControl("hdOrgStruct_Code_gvCompany"), HiddenField)

            Dim chkAllDept As CheckBox = CType(gv.Rows(i).Cells(2).FindControl("chkAllDept"), CheckBox)


            If chkCompany.Checked = True Then

                AccessValueBuDeptDTO.Bu = hdOrgStruct_Code_gvCompany.Value 'assign company



                If Not (Master_Role Is Nothing) Then
                    If Not (Master_Role.AuthoriserCustomValue.isDeptVisible) Then
                        AccessValueBuDeptDTO.Dept.Add("*")
                        AccessValueDTO.BuDept.Add(AccessValueBuDeptDTO)
                        AccessValueDTO.E1BuDept.Add(AccessValueBuDeptDTO)
                        Continue For
                    End If
                End If


                If (chkAllDept.Checked) And (Master_Role.AuthoriserCustomValue.EligibleBuDeptList.Any(Function(x) x.BuCode = hdOrgStruct_Code_gvCompany.Value And x.IsAllowSelectAllDepartment = True)) Then
                    AccessValueBuDeptDTO.Dept.Add("*") 'assign All Dept, then continue the rest of company
                    AccessValueDTO.BuDept.Add(AccessValueBuDeptDTO)
                    AccessValueDTO.E1BuDept.Add(AccessValueBuDeptDTO)
                    Continue For
                End If


                Dim gvDept As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvDept" + ViewState("FormMode"))

                For y = 0 To gvDept.Rows.Count - 1
                    Dim chkDept As CheckBox = CType(gvDept.Rows(y).Cells(0).FindControl("chkDept"), CheckBox)
                    Dim hdDept_Code_gvDept As HiddenField = CType(gvDept.Rows(y).Cells(2).FindControl("hdDept_Code_gvDept"), HiddenField)
                    Dim hdOrgStruct_Code_gvDept As HiddenField = CType(gvDept.Rows(y).Cells(1).FindControl("hdOrgStruct_Code_gvDept"), HiddenField)

                    If (hdOrgStruct_Code_gvDept.Value <> hdOrgStruct_Code_gvCompany.Value) Then
                        Continue For
                    End If

                    If chkDept.Checked = True Then
                        AccessValueBuDeptDTO.Dept.Add(hdDept_Code_gvDept.Value) 'assign Dept
                    End If

                Next

            End If

            If (AccessValueBuDeptDTO.Dept.Count > 0) Then
                AccessValueDTO.BuDept.Add(AccessValueBuDeptDTO)
                AccessValueDTO.E1BuDept.Add(AccessValueBuDeptDTO)
            End If

        Next


        Dim gvAuthorisation As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom1" + ViewState("FormMode")).FindControl("gvAuthorisation" + ViewState("FormMode"))

        For i = 0 To gvAuthorisation.Rows.Count - 1
            Dim chk_gvAuthorisation As CheckBox = CType(gvAuthorisation.Rows(i).Cells(0).FindControl("chk_gvAuthorisation"), CheckBox)
            Dim hdCode_gvAuthorisation As HiddenField = CType(gvAuthorisation.Rows(i).Cells(1).FindControl("hdCode_gvAuthorisation"), HiddenField)

            If chk_gvAuthorisation.Checked = True Then
                AccessValueDTO.AuthorisationCodeIndividualRoles.Add(hdCode_gvAuthorisation.Value)
            End If
        Next

        Dim gvAuthoriser As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom2" + ViewState("FormMode")).FindControl("gvAuthoriser" + ViewState("FormMode"))
        For i = 0 To gvAuthoriser.Rows.Count - 1
            Dim chk_gvAuthoriser As CheckBox = CType(gvAuthoriser.Rows(i).Cells(0).FindControl("chk_gvAuthoriser"), CheckBox)
            Dim hdCode_gvAuthoriser As HiddenField = CType(gvAuthoriser.Rows(i).Cells(1).FindControl("hdCode_gvAuthoriser"), HiddenField)

            If chk_gvAuthoriser.Checked = True Then
                AccessValueDTO.AuthoriserCodeIndividualRoles.Add(hdCode_gvAuthoriser.Value)
            End If
        Next


        ViewState("ModRole") = AccessValueDTO


    End Sub

    Protected Sub ModRole_Bind(RoleName As String)

        Dim dto As New AccessValueDTO
        If Not (ViewState("ModRole") Is Nothing) Then
            dto = ViewState("ModRole")

            Dim lsUserRole As DropDownList = frmUser.FindControl("trUserGrp").FindControl("lsUserRole" + ViewState("FormMode"))
            lsUserRole.SelectedValue = RoleName
            lsUserRole_SelectedIndexChanged()


            Dim gv As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvCompany" + ViewState("FormMode"))

            For i = 0 To gv.Rows.Count - 1
                Dim chkCompany As CheckBox = CType(gv.Rows(i).Cells(0).FindControl("chkCompany"), CheckBox)
                Dim hdOrgStruct_Code_gvCompany As HiddenField = CType(gv.Rows(i).Cells(1).FindControl("hdOrgStruct_Code_gvCompany"), HiddenField)

                Dim chkAllDept As CheckBox = CType(gv.Rows(i).Cells(2).FindControl("chkAllDept"), CheckBox)

                Dim ls_company = (From q In dto.E1BuDept Select q Where q.Bu = hdOrgStruct_Code_gvCompany.Value).ToList

                If (ls_company.Count > 0) Then
                    chkCompany.Checked = True
                    chkCompany_Check(Nothing, Nothing)

                    Dim lsDept = (From q In dto.E1BuDept Where q.Bu = hdOrgStruct_Code_gvCompany.Value
                                  From s In q.Dept
                                  Select s Where s.Contains("*")).ToList

                    If (lsDept.Count > 0) Then
                        chkAllDept.Checked = True
                    End If

                End If

            Next

            Dim gvDept As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCompany" + ViewState("FormMode")).FindControl("gvDept" + ViewState("FormMode"))

            For y = 0 To gvDept.Rows.Count - 1
                Dim chkDept As CheckBox = CType(gvDept.Rows(y).Cells(0).FindControl("chkDept"), CheckBox)
                Dim hdDept_Code_gvDept As HiddenField = CType(gvDept.Rows(y).Cells(2).FindControl("hdDept_Code_gvDept"), HiddenField)
                Dim hdOrgStruct_Code_gvDept As HiddenField = CType(gvDept.Rows(y).Cells(1).FindControl("hdOrgStruct_Code_gvDept"), HiddenField)


                Dim ls = (From q In dto.E1BuDept Where q.Bu = hdOrgStruct_Code_gvDept.Value
                          From s In q.Dept
                          Select s Where s = hdDept_Code_gvDept.Value Or s.Contains("*")).ToList

                If (ls.Count > 0) Then
                    chkDept.Checked = True
                End If
            Next


            Dim gvAuthorisation As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom1" + ViewState("FormMode")).FindControl("gvAuthorisation" + ViewState("FormMode"))

            For i = 0 To gvAuthorisation.Rows.Count - 1
                Dim chk_gvAuthorisation As CheckBox = CType(gvAuthorisation.Rows(i).Cells(0).FindControl("chk_gvAuthorisation"), CheckBox)
                Dim hdCode_gvAuthorisation As HiddenField = CType(gvAuthorisation.Rows(i).Cells(1).FindControl("hdCode_gvAuthorisation"), HiddenField)

                If Not (dto.AuthorisationCodeIndividualRoles Is Nothing) Then
                    If (dto.AuthorisationCodeIndividualRoles.Any(Function(x) x = hdCode_gvAuthorisation.Value)) Then
                        chk_gvAuthorisation.Checked = True
                    Else
                        chk_gvAuthorisation.Checked = False
                    End If
                End If

            Next

            Dim gvAuthoriser As GridView = frmUser.FindControl("trUserGrp").FindControl("tcRole" + ViewState("FormMode")).FindControl("tpCustom2" + ViewState("FormMode")).FindControl("gvAuthoriser" + ViewState("FormMode"))

            For i = 0 To gvAuthoriser.Rows.Count - 1
                Dim chk_gvAuthoriser As CheckBox = CType(gvAuthoriser.Rows(i).Cells(0).FindControl("chk_gvAuthoriser"), CheckBox)
                Dim hdCode_gvAuthoriser As HiddenField = CType(gvAuthoriser.Rows(i).Cells(1).FindControl("hdCode_gvAuthoriser"), HiddenField)

                If Not (dto.AuthoriserCodeIndividualRoles Is Nothing) Then
                    If (dto.AuthoriserCodeIndividualRoles.Any(Function(x) x = hdCode_gvAuthoriser.Value)) Then
                        chk_gvAuthoriser.Checked = True
                    Else
                        chk_gvAuthoriser.Checked = False
                    End If
                End If
            Next



        End If

        ModRole_Assign()

    End Sub



    Private Function getRoleName_By_RoleCode(roleCode As String) As String

        Dim masterRole As New List(Of AuthCodeSectionSetupDTO)



        If Not (ViewState("MasterUserRole") Is Nothing) Then
            masterRole = ViewState("MasterUserRole")
            Try
                Dim RoleName = masterRole.Where(Function(x) x.RoleCode = roleCode).Select(Function(x) x.RoleName).Single()

                Return RoleName
            Catch ex As Exception
                Return ""
            End Try


        End If

        Return ""

    End Function
    Protected Sub lblDescription_gvwUserGroupSelected_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim Lb_roleCode = CType(sender, LinkButton)

        Dim roleCode = Lb_roleCode.Text.Replace("&shy;", "")

        Dim RoleName = getRoleName_By_RoleCode(roleCode)

        If Not (RoleName = "") Then

            Dim em As New EmployeeProjectAccessInfoDTO

            If Not (ViewState("CurrUser") Is Nothing) Then
                em = ViewState("CurrUser")
                Dim ls = (From q In em.ListAccessValue Select q Where q.RoleName = RoleName).ToList

                If (ls.Count > 0) Then

                    ViewState("ModRole") = ls(0)
                    ModRole_Bind(RoleName)

                    Dim mpeUserGroup As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("trUserGrp").FindControl("mpeUserGroup"), AjaxControlToolkit.ModalPopupExtender)
                    mpeUserGroup.Show()


                End If

            End If


        Else
            ShowPopupMessage("Selected role is system default given and cannot be amended.", "I")
        End If


    End Sub

    Protected Sub btnUserGroupSelectedDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim btn As Button = CType(sender, Button)
        Dim gv As GridView = CType(frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected"), GridView)
        Dim idx As Integer = CType(btn.Parent.Parent, GridViewRow).RowIndex
        Dim lblDescription_gvwUserGroupSelected As LinkButton = CType(gv.Rows(idx).Cells(0).FindControl("lblDescription_gvwUserGroupSelected"), LinkButton)

        Dim roleCode = lblDescription_gvwUserGroupSelected.Text.Replace("&shy;", "")

        Dim RoleName = getRoleName_By_RoleCode(roleCode)
        If Not (RoleName = "") Then
            Dim em As New EmployeeProjectAccessInfoDTO

            If Not (ViewState("CurrUser") Is Nothing) Then
                em = ViewState("CurrUser")
                em.ListAccessValue.RemoveAll(Function(x) x.RoleName = RoleName)

                ViewState("CurrUser") = em

                gvwUserGroupSelected_Bind()

            End If
        Else
            ShowPopupMessage("Selected role is system default given and cannot be amended.", "I")
        End If

    End Sub

    Protected Overrides Sub OnPreRender(e As EventArgs)
        MyBase.OnPreRender(e)

        'Dim strIDs As String() = {"btnAdd", "btnUpdate", "btnEdit", "btnDelete"}
        'Dim gvw As GridView = CType(frmUser.FindControl("trUserGroup").FindControl("gvwDetail"), GridView)

        'For Each row As GridViewRow In gvw.Rows
        '    For Each strID As String In strIDs
        '        Dim btn As Button = CType(row.FindControl(strID), Button)

        '        If Not IsNothing(btn) Then
        '            btn.Enabled = gvw.Enabled
        '            btn.CssClass = IIf(btn.Enabled, "cssButton", "cssButtonDisabled")
        '        End If
        '    Next
        'Next

    End Sub

    Protected Function GetUserGroups() As List(Of AccessValueDTO)
        Dim rtn As New List(Of AccessValueDTO)
        Dim em As New EmployeeProjectAccessInfoDTO


        If Not (ViewState("CurrUser") Is Nothing) Then
            em = CType(ViewState("CurrUser"), EmployeeProjectAccessInfoDTO)
            If em IsNot Nothing Then
                Return em.ListAccessValue
            End If
        End If

        Return rtn
    End Function



#End Region


#Region "Division Option"


    Protected Sub ddl_DataBound(sender As Object, e As EventArgs)
        'Dim ddl As DropDownList = CType(sender, DropDownList)
        'Dim t As String = Request.Params("t")

        'If frmUser.CurrentMode = FormViewMode.Edit Then
        '    Dim hdn As HiddenField = CType(ddl.Parent.FindControl("hdn" & ddl.ID), HiddenField)
        '    If hdn Is Nothing Then
        '        GeneralManager.AddBlankDropDown(ddl, ddl.SelectedValue)
        '    Else
        '        Try
        '            GeneralManager.AddBlankDropDown(ddl, hdn.Value)
        '        Catch ex As Exception
        '            ddl.Items.Add(New ListItem(hdn.Value, hdn.Value))
        '            ddl.SelectedIndex = ddl.Items.Count - 1
        '        End Try
        '    End If

        'Else
        '    GeneralManager.AddBlankDropDown(ddl, String.Empty)
        'End If
    End Sub



#End Region

    Protected Function getE1ValidationRuleURL() As String
        Dim rtn = ""

        Try
            Dim objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), Nothing)
            If objSystemAccess IsNot Nothing AndAlso Not String.IsNullOrEmpty(objSystemAccess.EMS_Project_Code) Then

                Dim filters = $"Code = ""{objSystemAccess.EMS_Project_Code}"""
                Dim ds = EMSManager.getPageProjectMaster(objSystemAccess, filters, "SystemAccessCustomValidationURL", Nothing)

                If ds IsNot Nothing AndAlso ds.Tables.Contains("DataSet") AndAlso ds.Tables("DataSet").Rows.Count > 0 Then
                    rtn = Convert.ToString(ds.Tables("DataSet").Rows(0).Item("SystemAccessCustomValidationURL"))
                End If

            End If

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup,
                                        $"[{GeneralManager.GetUAMSiteName}] Err: getE1ValidationRuleURL: ", ex.ToString())
        End Try

        Return rtn
    End Function


    Protected Function Validation_BU(ByRef ls_AccessDTO As List(Of AccessValueDTO)) As String

        Dim rtn = ""

        Try

            Dim ls_r As New List(Of String)
            getMasterUserRole()
            Dim lsMasterRole As List(Of AuthCodeSectionSetupDTO) = ViewState("MasterUserRole")

            For Each rl As AccessValueDTO In ls_AccessDTO.ToList()

                If (rl.SortId = -1) Then
                    'default role
                    Continue For
                End If
                For Each bu As AccessValueBuDeptDTO In rl.E1BuDept.ToList()



                    If (bu.Dept.Any(Function(x) x = "*")) Then

                        'Dim IsAllowSelectAllDepartment As Boolean = If(lsMasterRole.
                        ' Where(Function(x) x.RoleCode = rl.RoleCode).
                        ' SelectMany(Function(x) x.AuthoriserCustomValue.EligibleBuDeptList).
                        ' Where(Function(x) x.BuCode = bu.Bu And x.IsAllowSelectAllDepartment).
                        ' Any(), True, False)

                        'If Not (IsAllowSelectAllDepartment) Then
                        '    ls_r.Add(rl.RoleCode)
                        'End If

                        Continue For
                    End If

                    Dim ls_MasterDept As List(Of String) = lsMasterRole _
                    .Where(Function(x) x.RoleCode = rl.RoleCode) _
                    .SelectMany(Function(dto) dto.AuthoriserCustomValue.EligibleBuDeptList _
                        .Where(Function(budept) budept.BuCode = bu.Bu) _
                        .SelectMany(Function(budept) budept.DepartmentList) _
                        .Select(Function(c) c.Code)) _
                    .ToList()

                    If ls_MasterDept.Count > 0 Then
                        Dim extraDepartments = bu.Dept.Except(ls_MasterDept).ToList()

                        If extraDepartments.Count > 0 Then
                            ls_r.Add(rl.RoleCode + "[" + String.Join("|", extraDepartments) + "]")
                        End If
                    Else

                        'no EligibleBuDeptList found in latest master, remove those previous assigned bu using old master
                        Dim remove_E1BuDept = rl.E1BuDept.FirstOrDefault(Function(x) x.Bu = bu.Bu)
                        Dim remove_BuDept = rl.BuDept.FirstOrDefault(Function(x) x.Bu = bu.Bu)

                        If remove_E1BuDept IsNot Nothing Then
                            rl.E1BuDept.Remove(remove_E1BuDept)
                        End If

                        If remove_BuDept IsNot Nothing Then
                            rl.BuDept.Remove(remove_BuDept)
                        End If

                    End If


                Next

            Next

            If ls_r.Count > 0 Then
                Return $"Please review again the BU and Department selection for role: ({String.Join(", ", ls_r)}), as some of the options are no longer valid in the Master Setup."
            End If
        Catch ex As Exception

        End Try


        Return ""

    End Function

End Class