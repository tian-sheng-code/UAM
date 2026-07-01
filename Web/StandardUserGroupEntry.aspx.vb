Imports System.IO
Partial Class StandardUserGroupEntry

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

      If (Request.QueryString("uid") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      End If

      If (HttpUtility.UrlEncode(Request.QueryString("uid")) <> Request.QueryString("uid")) Then
        GeneralManager.RedirectToErrorPage()
      End If

      If Not Page.IsPostBack Then
        If Request.QueryString("gcd") IsNot Nothing Then
          If (HttpUtility.UrlEncode(Request.QueryString("gcd")) = Request.QueryString("gcd")) Then
            frmUserGroup.DefaultMode = FormViewMode.Edit
            frmUserGroup.DataBind()
          Else
            GeneralManager.RedirectToErrorPage()
          End If
        Else
          frmUserGroup.DefaultMode = FormViewMode.Insert
          LockingManager.SetEnableDisableMenu(Me.Master, False)
        End If
        If (frmUserGroup.DefaultMode = FormViewMode.Edit) And (frmUserGroup.DataItemCount = 0) Then
          GeneralManager.RedirectToErrorPage()
        End If
      End If

    End If

  End Sub

  Private Sub SetHandler()
    If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    ElseIf (frmUserGroup.CurrentMode = FormViewMode.Insert) Then
      If popShowSessionExpirationPopupInsert IsNot Nothing Then AddHandler popShowSessionExpirationPopupInsert.btnOK_Click, AddressOf SessionExpirationOK
      If popShowSessionExtensionPopupInsert IsNot Nothing Then AddHandler popShowSessionExtensionPopupInsert.btnOK_Click, AddressOf SessionExtensionOK
    End If
  End Sub

  Protected Sub frmUserGroup_DataBound() Handles frmUserGroup.DataBound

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
      Dim lblPageTitle As Label = CType(frmUserGroup.FindControl("lblPageTitle"), Label)
      Dim lblSystemCompanyName As Label = CType(frmUserGroup.FindControl("lblSystemCompanyName"), Label)
      Dim btnSaveUserGroup As Button = CType(frmUserGroup.FindControl("btnSaveUserGroup"), Button)
      Dim btnSaveNewUserGroup As Button = CType(frmUserGroup.FindControl("btnSaveNewUserGroup"), Button)
      Dim btnCloseUserGroup As Button = CType(frmUserGroup.FindControl("btnCloseUserGroup"), Button)
      Dim lblActiveFrom As Label = CType(frmUserGroup.FindControl("lblActiveFrom"), Label)
      Dim lblActiveUntil As Label = CType(frmUserGroup.FindControl("lblActiveUntil"), Label)

      Dim cvActiveFrom As CustomValidator = CType(frmUserGroup.FindControl("cvActiveFrom"), CustomValidator)
      Dim cvActiveUntil As CustomValidator = CType(frmUserGroup.FindControl("cvActiveUntil"), CustomValidator)

      '--- Set Language
      btnSaveUserGroup.Text = Resources.Caption.ButtonSave
      btnSaveNewUserGroup.Text = Resources.Caption.ButtonSaveNew
      btnCloseUserGroup.Text = Resources.Caption.ButtonClose

      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserGroupEntry
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserGroupEntry

      lblActiveFrom.Text = Resources.Caption.ActiveFrom
      lblActiveUntil.Text = Resources.Caption.ActiveUntil

      cvActiveFrom.ErrorMessage = Resources.Message.ActiveFromFormat
      cvActiveUntil.ErrorMessage = Resources.Message.ActiveUntilFormat

      If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then '--- EDIT
        '--- Control Declarations
        Dim lblGroupCode As Label = CType(frmUserGroup.FindControl("lblGroupCode"), Label)
        Dim lblGroupDescription As Label = CType(frmUserGroup.FindControl("lblGroupDescription"), Label)
        Dim litDeleteUserGroupConfirmation As Literal = CType(frmUserGroup.FindControl("litDeleteUserGroupConfirmation"), Literal)
        Dim btnDeleteUserGroup As Button = CType(frmUserGroup.FindControl("btnDeleteUserGroup"), Button)
        Dim btnAddNewUserGroup As Button = CType(frmUserGroup.FindControl("btnAddNewUserGroup"), Button)
        Dim btnDeleteUserGroupOK As Button = CType(frmUserGroup.FindControl("btnDeleteUserGroupOK"), Button)
        Dim btnDeleteUserGroupCancel As Button = CType(frmUserGroup.FindControl("btnDeleteUserGroupCancel"), Button)
        Dim btnAuditUserGroup As Button = CType(frmUserGroup.FindControl("btnAuditUserGroup"), Button)
        Dim lblDeleteUserGroupTitle As Label = CType(frmUserGroup.FindControl("lblDeleteUserGroupTitle"), Label)

        '--- Set Language
        lblGroupCode.Text = Resources.Caption.GroupCode
        lblGroupDescription.Text = Resources.Caption.GroupDescription
        litDeleteUserGroupConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteUserGroup.Text = Resources.Caption.ButtonDelete
        btnAddNewUserGroup.Text = Resources.Caption.ButtonAddNew
        btnDeleteUserGroupOK.Text = Resources.Caption.ButtonDelete
        btnDeleteUserGroupCancel.Text = Resources.Caption.ButtonCancel
        btnAuditUserGroup.Text = Resources.Caption.ButtonAudit
        lblDeleteUserGroupTitle.Text = Resources.Caption.Confirmation

      Else '--- NEW

        '--- Control Declarations
        Dim lblGroup As Label = CType(frmUserGroup.FindControl("lblGroup"), Label)
        Dim rfvGroupCode As RequiredFieldValidator = CType(frmUserGroup.FindControl("rfvGroupCode"), RequiredFieldValidator)

        '--- Set Language
        lblGroup.Text = Resources.Caption.Group
        rfvGroupCode.ErrorMessage = Resources.Message.GroupRequired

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
    '---     Sub btnLockModeUserGroup_Click                                                     ---
    '-----------------------------------------------------------------------------------------

    If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(blnEditMode) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_AuditUserGroupButton()
      Call CheckRestriction_EditMode_LockModeUserGroupButton()
      Call CheckRestriction_EditMode_AddNewUserGroupButton()

      If (blnEditMode) Then
        Call CheckLockedRecord()
      End If

    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()
      Call CheckLockedRecord()
    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim cexActiveFrom As AjaxControlToolkit.CalendarExtender = CType(frmUserGroup.FindControl("cexActiveFrom"), AjaxControlToolkit.CalendarExtender)
    Dim cexActiveUntil As AjaxControlToolkit.CalendarExtender = CType(frmUserGroup.FindControl("cexActiveUntil"), AjaxControlToolkit.CalendarExtender)

    cexActiveFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexActiveUntil.Format = GeneralManager.GetDateTimeEntryFormatConfig

    If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      CheckRestriction_EditMode_SaveNewUserGroupButton()
      CheckRestriction_EditMode_SaveUserGroupButton()
      CheckRestriction_EditMode_DeleteUserGroupButton()
      
    Else '--- NEW

      Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
      txtUserID.Value = Request.QueryString("uid")

      Dim objMessage As New MessageObject
      Dim txtCompanyCode As HiddenField = CType(frmUserGroup.FindControl("txtCompanyCode"), HiddenField)
      txtCompanyCode.Value = StandardUserDB.GetCurrentCompanyCode(Request.QueryString("t"), objMessage)

      SetLimitedAdminAccess()
    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmUserGroup_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUserGroup.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
    Dim lstGroupCode As DropDownList = CType(frmUserGroup.FindControl("lstGroupCode"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(frmUserGroup.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUserGroup.FindControl("txtActiveUntil"), TextBox)
    Dim objMessage As MessageObject = New MessageObject()

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = StandardUserDB.GetCurrentCompanyCode(Request.QueryString("t"), objMessage) 'GeneralManager.GetCurrentCompanyCode
    e.Values("Group_Code") = lstGroupCode.SelectedValue
    e.Values("System_Code") = Request.QueryString("t")

    If (txtActiveFrom.Text <> "") Then
      e.Values("Active_From") = Format(Convert.ToDateTime(txtActiveFrom.Text), "yyyy/MM/dd")
    End If

    If (txtActiveUntil.Text <> "") Then
      e.Values("Active_Until") = Format(Convert.ToDateTime(txtActiveUntil.Text), "yyyy/MM/dd")
    End If
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.Values("Source_Table_Type") = ""
    End If

  End Sub

  Protected Sub frmUserGroup_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUserGroup.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
    Dim lstGroupCode As DropDownList = CType(frmUserGroup.FindControl("lstGroupCode"), DropDownList)

    Dim txtActiveFrom As TextBox = CType(frmUserGroup.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUserGroup.FindControl("txtActiveUntil"), TextBox)

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"

    If (txtActiveFrom.Text <> "") Then
      e.NewValues("Active_From") = Format(Convert.ToDateTime(txtActiveFrom.Text), "yyyy/MM/dd")
    End If

    If (txtActiveUntil.Text <> "") Then
      e.NewValues("Active_Until") = Format(Convert.ToDateTime(txtActiveUntil.Text), "yyyy/MM/dd")
    End If

    e.NewValues("System_Code") = Request.QueryString("t")
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.NewValues("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.NewValues("Source_Table_Type") = ""
    End If
  End Sub

  Protected Sub frmUserGroup_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmUserGroup.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmUserGroup.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Dim txtGroupCode As TextBox = CType(frmUserGroup.FindControl("txtGroupCode"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmUserGroup.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("User_ID") = txtUserID.Value
    e.Keys("Group_Code") = txtGroupCode.Text
    e.Keys("Section_ID") = txtSectionID.Value
    e.Keys("System_Code") = Request.QueryString("t")
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.Keys("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.Keys("Source_Table_Type") = ""
    End If
  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmUserGroup_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmUserGroup.ItemInserted

    GeneralManager.PreservedInsertedData(frmUserGroup, e)

  End Sub

  Protected Sub frmUserGroup_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmUserGroup.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmUserGroup, e)

  End Sub

  Protected Sub dtsUserGroup_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroup.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUserGroup_Click()
      Else
        'Dim objMessage As MessageObject = Nothing
        'Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        '  Call BackToBrowsePage()
        'Else
        Call BackToBrowsePageTemp()
        'End If

      End If
    Else
    If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    Else '--- Other Errors
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If
    End If

  End Sub

  Protected Sub dtsUserGroup_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroup.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUserGroup_Click()
      Else
        'Dim objMessage As MessageObject = Nothing
        'Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        '  Call BackToBrowsePage()
        'Else
        Call BackToBrowsePageTemp()
        'End If
      End If
    Else
      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsUserGroup_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroup.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      'Dim objMessage As MessageObject = Nothing
      'Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
      '  Call BackToBrowsePage()
      'Else
      Call BackToBrowsePageTemp()
      ' End If
    Else
    Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsUserGroup_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroup.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseUserGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewUserGroup_Click()
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Response.Redirect("StandardUserGroupEntry.aspx?t=" & Request.QueryString("t") & "&uid=" & txtUserID.Value & "&sourceTable=" & Request.QueryString("sourceTable") & strTransType)
  End Sub

  Protected Sub btnAuditUserGroup_Click()

    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Dim txtGroupCode As TextBox = CType(frmUserGroup.FindControl("txtGroupCode"), TextBox)

    Response.Redirect("StandardUserGroupAudit.aspx?t=" & Request.QueryString("t") & "&uid=" & txtUserID.Value & "&gcd=" & txtGroupCode.Text)

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Response.Redirect("StandardUserEntry.aspx?t=" & Request.QueryString("t") & "&id=" & txtUserID.Value & "&sourceTable=" & Request.QueryString("sourceTable") & strTransType)

  End Sub

  Private Sub BackToBrowsePageTemp()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Response.Redirect("StandardUserEntry.aspx?t=" & Request.QueryString("t") & "&id=" & txtUserID.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable & strTransType)

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveUserGroup As Button = CType(frmUserGroup.FindControl("btnSaveUserGroup"), Button)
    Dim btnSaveNewUserGroup As Button = CType(frmUserGroup.FindControl("btnSaveNewUserGroup"), Button)
    Dim btnDeleteUserGroup As Button = CType(frmUserGroup.FindControl("btnDeleteUserGroup"), Button)
    Dim btnAddNewUserGroup As Button = CType(frmUserGroup.FindControl("btnAddNewUserGroup"), Button)
    Dim btnAuditUserGroup As Button = CType(frmUserGroup.FindControl("btnAuditUserGroup"), Button)

    If btnSaveUserGroup IsNot Nothing Then
      btnSaveUserGroup.Enabled = rBlnValue
      btnSaveUserGroup.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnSaveNewUserGroup IsNot Nothing Then
      btnSaveNewUserGroup.Enabled = rBlnValue
      btnSaveNewUserGroup.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    End If
    If btnDeleteUserGroup IsNot Nothing Then
      btnDeleteUserGroup.Enabled = rBlnValue
      btnDeleteUserGroup.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnAddNewUserGroup IsNot Nothing Then
      btnAddNewUserGroup.Enabled = rBlnValue
      btnAddNewUserGroup.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnAuditUserGroup IsNot Nothing Then
      btnAuditUserGroup.Enabled = Not rBlnValue
      btnAuditUserGroup.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub lstGroupCode_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstGroupCode As DropDownList = CType(frmUserGroup.FindControl("lstGroupCode"), DropDownList)
    Call GeneralManager.AddBlankDropDown(lstGroupCode, "")
  End Sub

  Protected Sub cvActiveFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtActiveFrom As TextBox = CType(frmUserGroup.FindControl("txtActiveFrom"), TextBox)

    If IsDate(txtActiveFrom.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

  Protected Sub cvActiveUntil_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtActiveUntil As TextBox = CType(frmUserGroup.FindControl("txtActiveUntil"), TextBox)

    If IsDate(txtActiveUntil.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

  Private Sub SetLimitedAdminAccess()
    'If Current User is LimitedAdmin, should not be able to create LimitedAdmin or Admin
    Dim lstGroupCode As DropDownList = CType(frmUserGroup.FindControl("lstGroupCode"), DropDownList)
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject
    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    If objUser IsNot Nothing Then
      lstGroupCode.Items.Remove(lstGroupCode.Items.FindByValue(GeneralManager.GetGroupAllModules))
      lstGroupCode.Items.Remove(lstGroupCode.Items.FindByValue(GeneralManager.GetGroupLimitedAdmin))
      lstGroupCode.Items.Remove(lstGroupCode.Items.FindByValue("MANAGER"))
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

  Protected Sub tmrSessionExpirationInsert_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session expiration timer is up.                 ---
    '-----------------------------------------------------------------------------------------

    tmrSessionExpirationInsert.Enabled = False
    popShowSessionExtensionPopupInsert.Hide()
    popShowSessionExpirationPopupInsert.Show(Resources.Message.SessionExpiration, "I")
    Call UnlockRecord()

  End Sub

  Protected Sub tmrSessionExtension_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session extension / warning popup timer is up.  ---
    '-----------------------------------------------------------------------------------------

    tmrSessionExtension.Enabled = False
    popShowSessionExtensionPopup.Show(Resources.Message.SessionExtension, "C")

  End Sub

  Protected Sub tmrSessionExtensionInsert_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session extension / warning popup timer is up.  ---
    '-----------------------------------------------------------------------------------------

    tmrSessionExtensionInsert.Enabled = False
    popShowSessionExtensionPopupInsert.Show(Resources.Message.SessionExtension, "C")

  End Sub

  Protected Sub SessionExpirationOK(ByVal sender As Object, ByVal e As System.EventArgs)

    '---------------------------------------------------------------------------------------------
    '---  1. This section will be triggered when usergroup clicks on OK button (expiration prompt).  ---
    '---------------------------------------------------------------------------------------------

    Call BackToBrowsePage()

  End Sub

  Protected Sub SessionExtensionOK(ByVal sender As Object, ByVal e As System.EventArgs)

    '-------------------------------------------------------------------------------------------------
    '---  1. This section will be triggered when usergroup clicks on OK button (extension prompt).  ---
    '-------------------------------------------------------------------------------------------------

    Dim txtCompanyCode As HiddenField = CType(frmUserGroup.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Dim objMessage As MessageObject = Nothing
    objMessage = New MessageObject()
    If tmrSessionExpiration IsNot Nothing Then
      Call StandardLockingManager.ExtendLockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)
    Else
      Call StandardLockingManager.ExtendLockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpirationInsert, txtStartSessionExpirationInsert, objMessage)
    End If


  End Sub

  Private Sub CheckLockedRecord()

    '--------------------------------------------------------------------------------------------
    '---  1. This section checks whether or not record is being locked.                        ---
    '---  2. If not locked, then lock the record now.                                         ---
    '---  3. If locked, check whether was it locked by the same usergroup. if yes then reactivate. ---
    '---  4. If locked by other people then check the expiration, if expire then release.     ---
    '---  5. If locked by other people and not expire, then pop-up a message.                 ---
    '---  6. Open a form which is the part of the previous for will be considered as          ---
    '---     continuing the previous lock                                                     ---
    '--------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      Dim objLocking As Locking = Nothing
      Dim txtCompanyCode As HiddenField = CType(frmUserGroup.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
      Dim strLockedMessage As String = ""
      Dim strSessionID As String = UserManager.GetUserObjectProperty().Section_ID
      If txtUserID.Value = "" Then
        txtUserID.Value = Session("gSessionLogin").LockedSection_Key
      End If
      If txtCompanyCode.Value = "" Then
        txtCompanyCode.Value = StandardUserDB.GetCurrentCompanyCode(Request.QueryString("t"), objMessage) 'GeneralManager.GetCurrentCompanyCode
      End If
      objLocking = StandardLockingManager.GetLocking(Request.QueryString("t"), strSessionID, txtUserID.Value, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        If tmrSessionExpiration Is Nothing Then
          Call StandardLockingManager.LockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpirationInsert, tmrSessionExtensionInsert, txtStartSessionExpirationInsert, objMessage)
        Else
          Call StandardLockingManager.LockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
        End If

      Else '--- Reactivate previous locked-record
        If (objLocking.Using_Previous_Session = "Y") Then

          Call SetEnableLockUnlockButton(True)

          If txtCompanyCode.Value = "" Then
            txtCompanyCode.Value = objLocking.Company_Code
          End If
          If tmrSessionExpiration IsNot Nothing Then
            Call StandardLockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
          Else
            Call StandardLockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpirationInsert, tmrSessionExtensionInsert, txtStartSessionExpirationInsert, objMessage)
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

      Dim txtCompanyCode As HiddenField = CType(frmUserGroup.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)

      If tmrSessionExpiration IsNot Nothing Then
        Call StandardLockingManager.UnlockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)
      Else
        Call StandardLockingManager.UnlockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpirationInsert, tmrSessionExtensionInsert, objMessage)
      End If


    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("SDUG002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("SDUG003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserGroupButton()

    Dim btnLockModeUserGroup As Button = CType(frmUserGroup.FindControl("btnLockModeUserGroup"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUG007", True)) Then
      btnLockModeUserGroup.Enabled = False
      btnLockModeUserGroup.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserGroupButton()

    Dim btnSaveUserGroup As Button = CType(frmUserGroup.FindControl("btnSaveUserGroup"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUG005", True)) Then
      btnSaveUserGroup.Enabled = False
      btnSaveUserGroup.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserGroupButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserGroupButton and SaveUserGroupButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewUserGroup As Button = CType(frmUserGroup.FindControl("btnSaveNewUserGroup"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUG004", True)) Or (UserManager.GetIsRestrictedAccess("SDUG005", True)) Then
      btnSaveNewUserGroup.Enabled = False
      btnSaveNewUserGroup.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserGroupButton()

    Dim btnDeleteUserGroup As Button = CType(frmUserGroup.FindControl("btnDeleteUserGroup"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUG006", True)) Then
      btnDeleteUserGroup.Enabled = False
      btnDeleteUserGroup.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserGroupButton()

    Dim btnAddNewUserGroup As Button = CType(frmUserGroup.FindControl("btnAddNewUserGroup"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUG004", True)) Then
      btnAddNewUserGroup.Enabled = False
      btnAddNewUserGroup.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserGroupButton()

    'Dim btnAuditUserGroup As Button = CType(frmUserGroup.FindControl("btnAuditUserGroup"), Button)

    'If (UserManager.GetIsRestrictedAccess("SDUG008", True)) Then
    '  btnAuditUserGroup.Enabled = False
    '  btnAuditUserGroup.CssClass = "cssButtonDisabled"
    'End If

  End Sub

#End Region


End Class
