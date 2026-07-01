Imports System.IO
Imports System.Collections.Generic
Imports System.Linq

Partial Class NCTSUserEntry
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
            Dim lblEmployeeLocation As Label = CType(frmUser.FindControl("lblEmployeeLocation"), Label)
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

            'ucBrokerCard = CType(frmUser.FindControl("trBroker").FindControl("ucBrokerCard"), Card)

            'ucBrokerCard.Card_Label = Resources.Caption.BuildingAccessCard
            'ucBrokerCard.Card_ErrorLabel = Resources.Message.BuildingCardRequired
            'ucBrokerCard.Date_Label = Resources.Caption.HandoverDate
            'ucBrokerCard.Date_ErrorLabel = Resources.Message.HandoverDateFormat

            '--- Set Language
            Dim lblPageTitle As Label = CType(frmUser.FindControl("lblPageTitle"), Label)
            Dim objSystemAccess As SystemAccess
            Dim objMessage As MessageObject = New MessageObject()
            objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
            lblPageTitle.Text = objSystemAccess.System_Description
            lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
            Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry

            If btnSaveUser IsNot Nothing Then btnSaveUser.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSaveUser, Nothing) + ";")

            lblUserID.Text = Resources.NCTSCaption.UserID
            lblUserName.Text = Resources.NCTSCaption.UserName
            lblEmail.Text = Resources.NCTSCaption.Email
            lblEmailAuthentication.Text = Resources.NCTSCaption.EmailAuthentication
            lblEmployeeID.Text = Resources.NCTSCaption.EmployeeID
            lblStatus.Text = Resources.Caption.Status
            lblEmployeeLocation.Text = Resources.NCTSCaption.EmployeeLocation
            lblUserGroup.Text = Resources.Standard2Caption.UserGroup
            lblActiveFrom.Text = Resources.NCTSCaption.ActiveFrom
            lblActiveUntil.Text = Resources.NCTSCaption.ActiveUntil
            If lblEffectiveDate IsNot Nothing Then lblEffectiveDate.Text = Resources.Caption.RequestEffectiveDate
            'If lblRemarks IsNot Nothing Then lblRemarks.Text = Resources.Caption.Remarks

            'lblSameAccess.Text = Resources.NCTSCaption.SameAccess
            btnSaveUser.Text = Resources.Caption.ButtonSaveAsDraft
            btnCloseUser.Text = Resources.Caption.ButtonClose
            btnSubmit.Text = Resources.Caption.ButtonSubmit
            btnHelp.Text = Resources.Caption.ButtonHelp

            If btnSubmit IsNot Nothing Then btnSubmit.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnSubmit, Nothing) + ";")

            rfvUserName.ErrorMessage = Resources.NCTSMessage.UserNameRequired
            rfvEmail.ErrorMessage = Resources.NCTSMessage.EmailRequired
            revEmail.ErrorMessage = Resources.NCTSMessage.InvalidEmail
            revEmailAuthentication.ErrorMessage = Resources.NCTSMessage.InvalidEmail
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
        Dim lstUserGroup As New List(Of NCTS.UserGroup)
        Dim lstUserBroker As New List(Of NCTS.UserBroker)

        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim cexActiveFrom As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveFrom"), AjaxControlToolkit.CalendarExtender)
        Dim cexActiveUntil As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveUntil"), AjaxControlToolkit.CalendarExtender)
        Dim cexEffectiveDate As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexEffectiveDate"), AjaxControlToolkit.CalendarExtender)
        Dim ddlReadDivOption As DropDownList = CType(frmUser.FindControl("ddlReadDivOption"), DropDownList)
        Dim ddlWriteDivOption As DropDownList = CType(frmUser.FindControl("ddlWriteDivOption"), DropDownList)

        cexEffectiveDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
        cexActiveFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
        cexActiveUntil.Format = GeneralManager.GetDateTimeEntryFormatConfig

        If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT

            Dim objUser As NCTS = CType(frmUser.DataItem(), NCTS)

            lstUserGroup = objUser.UserGroupList
            lstUserBroker = objUser.UserBrokerList

            Dim txtReadDivOption As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivOption"), HiddenField)
            If txtReadDivOption.Value <> "" Then
                If Not ddlReadDivOption.Items.FindByValue(txtReadDivOption.Value) Is Nothing Then
                    ddlReadDivOption.SelectedValue = txtReadDivOption.Value
                    ddlReadDivOption_SelectedIndexChanged(ddlReadDivOption, Nothing)
                Else
                    ddlReadDivOption_SelectedIndexChanged(ddlReadDivOption, Nothing)
                End If
            Else
                ddlReadDivOption_SelectedIndexChanged(ddlReadDivOption, Nothing)
            End If

            Dim txtWriteDivOption As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivOption"), HiddenField)
            If txtWriteDivOption.Value <> "" Then
                If Not ddlWriteDivOption.Items.FindByValue(txtWriteDivOption.Value) Is Nothing Then
                    ddlWriteDivOption.SelectedValue = txtWriteDivOption.Value
                    ddlWriteDivOption_SelectedIndexChanged(ddlWriteDivOption, Nothing)
                Else
                    ddlWriteDivOption_SelectedIndexChanged(ddlWriteDivOption, Nothing)
                End If
            Else
                ddlWriteDivOption_SelectedIndexChanged(ddlWriteDivOption, Nothing)
            End If

            Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)


            Dim txtBroker_hidden As HiddenField = CType(frmUser.FindControl("trBroker").FindControl("txtBroker_hidden"), HiddenField)
            If (objUser.UserBrokerList.Count > 0) Then
                txtBroker_hidden.Value = objUser.UserBrokerList(0).ID.ToString()
            Else
                txtBroker_hidden.Value = "0"
            End If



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

            lstUserGroup = New List(Of NCTS.UserGroup)()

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

            Dim txtReadDivOption As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivOption"), HiddenField)
            Dim txtWriteDivOption As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivOption"), HiddenField)
            Dim txtBroker_hidden As HiddenField = CType(frmUser.FindControl("trBroker").FindControl("txtBroker_hidden"), HiddenField)

            txtBroker_hidden.Value = "0"
            txtReadDivOption.Value = ""
            txtWriteDivOption.Value = ""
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
        ViewState("UserGroupDetail") = lstUserGroup
        ShowHideAdditionalColumn()
        Call RefreshDetail()
        Call gvwUserGroupSelected_Bind()
        Call gvwUserGroup_Bind()
        Call ddlDivisionAccessSelectOption_Bind()
        Call gvwDivisionAccess_Bind()
        Call ddlBroker_Bind()

    End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

    Protected Sub frmUser_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUser.ItemInserting

        Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim ddlEmployeeLocation As DropDownList = CType(frmUser.FindControl("ddlEmployeeLocation"), DropDownList)
        Dim objMessage As MessageObject = New MessageObject()

        If GetUserGroups().Count() < 1 Then
            ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.NCTSMessage.UserGroupRequired, "Please select User Group information"), "W")
            e.Cancel = True
        End If


        RetrieveSelectedDivision()
        If Not (ValidateDivisionAccess()) Then
            Exit Sub
        End If

        Dim txtReadDivCode As HiddenField = CType(frmUser.FindControl("txtReadDivCode"), HiddenField)
        Dim txtWriteDivCode As HiddenField = CType(frmUser.FindControl("txtWriteDivCode"), HiddenField)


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

        e.Values("Employee_Location") = ddlEmployeeLocation.SelectedValue


        e.Values("UserGroupList") = GetUserGroups()

        e.Values("Read_Division_Code") = txtReadDivCode.Value
        e.Values("Write_Division_Code") = txtWriteDivCode.Value

        Dim lstCopyUser As DropDownList = CType(frmUser.FindControl("lstCopyUser"), DropDownList)

        'If lstCopyUser.SelectedValue <> "" Then
        '  Dim objCopyUser As NCTS = NCTSManager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
        '  e.Values("UserGroupList") = objCopyUser.UserGroupList
        'End If


    End Sub

    Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUser.ItemUpdating

        Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim ddlEmployeeLocation As DropDownList = CType(frmUser.FindControl("ddlEmployeeLocation"), DropDownList)

        RetrieveSelectedDivision()
        If Not (ValidateDivisionAccess()) Then
            Exit Sub
        End If

        Dim txtReadDivCode As HiddenField = CType(frmUser.FindControl("txtReadDivCode"), HiddenField)
        Dim txtWriteDivCode As HiddenField = CType(frmUser.FindControl("txtWriteDivCode"), HiddenField)


        txtSaveNew.Value = e.CommandArgument

        e.NewValues("Action") = "UPDATE"
        e.NewValues("Status") = lstStatusCode.SelectedValue
        e.NewValues("System_Code") = Request.QueryString("t")
        If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
            e.NewValues("Source_Table_Type") = GeneralManager.GetTemporaryTable
        Else
            e.NewValues("Source_Table_Type") = ""
        End If

        e.NewValues("Employee_Location") = ddlEmployeeLocation.SelectedValue

        e.NewValues("Read_Division_Code") = txtReadDivCode.Value
        e.NewValues("Write_Division_Code") = txtWriteDivCode.Value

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
        Response.Redirect("NCTSUserEntry.aspx?t=" & Request.QueryString("t"))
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
        Dim objUser As NCTS = New NCTS()
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim dteEffective As Date = Date.Now
        objUser = NCTSManager.GetUser(Request.QueryString("t"), "", txtUserID.Value, objMessage)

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
        'objMessage = NCTSUserManager.UpdateUserStatus(objUser)
        objMessage = NCTSManager.InsertUpdateUser(objUser)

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
        Dim objUser As NCTS = New NCTS()
        Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
        Dim txtLoginUserID As TextBox = CType(frmUser.FindControl("txtLoginUserID"), TextBox)
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
        Dim ddlEmployeeLocation As DropDownList = CType(frmUser.FindControl("ddlEmployeeLocation"), DropDownList)
        Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
        Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("ddlStatus"), DropDownList)
        Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
        Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim dteEffective As Date = Date.Now
        If Request.QueryString("sourceTable") <> GeneralManager.GetTemporaryTable Then
            Dim objUserTemp As NCTS = New NCTS()
            objUserTemp = NCTSManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Value, objMessage)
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
        objUser.Employee_Location = ddlEmployeeLocation.SelectedValue
        objUser.Active_From = txtActiveFrom.Text
        objUser.Active_Until = txtActiveUntil.Text
        objUser.Status = GeneralManager.GetStatusInactive
        objUser.Section_ID = NCTSManager.GetUserObjectProperty().Section_ID
        If txtEffectiveDate.Text <> "" Then
            objUser.Effective_Date = txtEffectiveDate.Text
            objUser.Effective_Time = txtEffectiveTime.Text
        Else
            objUser.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            objUser.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
        End If
        If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        objUser.Request_Remarks = txtRemarks.Text
        objMessage = NCTSManager.DeleteUser(objUser, False)

        If (objMessage.MsgCode = "") Then '--- Check For Error      
            Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

            If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
            If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
                'ApprovalManager.TransferEffectiveUser(True, objMessage)
                ApprovalManager.TransferNCTSUsers(objSystemAccess, "", objMessage)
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
        Dim objUser As NCTS = New NCTS()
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

    Protected Sub btnSubmit_Click()
        If Not IsValid() Then Exit Sub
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
        Dim ddlEmployeeLocation As DropDownList = CType(frmUser.FindControl("ddlEmployeeLocation"), DropDownList)

        Dim pnlReadDivOption As Panel = CType(frmUser.FindControl("pnlReadDivOption"), Panel)
        Dim ddlReadDivOption As DropDownList = CType(frmUser.FindControl("ddlReadDivOption"), DropDownList)
        Dim txtReadDivCode As HiddenField = CType(frmUser.FindControl("txtReadDivCode"), HiddenField)
        Dim txtReadDivOption As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivOption"), HiddenField)

        Dim pnlWriteDivOption As Panel = CType(frmUser.FindControl("pnlWriteDivOption"), Panel)
        Dim ddlWriteDivOption As DropDownList = CType(frmUser.FindControl("ddlWriteDivOption"), DropDownList)
        Dim txtWriteDivCode As HiddenField = CType(frmUser.FindControl("txtWriteDivCode"), HiddenField)
        Dim txtWriteDivOption As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivOption"), HiddenField)
        Dim ddBroker As DropDownList = CType(frmUser.FindControl("trBroker").FindControl("ddBroker"), DropDownList)


        Dim objUser As NCTS = New NCTS()
        Dim revRemarks As RegularExpressionValidator = CType(frmUser.FindControl("revRemarks"), RegularExpressionValidator)

        Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)
        If cvEffectiveDate.IsValid = False Then
            Exit Sub
        End If

        If revRemarks.IsValid = False Then
            Exit Sub
        End If

        If GetUserGroups().Count() < 1 Then
            ShowPopupMessage(IIf(GeneralManager.GetIsMultiLanguageStatusConfig, Resources.NCTSMessage.UserGroupRequired, "Please select User Group information"), "W")
            Exit Sub
        End If

        RetrieveSelectedDivision()
        If Not (ValidateDivisionAccess()) Then
            Exit Sub
        End If

        If (IsRequireBrokerAssignment_Check()) Then
            If (ddBroker.SelectedValue = "0") Then
                ShowPopupMessage("Please select Broker", "W")
                Exit Sub
            Else
                Dim bk As New NCTS.UserBroker
                bk.ID = ddBroker.SelectedValue

                objUser.UserBrokerList.Add(bk)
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
            objUser.Active_From = txtActiveFrom.Text
            objUser.Active_Until = txtActiveUntil.Text
            objUser.Status = lstStatusCode.SelectedValue
            objUser.Employee_Location = ddlEmployeeLocation.SelectedValue
            objUser.Read_Division_Option = txtReadDivOption.Value
            objUser.Read_Division_Code = txtReadDivCode.Value
            objUser.Write_Division_Option = txtWriteDivOption.Value
            objUser.Write_Division_Code = txtWriteDivCode.Value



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

            objMessage = NCTSManager.SubmitUser(objUser)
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
        Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=NCTS_APPROVALFORM" & "&t=" & Request.QueryString("t") & "&para1=" & txtUserID.Value & "&para2=" & txtRequestID.Text & "&para3=" & strPreviousRequestID & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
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
            Response.Redirect("NCTSUserBrowse.aspx?t=" & Request.QueryString("t"))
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
        Dim strTransType As String = String.Empty
        If Request.QueryString("type") IsNot Nothing Then
            strTransType = "&type=" & Request.QueryString("type")
        End If
        Response.Redirect("NCTSUserEntry.aspx?id=" & txtUserID.Value & "&t=" & Request.QueryString("t") & "&sourceTable=" & rStrSourceTable & strTransType)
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

        Dim gvwDivisionAccess As GridView = CType(frmUser.FindControl("trDivisionAccess").FindControl("gvwDivisionAccess"), GridView)
        gvwDivisionAccess.Enabled = rBlnValue

        For i = 0 To gvwDivisionAccess.Rows.Count - 1

            Dim ddlDivisionAccess As DropDownList = CType(gvwDivisionAccess.Rows(i).Cells(1).FindControl("ddlDivisionAccess"), DropDownList)

            ddlDivisionAccess.Enabled = rBlnValue
            ddlDivisionAccess.CssClass = IIf(ddlDivisionAccess.Enabled, "cssDropdownMandatory", "cssButtonAutoDisabled cssDropdownMandatory")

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
        Dim objUser As NCTS = Nothing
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
        Dim ddlEmployeeLocation As DropDownList = CType(frmUser.FindControl("ddlEmployeeLocation"), DropDownList)

        Dim lblUserNameValueChanged As Label = CType(frmUser.FindControl("lblUserNameValueChanged"), Label)
        Dim lblEmailValueChanged As Label = CType(frmUser.FindControl("lblEmailValueChanged"), Label)
        Dim lblEmailAuthenticationValueChanged As Label = CType(frmUser.FindControl("lblEmailAuthenticationValueChanged"), Label)
        Dim lblReplacementEmailValueChanged As Label = CType(frmUser.FindControl("lblReplacementEmailValueChanged"), Label)

        Dim lblActiveFromValueChanged As Label = CType(frmUser.FindControl("lblActiveFromValueChanged"), Label)
        Dim lblActiveUntilValueChanged As Label = CType(frmUser.FindControl("lblActiveUntilValueChanged"), Label)
        Dim lblStatusValueChanged As Label = CType(frmUser.FindControl("lblStatusValueChanged"), Label)
        Dim lblEmployeeIDValueChanged As Label = CType(frmUser.FindControl("lblEmployeeIDValueChanged"), Label)
        Dim lblEffectiveDateValueChanged As Label = CType(frmUser.FindControl("lblEffectiveDateValueChanged"), Label)
        Dim lblEmployeeLocationValueChanged As Label = CType(frmUser.FindControl("lblEmployeeLocationValueChanged"), Label)

        Dim objApproval As Approval
        objUser = NCTSManager.GetUser(Request.QueryString("t"), "", txtUserID.Value, objMessage)
        objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Value, objMessage)
        If objUser IsNot Nothing Then
            If Not objApproval Is Nothing Then
                If objApproval.Request_Type = GeneralManager.GetRequestNew Then
                    lblUserNameValueChanged.CssClass = "cssLabelOK"
                    lblEmailValueChanged.CssClass = "cssLabelOK"
                    lblEmailAuthenticationValueChanged.CssClass = "cssLabelOK"
                    lblReplacementEmailValueChanged.CssClass = "cssLabelOK"
                    lblEmployeeLocationValueChanged.CssClass = "cssLabelOK"
                    lblStatusValueChanged.CssClass = "cssLabelOK"
                    lblActiveFromValueChanged.CssClass = "cssLabelOK"
                    lblActiveUntilValueChanged.CssClass = "cssLabelOK"
                    lblEmployeeIDValueChanged.CssClass = "cssLabelOK"
                Else
                    lblUserNameValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.User_Name
                    lblEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Email
                    lblEmailAuthenticationValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Email_Authentication
                    lblReplacementEmailValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.ReplacementEmail
                    If lstStatusCode.Items.FindByValue(objUser.Status) Is Nothing Then
                        lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
                    Else
                        lblStatusValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & lstStatusCode.Items.FindByValue(objUser.Status).Text
                    End If
                    lblActiveFromValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Active_From
                    lblActiveUntilValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Active_Until
                    lblEmployeeIDValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & objUser.Employee_ID

                    If ddlEmployeeLocation.Items.FindByValue(objUser.Employee_Location) Is Nothing Then
                        lblEmployeeLocationValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
                    Else
                        lblEmployeeLocationValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue & ddlEmployeeLocation.Items.FindByValue(objUser.Employee_Location).Text
                    End If
                End If
            End If

            lblUserNameValueChanged.Visible = objUser.User_Name <> txtUserName.Text
            lblEmailValueChanged.Visible = objUser.Email <> txtEmail.Text
            lblEmailAuthenticationValueChanged.Visible = objUser.Email_Authentication <> txtEmailAuthentication.Text
            lblReplacementEmailValueChanged.Visible = objUser.ReplacementEmail <> txtReplacementEmail.Text
            lblStatusValueChanged.Visible = objUser.Status <> lstStatusCode.SelectedValue
            lblActiveFromValueChanged.Visible = objUser.Active_From <> txtActiveFrom.Text
            lblActiveUntilValueChanged.Visible = objUser.Active_Until <> txtActiveUntil.Text
            lblEmployeeIDValueChanged.Visible = txtEmployeeID.Text <> objUser.Employee_ID
            lblEffectiveDateValueChanged.Visible = txtEffectiveDate.Text <> "" Or txtEffectiveTime.Text <> ""
            lblEmployeeLocationValueChanged.Visible = objUser.Employee_Location <> ddlEmployeeLocation.SelectedValue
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
            lblEmployeeLocationValueChanged.Visible = ddlEmployeeLocation.SelectedValue <> ""

            If objApproval.Request_Type = GeneralManager.GetRequestNew Then
                lblUserNameValueChanged.CssClass = "cssLabelOK"
                lblEmailValueChanged.CssClass = "cssLabelOK"
                lblEmailAuthenticationValueChanged.CssClass = "cssLabelOK"
                lblReplacementEmailValueChanged.CssClass = "cssLabelOK"
                lblEmployeeLocationValueChanged.CssClass = "cssLabelOK"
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
        Dim ddlEmployeeLocation As DropDownList = CType(frmUser.FindControl("ddlEmployeeLocation"), DropDownList)

        Dim objCopyUser As NCTS = NCTSManager.GetUser(Request.QueryString("t"), "", lstCopyUser.SelectedValue, objMessage)
        If objCopyUser IsNot Nothing Then
            ddlEmployeeLocation.SelectedIndex = ddlEmployeeLocation.Items.IndexOf(ddlEmployeeLocation.Items.FindByValue(objCopyUser.Employee_Location))

            objCopyUser.UserGroupList.Add(New NCTS.UserGroup())
            ViewState("UserGroupDetail") = objCopyUser.UserGroupList

            RefreshDetail()
        End If

    End Sub

    Private Sub ShowHideAdditionalColumn()

        Dim objMessage As MessageObject = New MessageObject()
        Dim strSystemCode = Request.QueryString("t")


        Dim objOptionalField As NCTS = NCTSManager.GetOptionalFieldStatus(strSystemCode, objMessage)

        Dim pnlEmailAuthentication As Panel = CType(frmUser.FindControl("pnlEmailAuthentication"), Panel)
        pnlEmailAuthentication.Visible = objOptionalField.Email_Authentication_Exists

        Dim pnlReadDivOption As Panel = CType(frmUser.FindControl("pnlReadDivOption"), Panel)
        Dim rfvReadDivOption As RequiredFieldValidator = CType(frmUser.FindControl("rfvReadDivOption"), RequiredFieldValidator)

        Dim cblReadDiv As CheckBoxList = CType(frmUser.FindControl("cblReadDiv"), CheckBoxList)
        Dim lstReadDiv As List(Of NCTS.Division) = New List(Of NCTS.Division)


        Dim ddlReadDivOption As DropDownList = CType(frmUser.FindControl("ddlReadDivOption"), DropDownList)

        lstReadDiv = NCTSManager.GetMasterDivision(Request.QueryString("t"), "", "A", objMessage, "")
        cblReadDiv.DataSource = lstReadDiv
        cblReadDiv.DataTextField = "Name"
        cblReadDiv.DataValueField = "ID"
        cblReadDiv.DataBind()

        Dim gvwDivisionAccess As GridView = frmUser.FindControl("trDivisionAccess").FindControl("gvwDivisionAccess")
        gvwDivisionAccess.DataSource = lstReadDiv
        gvwDivisionAccess.DataBind()

        Dim txtReadDivOption As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivOption"), HiddenField)

        If txtReadDivOption.Value = "P" Then
            Dim txtReadDivCode As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivCode"), HiddenField)
            Dim arrSellerCode As String() = txtReadDivCode.Value.Split("||")
            For Each objReadDiv As ListItem In cblReadDiv.Items
                If arrSellerCode.Contains(objReadDiv.Value) Then
                    objReadDiv.Selected = True
                End If
            Next
        End If




        Dim pnlWriteDivOption As Panel = CType(frmUser.FindControl("pnlWriteDivOption"), Panel)
        Dim rfvWriteDivOption As RequiredFieldValidator = CType(frmUser.FindControl("rfvWriteDivOption"), RequiredFieldValidator)

        Dim cblWriteDiv As CheckBoxList = CType(frmUser.FindControl("cblWriteDiv"), CheckBoxList)
        Dim lstWriteDiv As List(Of NCTS.Division) = New List(Of NCTS.Division)


        Dim ddlWriteDivOption As DropDownList = CType(frmUser.FindControl("ddlWriteDivOption"), DropDownList)

        lstWriteDiv = NCTSManager.GetMasterDivision(Request.QueryString("t"), "", "A", objMessage, "")
        cblWriteDiv.DataSource = lstWriteDiv
        cblWriteDiv.DataTextField = "Name"
        cblWriteDiv.DataValueField = "ID"
        cblWriteDiv.DataBind()


        Dim txtWriteDivOption As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivOption"), HiddenField)

        If txtWriteDivOption.Value = "P" Then
            Dim txtWriteDivCode As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivCode"), HiddenField)
            Dim arrSellerCode As String() = txtWriteDivCode.Value.Split("||")
            For Each objWriteDiv As ListItem In cblWriteDiv.Items
                If arrSellerCode.Contains(objWriteDiv.Value) Then
                    objWriteDiv.Selected = True
                End If
            Next
        End If
    End Sub

    Private Sub SaveInitialData()
        'For change validation
        If Not IsPostBack Then

            Dim objUser As NCTS = CType(frmUser.DataItem(), NCTS)
            Dim coll As New NameValueCollection
            coll.Add("User_Name", DataBinder.Eval(frmUser.DataItem, "User_Name"))
            coll.Add("Email", DataBinder.Eval(frmUser.DataItem, "Email"))
            coll.Add("Email_Authentication", DataBinder.Eval(frmUser.DataItem, "Email_Authentication"))
            coll.Add("Employee_Location", DataBinder.Eval(frmUser.DataItem, "Employee_Location"))
            coll.Add("Request_Remarks", DataBinder.Eval(frmUser.DataItem, "Request_Remarks"))
            coll.Add("Active_From", DataBinder.Eval(frmUser.DataItem, "Active_From"))
            coll.Add("Active_Until", DataBinder.Eval(frmUser.DataItem, "Active_Until"))
            coll.Add("Effective_Date", DataBinder.Eval(frmUser.DataItem, "Effective_Date"))
            coll.Add("Effective_Time", DataBinder.Eval(frmUser.DataItem, "Effective_Time"))
            coll.Add("Read_Division_Option", DataBinder.Eval(frmUser.DataItem, "Read_Division_Option"))
            coll.Add("Read_Division_Code", DataBinder.Eval(frmUser.DataItem, "Read_Division_Code"))
            coll.Add("Write_Division_Option", DataBinder.Eval(frmUser.DataItem, "Write_Division_Option"))
            coll.Add("Write_Division_Code", DataBinder.Eval(frmUser.DataItem, "Write_Division_Code"))

            coll.Add("User_Role", String.Empty)
            If objUser IsNot Nothing Then
                coll.Add("User_Role", String.Join(",", (From obj As NCTS.UserGroup In objUser.UserGroupList Select obj.Code).ToList()))
                coll.Add("Read_Division", String.Join(",", (From obj As NCTS.Division In objUser.ReadDivisionList Select obj.ID).ToList()))
                coll.Add("Write_Division", String.Join(",", (From obj As NCTS.Division In objUser.WriteDivisionList Select obj.ID).ToList()))
                If (objUser.UserBrokerList.Count > 0) Then
                    coll.Add("User_Broker", objUser.UserBrokerList(0).ID.ToString())
                Else
                    coll.Add("User_Broker", "0")
                End If

            Else
                coll.Add("User_Role", String.Empty)
                coll.Add("Read_Division", String.Empty)
                coll.Add("Write_Division", String.Empty)
                coll.Add("User_Broker", "0")
            End If
            OldData = coll
        End If
    End Sub

    Private Function CheckDataChanged(ByRef rObjMessage As MessageObject) As Boolean
        Dim blnChangedData As Boolean = False
        Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
        Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
        Dim txtEmailAuthentication As TextBox = CType(frmUser.FindControl("txtEmailAuthentication"), TextBox)
        Dim txtReplacementEmail As TextBox = CType(frmUser.FindControl("txtReplacementEmail"), TextBox)
        Dim ddlEmployeeLocation As DropDownList = CType(frmUser.FindControl("ddlEmployeeLocation"), DropDownList)
        Dim txtActiveFrom As TextBox = CType(frmUser.FindControl("txtActiveFrom"), TextBox)
        Dim txtActiveUntil As TextBox = CType(frmUser.FindControl("txtActiveUntil"), TextBox)
        Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
        Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
        Dim txtRemarks As TextBox = CType(frmUser.FindControl("txtRemarks"), TextBox)
        Dim txtReadDivOption As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivOption"), HiddenField)
        Dim txtWriteDivOption As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivOption"), HiddenField)

        Dim txtReadDivCode As HiddenField = CType(frmUser.FindControl("txtReadDivCode"), HiddenField)

        Dim txtWriteDivCode As HiddenField = CType(frmUser.FindControl("txtWriteDivCode"), HiddenField)

        Dim ddBroker As DropDownList = CType(frmUser.FindControl("trBroker").FindControl("ddBroker"), DropDownList)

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
            String.Compare(OldData("ReplacementEmail"), txtReplacementEmail.Text, True) <> 0 Or
           String.Compare(OldData("Employee_Location"), ddlEmployeeLocation.SelectedValue, True) <> 0 Or
           String.Compare(OldData("Request_Remarks"), txtRemarks.Text, True) <> 0 Or
               String.Compare(OldData("User_Broker"), ddBroker.SelectedValue, True) <> 0 Or
           String.Compare(OldData("Read_Division_Option"), txtReadDivOption.Value, True) <> 0 Or
           String.Compare(OldData("Read_Division_Code"), txtReadDivCode.Value, True) <> 0 Or
          String.Compare(OldData("Write_Division_Option"), txtWriteDivOption.Value, True) <> 0 Or
           String.Compare(OldData("Write_Division_Code"), txtWriteDivCode.Value, True) <> 0 Then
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
                        For Each obj As NCTS.UserGroup In GetUserGroups()
                            If oldUserRole.IndexOf(obj.Code) = -1 Then
                                blnChangedData = True
                                Exit For
                            End If
                        Next
                    End If
                End If
                ''end of role checking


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

    Private Sub RetrieveSelectedDivision()
        Dim ddlReadDivOption As DropDownList = CType(frmUser.FindControl("ddlReadDivOption"), DropDownList)

        Dim cblReadDiv As CheckBoxList = CType(frmUser.FindControl("trReadDivCode").FindControl("cblReadDiv"), CheckBoxList)

        Dim txtReadDivOption As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivOption"), HiddenField)
        Dim txtWriteDivOption As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivOption"), HiddenField)

        Dim txtReadDivCode As HiddenField = CType(frmUser.FindControl("txtReadDivCode"), HiddenField)
        Dim txtWriteDivCode As HiddenField = CType(frmUser.FindControl("txtWriteDivCode"), HiddenField)
        txtReadDivCode.Value = ""
        txtWriteDivCode.Value = ""

        Dim gvw As GridView = frmUser.FindControl("trDivisionAccess").FindControl("gvwDivisionAccess")
        Dim ddlDivisionAccessSelectOption As DropDownList = CType(frmUser.FindControl("trDivisionAccess").FindControl("ddlDivisionAccessSelectOption"), DropDownList)

        If (ddlDivisionAccessSelectOption.SelectedValue = "V") Then
            txtReadDivOption.Value = "F"
            txtWriteDivOption.Value = ""
        ElseIf (ddlDivisionAccessSelectOption.SelectedValue = "F") Then
            txtReadDivOption.Value = "F"
            txtWriteDivOption.Value = "F"
        Else
            txtReadDivOption.Value = ""
            txtWriteDivOption.Value = ""

            For i = 0 To gvw.Rows.Count - 1

                Dim ddlDivisionAccess As DropDownList = CType(gvw.Rows(i).Cells(1).FindControl("ddlDivisionAccess"), DropDownList)
                Dim txtID_gvwDivisionAccess As HiddenField = CType(gvw.Rows(i).Cells(0).FindControl("txtID_gvwDivisionAccess"), HiddenField)


                If ddlDivisionAccess.SelectedValue = "V" Then
                    txtReadDivOption.Value = "P"
                    If txtReadDivCode.Value = "" Then
                        txtReadDivCode.Value = txtID_gvwDivisionAccess.Value
                    Else
                        txtReadDivCode.Value = txtReadDivCode.Value + "||" + txtID_gvwDivisionAccess.Value
                    End If

                ElseIf ddlDivisionAccess.SelectedValue = "F" Then

                    txtWriteDivOption.Value = "P"
                    txtReadDivOption.Value = "P"

                    If txtReadDivCode.Value = "" Then
                        txtReadDivCode.Value = txtID_gvwDivisionAccess.Value
                    Else
                        txtReadDivCode.Value = txtReadDivCode.Value + "||" + txtID_gvwDivisionAccess.Value
                    End If

                    If txtWriteDivCode.Value = "" Then
                        txtWriteDivCode.Value = txtID_gvwDivisionAccess.Value
                    Else
                        txtWriteDivCode.Value = txtWriteDivCode.Value + "||" + txtID_gvwDivisionAccess.Value
                    End If


                End If
            Next
        End If



    End Sub

    Private Function ValidateDivisionAccess() As Boolean

        Dim txtReadDivCode As HiddenField = CType(frmUser.FindControl("txtReadDivCode"), HiddenField)
        Dim txtWriteDivCode As HiddenField = CType(frmUser.FindControl("txtWriteDivCode"), HiddenField)
        Dim txtReadDivOption As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivOption"), HiddenField)
        Dim txtWriteDivOption As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivOption"), HiddenField)

        If (txtReadDivOption.Value = "P" And txtReadDivCode.Value = "" And txtWriteDivOption.Value = "P" And txtWriteDivCode.Value = "") Then
            ShowPopupMessage("Please complete the division access", "W")
            Return False
        End If
        'If (txtWriteDivOption.Value = "P" And txtWriteDivCode.Value = "") Then
        '    ShowPopupMessage("Please complete the division access", "W")
        '    Return False
        'End If

        Return True
    End Function

    Private Sub SetAutoCompleteData()

        Dim ucBrokerCard = CType(frmUser.FindControl("trBroker").FindControl("ucBrokerCard"), Card)

        Dim objMsg As New MessageObject
        Dim ds As New DataSet

        ds = NCTSManager.GetBroker(Request.QueryString("t"))
        Dim dt2 = ds.Tables(0)
        dt2.Columns(0).ColumnName = "value"
        dt2.Columns(1).ColumnName = "label"


        ucBrokerCard.Data_Source = dt2
        ucBrokerCard.VCE_PopupPosition = AjaxControlToolkit.ValidatorCalloutPosition.TopRight
        ucBrokerCard.Card_Type = "BrokerCard"
        ucBrokerCard.Card_Value = "BrokerCard"

        Dim tr = CType(frmUser.FindControl("trBroker").FindControl("ucBrokerCard").FindControl("cdDateRow"), HtmlControl)
        tr.Visible = False
    End Sub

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
                Dim objUser As NCTS
                Dim objMessage As MessageObject = Nothing
                Dim txtUserID As HiddenField = CType(frmUser.FindControl("txtUserID"), HiddenField)
                objUser = NCTSManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Value, objMessage)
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

        Dim objList As List(Of NCTS.UserGroup) = ViewState("UserGroupDetail")

        If (objList IsNot Nothing) Then
            For Each g As NCTS.UserGroup In objList

                If (txtCode_gvwUserGroup.Value = g.Code) Then
                    'e.Row.Visible = False
                    e.Row.Enabled = False
                    CType(e.Row.Cells(0).FindControl("chkSelect"), CheckBox).Checked = True

                End If

            Next
        End If



    End Sub

    Protected Sub gvwDivisionAccess_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim ddlDivisionAccessSelectOption As DropDownList = CType(frmUser.FindControl("ddlDivisionAccessSelectOption"), DropDownList)
        Dim ddlDivisionAccess As DropDownList = CType(e.Row.Cells(1).FindControl("ddlDivisionAccess"), DropDownList)
        If (ddlDivisionAccessSelectOption.Enabled = True) Then
            ddlDivisionAccess.Enabled = True
            ddlDivisionAccess.CssClass = "cssDropdownMandatory"
        Else
            ddlDivisionAccess.Enabled = False
            ddlDivisionAccess.CssClass = "cssButtonAutoDisabled cssDropdownMandatory"
        End If



    End Sub
    Protected Sub btnUserGroupOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim objList As New List(Of NCTS.UserGroup)
        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")


        For i = 0 To gvw.Rows.Count - 1

            Dim chkSelect As CheckBox = CType(gvw.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim txtCode_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtCode_gvwUserGroup"), HiddenField)
            Dim txtDescription_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtDescription_gvwUserGroup"), HiddenField)
            Dim txtRemark_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtRemark_gvwUserGroup"), HiddenField)
            Dim txtIsRequireBrokerAssignment_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtIsRequireBrokerAssignment_gvwUserGroup"), HiddenField)

            If chkSelect.Checked = True Then

                Dim objGrp As New NCTS.UserGroup

                objGrp.Code = txtCode_gvwUserGroup.Value
                objGrp.Description = txtDescription_gvwUserGroup.Value
                objGrp.Remark = txtRemark_gvwUserGroup.Value
                objGrp.Active_From = ""
                objGrp.Active_Until = ""
                objGrp.IsRequireBrokerAssignment = txtIsRequireBrokerAssignment_gvwUserGroup.Value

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

        Dim tr = CType(frmUser.FindControl("trBroker"), HtmlControl)
        tr.Visible = False

        If (IsRequireBrokerAssignment_Check()) Then
            tr.Visible = True
        Else
            tr.Visible = False
        End If

    End Sub

    Protected Function IsRequireBrokerAssignment_Check() As Boolean


        Dim gvwUserGroupSelected As GridView = CType(frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected"), GridView)


        For i = 0 To gvwUserGroupSelected.Rows.Count - 1

            Dim txtIsRequireBrokerAssignment_gvwUserGroupSelected As HiddenField = CType(gvwUserGroupSelected.Rows(i).Cells(0).FindControl("txtIsRequireBrokerAssignment_gvwUserGroupSelected"), HiddenField)

            If (txtIsRequireBrokerAssignment_gvwUserGroupSelected.Value = "Y") Then
                Return True
            End If



        Next

        Return False
    End Function

    Protected Sub gvwUserGroup_Bind()
        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")
        gvw.DataBind()
    End Sub

    Protected Sub ddlDivisionAccessSelectOption_Bind()

        Dim txtReadDivOption As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivOption"), HiddenField)
        Dim txtWriteDivOption As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivOption"), HiddenField)
        Dim ddlDivisionAccessSelectOption As DropDownList = CType(frmUser.FindControl("trDivisionAccess").FindControl("ddlDivisionAccessSelectOption"), DropDownList)

        If (txtWriteDivOption.Value = "F" And txtReadDivOption.Value = "F") Then
            ddlDivisionAccessSelectOption.SelectedValue = "F"
        ElseIf (txtReadDivOption.Value = "F" And txtWriteDivOption.Value = "") Then
            ddlDivisionAccessSelectOption.SelectedValue = "V"
        Else
            ddlDivisionAccessSelectOption.SelectedValue = "N"
        End If

    End Sub

    Protected Sub ddlBroker_Bind()

        Dim ddBroker As DropDownList = CType(frmUser.FindControl("trBroker").FindControl("ddBroker"), DropDownList)
        Dim txtBroker_hidden As HiddenField = CType(frmUser.FindControl("trBroker").FindControl("txtBroker_hidden"), HiddenField)

        ddBroker.SelectedValue = txtBroker_hidden.Value

    End Sub

    Protected Sub gvwDivisionAccess_Bind()

        Dim ddlDivisionAccessSelectOption As DropDownList = CType(frmUser.FindControl("trDivisionAccess").FindControl("ddlDivisionAccessSelectOption"), DropDownList)
        Dim gvw As GridView = frmUser.FindControl("trDivisionAccess").FindControl("gvwDivisionAccess")
        Dim txtReadDivOption As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivOption"), HiddenField)
        Dim txtWriteDivOption As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivOption"), HiddenField)



        If (ddlDivisionAccessSelectOption.SelectedValue = "F" Or ddlDivisionAccessSelectOption.SelectedValue = "V") Then

            For i = 0 To gvw.Rows.Count - 1

                Dim ddlDivisionAccess As DropDownList = CType(gvw.Rows(i).Cells(1).FindControl("ddlDivisionAccess"), DropDownList)
                ddlDivisionAccess.SelectedValue = ddlDivisionAccessSelectOption.SelectedValue
            Next

        Else
            Dim txtWriteDivCode As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivCode"), HiddenField)
            Dim txtReadDivCode As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivCode"), HiddenField)

            Dim arrWriteDivCode As String() = txtWriteDivCode.Value.Split("||")
            Dim arrReadDivCode As String() = txtReadDivCode.Value.Split("||")

            For i = 0 To gvw.Rows.Count - 1
                Dim ddlDivisionAccess As DropDownList = CType(gvw.Rows(i).Cells(1).FindControl("ddlDivisionAccess"), DropDownList)
                Dim txtID_gvwDivisionAccess As HiddenField = CType(gvw.Rows(i).Cells(0).FindControl("txtID_gvwDivisionAccess"), HiddenField)
                If arrWriteDivCode.Contains(txtID_gvwDivisionAccess.Value) Or txtWriteDivOption.Value = "F" Then
                    ddlDivisionAccess.SelectedValue = "F"
                ElseIf arrReadDivCode.Contains(txtID_gvwDivisionAccess.Value) Or txtReadDivOption.Value = "F" Then
                    ddlDivisionAccess.SelectedValue = "V"
                End If
            Next

        End If



    End Sub

    Protected Sub btnUserGroupSelectedDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim intRowIndex = CType(CType(sender, Control).NamingContainer, GridViewRow).RowIndex
        'Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroupSelected")

        'Dim txtCode_gvwUserGroupSelected As HiddenField = CType(gvw.Rows(intRowIndex).Cells(0).FindControl("txtCode_gvwUserGroupSelected"), HiddenField)

        Dim objList As List(Of NCTS.UserGroup) = ViewState("UserGroupDetail")
        objList.RemoveAt(intRowIndex)


        ViewState("UserGroupDetail") = objList

        Dim gvw As GridView = frmUser.FindControl("trUserGrp").FindControl("gvwUserGroup")


        gvw.DataBind()
        'Dim udp As UpdatePanel = frmUser.FindControl("trUserGrp").FindControl("udpUserGroupGrid")
        'udp.Update()

        Call gvwUserGroupSelected_Bind()
    End Sub


    Protected Sub btnDetailEdit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call RefreshDetail(Val(CType(sender, Button).CommandArgument))
    End Sub

    Protected Sub btnDetailDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

        Dim objList As List(Of NCTS.UserGroup) = ViewState("UserGroupDetail")
        objList.RemoveAt(intRowIndex)

        Call RefreshDetail()
    End Sub

    Protected Sub SaveDetail(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
        Dim ddlUserGroup As DropDownList = CType(rObjRow.FindControl("ddlUserGroup"), DropDownList)
        Dim txtActiveFrom As TextBox = CType(rObjRow.FindControl("txtActiveFrom"), TextBox)
        Dim txtActiveUntil As TextBox = CType(rObjRow.FindControl("txtActiveUntil"), TextBox)

        Dim objList As List(Of NCTS.UserGroup) = ViewState("UserGroupDetail")
        Dim objDetail As NCTS.UserGroup = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

        objDetail.Code = ddlUserGroup.SelectedValue
        objDetail.Description = ddlUserGroup.SelectedItem.Text
        objDetail.Active_From = txtActiveFrom.Text
        objDetail.Active_Until = txtActiveUntil.Text

        If rBlnAddNew Then 'add empty item for new record
            objList.Add(New NCTS.UserGroup())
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
        Dim objItem As NCTS.UserGroup = CType(e.Row.DataItem, NCTS.UserGroup)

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

    End Sub

    Protected Function GetUserGroups() As List(Of NCTS.UserGroup)
        Dim lst As List(Of NCTS.UserGroup) = ViewState("UserGroupDetail")
        'lst = lst.GetRange(0, lst.Count - 1)
        Return lst
    End Function

    Protected Sub rfvUserGroup2_ServerValidate(source As Object, args As ServerValidateEventArgs)
        Dim lst As List(Of NCTS.UserGroup) = ViewState("UserGroupDetail")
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


#Region "Division Option"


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

    Protected Sub ddlReadDivOption_DataBound(sender As Object, e As EventArgs)
        Dim ddlReadDivOption As DropDownList = CType(frmUser.FindControl("ddlReadDivOption"), DropDownList)
        Dim t As String = Request.Params("t")

        If frmUser.CurrentMode = FormViewMode.Insert Then
            If ddlReadDivOption.Items.FindByValue("F") IsNot Nothing Then
                ddlReadDivOption.SelectedValue = "F"
                ddlReadDivOption_SelectedIndexChanged(ddlReadDivOption, Nothing)
            End If

        End If



    End Sub
    Protected Sub ddlDivisionAccess_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim ddlDivisionAccessSelectOption As DropDownList = CType(frmUser.FindControl("trDivisionAccess").FindControl("ddlDivisionAccessSelectOption"), DropDownList)
        ddlDivisionAccessSelectOption.SelectedIndex = 0

    End Sub

    Protected Sub ddlDivisionAccessSelectOption_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim ddl As DropDownList = CType(sender, DropDownList)

        If ddl.SelectedIndex = 0 Then Exit Sub

        Dim gvw As GridView = frmUser.FindControl("trDivisionAccess").FindControl("gvwDivisionAccess")

        For i = 0 To gvw.Rows.Count - 1

            Dim ddlDivisionAccess As DropDownList = CType(gvw.Rows(i).Cells(1).FindControl("ddlDivisionAccess"), DropDownList)
            ddlDivisionAccess.SelectedIndex = ddl.SelectedIndex
        Next
    End Sub

    Protected Sub ddlReadDivOption_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim ddlReadDivOption As DropDownList = CType(sender, DropDownList)
        Dim cblReadDiv As CheckBoxList = CType(frmUser.FindControl("trReadDivCode").FindControl("cblReadDiv"), CheckBoxList)
        Dim txtReadDivOption As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivOption"), HiddenField)
        txtReadDivOption.Value = ddlReadDivOption.SelectedValue
        If ddlReadDivOption.SelectedValue = "P" Then
            cblReadDiv.Visible = True
        Else
            For i As Integer = 0 To cblReadDiv.Items.Count - 1
                Dim cblItem As ListItem = cblReadDiv.Items(i)
                cblItem.Selected = False
            Next
            cblReadDiv.Visible = False
        End If
    End Sub

    Protected Sub cblReadDiv_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim ddlReadDivOption As DropDownList = CType(frmUser.FindControl("trReadDivCode").FindControl("ddlReadDivOption"), DropDownList)
        Dim cblReadDiv As CheckBoxList = CType(sender, CheckBoxList)
        'Dim txtReadDivCode As HiddenField = CType(frmUser.FindControl("trReadDivCode").FindControl("txtReadDivCode"), HiddenField)
        'Dim strReadDiv As String = ""
        'For Each objReadDiv As ListItem In cblReadDiv.Items
        '  If objReadDiv.Selected = True Then
        '    If strReadDiv = "" Then
        '      strReadDiv = objReadDiv.Value
        '    Else
        '      strReadDiv = "||" + objReadDiv.Value
        '    End If
        '  End If
        'Next
        'txtReadDivCode.Value = strReadDiv
    End Sub


    Protected Sub ddlWriteDivOption_DataBound(sender As Object, e As EventArgs)
        Dim ddlWriteDivOption As DropDownList = CType(frmUser.FindControl("ddlWriteDivOption"), DropDownList)
        Dim t As String = Request.Params("t")

        If frmUser.CurrentMode = FormViewMode.Insert Then
            If ddlWriteDivOption.Items.FindByValue("") IsNot Nothing Then
                ddlWriteDivOption.SelectedValue = ""
                ddlWriteDivOption_SelectedIndexChanged(ddlWriteDivOption, Nothing)
            End If
        End If
    End Sub

    Protected Sub ddlWriteDivOption_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim ddlWriteDivOption As DropDownList = CType(sender, DropDownList)
        Dim cblWriteDiv As CheckBoxList = CType(frmUser.FindControl("trWriteDivCode").FindControl("cblWriteDiv"), CheckBoxList)
        Dim txtWriteDivOption As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivOption"), HiddenField)
        txtWriteDivOption.Value = ddlWriteDivOption.SelectedValue

        If ddlWriteDivOption.SelectedValue = "P" Then
            cblWriteDiv.Visible = True
        Else
            For i As Integer = 0 To cblWriteDiv.Items.Count - 1
                Dim cblItem As ListItem = cblWriteDiv.Items(i)
                cblItem.Selected = False
            Next
            cblWriteDiv.Visible = False
        End If
    End Sub

    Protected Sub cblWriteDiv_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim ddlWriteDivOption As DropDownList = CType(frmUser.FindControl("trWriteDivCode").FindControl("ddlWriteDivOption"), DropDownList)
        Dim cblWriteDiv As CheckBoxList = CType(sender, CheckBoxList)
        'Dim txtWriteDivCode As HiddenField = CType(frmUser.FindControl("trWriteDivCode").FindControl("txtWriteDivCode"), HiddenField)
        'Dim strWriteDiv As String = ""
        'For Each objWriteDiv As ListItem In cblWriteDiv.Items
        '  If objWriteDiv.Selected = True Then
        '    If strWriteDiv = "" Then
        '      strWriteDiv = objWriteDiv.Value
        '    Else
        '      strWriteDiv = "||" + objWriteDiv.Value
        '    End If
        '  End If
        'Next
        'txtWriteDivCode.Value = strWriteDiv
    End Sub


#End Region



End Class


