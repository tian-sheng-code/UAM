Imports System.IO
Imports System.Collections.Generic
Partial Class HDPRoleEntry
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
        frmUserRole.DefaultMode = FormViewMode.Edit
        frmUserRole.DataBind()
        'Else
        'GeneralManager.RedirectToErrorPage()
        'End If
      Else
        frmUserRole.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)
      End If
      If (frmUserRole.DefaultMode = FormViewMode.Edit) And (frmUserRole.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If


    End If

  End Sub

  Private Sub SetHandler()
    If (frmUserRole.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If
  End Sub

  Protected Sub frmUserRole_DataBound() Handles frmUserRole.DataBound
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
      Dim lblPageTitle As Label = CType(frmUserRole.FindControl("lblPageTitle"), Label)
      Dim lblSystemCompanyName As Label = CType(frmUserRole.FindControl("lblSystemCompanyName"), Label)
      Dim revRoleDescLength As RegularExpressionValidator = CType(frmUserRole.FindControl("revRoleDescLength"), RegularExpressionValidator)
      Dim pnlAccessPermission As Panel = CType(frmUserRole.FindControl("pnlAccessPermission"), Panel)
      Dim pnlTechnicianView As Panel = CType(frmUserRole.FindControl("pnlTechnicianView"), Panel)
      Dim pnlCoordinator As Panel = CType(frmUserRole.FindControl("pnlCoordinator"), Panel)

      '--- Set Language
      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.HDPCaption.ScreenMasterRoleBrowse & " > " & objSystemAccess.System_Description & " " & Resources.HDPCaption.ScreenMasterRoleEntry
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName

      Page.Title = objSystemAccess.System_Description & " " & Resources.HDPCaption.ScreenMasterRoleEntry

      revRoleDescLength.ErrorMessage = Resources.HDPMessage.RoleDescriptionMaxLength

      If objSystemAccess.System_Description.Contains("Travel") Then
        pnlAccessPermission.Visible = False
        pnlTechnicianView.Visible = False
        pnlCoordinator.Visible = True
      Else
        pnlAccessPermission.Visible = True
        pnlTechnicianView.Visible = True
        pnlCoordinator.Visible = False
      End If

      If (frmUserRole.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim btnAddNewUserRole As Button = CType(frmUserRole.FindControl("btnAddNewUserRole"), Button)
        Dim btnDeleteUserRoleOK As Button = CType(frmUserRole.FindControl("btnDeleteUserRoleOK"), Button)
        Dim btnDeleteUserRoleCancel As Button = CType(frmUserRole.FindControl("btnDeleteUserRoleCancel"), Button)
        Dim btnAuditUserRole As Button = CType(frmUserRole.FindControl("btnAuditUserRole"), Button)
        Dim btnPrintUserRole As Button = CType(frmUserRole.FindControl("btnPrintUserRole"), Button)
        Dim lblDeleteUserRoleTitle As Label = CType(frmUserRole.FindControl("lblDeleteUserRoleTitle"), Label)
        Dim litDeleteUserRoleConfirmation As Literal = CType(frmUserRole.FindControl("litDeleteUserRoleConfirmation"), Literal)

        '--- Set Language

        btnAddNewUserRole.Text = Resources.Caption.ButtonAddNew
        btnDeleteUserRoleOK.Text = Resources.Caption.ButtonDelete
        btnDeleteUserRoleCancel.Text = Resources.Caption.ButtonCancel
        btnAuditUserRole.Text = Resources.Caption.ButtonAudit
        btnPrintUserRole.Text = Resources.Caption.ButtonPrint

        lblDeleteUserRoleTitle.Text = Resources.Caption.Confirmation
        litDeleteUserRoleConfirmation.Text = Resources.Message.DeleteConfirmation

      Else '--- NEW
        Dim rfvUserRoleID As RequiredFieldValidator = CType(frmUserRole.FindControl("rfvUserRoleID"), RequiredFieldValidator)

        'rfvUserRoleID.ErrorMessage = Resources.Message.UserIDRequired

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

    If (frmUserRole.CurrentMode = FormViewMode.Edit) Then '--- EDIT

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

    If (frmUserRole.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      SetLimitedAdminAccess()
      Dim cbRequestFull As CheckBox = CType(frmUserRole.FindControl("cbRequestFull"), CheckBox)
      Dim cbRequestView As CheckBox = CType(frmUserRole.FindControl("cbRequestView"), CheckBox)
      Dim cbRequestAdd As CheckBox = CType(frmUserRole.FindControl("cbRequestAdd"), CheckBox)
      Dim cbRequestEdit As CheckBox = CType(frmUserRole.FindControl("cbRequestEdit"), CheckBox)
      Dim cbRequestDelete As CheckBox = CType(frmUserRole.FindControl("cbRequestDelete"), CheckBox)

      Dim cbReportFull As CheckBox = CType(frmUserRole.FindControl("cbReportFull"), CheckBox)
      Dim cbReportView As CheckBox = CType(frmUserRole.FindControl("cbReportView"), CheckBox)
      Dim cbReportAdd As CheckBox = CType(frmUserRole.FindControl("cbReportAdd"), CheckBox)
      Dim cbReportEdit As CheckBox = CType(frmUserRole.FindControl("cbReportEdit"), CheckBox)
      Dim cbReportDelete As CheckBox = CType(frmUserRole.FindControl("cbReportDelete"), CheckBox)

      ' --- To make sure the checkbox for full is checked
      If cbRequestView.Checked = True And cbRequestAdd.Checked = True And cbRequestEdit.Checked = True And cbRequestDelete.Checked = True Then
        cbRequestFull.Checked = True
      Else
        cbRequestFull.Checked = False
      End If

   
      If cbReportView.Checked = True And cbReportAdd.Checked = True And cbReportEdit.Checked = True And cbReportDelete.Checked = True Then
        cbReportFull.Checked = True
      Else
        cbReportFull.Checked = False
      End If

      txtTechnicianView_ValueChanged()


    Else '--- NEW


      SetLimitedAdminAccess()
    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmUserRole_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUserRole.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmUserRole.FindControl("txtSaveNew"), HiddenField)
    Dim rblTechnicianView As RadioButtonList = CType(frmUserRole.FindControl("rblTechnicianView"), RadioButtonList)
    txtSaveNew.Value = e.CommandArgument

    Dim objMessage As MessageObject = New MessageObject
    Dim txtRoleName As TextBox = CType(frmUserRole.FindControl("txtRoleName"), TextBox)
    Dim lstRole As List(Of HDP) = New List(Of HDP)
    Dim blnRoleNameExist As Boolean = False
    Dim i As Integer
    Dim objRole As HDP = Nothing
    lstRole = HDPManager.GetRoles(Request.QueryString("t"), "", "", objMessage, "")
    For i = 0 To lstRole.Count - 1
      objRole = lstRole(i)
      If Trim(objRole.Role_Name).ToLower = Trim(txtRoleName.Text).ToLower Then
        blnRoleNameExist = True
        Exit For
      End If
    Next

    If blnRoleNameExist = True Then
      Call ShowPopupMessage(Resources.Message.DuplicationRecordRole, "E")
      e.Cancel = True
      Exit Sub
    End If

    e.Values("Action") = "INSERT"
    e.Values("System_Code") = Request.QueryString("t")
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Values("Role_ID") = 0
    e.Values("Status_User") = True
    e.Values("Role_Technician_View") = rblTechnicianView.SelectedValue
  End Sub

  Protected Sub frmUserRole_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUserRole.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUserRole.FindControl("txtSaveNew"), HiddenField)
    Dim rblTechnicianView As RadioButtonList = CType(frmUserRole.FindControl("rblTechnicianView"), RadioButtonList)
    Dim txtRoleID As HiddenField = CType(frmUserRole.FindControl("txtRoleID"), HiddenField)

    Dim objMessage As MessageObject = New MessageObject
    Dim txtRoleName As TextBox = CType(frmUserRole.FindControl("txtRoleName"), TextBox)
    Dim lstRole As List(Of HDP) = New List(Of HDP)
    Dim blnRoleNameExist As Boolean = False
    Dim i As Integer
    Dim objRole As HDP = Nothing
    lstRole = HDPManager.GetRoles(Request.QueryString("t"), "", "", objMessage, "")
    For i = 0 To lstRole.Count - 1
      objRole = lstRole(i)
      If Trim(objRole.Role_Name).ToLower = Trim(txtRoleName.Text).ToLower Then
        If objRole.Role_ID <> txtRoleID.Value Then
          blnRoleNameExist = True
          Exit For
        End If
      End If
    Next

    If blnRoleNameExist = True Then
      Call ShowPopupMessage(Resources.Message.DuplicationRecordRole, "E")
      e.Cancel = True
      Exit Sub
    End If

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("System_Code") = Request.QueryString("t")
    e.NewValues("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.NewValues("Status_User") = True
    e.NewValues("Role_Technician_View") = rblTechnicianView.SelectedValue
  End Sub

  Protected Sub frmUserRole_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmUserRole.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmUserRole.FindControl("txtCompanyCode"), HiddenField)
    Dim txtRoleID As HiddenField = CType(frmUserRole.FindControl("txtRoleID"), HiddenField)
    Dim txtSectionID As HiddenField = CType(frmUserRole.FindControl("txtSectionID"), HiddenField)

    If txtRoleID.Value = 1 Then
      Call ShowPopupMessage(Resources.HDPMessage.DefaultRole, "E")
      e.Cancel = True
      Exit Sub
    End If

    e.Keys("Action") = "DELETE"
    e.Keys("System_Code") = Request.QueryString("t")
    e.Keys("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Keys("Role_ID") = txtRoleID.Value
    e.Keys("Section_ID") = txtSectionID.Value

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmUserRole_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmUserRole.ItemInserted

    GeneralManager.PreservedInsertedData(frmUserRole, e)

  End Sub

  Protected Sub frmUserRole_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmUserRole.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmUserRole, e)

  End Sub

  Protected Sub dtsUser_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserRole.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmUserRole.FindControl("txtSaveNew"), HiddenField)
      Dim txtRoleID As HiddenField = CType(frmUserRole.FindControl("txtRoleID"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUserRole_Click()
      Else
        Response.Redirect("HDPRoleEntry.aspx?id=" & e.ReturnValue.ReturnKey & "&t=" & Request.QueryString("t"))
      End If
    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsUser_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserRole.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmUserRole.FindControl("txtSaveNew"), HiddenField)
      Dim txtRoleID As HiddenField = CType(frmUserRole.FindControl("txtRoleID"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUserRole_Click()
      Else
        'Call BackToBrowsePage()
        btnLockModeUserRole_Click()
        Response.Redirect("HDPRoleEntry.aspx?id=" & txtRoleID.Value & "&t=" & Request.QueryString("t"))
      End If
    Else
      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsUserRole_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserRole.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsUser_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserRole.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseUserRole_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewUserRole_Click()
    Response.Redirect("HDPRoleEntry.aspx?t=" & Request.QueryString("t"))
  End Sub

  Protected Sub btnLockModeUserRole_Click()

    Dim btnLockModeUserRole As Button = CType(frmUserRole.FindControl("btnLockModeUserRole"), Button)

    If (btnLockModeUserRole.CommandArgument = "View") Then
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

  Protected Sub btnAuditUserRole_Click()

    Dim txtRoleID As HiddenField = CType(frmUserRole.FindControl("txtRoleID"), HiddenField)
    Response.Redirect("HDPRoleAudit.aspx?id=" & txtRoleID.Value & "&t=" & Request.QueryString("t"))

  End Sub


  Protected Sub btnPrintUserRole_Click()

    'Dim txtRoleID As HiddenField = CType(frmUserRole.FindControl("txtRoleID"), TextBox)
    'Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=SAMPLE_REPORT" & "&para1=" & txtRoleID.Value & "&para2=','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    'ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

  Protected Sub btnDeleteUserRoleOK_Click()
    frmUserRole.UpdateItem(True)
  End Sub


#End Region

#Region "Event Handler"


  Protected Sub cbRequestFull_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Dim cbRequestFull As CheckBox = CType(frmUserRole.FindControl("cbRequestFull"), CheckBox)
    Dim cbRequestView As CheckBox = CType(frmUserRole.FindControl("cbRequestView"), CheckBox)
    Dim cbRequestAdd As CheckBox = CType(frmUserRole.FindControl("cbRequestAdd"), CheckBox)
    Dim cbRequestEdit As CheckBox = CType(frmUserRole.FindControl("cbRequestEdit"), CheckBox)
    Dim cbRequestDelete As CheckBox = CType(frmUserRole.FindControl("cbRequestDelete"), CheckBox)
    If cbRequestFull.Checked = False Then
      cbRequestView.Checked = False
      cbRequestAdd.Checked = False
      cbRequestEdit.Checked = False
      cbRequestDelete.Checked = False
    Else
      cbRequestView.Checked = True
      cbRequestAdd.Checked = True
      cbRequestEdit.Checked = True
      cbRequestDelete.Checked = True
    End If
  End Sub


  Protected Sub cbReportFull_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Dim cbReportFull As CheckBox = CType(frmUserRole.FindControl("cbReportFull"), CheckBox)
    Dim cbReportView As CheckBox = CType(frmUserRole.FindControl("cbReportView"), CheckBox)
    Dim cbReportAdd As CheckBox = CType(frmUserRole.FindControl("cbReportAdd"), CheckBox)
    Dim cbReportEdit As CheckBox = CType(frmUserRole.FindControl("cbReportEdit"), CheckBox)
    Dim cbReportDelete As CheckBox = CType(frmUserRole.FindControl("cbReportDelete"), CheckBox)

    If cbReportFull.Checked = False Then
      cbReportView.Checked = False
      cbReportAdd.Checked = False
      cbReportEdit.Checked = False
      cbReportDelete.Checked = False
    Else
      cbReportView.Checked = True
      cbReportAdd.Checked = True
      cbReportEdit.Checked = True
      cbReportDelete.Checked = True
    End If
  End Sub


  Protected Sub txtTechnicianView_ValueChanged()
    Dim rblTechnicianView As RadioButtonList = CType(frmUserRole.FindControl("rblTechnicianView"), RadioButtonList)
    Dim txtTechnicianView As HiddenField = CType(frmUserRole.FindControl("txtTechnicianView"), HiddenField)
    rblTechnicianView.SelectedValue = txtTechnicianView.Value
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("HDPRoleBrowse.aspx?t=" & Request.QueryString("t"))

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveUserRole As Button = CType(frmUserRole.FindControl("btnSaveUserRole"), Button)
    Dim btnSaveNewUserRole As Button = CType(frmUserRole.FindControl("btnSaveNewUserRole"), Button)
    Dim btnLockModeUserRole As Button = CType(frmUserRole.FindControl("btnLockModeUserRole"), Button)
    Dim btnAddNewUserRole As Button = CType(frmUserRole.FindControl("btnAddNewUserRole"), Button)
    Dim btnAuditUserRole As Button = CType(frmUserRole.FindControl("btnAuditUserRole"), Button)
    Dim btnPrintUserRole As Button = CType(frmUserRole.FindControl("btnPrintUserRole"), Button)
    Dim btnCloseUserRole As Button = CType(frmUserRole.FindControl("btnCloseUserRole"), Button)
    Dim btnDeleteUserRole As Button = CType(frmUserRole.FindControl("btnDeleteUserRole"), Button)

    btnSaveUserRole.Enabled = rBlnValue
    btnSaveNewUserRole.Enabled = rBlnValue
    btnDeleteUserRole.Enabled = rBlnValue
    btnAddNewUserRole.Enabled = Not rBlnValue
    btnAuditUserRole.Enabled = Not rBlnValue
    btnPrintUserRole.Enabled = Not rBlnValue
    btnCloseUserRole.Enabled = Not rBlnValue

    btnSaveUserRole.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewUserRole.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteUserRole.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewUserRole.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditUserRole.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintUserRole.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCloseUserRole.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeUserRole.CommandArgument = "View"
      btnLockModeUserRole.Text = Resources.Caption.ViewMode
    Else
      btnLockModeUserRole.CommandArgument = "Edit"
      btnLockModeUserRole.Text = Resources.Caption.EditMode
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
    'Dim chkUserSetup As CheckBox = CType(frmUserRole.FindControl("chkUserSetup"), CheckBox)
    'Dim chkUserRoleAccessRights As CheckBox = CType(frmUserRole.FindControl("chkUserRoleAccessRights"), CheckBox)
    'Dim btnLockModeUserRole As Button = CType(frmUserRole.FindControl("btnLockModeUserRole"), Button)

    'Dim blnLimitedAdmin As Boolean = False
    'Dim blnAllModules As Boolean = False
    'Dim objHDP As HDP = Nothing
    'Dim objUser As User
    'Dim objMessage As MessageObject = New MessageObject

    ''If Current User is LimitedAdmin, should not be able to edit/create LimitedAdmin or Admin
    ''If Current User is Limited Admin, should not be able to reset password for OtherLimitedAdmin or Admin

    'objUser = UserManager.GetUserRole(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    'If objUser IsNot Nothing Then
    '  'If (blnLimitedAdmin = True Or blnAllModules = True) And btnLockModeUser IsNot Nothing Then
    '  If btnLockModeUserRole IsNot Nothing Then
    '    If chkUserSetup.Checked = True Then
    '      If btnLockModeUserRole.CommandArgument = "View" Then btnLockModeUserRole_Click()
    '      btnLockModeUserRole.CssClass = "cssButtonDisabled"
    '      btnLockModeUserRole.Enabled = False
    '    Else
    '      chkUserSetup.Checked = False
    '      chkUserSetup.Enabled = False
    '      chkUserRoleAccessRights.Checked = False
    '      chkUserRoleAccessRights.Enabled = False
    '    End If
    '  Else
    '    chkUserSetup.Checked = False
    '    chkUserSetup.Enabled = False
    '    chkUserRoleAccessRights.Checked = False
    '    chkUserRoleAccessRights.Enabled = False
    '  End If
    'End If

    'Check for Admin/LimitedAdmin profile should not be used for Copy Profile
    'If lstUserRole.SelectedValue.ToLower.Contains("admin") = True And btnCopyProfile IsNot Nothing Then
    '  btnCopyProfile.Enabled = False
    '  btnCopyProfile.CssClass = "cssButtonMidDisabled"
    'End If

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

    Dim txtCompanyCode As HiddenField = CType(frmUserRole.FindControl("txtCompanyCode"), HiddenField)
    Dim txtRoleID As HiddenField = CType(frmUserRole.FindControl("txtRoleID"), HiddenField)
    Dim objMessage As MessageObject = Nothing

    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtRoleID.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCompanyCode As HiddenField = CType(frmUserRole.FindControl("txtCompanyCode"), HiddenField)
      Dim txtRoleID As HiddenField = CType(frmUserRole.FindControl("txtRoleID"), HiddenField)
      Dim strLockedMessage As String = ""


      Dim strSessionID As String = UserManager.GetUserObjectProperty().Section_ID
      Dim strRecordID As String = txtRoleID.Value
      If txtCompanyCode.Value = "" Then
        txtCompanyCode.Value = GeneralManager.GetCurrentCompanyCode
      End If
      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtRoleID.Value, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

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

      Dim txtCompanyCode As HiddenField = CType(frmUserRole.FindControl("txtCompanyCode"), HiddenField)
      Dim txtRoleID As HiddenField = CType(frmUserRole.FindControl("txtRoleID"), HiddenField)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtRoleID.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_EditMode_AllButton()
    Dim btnLockModeUserRole As Button = CType(frmUserRole.FindControl("btnLockModeUserRole"), Button)
    If btnLockModeUserRole.CommandArgument = "View" Then



    End If
  End Sub

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("HDUG002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("HDUG003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserButton()

    Dim btnLockModeUser As Button = CType(frmUserRole.FindControl("btnLockModeUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUG007", True)) Then
      btnLockModeUser.Enabled = False
      btnLockModeUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    'Dim btnSaveUser As Button = CType(frmUserRole.FindControl("btnSaveUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("HDUG005", True)) Then
    '  btnSaveUser.Enabled = False
    '  btnSaveUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewUser As Button = CType(frmUserRole.FindControl("btnSaveNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUG004", True)) Or (UserManager.GetIsRestrictedAccess("HDUG005", True)) Then
      btnSaveNewUser.Enabled = False
      btnSaveNewUser.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserButton()

    'Dim btnDeleteUser As Button = CType(frmUserRole.FindControl("btnDeleteUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("HDUG006", True)) Then
    '  btnDeleteUser.Enabled = False
    '  btnDeleteUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserButton()

    Dim btnAddNewUser As Button = CType(frmUserRole.FindControl("btnAddNewUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUG004", True)) Then
      btnAddNewUser.Enabled = False
      btnAddNewUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserButton()

    'Dim btnAuditUser As Button = CType(frmUserRole.FindControl("btnAuditUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("HDUG008", True)) Then
    '  btnAuditUser.Enabled = False
    '  btnAuditUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintUserButton()

    'Dim btnPrintUser As Button = CType(frmUserRole.FindControl("btnPrintUser"), Button)

    'If (UserManager.GetIsRestrictedAccess("HDUG009", True)) Then
    '  btnPrintUser.Enabled = False
    '  btnPrintUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

#End Region
End Class
