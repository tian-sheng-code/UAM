Imports System.IO
Imports System.Collections.Generic

Partial Class ICPUserEntry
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
            Dim lblInactive As Label = CType(frmUser.FindControl("lblInactive"), Label)
            Dim lblLimitedAdmin As Label = CType(frmUser.FindControl("lblLimitedAdmin"), Label)
            Dim lblImportUpdate As Label = CType(frmUser.FindControl("lblImportUpdate"), Label)
            Dim lblBatchPrinting As Label = CType(frmUser.FindControl("lblBatchPrinting"), Label)
            Dim lblReport As Label = CType(frmUser.FindControl("lblReport"), Label)
            Dim lblSystemSetup As Label = CType(frmUser.FindControl("lblSystemSetup"), Label)
            Dim lblReport2 As Label = CType(frmUser.FindControl("lblReport2"), Label)
            Dim lblApprovalAccess As Label = CType(frmUser.FindControl("lblApprovalAccess"), Label)
            Dim lblClaimSurveyBy As Label = CType(frmUser.FindControl("lblClaimSurveyBy"), Label)
            Dim lblBrokers As Label = CType(frmUser.FindControl("lblBrokers"), Label)
            Dim lblSellers As Label = CType(frmUser.FindControl("lblSellers"), Label)
            Dim lblInsuranceClauses As Label = CType(frmUser.FindControl("lblInsuranceClauses"), Label)
            Dim lblReversePrinting As Label = CType(frmUser.FindControl("lblReversePrinting"), Label)
            Dim lblApprovalGroupingAccess As Label = CType(frmUser.FindControl("lblApprovalGroupingAccess"), Label)
            Dim lblEffectiveDate As Label = CType(frmUser.FindControl("lblEffectiveDate"), Label)
            Dim lblRemarks As Label = CType(frmUser.FindControl("lblRemarks"), Label)
            Dim lblReportDesc As Label = CType(frmUser.FindControl("lblReportDesc"), Label)
            Dim lblReport2Desc As Label = CType(frmUser.FindControl("lblReport2Desc"), Label)

            Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
            Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
            Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)
            Dim btnCloseUser As Button = CType(frmUser.FindControl("btnCloseUser"), Button)
            Dim btnHelp As Button = CType(frmUser.FindControl("btnHelp"), Button)

            Dim rfvUserName As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserName"), RequiredFieldValidator)
            Dim rfvEmail As RequiredFieldValidator = CType(frmUser.FindControl("rfvEmail"), RequiredFieldValidator)
            Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
            Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
            Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
            Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
            Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

            '--- Set Language

            Dim objSystemAccess As SystemAccess
            Dim objMessage As MessageObject = New MessageObject()
            Dim txtSystemDesc As TextBox = CType(frmUser.FindControl("txtSystemDesc"), TextBox)
            Dim txtSystemCompanyName As TextBox = CType(frmUser.FindControl("txtSystemCompanyName"), TextBox)
            objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

            lblPageTitle.Text = objSystemAccess.System_Description
            lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
            Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry

            If btnSaveUser IsNot Nothing Then btnSaveUser.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSaveUser, Nothing) + ";")

            lblUserID.Text = Resources.Caption.UserID
            lblUserName.Text = Resources.Caption.UserName
            lblEmail.Text = Resources.Caption.Email
            lblEmployeeID.Text = Resources.Caption.EmployeeID
            lblInactive.Text = Resources.Caption.Inactive
            lblLimitedAdmin.Text = Resources.ICPCaption.LimitedAdmin
            lblImportUpdate.Text = Resources.ICPCaption.ImportAndUpdate
            lblBatchPrinting.Text = Resources.ICPCaption.BatchPrinting
            lblReport.Text = Resources.ICPCaption.Report
            lblSystemSetup.Text = Resources.ICPCaption.SystemSetup
            lblReport2.Text = Resources.ICPCaption.Report2
            lblApprovalAccess.Text = Resources.ICPCaption.ApprovalAccess
            lblClaimSurveyBy.Text = Resources.ICPCaption.ClaimSurveyBy
            lblBrokers.Text = Resources.ICPCaption.Brokers
            lblSellers.Text = Resources.ICPCaption.Sellers
            lblInsuranceClauses.Text = Resources.ICPCaption.InsuranceClauses
            lblReversePrinting.Text = Resources.ICPCaption.ReversePrinting
            If lblEffectiveDate IsNot Nothing Then lblEffectiveDate.Text = Resources.Caption.RequestEffectiveDate
            If lblRemarks IsNot Nothing Then lblRemarks.Text = Resources.Caption.ReasonForSystemAccessRequest

            lblReportDesc.Text = "User can generate" + "<br />" + "1. report by Certificate No range" + "<br />" + "2. report by BL Date Range"
            lblReport2Desc.Text = "User can generate" + "<br />" + "1. status of certificate by Certificate No" + "<br />" + "2. blank certificate number by Broker "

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

            rfvUserID.ErrorMessage = Resources.Message.UserIDRequired
            revUserID.ErrorMessage = Resources.Message.RegularExpressionValidatorURL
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
                Dim btnSubmitOK As Button = CType(frmUser.FindControl("btnSubmitOK"), Button)
                Dim btnSubmitCancel As Button = CType(frmUser.FindControl("btnSubmitCancel"), Button)
                Dim lblDeleteUserTitle As Label = CType(frmUser.FindControl("lblDeleteUserTitle"), Label)
                Dim lblResetPasswordTitle As Label = CType(frmUser.FindControl("lblResetPasswordTitle"), Label)
                Dim lblResetPasswordDoneTitle As Label = CType(frmUser.FindControl("lblResetPasswordDoneTitle"), Label)
                Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)
                Dim lblReactivateUserTitle As Label = CType(frmUser.FindControl("lblReactivateUserTitle"), Label)
                Dim lblWarningResetPasswordTitle As Label = CType(frmUser.FindControl("lblWarningResetPasswordTitle"), Label)
                Dim lblSubmitResetTitle As Label = CType(frmUser.FindControl("lblSubmitResetTitle"), Label)
                Dim litDeleteUserConfirmation As Literal = CType(frmUser.FindControl("litDeleteUserConfirmation"), Literal)
                Dim litResetPasswordConfirmation As Literal = CType(frmUser.FindControl("litResetPasswordConfirmation"), Literal)
                Dim litResetPasswordDone As Literal = CType(frmUser.FindControl("litResetPasswordDone"), Literal)
                Dim litReactivateUserConfirmation As Literal = CType(frmUser.FindControl("litReactivateUserConfirmation"), Literal)
                Dim litWarningResetPassword As Literal = CType(frmUser.FindControl("litWarningResetPassword"), Literal)
                Dim litSubmitReset As Literal = CType(frmUser.FindControl("litSubmitReset"), Literal)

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
                btnSubmitOK.Text = Resources.Caption.ButtonOK
                btnSubmitCancel.Text = Resources.Caption.ButtonCancel
                lblDeleteUserTitle.Text = Resources.Caption.Confirmation
                lblResetPasswordTitle.Text = Resources.Caption.Confirmation
                lblResetPasswordDoneTitle.Text = Resources.Caption.Information
                lblReactivateUserTitle.Text = Resources.Caption.Confirmation
                lblWarningResetPasswordTitle.Text = Resources.Caption.Information
                lblSubmitResetTitle.Text = Resources.Caption.Information

                'lblUserPassword.Text = Resources.Message.UserPassword
                If Request.QueryString("sourceTable") = "" Then
                    litDeleteUserConfirmation.Text = Resources.Message.InactiveConfirmation
                Else
                    litDeleteUserConfirmation.Text = Resources.Message.DeleteConfirmation
                End If
                litResetPasswordConfirmation.Text = Resources.Message.ResetPasswordConfirmation
                litResetPasswordDone.Text = Resources.Message.ResetPasswordCompletion
                litReactivateUserConfirmation.Text = Resources.Message.ReactivateUserConfirmation
                litWarningResetPassword.Text = Resources.ICPMessage.UpdateUserConfirmation
                litSubmitReset.Text = Resources.ICPMessage.UpdateUserConfirmation
            Else '--- NEW
                Dim lblSameAccess As Label = CType(frmUser.FindControl("lblSameAccess"), Label)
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

            Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
            Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
            Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)

            Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

            '--- Set expression
            revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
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

        txtSaveNew.Value = e.CommandArgument

        e.Values("Action") = "INSERT"
        e.Values("System_Code") = Request.QueryString("t")
        e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
        'If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
        e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
        'Else
        'e.Values("Source_Table_Type") = ""
        'End If
    End Sub

    Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUser.ItemUpdating

        Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
        txtSaveNew.Value = e.CommandArgument

        e.NewValues("Action") = "UPDATE"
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
                    ApprovalManager.TransferICPUsers(objSystemAccess, "", objMessage)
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
                    ApprovalManager.TransferICPUsers(objSystemAccess, "", objMessage)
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
        Response.Redirect("ICPUserEntry.aspx?t=" & Request.QueryString("t"))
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

        Response.Redirect("ICPUserAudit.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

    End Sub

    Protected Sub btnSaveUser_Click()
        If Page.IsValid Then
            Dim mpePopupWarningResetPassword As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("mpePopupWarningResetPassword"), AjaxControlToolkit.ModalPopupExtender)
            mpePopupWarningResetPassword.Show()
        End If
    End Sub

    Protected Sub btnWarningResetOK_Click()
        'Dim objArgs As FormViewUpdateEventArgs = New FormViewUpdateEventArgs("")
        'frmUser_ItemUpdating(Me, objArgs)
        frmUser.UpdateItem(True)
    End Sub

    Protected Sub btnReactivateUser_Click()
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        Dim chkInactive As CheckBox = CType(frmUser.FindControl("chkInactive"), CheckBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim dteEffective As Date = Date.Now
        Dim objICP As ICP = New ICP()
        objICP = ICPManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)
        objICP.System_Code = Request.QueryString("t")
        objICP.User_ID = txtUserID.Text
        objICP.Inactive = chkInactive.Checked
        objICP.Company_Code = GeneralManager.GetCurrentCompanyCode
        If txtEffectiveDate.Text <> "" Then
            objICP.Effective_Date = txtEffectiveDate.Text
            objICP.Effective_Time = txtEffectiveTime.Text
        Else
            objICP.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            objICP.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
        End If
        objICP.Request_Remarks = txtRemarks.Text
        objMessage = ICPManager.ReactivateUser(objICP)

        If (objMessage.MsgCode = "") Then '--- Check For Error
            Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
            Dim strTransType As String = String.Empty
            If Request.QueryString("type") IsNot Nothing Then
                strTransType = "&type=" & Request.QueryString("type")
            End If
            If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
            If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
                'ApprovalManager.TransferEffectiveUser(True, objMessage)
                ApprovalManager.TransferICPUsers(objSystemAccess, "", objMessage)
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

        Response.Redirect("ICPUserCopyProfile.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t"))

    End Sub

    Protected Sub btnDeleteUser_Click()
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim chkInactive As CheckBox = CType(frmUser.FindControl("chkInactive"), CheckBox)
        Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
        Dim chkImportUpdate As CheckBox = CType(frmUser.FindControl("chkImportUpdate"), CheckBox)
        Dim chkBatchPrinting As CheckBox = CType(frmUser.FindControl("chkBatchPrinting"), CheckBox)
        Dim chkReport As CheckBox = CType(frmUser.FindControl("chkReport"), CheckBox)
        Dim chkClaimSurveyBy As CheckBox = CType(frmUser.FindControl("chkClaimSurveyBy"), CheckBox)
        Dim chkBrokers As CheckBox = CType(frmUser.FindControl("chkBrokers"), CheckBox)
        Dim chkSellers As CheckBox = CType(frmUser.FindControl("chkSellers"), CheckBox)
        Dim chkInsuranceClauses As CheckBox = CType(frmUser.FindControl("chkInsuranceClauses"), CheckBox)
        Dim chkReversePrinting As CheckBox = CType(frmUser.FindControl("chkReversePrinting"), CheckBox)
        Dim chkApprovalGroupingAccess As CheckBox = CType(frmUser.FindControl("chkApprovalGroupingAccess"), CheckBox)
        Dim chkSystemSetup As CheckBox = CType(frmUser.FindControl("chkSystemSetup"), CheckBox)
        Dim chkReport2 As CheckBox = CType(frmUser.FindControl("chkReport2"), CheckBox)
        Dim chkApprovalAccess As CheckBox = CType(frmUser.FindControl("chkApprovalAccess"), CheckBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim dteEffective As Date = Date.Now
        Dim objICP As ICP = New ICP()
        If Request.QueryString("sourceTable") <> GeneralManager.GetTemporaryTable Then
            Dim objICPTemp As ICP = New ICP()
            objICPTemp = ICPManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
            If Not objICPTemp Is Nothing Then
                If objICPTemp.User_ID <> "" Then
                    ShowPopupMessage(Resources.Message.DuplicationRecordTemp, "W")
                    Exit Sub
                End If
            End If
        End If
        objICP.System_Code = Request.QueryString("t")
        objICP.User_ID = txtUserID.Text
        objICP.User_Name = txtUserName.Text
        objICP.Email = txtEmail.Text
        objICP.Employee_ID = txtEmployeeID.Text
        objICP.Inactive = chkInactive.Checked
        objICP.Limited = chkLimitedAdmin.Checked
        objICP.Import_Update = chkImportUpdate.Checked
        objICP.Batch_Printing = chkBatchPrinting.Checked
        objICP.Report = chkReport.Checked
        objICP.Claim_Survey_By = chkClaimSurveyBy.Checked
        objICP.Brokers = chkBrokers.Checked
        objICP.Sellers = chkSellers.Checked
        objICP.Insurance_Clauses = chkInsuranceClauses.Checked
        objICP.Reverse_Printing = chkReversePrinting.Checked
        objICP.ApprovalGroupingAccess = chkApprovalGroupingAccess.Checked
        objICP.System_Setup = chkSystemSetup.Checked
        objICP.Report2 = chkReport2.Checked
        objICP.Approval_Access = chkApprovalAccess.Checked
        objICP.Company_Code = GeneralManager.GetCurrentCompanyCode
        objICP.Section_ID = UserManager.GetUserObjectProperty().Section_ID
        If txtEffectiveDate.Text <> "" Then
            objICP.Effective_Date = txtEffectiveDate.Text
            objICP.Effective_Time = txtEffectiveTime.Text
        Else
            objICP.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            objICP.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
        End If
        If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objICP.Source_Table_Type = GeneralManager.GetTemporaryTable
        objICP.Request_Remarks = txtRemarks.Text
        objMessage = ICPManager.DeleteUser(objICP, False)

        If (objMessage.MsgCode = "") Then '--- Check For Error      

            Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
            If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
            If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
                'ApprovalManager.TransferEffectiveUser(True, objMessage)
                ApprovalManager.TransferICPUsers(objSystemAccess, "", objMessage)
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
        Dim strPassword As String = ICPManager.ResetUserPassword(Request.QueryString("t"), "", txtUserID.Text, objMessage, True, "")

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
        Dim chkInactive As CheckBox = CType(frmUser.FindControl("chkInactive"), CheckBox)
        Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
        Dim chkImportUpdate As CheckBox = CType(frmUser.FindControl("chkImportUpdate"), CheckBox)
        Dim chkBatchPrinting As CheckBox = CType(frmUser.FindControl("chkBatchPrinting"), CheckBox)
        Dim chkReport As CheckBox = CType(frmUser.FindControl("chkReport"), CheckBox)
        Dim chkClaimSurveyBy As CheckBox = CType(frmUser.FindControl("chkClaimSurveyBy"), CheckBox)
        Dim chkBrokers As CheckBox = CType(frmUser.FindControl("chkBrokers"), CheckBox)
        Dim chkSellers As CheckBox = CType(frmUser.FindControl("chkSellers"), CheckBox)
        Dim chkInsuranceClauses As CheckBox = CType(frmUser.FindControl("chkInsuranceClauses"), CheckBox)
        Dim chkReversePrinting As CheckBox = CType(frmUser.FindControl("chkReversePrinting"), CheckBox)
        Dim chkApprovalGroupingAccess As CheckBox = CType(frmUser.FindControl("chkApprovalGroupingAccess"), CheckBox)
        Dim chkSystemSetup As CheckBox = CType(frmUser.FindControl("chkSystemSetup"), CheckBox)
        Dim chkReport2 As CheckBox = CType(frmUser.FindControl("chkReport2"), CheckBox)
        Dim chkApprovalAccess As CheckBox = CType(frmUser.FindControl("chkApprovalAccess"), CheckBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
        Dim objICP As ICP = New ICP
        objICP.System_Code = Request.QueryString("t")
        objICP.User_ID = txtUserID.Text
        objICP.User_Name = txtUserName.Text
        objICP.Email = txtEmail.Text
        objICP.Employee_ID = txtEmployeeID.Text
        objICP.Inactive = chkInactive.Checked
        objICP.Limited = chkLimitedAdmin.Checked
        objICP.Import_Update = chkImportUpdate.Checked
        objICP.Batch_Printing = chkBatchPrinting.Checked
        objICP.Report = chkReport.Checked
        objICP.Claim_Survey_By = chkClaimSurveyBy.Checked
        objICP.Brokers = chkBrokers.Checked
        objICP.Sellers = chkSellers.Checked
        objICP.Insurance_Clauses = chkInsuranceClauses.Checked
        objICP.Reverse_Printing = chkReversePrinting.Checked
        objICP.ApprovalGroupingAccess = chkApprovalGroupingAccess.Checked
        objICP.System_Setup = chkSystemSetup.Checked
        objICP.Report2 = chkReport2.Checked
        objICP.Approval_Access = chkApprovalAccess.Checked
        objICP.Company_Code = GeneralManager.GetCurrentCompanyCode
        objICP.Source_Table_Type = GeneralManager.GetTemporaryTable
        If txtEffectiveDate.Text <> "" Then
            objICP.Effective_Date = txtEffectiveDate.Text
            objICP.Effective_Time = txtEffectiveTime.Text
        Else
            objICP.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            objICP.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
        End If
        objICP.Request_ID = txtRequestID.Text

        'objMessage = ICPManager.AcknowledgeUser(objICP)

        If (objMessage.MsgCode = "") Then '--- Check For Error      
            ReloadPage(GeneralManager.GetTemporaryTable)
        Else
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        End If
    End Sub

    Protected Sub btnSubmit_Click()

        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        Dim txtUserIDO As HiddenField = CType(frmUser.FindControl("txtUserIDO"), HiddenField)
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim chkInactive As CheckBox = CType(frmUser.FindControl("chkInactive"), CheckBox)
        Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
        Dim chkImportUpdate As CheckBox = CType(frmUser.FindControl("chkImportUpdate"), CheckBox)
        Dim chkBatchPrinting As CheckBox = CType(frmUser.FindControl("chkBatchPrinting"), CheckBox)
        Dim chkReport As CheckBox = CType(frmUser.FindControl("chkReport"), CheckBox)
        Dim chkClaimSurveyBy As CheckBox = CType(frmUser.FindControl("chkClaimSurveyBy"), CheckBox)
        Dim chkBrokers As CheckBox = CType(frmUser.FindControl("chkBrokers"), CheckBox)
        Dim chkSellers As CheckBox = CType(frmUser.FindControl("chkSellers"), CheckBox)
        Dim chkInsuranceClauses As CheckBox = CType(frmUser.FindControl("chkInsuranceClauses"), CheckBox)
        Dim chkReversePrinting As CheckBox = CType(frmUser.FindControl("chkReversePrinting"), CheckBox)
        Dim chkApprovalGroupingAccess As CheckBox = CType(frmUser.FindControl("chkApprovalGroupingAccess"), CheckBox)
        Dim chkSystemSetup As CheckBox = CType(frmUser.FindControl("chkSystemSetup"), CheckBox)
        Dim chkReport2 As CheckBox = CType(frmUser.FindControl("chkReport2"), CheckBox)
        Dim chkApprovalAccess As CheckBox = CType(frmUser.FindControl("chkApprovalAccess"), CheckBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRequestID As TextBox = CType(frmUser.FindControl("txtRequestID"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim objICP As ICP = New ICP()
        Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

        Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
        If cvEffectiveDate.IsValid = False Then
            Exit Sub
        End If

        If revRemarks.IsValid = False Then
            Exit Sub
        End If

        If chkLimitedAdmin.Checked = False And chkImportUpdate.Checked = False And chkBatchPrinting.Checked = False And
          chkReport.Checked = False And chkClaimSurveyBy.Checked = False And chkBrokers.Checked = False And
          chkSellers.Checked = False And chkInsuranceClauses.Checked = False And chkReversePrinting.Checked = False And
          chkSystemSetup.Checked = False And chkReport2.Checked = False And chkApprovalAccess.Checked = False And chkApprovalGroupingAccess.Checked = False Then

            Call ShowPopupMessage(Resources.ICPMessage.AccessSelection, "W")
            Exit Sub
        End If

        If CheckDataChanged(objMessage) Then
            objICP.System_Code = Request.QueryString("t")
            objICP.User_ID = txtUserID.Text
            If txtUserIDO IsNot Nothing Then
                objICP.User_ID_Original = txtUserIDO.Value
            Else
                objICP.User_ID_Original = txtUserID.Text
            End If
            objICP.User_Name = txtUserName.Text
            objICP.Email = txtEmail.Text
            objICP.Employee_ID = txtEmployeeID.Text
            objICP.Inactive = chkInactive.Checked
            objICP.Limited = chkLimitedAdmin.Checked
            objICP.Import_Update = chkImportUpdate.Checked
            objICP.Batch_Printing = chkBatchPrinting.Checked
            objICP.Report = chkReport.Checked
            objICP.Claim_Survey_By = chkClaimSurveyBy.Checked
            objICP.Brokers = chkBrokers.Checked
            objICP.Sellers = chkSellers.Checked
            objICP.Insurance_Clauses = chkInsuranceClauses.Checked
            objICP.Reverse_Printing = chkReversePrinting.Checked
            objICP.ApprovalGroupingAccess = chkApprovalGroupingAccess.Checked
            objICP.System_Setup = chkSystemSetup.Checked
            objICP.Report2 = chkReport2.Checked
            objICP.Approval_Access = chkApprovalAccess.Checked
            objICP.Company_Code = GeneralManager.GetCurrentCompanyCode
            objICP.Section_ID = UserManager.GetUserObjectProperty().Section_ID
            If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
                objICP.Source_Table_Type = Request.QueryString("sourceTable")
            Else
                objICP.Source_Table_Type = ""
            End If
            If txtEffectiveDate.Text <> "" Then
                objICP.Effective_Date = txtEffectiveDate.Text
                objICP.Effective_Time = txtEffectiveTime.Text
            Else
                objICP.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                objICP.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
            End If
            If txtRequestID IsNot Nothing Then objICP.Request_ID = txtRequestID.Text
            objICP.Request_Remarks = txtRemarks.Text
            Dim txtRequestType As HiddenField = CType(frmUser.FindControl("txtRequestType"), HiddenField)
            If txtRequestType Is Nothing Then
                objICP.Action = "INSERT"
            Else
                If txtRequestType.Value = GeneralManager.GetRequestNew Then
                    objICP.Action = "INSERT"
                Else
                    objICP.Action = "UPDATE"
                End If
            End If

            objMessage = ICPManager.SubmitUser(objICP)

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
        Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=ICP_APPROVALFORM" & "&t=" & Request.QueryString("t") & "&para1=" & txtUserID.Text & "&para2=" & txtRequestID.Text & "&para3=" & strPreviousRequestID & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
        ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

    End Sub

    Protected Sub checkLimitedAdmin_CheckedChanged()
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
        Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
        Dim chkImportUpdate As CheckBox = CType(frmUser.FindControl("chkImportUpdate"), CheckBox)
        Dim chkBatchPrinting As CheckBox = CType(frmUser.FindControl("chkBatchPrinting"), CheckBox)
        Dim chkReport As CheckBox = CType(frmUser.FindControl("chkReport"), CheckBox)
        Dim chkClaimSurveyBy As CheckBox = CType(frmUser.FindControl("chkClaimSurveyBy"), CheckBox)
        Dim chkBrokers As CheckBox = CType(frmUser.FindControl("chkBrokers"), CheckBox)
        Dim chkSellers As CheckBox = CType(frmUser.FindControl("chkSellers"), CheckBox)
        Dim chkInsuranceClauses As CheckBox = CType(frmUser.FindControl("chkInsuranceClauses"), CheckBox)
        Dim chkReversePrinting As CheckBox = CType(frmUser.FindControl("chkReversePrinting"), CheckBox)
        Dim chkApprovalGroupingAccess As CheckBox = CType(frmUser.FindControl("chkApprovalGroupingAccess"), CheckBox)
        Dim chkSystemSetup As CheckBox = CType(frmUser.FindControl("chkSystemSetup"), CheckBox)
        Dim chkReport2 As CheckBox = CType(frmUser.FindControl("chkReport2"), CheckBox)
        Dim chkApprovalAccess As CheckBox = CType(frmUser.FindControl("chkApprovalAccess"), CheckBox)

        If lstCopyUser.SelectedValue = "" Then
            chkLimitedAdmin.Checked = False
            chkImportUpdate.Checked = False
            chkBatchPrinting.Checked = False
            chkReport.Checked = False
            chkClaimSurveyBy.Checked = False
            chkBrokers.Checked = False
            chkSellers.Checked = False
            chkInsuranceClauses.Checked = False
            chkReversePrinting.Checked = False
            chkApprovalGroupingAccess.Checked = False
            chkSystemSetup.Checked = False
            chkReport2.Checked = False
            chkApprovalAccess.Checked = False
        Else
            Dim objMessage As MessageObject = New MessageObject
            Dim objICP As ICP = ICPManager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
            If Not objICP Is Nothing Then
                chkLimitedAdmin.Checked = objICP.Limited
                chkImportUpdate.Checked = objICP.Import_Update
                chkBatchPrinting.Checked = objICP.Batch_Printing
                chkReport.Checked = objICP.Report
                chkClaimSurveyBy.Checked = objICP.Claim_Survey_By
                chkBrokers.Checked = objICP.Brokers
                chkSellers.Checked = objICP.Sellers
                chkInsuranceClauses.Checked = objICP.Insurance_Clauses
                chkReversePrinting.Checked = objICP.Reverse_Printing
                chkApprovalGroupingAccess.Checked = objICP.ApprovalGroupingAccess
                chkSystemSetup.Checked = objICP.System_Setup
                chkReport2.Checked = objICP.Report2
                chkApprovalAccess.Checked = objICP.Approval_Access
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
            Response.Redirect("ICPUserBrowse.aspx?t=" & Request.QueryString("t"))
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
        Response.Redirect("ICPUserEntry.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType)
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
        Dim objICP As ICP = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim chkInactive As CheckBox = CType(frmUser.FindControl("chkInactive"), CheckBox)
        Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
        Dim chkImportUpdate As CheckBox = CType(frmUser.FindControl("chkImportUpdate"), CheckBox)
        Dim chkBatchPrinting As CheckBox = CType(frmUser.FindControl("chkBatchPrinting"), CheckBox)
        Dim chkReport As CheckBox = CType(frmUser.FindControl("chkReport"), CheckBox)
        Dim chkClaimSurveyBy As CheckBox = CType(frmUser.FindControl("chkClaimSurveyBy"), CheckBox)
        Dim chkBrokers As CheckBox = CType(frmUser.FindControl("chkBrokers"), CheckBox)
        Dim chkSellers As CheckBox = CType(frmUser.FindControl("chkSellers"), CheckBox)
        Dim chkInsuranceClauses As CheckBox = CType(frmUser.FindControl("chkInsuranceClauses"), CheckBox)
        Dim chkReversePrinting As CheckBox = CType(frmUser.FindControl("chkReversePrinting"), CheckBox)
        Dim chkApprovalGroupingAccess As CheckBox = CType(frmUser.FindControl("chkApprovalGroupingAccess"), CheckBox)
        Dim chkSystemSetup As CheckBox = CType(frmUser.FindControl("chkSystemSetup"), CheckBox)
        Dim chkReport2 As CheckBox = CType(frmUser.FindControl("chkReport2"), CheckBox)
        Dim chkApprovalAccess As CheckBox = CType(frmUser.FindControl("chkApprovalAccess"), CheckBox)

        Dim lblUserNameValueChanged As Label = CType(frmUser.FindControl("lblUserNameValueChanged"), Label)
        Dim lblEmailValueChanged As Label = CType(frmUser.FindControl("lblEmailValueChanged"), Label)
        Dim lblInactiveValueChanged As Label = CType(frmUser.FindControl("lblInactiveValueChanged"), Label)
        Dim lblLimitedAdminValueChanged As Label = CType(frmUser.FindControl("lblLimitedAdminValueChanged"), Label)
        Dim lblImportUpdateValueChanged As Label = CType(frmUser.FindControl("lblImportUpdateValueChanged"), Label)
        Dim lblBatchPrintingValueChanged As Label = CType(frmUser.FindControl("lblBatchPrintingValueChanged"), Label)
        Dim lblReportValueChanged As Label = CType(frmUser.FindControl("lblReportValueChanged"), Label)
        Dim lblSystemSetupValueChanged As Label = CType(frmUser.FindControl("lblSystemSetupValueChanged"), Label)
        Dim lblClaimSurveyByValueChanged As Label = CType(frmUser.FindControl("lblClaimSurveyByValueChanged"), Label)
        Dim lblBrokersValueChanged As Label = CType(frmUser.FindControl("lblBrokersValueChanged"), Label)
        Dim lblSellersValueChanged As Label = CType(frmUser.FindControl("lblSellersValueChanged"), Label)
        Dim lblInsuranceClausesValueChanged As Label = CType(frmUser.FindControl("lblInsuranceClausesValueChanged"), Label)
        Dim lblReversePrintingValueChanged As Label = CType(frmUser.FindControl("lblReversePrintingValueChanged"), Label)
        Dim lblApprovalGroupingAccessValueChanged As Label = CType(frmUser.FindControl("lblApprovalGroupingAccessValueChanged"), Label)
        Dim lblEmployeeIDValueChanged As Label = CType(frmUser.FindControl("lblEmployeeIDValueChanged"), Label)
        Dim lblEffectiveDateValueChanged As Label = CType(frmUser.FindControl("lblEffectiveDateValueChanged"), Label)
        Dim lblReport2ValueChanged As Label = CType(frmUser.FindControl("lblReport2ValueChanged"), Label)
        Dim lblApprovalAccessValueChanged As Label = CType(frmUser.FindControl("lblApprovalAccessValueChanged"), Label)
        Dim objApproval As Approval

        objICP = ICPManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)
        objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Text, objMessage)

        If Not objApproval Is Nothing Then
            If objApproval.Request_Type = GeneralManager.GetRequestNew Then
                lblUserNameValueChanged.CssClass = "cssLabelOK"
                lblEmailValueChanged.CssClass = "cssLabelOK"
                lblEmployeeIDValueChanged.CssClass = "cssLabelOK"
                lblInactiveValueChanged.CssClass = "cssLabelOK"
                lblLimitedAdminValueChanged.CssClass = "cssLabelOK"
                lblImportUpdateValueChanged.CssClass = "cssLabelOK"
                lblBatchPrintingValueChanged.CssClass = "cssLabelOK"
                lblReportValueChanged.CssClass = "cssLabelOK"
                lblClaimSurveyByValueChanged.CssClass = "cssLabelOK"
                lblBrokersValueChanged.CssClass = "cssLabelOK"
                lblSellersValueChanged.CssClass = "cssLabelOK"
                lblInsuranceClausesValueChanged.CssClass = "cssLabelOK"
                lblReversePrintingValueChanged.CssClass = "cssLabelOK"
                lblApprovalGroupingAccessValueChanged.CssClass = "cssLabelOK"
                lblSystemSetupValueChanged.CssClass = "cssLabelOK"
                lblReport2ValueChanged.CssClass = "cssLabelOK"
                lblApprovalAccessValueChanged.CssClass = "cssLabelOK"
            Else
                lblUserNameValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.User_Name
                lblEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Email
                lblEmployeeIDValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Employee_ID
                lblInactiveValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Inactive
                lblLimitedAdminValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Limited
                lblImportUpdateValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Import_Update
                lblBatchPrintingValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Batch_Printing
                lblReportValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Report
                lblClaimSurveyByValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Claim_Survey_By
                lblBrokersValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Brokers
                lblSellersValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Sellers
                lblInsuranceClausesValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Insurance_Clauses
                lblReversePrintingValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Reverse_Printing
                lblApprovalGroupingAccessValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.ApprovalGroupingAccess
                lblSystemSetupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.System_Setup
                lblReport2ValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Report2
                lblApprovalAccessValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objICP.Approval_Access

            End If
        End If

        If objICP.User_Name <> txtUserName.Text Then
            lblUserNameValueChanged.Visible = True
        End If
        If objICP.Email <> txtEmail.Text Then
            lblEmailValueChanged.Visible = True
        End If
        If objICP.Employee_ID <> txtEmployeeID.Text Then
            lblEmployeeIDValueChanged.Visible = True
        End If

        If txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> "" Then
            lblEffectiveDateValueChanged.Visible = True
        End If
        If objICP.Inactive <> chkInactive.Checked Then
            lblInactiveValueChanged.Visible = True
        End If
        If objICP.Limited <> chkLimitedAdmin.Checked Then
            lblLimitedAdminValueChanged.Visible = True
        End If
        If objICP.Import_Update <> chkImportUpdate.Checked Then
            lblImportUpdateValueChanged.Visible = True
        End If
        If objICP.Batch_Printing <> chkBatchPrinting.Checked Then
            lblBatchPrintingValueChanged.Visible = True
        End If
        If objICP.Report <> chkReport.Checked Then
            lblReportValueChanged.Visible = True
        End If
        If objICP.Claim_Survey_By <> chkClaimSurveyBy.Checked Then
            lblClaimSurveyByValueChanged.Visible = True
        End If
        If objICP.Brokers <> chkBrokers.Checked Then
            lblBrokersValueChanged.Visible = True
        End If
        If objICP.Sellers <> chkSellers.Checked Then
            lblSellersValueChanged.Visible = True
        End If
        If objICP.Insurance_Clauses <> chkInsuranceClauses.Checked Then
            lblInsuranceClausesValueChanged.Visible = True
        End If
        If objICP.Reverse_Printing <> chkReversePrinting.Checked Then
            lblReversePrintingValueChanged.Visible = True
        End If
        If objICP.ApprovalGroupingAccess <> chkApprovalGroupingAccess.Checked Then
            lblApprovalGroupingAccessValueChanged.Visible = True
        End If

        If objICP.System_Setup <> chkSystemSetup.Checked Then
            lblSystemSetupValueChanged.Visible = True
        End If
        If objICP.Report2 <> chkReport2.Checked Then
            lblReport2ValueChanged.Visible = True
        End If
        If objICP.Approval_Access <> chkApprovalAccess.Checked Then
            lblApprovalAccessValueChanged.Visible = True
        End If

    End Sub

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Protected Sub SetLimitedAdminAccess()
        Dim blnValue As Boolean
        Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
        Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
        Dim chkImportUpdate As CheckBox = CType(frmUser.FindControl("chkImportUpdate"), CheckBox)
        Dim chkBatchPrinting As CheckBox = CType(frmUser.FindControl("chkBatchPrinting"), CheckBox)
        Dim chkReport As CheckBox = CType(frmUser.FindControl("chkReport"), CheckBox)
        Dim chkSystemSetup As CheckBox = CType(frmUser.FindControl("chkSystemSetup"), CheckBox)
        Dim chkClaimSurveyBy As CheckBox = CType(frmUser.FindControl("chkClaimSurveyBy"), CheckBox)
        Dim chkBrokers As CheckBox = CType(frmUser.FindControl("chkBrokers"), CheckBox)
        Dim chkSellers As CheckBox = CType(frmUser.FindControl("chkSellers"), CheckBox)
        Dim chkInsuranceClauses As CheckBox = CType(frmUser.FindControl("chkInsuranceClauses"), CheckBox)
        Dim chkReversePrinting As CheckBox = CType(frmUser.FindControl("chkReversePrinting"), CheckBox)
        Dim chkApprovalGroupingAccess As CheckBox = CType(frmUser.FindControl("chkApprovalGroupingAccess"), CheckBox)
        Dim btnCopyProfile As Button = CType(frmUser.FindControl("btnCopyProfile"), Button)
        Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        Dim chkReport2 As CheckBox = CType(frmUser.FindControl("chkReport2"), CheckBox)
        Dim chkApprovalAccess As CheckBox = CType(frmUser.FindControl("chkApprovalAccess"), CheckBox)

        Dim pnlSystemSetup As Panel = CType(frmUser.FindControl("pnlSystemSetup"), Panel)
        Dim pnlLimitedAdminSetup As Panel = CType(frmUser.FindControl("pnlLimitedAdminSetup"), Panel)
        blnValue = chkLimitedAdmin.Checked

        If blnValue = True Then
            chkSystemSetup.Checked = blnValue
            chkImportUpdate.Checked = Not blnValue
            chkBatchPrinting.Checked = Not blnValue
            chkReport.Checked = Not blnValue
            chkClaimSurveyBy.Checked = Not blnValue
            chkBrokers.Checked = Not blnValue
            chkSellers.Checked = Not blnValue
            chkInsuranceClauses.Checked = Not blnValue
            chkReversePrinting.Checked = Not blnValue
            chkApprovalGroupingAccess.Checked = Not blnValue
            chkReport2.Checked = Not blnValue
            chkApprovalAccess.Checked = Not blnValue
        End If

        If btnLockModeUser IsNot Nothing Then
            If btnLockModeUser.CommandArgument = "View" Then
                'pnlLimitedAdminSetup.Enabled = False
                pnlSystemSetup.Enabled = Not blnValue
            End If
        Else
            pnlSystemSetup.Enabled = Not blnValue
        End If

        'If Current User is Limited Admin, Should not be able to create LimitedAdmin or Admin
        Dim objUser As User
        Dim objMessage As MessageObject = New MessageObject
        objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
        If objUser IsNot Nothing Then
            pnlLimitedAdminSetup.Enabled = False
            chkSystemSetup.Enabled = False
            If (chkSystemSetup.Checked = True Or chkLimitedAdmin.Checked = True) And btnLockModeUser IsNot Nothing Then
                If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
                'btnLockModeUser.CssClass = "cssButtonDisabled"
                btnLockModeUser.Visible = False
                If btnResetPassword IsNot Nothing And txtUserID.Text <> GeneralManager.GetCurrentUserID Then
                    'btnResetPassword.CssClass = "cssButtonMidDisabled"
                    btnResetPassword.Visible = False
                End If
            End If

            'Check for Admin/LimitedAdmin profile should not be used for Copy Profile
            If (chkSystemSetup.Checked = True Or chkLimitedAdmin.Checked = True) And btnCopyProfile IsNot Nothing Then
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
            coll.Add("Request_Remarks", DataBinder.Eval(frmUser.DataItem, "Request_Remarks"))
            coll.Add("Effective_Date", DataBinder.Eval(frmUser.DataItem, "Effective_Date"))
            coll.Add("Effective_Time", DataBinder.Eval(frmUser.DataItem, "Effective_Time"))
            coll.Add("Limited", DataBinder.Eval(frmUser.DataItem, "Limited"))
            coll.Add("Import_Update", DataBinder.Eval(frmUser.DataItem, "Import_Update"))
            coll.Add("Report", DataBinder.Eval(frmUser.DataItem, "Report"))
            coll.Add("Claim_Survey_By", DataBinder.Eval(frmUser.DataItem, "Claim_Survey_By"))
            coll.Add("Sellers", DataBinder.Eval(frmUser.DataItem, "Sellers"))
            coll.Add("Reverse_Printing", DataBinder.Eval(frmUser.DataItem, "Reverse_Printing"))
            coll.Add("System_Setup", DataBinder.Eval(frmUser.DataItem, "System_Setup"))
            coll.Add("Batch_Printing", DataBinder.Eval(frmUser.DataItem, "Batch_Printing"))
            coll.Add("Brokers", DataBinder.Eval(frmUser.DataItem, "Brokers"))
            coll.Add("Insurance_Clauses", DataBinder.Eval(frmUser.DataItem, "Insurance_Clauses"))
            coll.Add("Report2", DataBinder.Eval(frmUser.DataItem, "Report2"))
            coll.Add("Approval_Access", DataBinder.Eval(frmUser.DataItem, "Approval_Access"))
            coll.Add("ApprovalGroupingAccess", DataBinder.Eval(frmUser.DataItem, "ApprovalGroupingAccess"))
            OldData = coll
        End If
    End Sub

    Private Function CheckDataChanged(ByRef rObjMessage As MessageObject) As Boolean
        Dim blnChangedData As Boolean = False
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim chkLimitedAdmin As CheckBox = CType(frmUser.FindControl("chkLimitedAdmin"), CheckBox)
        Dim chkImportUpdate As CheckBox = CType(frmUser.FindControl("chkImportUpdate"), CheckBox)
        Dim chkBatchPrinting As CheckBox = CType(frmUser.FindControl("chkBatchPrinting"), CheckBox)
        Dim chkReport As CheckBox = CType(frmUser.FindControl("chkReport"), CheckBox)
        Dim chkClaimSurveyBy As CheckBox = CType(frmUser.FindControl("chkClaimSurveyBy"), CheckBox)
        Dim chkBrokers As CheckBox = CType(frmUser.FindControl("chkBrokers"), CheckBox)
        Dim chkSellers As CheckBox = CType(frmUser.FindControl("chkSellers"), CheckBox)
        Dim chkInsuranceClauses As CheckBox = CType(frmUser.FindControl("chkInsuranceClauses"), CheckBox)
        Dim chkReversePrinting As CheckBox = CType(frmUser.FindControl("chkReversePrinting"), CheckBox)
        Dim chkApprovalGroupingAccess As CheckBox = CType(frmUser.FindControl("chkApprovalGroupingAccess"), CheckBox)
        Dim chkSystemSetup As CheckBox = CType(frmUser.FindControl("chkSystemSetup"), CheckBox)
        Dim chkReport2 As CheckBox = CType(frmUser.FindControl("chkReport2"), CheckBox)
        Dim chkApprovalAccess As CheckBox = CType(frmUser.FindControl("chkApprovalAccess"), CheckBox)

        If frmUser.CurrentMode = FormViewMode.Insert Then
            'new or save as draft request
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
                 CBool(OldData("Limited")) <> chkLimitedAdmin.Checked Or
                 CBool(OldData("Import_Update")) <> chkImportUpdate.Checked Or
                 CBool(OldData("Report")) <> chkReport.Checked Or
                 CBool(OldData("Claim_Survey_By")) <> chkClaimSurveyBy.Checked Or
                 CBool(OldData("Sellers")) <> chkSellers.Checked Or
                 CBool(OldData("Reverse_Printing")) <> chkReversePrinting.Checked Or
                 CBool(OldData("ApprovalGroupingAccess")) <> chkApprovalGroupingAccess.Checked Or
                 CBool(OldData("System_Setup")) <> chkSystemSetup.Checked Or
                 CBool(OldData("Batch_Printing")) <> chkBatchPrinting.Checked Or
                 CBool(OldData("Brokers")) <> chkBrokers.Checked Or
                 CBool(OldData("Insurance_Clauses")) <> chkInsuranceClauses.Checked Or
                 CBool(OldData("Report2")) <> chkReport2.Checked Or
                 CBool(OldData("Approval_Access")) <> chkApprovalAccess.Checked Then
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
        Dim chkInactive As CheckBox = CType(frmUser.FindControl("chkInactive"), CheckBox)
        Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
        Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)
        Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
        Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)
        Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)
        Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
        Dim pnlSystemSetup As Panel = CType(frmUser.FindControl("pnlSystemSetup"), Panel)
        Dim pnlLimitedAdminSetup As Panel = CType(frmUser.FindControl("pnlLimitedAdminSetup"), Panel)
        Dim btnSubmit As Button = CType(frmUser.FindControl("btnSubmit"), Button)
        Dim btnAcknowledge As Button = CType(frmUser.FindControl("btnAcknowledge"), Button)
        Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)
        Dim txtApprovalStatus As HiddenField = CType(frmUser.FindControl("txtApprovalStatus"), HiddenField)

        If chkInactive.Checked = True Then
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
                pnlSystemSetup.Enabled = False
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
        If txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingHODApproval Or
         txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingAccountApproval Or
         txtApprovalStatus.Value = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
            If btnLockModeUser.CommandArgument = "View" Then btnLockModeUser_Click()
            btnLockModeUser.Visible = False
            'btnLockModeUser.CssClass = "cssButtonDisabled"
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
            '.CssClass = "cssButtonDisabled"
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
                Dim objICP As ICP
                Dim objMessage As MessageObject = Nothing
                Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
                objICP = ICPManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
                If objICP.User_ID <> "" Then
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

        Call UserManager.GetIsRestrictedAccess("ICUH002", False)

    End Sub

    Private Sub CheckRestriction_EditMode_Screen()

        Call UserManager.GetIsRestrictedAccess("ICUH003", False)

    End Sub

    Private Sub CheckRestriction_EditMode_LockModeUserButton()

        Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)

        If (UserManager.GetIsRestrictedAccess("ICUH007", True)) Then
            btnLockModeUser.Visible = False
            'btnLockModeUser.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveUserButton()

        Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)

        If (UserManager.GetIsRestrictedAccess("ICUH005", True)) Then
            btnSaveUser.Visible = False
            'btnSaveUser.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveNewUserButton()

        '-----------------------------------------------------------------------------------------
        '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
        '-----------------------------------------------------------------------------------------

        Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)

        If (UserManager.GetIsRestrictedAccess("ICUH004", True)) Or (UserManager.GetIsRestrictedAccess("ICUH005", True)) Then
            btnSaveNewUser.Visible = False
            'btnSaveNewUser.CssClass = "cssButtonMidDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_DeleteUserButton()

        Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)

        If (UserManager.GetIsRestrictedAccess("ICUH006", True)) Then
            btnDeleteUser.Visible = False
            'btnDeleteUser.CssClass = "cssButtonMidDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_AddNewUserButton()

        Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)

        If (UserManager.GetIsRestrictedAccess("ICUH004", True)) Then
            btnAddNewUser.Visible = False
            'btnAddNewUser.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_AuditUserButton()

        'Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)

        'If (UserManager.GetIsRestrictedAccess("ICUH008", True)) Then
        '  btnAuditUser.Enabled = False
        '  btnAuditUser.CssClass = "cssButtonDisabled"
        'End If

    End Sub

    Private Sub CheckRestriction_EditMode_PrintUserButton()

        Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)

        If (UserManager.GetIsRestrictedAccess("ICUH009", True)) Then
            btnPrintUser.Visible = False
            'btnPrintUser.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_ResetPasswordUserButton()

        Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)

        If (UserManager.GetIsRestrictedAccess("ICUH010", True)) Then
            btnResetPassword.Visible = False
            'btnResetPassword.CssClass = "cssButtonMidDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_UserPasswordAccess()

        'Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)

        'If (UserManager.GetIsRestrictedAccess("ICUH011", True)) Then
        '  lblUserPassword.Visible = False
        'End If

    End Sub

    Private Sub CheckRestriction_EditMode_ReactivateUserButton()

        Dim btnReactivateUser As Button = CType(frmUser.FindControl("btnReactivateUser"), Button)

        If (UserManager.GetIsRestrictedAccess("ICUH013", True)) Then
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

        If (UserManager.GetIsRestrictedAccess("ICUH015", True)) Then
            btnCopyProfile.Visible = False
            'btnCopyProfile.CssClass = "cssButtonMidDisabled"
        End If

    End Sub

#End Region
End Class
