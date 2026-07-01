Imports System.IO

Partial Class UserEntry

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
      If Request.QueryString("id") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
          frmUser.DefaultMode = FormViewMode.Edit
          frmUser.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        frmUser.DefaultMode = FormViewMode.Insert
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
      Dim lblUserID As Label = CType(frmUser.FindControl("lblUserID"), Label)
      Dim lblUserName As Label = CType(frmUser.FindControl("lblUserName"), Label)
      Dim lblEmail As Label = CType(frmUser.FindControl("lblEmail"), Label)
      Dim lblEmployeeID As Label = CType(frmUser.FindControl("lblEmployeeID"), Label)
      Dim lblStatus As Label = CType(frmUser.FindControl("lblStatus"), Label)
      Dim lblActiveFrom As Label = CType(frmUser.FindControl("lblActiveFrom"), Label)
      Dim lblActiveUntil As Label = CType(frmUser.FindControl("lblActiveUntil"), Label)
      Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
      Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)
      Dim btnCloseUser As Button = CType(frmUser.FindControl("btnCloseUser"), Button)
      Dim rfvUserName As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserName"), RequiredFieldValidator)
      Dim rfvEmail As RequiredFieldValidator = CType(frmUser.FindControl("rfvEmail"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
      Dim cvActiveFrom As CustomValidator = CType(frmUser.FindControl("cvActiveFrom"), CustomValidator)
      Dim cvActiveUntil As CustomValidator = CType(frmUser.FindControl("cvActiveUntil"), CustomValidator) 

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenUserEntry
      Page.Title = Resources.Caption.ScreenUserEntry
      lblUserID.Text = Resources.Caption.UserID
      lblUserName.Text = Resources.Caption.UserName
      lblEmail.Text = Resources.Caption.Email
      lblEmployeeID.Text = Resources.Caption.EmployeeID
      lblStatus.Text = Resources.Caption.Status
      lblActiveFrom.Text = Resources.Caption.ActiveFrom
      lblActiveUntil.Text = Resources.Caption.ActiveUntil
      btnSaveUser.Text = Resources.Caption.ButtonSave
      btnSaveNewUser.Text = Resources.Caption.ButtonSaveNew
      btnCloseUser.Text = Resources.Caption.ButtonClose

   
      rfvUserName.ErrorMessage = Resources.Message.UserNameRequired
      rfvEmail.ErrorMessage = Resources.Message.EmailRequired
      revEmail.ErrorMessage = Resources.Message.RegularExpressionValidatorEmail

      cvActiveFrom.ErrorMessage = Resources.Message.ActiveFromFormat
      cvActiveUntil.ErrorMessage = Resources.Message.ActiveUntilFormat

      If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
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
        Dim lblDeleteUserTitle As Label = CType(frmUser.FindControl("lblDeleteUserTitle"), Label)
        Dim lblResetPasswordTitle As Label = CType(frmUser.FindControl("lblResetPasswordTitle"), Label)
        Dim lblResetPasswordDoneTitle As Label = CType(frmUser.FindControl("lblResetPasswordDoneTitle"), Label)
        Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)
        Dim litDeleteUserConfirmation As Literal = CType(frmUser.FindControl("litDeleteUserConfirmation"), Literal)
        Dim litResetPasswordConfirmation As Literal = CType(frmUser.FindControl("litResetPasswordConfirmation"), Literal)
        Dim litResetPasswordDone As Literal = CType(frmUser.FindControl("litResetPasswordDone"), Literal)

        '--- Set Language
        btnDeleteUser.Text = Resources.Caption.ButtonDelete
        btnAddNewUser.Text = Resources.Caption.ButtonAddNew
        btnDeleteUserOK.Text = Resources.Caption.ButtonDelete
        btnDeleteUserCancel.Text = Resources.Caption.ButtonCancel
        btnAuditUser.Text = Resources.Caption.ButtonAudit
        btnPrintUser.Text = Resources.Caption.ButtonPrint
        btnResetPassword.Text = Resources.Caption.ButtonResetPassword
        btnResetPasswordOK.Text = Resources.Caption.ButtonOK
        btnResetPasswordCancel.Text = Resources.Caption.ButtonCancel
        btnResetDoneOK.Text = Resources.Caption.ButtonOK
        lblDeleteUserTitle.Text = Resources.Caption.Confirmation
        lblResetPasswordTitle.Text = Resources.Caption.Confirmation
        lblResetPasswordDoneTitle.Text = Resources.Caption.Information

        'lblUserPassword.Text = Resources.Message.UserPassword
        litDeleteUserConfirmation.Text = Resources.Message.DeleteConfirmation
        litResetPasswordConfirmation.Text = Resources.Message.ResetPasswordConfirmation
        litResetPasswordDone.Text = Resources.Message.ResetPasswordCompletion

      Else '--- NEW

        '--- Control Declarations
        Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
        Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
        Dim lblAuto As Label = CType(frmUser.FindControl("lblAuto"), Label)

        '--- Set Language
        rfvUserID.ErrorMessage = Resources.Message.UserIDRequired
        revUserID.ErrorMessage = Resources.Message.RegularExpressionValidatorURL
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

    Dim cexActiveFrom As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveFrom"), AjaxControlToolkit.CalendarExtender)
    Dim cexActiveUntil As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexActiveUntil"), AjaxControlToolkit.CalendarExtender)

    cexActiveFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexActiveUntil.Format = GeneralManager.GetDateTimeEntryFormatConfig

    If (frmUser.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
      Dim ctrUserGroupBrowse As UserGroupBrowse = CType(frmUser.FindControl("ctrUserGroupBrowse"), UserGroupBrowse)
      Dim ctrUserItemProvider As UserItemProvider = CType(frmUser.FindControl("ctrUserItemProvider"), UserItemProvider)
      Dim ctrUserSectionOwnerBrowse As UserSectionOwnerBrowse = CType(frmUser.FindControl("ctrUserSectionOwnerBrowse"), UserSectionOwnerBrowse)

      ctrUserGroupBrowse.User_ID = txtUserID.Text
      ctrUserItemProvider.User_ID = txtUserID.Text
      ctrUserSectionOwnerBrowse.User_ID = txtUserID.Text
      SetLimitedAdminAccess()
    Else '--- NEW

      '--- Control Declarations
      Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
      Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
      Dim lblAuto As Label = CType(frmUser.FindControl("lblAuto"), Label)
      Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

      '--- Set expression
      revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig

      If (GeneralManager.GetIsAutoNumberUserHeadConfig) Then
        txtUserID.CssClass = "cssTextBoxReadOnly"
        txtUserID.ReadOnly = True
        rfvUserID.Enabled = False
        lblAuto.Visible = True
      End If

    End If

    CheckRestriction_ItemProvider()

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmUser_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUser.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList) 

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Values("Status") = lstStatusCode.SelectedValue

   

  End Sub

  Protected Sub frmUser_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUser.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmUser.FindControl("lstStatusCode"), DropDownList)
    
    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Status") = lstStatusCode.SelectedValue 

     

  End Sub

  Protected Sub frmUser_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmUser.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmUser.FindControl("txtSectionID"), HiddenField)
     
    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("User_ID") = txtUserID.Text
    e.Keys("Section_ID") = txtSectionID.Value
 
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
            If (txtSaveNew.Value = "SaveNew") Then
                Call btnAddNewUser_Click()
            Else
                Response.Redirect("UserEntry.aspx?id=" & e.ReturnValue.ReturnKey)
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
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUser_Click()
      Else
        Call BackToBrowsePage()
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsUser_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUser.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToBrowsePage()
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
    Response.Redirect("UserEntry.aspx")
  End Sub

  Protected Sub btnLockModeUser_Click()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)
    Dim ctrUserGroupBrowse As UserGroupBrowse = CType(frmUser.FindControl("ctrUserGroupBrowse"), UserGroupBrowse)
    Dim ctrUserItemProvider As UserItemProvider = CType(frmUser.FindControl("ctrUserItemProvider"), UserItemProvider)
    Dim ctrUserSectionOwnerBrowse As UserSectionOwnerBrowse = CType(frmUser.FindControl("ctrUserSectionOwnerBrowse"), UserSectionOwnerBrowse)

    If (btnLockModeUser.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewUserButton()
      Call CheckRestriction_EditMode_AuditUserButton()
      Call CheckRestriction_EditMode_PrintUserButton()
      ctrUserGroupBrowse.Lock_Mode = False
      ctrUserItemProvider.Lock_Mode = False
      ctrUserSectionOwnerBrowse.Lock_Mode = False
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveUserButton()
      Call CheckRestriction_EditMode_SaveNewUserButton()
      Call CheckRestriction_EditMode_DeleteUserButton() 
      ctrUserGroupBrowse.Lock_Mode = True
      ctrUserItemProvider.Lock_Mode = True
      ctrUserSectionOwnerBrowse.Lock_Mode = True
    End If

  End Sub

  Protected Sub btnAuditUser_Click()

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    Response.Redirect("UserAudit.aspx?id=" & txtUserID.Text)

  End Sub

  Protected Sub btnResetPassword_Click()

    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim strPassword As String = UserManager.ResetUserPassword(txtUserID.Text, objMessage)

    If (objMessage.MsgCode <> "") Then
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

    '--- From the first modal popup button onclick event open the second modalPopup 
    'Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)
    'lblUserPassword.Text = Replace(Resources.Message.UserPassword, "<Password>", strPassword)

    Dim mpeResetDone As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("mpeResetDone"), AjaxControlToolkit.ModalPopupExtender)
    mpeResetDone.Show()

  End Sub

  Protected Sub btnPrintUser_Click()

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=SAMPLE_REPORT" & "&para1=" & txtUserID.Text & "&para2=','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

    Protected Sub btnAccessRights_Click()
        Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
        Response.Redirect("AccessControlEntry.aspx?id=" & txtUserID.Text & "&t=U")
    End Sub

    Protected Sub txtSelectedUserID_OnValueChanged()

        Dim objMessage As MessageObject = New MessageObject
        Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)

        If Not (String.IsNullOrEmpty(txtSelectedUserID.Value)) Then
            Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
            Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
            Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
            Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)

            Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtSelectedUserID.Value, objMessage)
            If (objEmployee) IsNot Nothing Then
                txtUserID.Text = objEmployee.Employee_ID
                txtEmployeeID.Text = objEmployee.Employee_ID
                txtUserName.Text = objEmployee.Employee_Name
                txtEmail.Text = objEmployee.Email
            End If

        End If


    End Sub

#End Region

#Region "Sub / Function"

    Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("UserBrowse.aspx")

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
    Dim ctrUserGroupBrowse As UserGroupBrowse = CType(frmUser.FindControl("ctrUserGroupBrowse"), UserGroupBrowse)
    Dim ctrUserItemProvider As UserItemProvider = CType(frmUser.FindControl("ctrUserItemProvider"), UserItemProvider)
    Dim ctrUserSectionOwnerBrowse As UserSectionOwnerBrowse = CType(frmUser.FindControl("ctrUserSectionOwnerBrowse"), UserSectionOwnerBrowse)



    btnSaveUser.Visible = rBlnValue
    btnSaveNewUser.Visible = rBlnValue
    btnDeleteUser.Visible = rBlnValue
    btnAddNewUser.Visible = Not rBlnValue
    btnAuditUser.Visible = Not rBlnValue
    btnPrintUser.Visible = Not rBlnValue
    btnCloseUser.Visible = Not rBlnValue
    ctrUserGroupBrowse.Lock_Mode = rBlnValue
    ctrUserItemProvider.Lock_Mode = rBlnValue
    ctrUserSectionOwnerBrowse.Lock_Mode = rBlnValue



    btnSaveUser.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewUser.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteUser.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewUser.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditUser.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintUser.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCloseUser.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeUser.CommandArgument = "View"
      btnLockModeUser.Text = Resources.Caption.ViewMode
      btnLockModeUser.CssClass = "cssButtonMid"
    Else
      btnLockModeUser.CommandArgument = "Edit"
      btnLockModeUser.Text = Resources.Caption.EditMode
      btnLockModeUser.CssClass = "cssButton"
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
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
    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)
    'If Current User is LimitedAdmin, should not be able to edit LimitedAdmin or Admin
    'If Current User is Limited Admin, should not be able to reset password for OtherLimitedAdmin or Admin
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject
    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    If objUser IsNot Nothing Then
      If (UserManager.GetUserGroup(txtUserID.Text, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Or UserManager.GetUserGroup(txtUserID.Text, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing) And btnLockModeUser IsNot Nothing Then
        btnLockModeUser.CssClass = "cssButtonDisabled"
        btnLockModeUser.Enabled = False
        If btnResetPassword IsNot Nothing And txtUserID.Text <> GeneralManager.GetCurrentUserID Then
          btnResetPassword.CssClass = "cssButtonMidDisabled"
          btnResetPassword.Enabled = False
        End If
      End If

    End If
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

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("USHD002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("USHD003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserButton()

    Dim btnLockModeUser As Button = CType(frmUser.FindControl("btnLockModeUser"), Button)

    If (UserManager.GetIsRestrictedAccess("USHD007", True)) Then
      btnLockModeUser.Enabled = False
      btnLockModeUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)

    If (UserManager.GetIsRestrictedAccess("USHD005", True)) Then
      btnSaveUser.Enabled = False
      btnSaveUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewUser As Button = CType(frmUser.FindControl("btnSaveNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("USHD004", True)) Or (UserManager.GetIsRestrictedAccess("USHD005", True)) Then
      btnSaveNewUser.Enabled = False
      btnSaveNewUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserButton()

    Dim btnDeleteUser As Button = CType(frmUser.FindControl("btnDeleteUser"), Button)

    If (UserManager.GetIsRestrictedAccess("USHD006", True)) Then
      btnDeleteUser.Enabled = False
      btnDeleteUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserButton()

    Dim btnAddNewUser As Button = CType(frmUser.FindControl("btnAddNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("USHD004", True)) Then
      btnAddNewUser.Enabled = False
      btnAddNewUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserButton()

    Dim btnAuditUser As Button = CType(frmUser.FindControl("btnAuditUser"), Button)

    If (UserManager.GetIsRestrictedAccess("USHD008", True)) Then
      btnAuditUser.Enabled = False
      btnAuditUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintUserButton()

    Dim btnPrintUser As Button = CType(frmUser.FindControl("btnPrintUser"), Button)

    If (UserManager.GetIsRestrictedAccess("USHD009", True)) Then
      btnPrintUser.Enabled = False
      btnPrintUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_ResetPasswordUserButton()

    Dim btnResetPassword As Button = CType(frmUser.FindControl("btnResetPassword"), Button)

    If (UserManager.GetIsRestrictedAccess("USHD010", True)) Then
      btnResetPassword.Enabled = False
      btnResetPassword.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_UserPasswordAccess()

    Dim lblUserPassword As Label = CType(frmUser.FindControl("lblUserPassword"), Label)

    If (UserManager.GetIsRestrictedAccess("USHD011", True)) Then
      lblUserPassword.Visible = False
    End If

  End Sub



  Private Sub CheckRestriction_ItemProvider()

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim ctrUserItemProvider As UserItemProvider = CType(frmUser.FindControl("ctrUserItemProvider"), UserItemProvider)
    If Not ctrUserItemProvider Is Nothing Then

      'move to User Item provider master page (fransisca 2014-02-28)
      'If (UserManager.GetIsItemProviderGroup(GeneralManager.GetCurrentCompanyCode, "ITEMPROVIDER", txtUserID.Text)) Then
      'ctrUserItemProvider.Visible = True
      'Else
      ctrUserItemProvider.Visible = False
      'End If
    End If
  End Sub
#End Region

End Class

