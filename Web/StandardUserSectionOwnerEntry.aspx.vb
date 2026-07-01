Imports System.IO

Partial Class StandardUserSectionOwnerEntry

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
        If Request.QueryString("mid") IsNot Nothing Then
          If (HttpUtility.UrlEncode(Request.QueryString("mid")) = Request.QueryString("mid")) Then
            frmUserSectionOwner.DefaultMode = FormViewMode.Edit
            frmUserSectionOwner.DataBind()
          Else
            GeneralManager.RedirectToErrorPage()
          End If
        Else
          frmUserSectionOwner.DefaultMode = FormViewMode.Insert
          LockingManager.SetEnableDisableMenu(Me.Master, False)
        End If
        If (frmUserSectionOwner.DefaultMode = FormViewMode.Edit) And (frmUserSectionOwner.DataItemCount = 0) Then
          GeneralManager.RedirectToErrorPage()
        End If
      End If

    End If

  End Sub

  Private Sub SetHandler()
    If (frmUserSectionOwner.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    ElseIf (frmUserSectionOwner.CurrentMode = FormViewMode.Insert) Then
      If popShowSessionExpirationPopupInsert IsNot Nothing Then AddHandler popShowSessionExpirationPopupInsert.btnOK_Click, AddressOf SessionExpirationOK
      If popShowSessionExtensionPopupInsert IsNot Nothing Then AddHandler popShowSessionExtensionPopupInsert.btnOK_Click, AddressOf SessionExtensionOK
    End If
  End Sub

  Protected Sub frmUserSectionOwner_DataBound() Handles frmUserSectionOwner.DataBound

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
      Dim lblPageTitle As Label = CType(frmUserSectionOwner.FindControl("lblPageTitle"), Label)
      Dim lblSystemCompanyName As Label = CType(frmUserSectionOwner.FindControl("lblSystemCompanyName"), Label)
      Dim btnSaveUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnSaveUserSectionOwner"), Button)
      Dim btnSaveNewUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnSaveNewUserSectionOwner"), Button)
      Dim btnCloseUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnCloseUserSectionOwner"), Button)
      Dim lblActiveFrom As Label = CType(frmUserSectionOwner.FindControl("lblActiveFrom"), Label)
      Dim lblActiveUntil As Label = CType(frmUserSectionOwner.FindControl("lblActiveUntil"), Label)

      Dim cvActiveFrom As CustomValidator = CType(frmUserSectionOwner.FindControl("cvActiveFrom"), CustomValidator)
      Dim cvActiveUntil As CustomValidator = CType(frmUserSectionOwner.FindControl("cvActiveUntil"), CustomValidator)

      '--- Set Language
      btnSaveUserSectionOwner.Text = Resources.Caption.ButtonSave
      btnSaveNewUserSectionOwner.Text = Resources.Caption.ButtonSaveNew
      btnCloseUserSectionOwner.Text = Resources.Caption.ButtonClose

      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserSectionOwnerEntry
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserSectionOwnerEntry

      lblActiveFrom.Text = Resources.Caption.ActiveFrom
      lblActiveUntil.Text = Resources.Caption.ActiveUntil

      cvActiveFrom.ErrorMessage = Resources.Message.ActiveFromFormat
      cvActiveUntil.ErrorMessage = Resources.Message.ActiveUntilFormat

      If (frmUserSectionOwner.CurrentMode = FormViewMode.Edit) Then '--- EDIT
        '--- Control Declarations
        Dim lblSectionID As Label = CType(frmUserSectionOwner.FindControl("lblSectionID"), Label)
        Dim lblSectionDescription As Label = CType(frmUserSectionOwner.FindControl("lblSectionDescription"), Label)
        Dim litDeleteUserSectionOwnerConfirmation As Literal = CType(frmUserSectionOwner.FindControl("litDeleteUserSectionOwnerConfirmation"), Literal)
        Dim btnDeleteUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnDeleteUserSectionOwner"), Button)
        Dim btnAddNewUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnAddNewUserSectionOwner"), Button)
        Dim btnDeleteUserSectionOwnerOK As Button = CType(frmUserSectionOwner.FindControl("btnDeleteUserSectionOwnerOK"), Button)
        Dim btnDeleteUserSectionOwnerCancel As Button = CType(frmUserSectionOwner.FindControl("btnDeleteUserSectionOwnerCancel"), Button)
        Dim btnAuditUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnAuditUserSectionOwner"), Button)
        Dim lblDeleteUserSectionOwnerTitle As Label = CType(frmUserSectionOwner.FindControl("lblDeleteUserSectionOwnerTitle"), Label)

        '--- Set Language
        lblSectionID.Text = Resources.Caption.SectionID
        lblSectionDescription.Text = Resources.Caption.SectionDescription
        litDeleteUserSectionOwnerConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteUserSectionOwner.Text = Resources.Caption.ButtonDelete
        btnAddNewUserSectionOwner.Text = Resources.Caption.ButtonAddNew
        btnDeleteUserSectionOwnerOK.Text = Resources.Caption.ButtonDelete
        btnDeleteUserSectionOwnerCancel.Text = Resources.Caption.ButtonCancel
        btnAuditUserSectionOwner.Text = Resources.Caption.ButtonAudit
        lblDeleteUserSectionOwnerTitle.Text = Resources.Caption.Confirmation

      Else '--- NEW

        '--- Control Declarations
        Dim lblSection As Label = CType(frmUserSectionOwner.FindControl("lblSection"), Label)
        Dim rfvSectionID As RequiredFieldValidator = CType(frmUserSectionOwner.FindControl("rfvSectionID"), RequiredFieldValidator)

        '--- Set Language
        lblSection.Text = Resources.Caption.Section
        rfvSectionID.ErrorMessage = Resources.Message.GroupRequired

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
    '---     Sub btnLockModeUserSectionOwner_Click                                                     ---
    '-----------------------------------------------------------------------------------------

    If (frmUserSectionOwner.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(blnEditMode) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_AuditUserSectionOwnerButton()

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

    Dim cexActiveFrom As AjaxControlToolkit.CalendarExtender = CType(frmUserSectionOwner.FindControl("cexActiveFrom"), AjaxControlToolkit.CalendarExtender)
    Dim cexActiveUntil As AjaxControlToolkit.CalendarExtender = CType(frmUserSectionOwner.FindControl("cexActiveUntil"), AjaxControlToolkit.CalendarExtender)

    cexActiveFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexActiveUntil.Format = GeneralManager.GetDateTimeEntryFormatConfig

    If (frmUserSectionOwner.CurrentMode = FormViewMode.Edit) Then '--- EDIT

    Else '--- NEW

      Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)
      txtUserID.Value = Request.QueryString("uid")

    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmUserSectionOwner_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUserSectionOwner.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmUserSectionOwner.FindControl("txtSaveNew"), HiddenField)
    Dim lstSectionID As DropDownList = CType(frmUserSectionOwner.FindControl("lstSectionID"), DropDownList)
    Dim txtActiveFrom As TextBox = CType(frmUserSectionOwner.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUserSectionOwner.FindControl("txtActiveUntil"), TextBox)
    Dim objMessage As MessageObject = New MessageObject()
    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = StandardUserDB.GetCurrentCompanyCode(Request.QueryString("t"), objMessage) 'GeneralManager.GetCurrentCompanyCode
    e.Values("MSection_ID") = lstSectionID.SelectedValue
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

  Protected Sub frmUserSectionOwner_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUserSectionOwner.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUserSectionOwner.FindControl("txtSaveNew"), HiddenField)
    Dim lstSectionID As DropDownList = CType(frmUserSectionOwner.FindControl("lstSectionID"), DropDownList)

    Dim txtActiveFrom As TextBox = CType(frmUserSectionOwner.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmUserSectionOwner.FindControl("txtActiveUntil"), TextBox)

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

  Protected Sub frmUserSectionOwner_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmUserSectionOwner.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmUserSectionOwner.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)
    Dim txtMSectionID As TextBox = CType(frmUserSectionOwner.FindControl("txtMSectionID"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmUserSectionOwner.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("User_ID") = txtUserID.Value
    e.Keys("MSection_ID") = txtMSectionID.Text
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

  Protected Sub frmUserSectionOwner_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmUserSectionOwner.ItemInserted

    GeneralManager.PreservedInsertedData(frmUserSectionOwner, e)

  End Sub

  Protected Sub frmUserSectionOwner_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmUserSectionOwner.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmUserSectionOwner, e)

  End Sub

  Protected Sub dtsUserSectionOwner_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserSectionOwner.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmUserSectionOwner.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUserSectionOwner_Click()
      Else
        Dim objMessage As MessageObject = Nothing
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
          Call BackToBrowsePage()
        Else
          Call BackToBrowsePageTemp()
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

  Protected Sub dtsUserSectionOwner_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserSectionOwner.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmUserSectionOwner.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewUserSectionOwner_Click()
      Else
        Dim objMessage As MessageObject = Nothing
        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
          Call BackToBrowsePage()
        Else
          Call BackToBrowsePageTemp()
        End If
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsUserSectionOwner_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserSectionOwner.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim objMessage As MessageObject = Nothing
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        Call BackToBrowsePage()
      Else
        Call BackToBrowsePageTemp()
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsUserSectionOwner_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserSectionOwner.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseUserSectionOwner_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewUserSectionOwner_Click()
    Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)
    Response.Redirect("StandardUserSectionOwnerEntry.aspx?t=" & Request.QueryString("t") & "&uid=" & txtUserID.Value & "&sourceTable=" & Request.QueryString("sourceTable"))
  End Sub

  Protected Sub btnAuditUserSectionOwner_Click()

    Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)
    Dim txtMSectionID As TextBox = CType(frmUserSectionOwner.FindControl("txtMSectionID"), TextBox)

    Response.Redirect("StandardUserSectionOwnerAudit.aspx?t=" & Request.QueryString("t") & "&uid=" & txtUserID.Value & "&mid=" & txtMSectionID.Text)

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)

    Response.Redirect("StandardUserEntry.aspx?t=" & Request.QueryString("t") & "&id=" & txtUserID.Value & "&sourceTable=" & Request.QueryString("sourceTable"))

  End Sub

  Private Sub BackToBrowsePageTemp()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)

    Response.Redirect("StandardUserEntry.aspx?t=" & Request.QueryString("t") & "&id=" & txtUserID.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable)

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------



    Dim btnSaveUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnSaveUserSectionOwner"), Button)
    Dim btnSaveNewUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnSaveNewUserSectionOwner"), Button)
    Dim btnDeleteUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnDeleteUserSectionOwner"), Button)
    Dim btnAddNewUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnAddNewUserSectionOwner"), Button)
    Dim btnAuditUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnAuditUserSectionOwner"), Button)

    If btnSaveUserSectionOwner IsNot Nothing Then
      btnSaveUserSectionOwner.Enabled = rBlnValue
      btnSaveUserSectionOwner.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnSaveNewUserSectionOwner IsNot Nothing Then
      btnSaveNewUserSectionOwner.Enabled = rBlnValue
      btnSaveNewUserSectionOwner.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    End If
    If btnDeleteUserSectionOwner IsNot Nothing Then
      btnDeleteUserSectionOwner.Enabled = rBlnValue
      btnDeleteUserSectionOwner.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnAddNewUserSectionOwner IsNot Nothing Then
      btnAddNewUserSectionOwner.Enabled = rBlnValue
      btnAddNewUserSectionOwner.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnAuditUserSectionOwner IsNot Nothing Then
      btnAuditUserSectionOwner.Enabled = Not rBlnValue
      btnAuditUserSectionOwner.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub lstSectionID_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstSectionID As DropDownList = CType(frmUserSectionOwner.FindControl("lstSectionID"), DropDownList)
    Call GeneralManager.AddBlankDropDown(lstSectionID, "")
  End Sub

  Protected Sub cvActiveFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtActiveFrom As TextBox = CType(frmUserSectionOwner.FindControl("txtActiveFrom"), TextBox)

    If IsDate(txtActiveFrom.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

  Protected Sub cvActiveUntil_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtActiveUntil As TextBox = CType(frmUserSectionOwner.FindControl("txtActiveUntil"), TextBox)

    If IsDate(txtActiveUntil.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

#End Region

#Region "Locking & Timers"

  Protected Sub tmrSessionExpiration_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session expiration timer is up.                 ---
    '---     For Edit Item template
    '-----------------------------------------------------------------------------------------

    tmrSessionExpiration.Enabled = False
    popShowSessionExtensionPopup.Hide()
    popShowSessionExpirationPopup.Show(Resources.Message.SessionExpiration, "I")
    Call UnlockRecord()

  End Sub

  Protected Sub tmrSessionExpirationInsert_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session expiration timer is up.                 ---
    '---     for Insert Item template
    '-----------------------------------------------------------------------------------------

    tmrSessionExpirationInsert.Enabled = False
    popShowSessionExtensionPopupInsert.Hide()
    popShowSessionExpirationPopupInsert.Show(Resources.Message.SessionExpiration, "I")
    Call UnlockRecord()

  End Sub

  Protected Sub tmrSessionExtension_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session extension / warning popup timer is up.  ---
    '---     For Edit Item Template                                                         ---
    '-----------------------------------------------------------------------------------------

    tmrSessionExtension.Enabled = False
    popShowSessionExtensionPopup.Show(Resources.Message.SessionExtension, "C")

  End Sub

  Protected Sub tmrSessionExtensionInsert_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session extension / warning popup timer is up.  ---
    '---     For Insert Item template                                                       ---
    '-----------------------------------------------------------------------------------------

    tmrSessionExtensionInsert.Enabled = False
    popShowSessionExtensionPopupInsert.Show(Resources.Message.SessionExtension, "C")

  End Sub

  Protected Sub SessionExpirationOK(ByVal sender As Object, ByVal e As System.EventArgs)

    '---------------------------------------------------------------------------------------------
    '---  1. This section will be triggered when usersectionowner clicks on OK button (expiration prompt).  ---
    '---------------------------------------------------------------------------------------------

    Call BackToBrowsePage()

  End Sub

  Protected Sub SessionExtensionOK(ByVal sender As Object, ByVal e As System.EventArgs)

    '-------------------------------------------------------------------------------------------------
    '---  1. This section will be triggered when usersectionowner clicks on OK button (extension prompt).  ---
    '-------------------------------------------------------------------------------------------------

    Dim txtCompanyCode As HiddenField = CType(frmUserSectionOwner.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)
    Dim objMessage As MessageObject = Nothing

    If frmUserSectionOwner.CurrentMode = FormViewMode.Insert Then
      '--- for InsertItem template    ---'
      Call StandardLockingManager.ExtendLockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpirationInsert, txtStartSessionExpirationInsert, objMessage)
    Else
      '--- for EditItem template    ---'
      Call StandardLockingManager.ExtendLockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)
    End If


  End Sub

  Private Sub CheckLockedRecord()

    '--------------------------------------------------------------------------------------------
    '---  1. This section checks whether or not record is being locked.                        ---
    '---  2. If not locked, then lock the record now.                                         ---
    '---  3. If locked, check whether was it locked by the same usersectionowner. if yes then reactivate. ---
    '---  4. If locked by other people then check the expiration, if expire then release.     ---
    '---  5. If locked by other people and not expire, then pop-up a message.                 ---
    '---  6. Open a form which is the part of the previous for will be considered as          ---
    '---     continuing the previous lock                                                     ---
    '--------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      Dim objLocking As Locking = Nothing
      Dim txtCompanyCode As HiddenField = CType(frmUserSectionOwner.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)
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
        If txtUserID.Value <> "" Then
          Call SetEnableLockUnlockButton(True)
          If tmrSessionExpiration Is Nothing Then
            Call StandardLockingManager.LockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpirationInsert, tmrSessionExtensionInsert, txtStartSessionExpirationInsert, objMessage)
          Else
            Call StandardLockingManager.LockRecord(Request.QueryString("t"), txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
          End If

        End If
      Else '--- Reactivate previous locked-record
        If (objLocking.Using_Previous_Session = "Y") Then
          If txtCompanyCode.Value = "" Then
            txtCompanyCode.Value = objLocking.Company_Code
          End If
          Call SetEnableLockUnlockButton(True)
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

      Dim txtCompanyCode As HiddenField = CType(frmUserSectionOwner.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserID As HiddenField = CType(frmUserSectionOwner.FindControl("txtUserID"), HiddenField)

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

    Call UserManager.GetIsRestrictedAccess("SDUS002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("SDUS003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeUserSectionOwnerButton()

    Dim btnLockModeUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnLockModeUserSectionOwner"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUS007", True)) Then
      btnLockModeUserSectionOwner.Enabled = False
      btnLockModeUserSectionOwner.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserSectionOwnerButton()

    'Dim btnSaveUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnSaveUserSectionOwner"), Button)

    'If (UserManager.GetIsRestrictedAccess("USOW005", True)) Then
    '  btnSaveUserSectionOwner.Enabled = False
    '  btnSaveUserSectionOwner.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewUserSectionOwnerButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserSectionOwnerButton and SaveUserSectionOwnerButton.                       ---
    '-----------------------------------------------------------------------------------------

    'Dim btnSaveNewUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnSaveNewUserSectionOwner"), Button)

    'If (UserManager.GetIsRestrictedAccess("USOW004", True)) Or (UserManager.GetIsRestrictedAccess("USOW005", True)) Then
    '  btnSaveNewUserSectionOwner.Enabled = False
    '  btnSaveNewUserSectionOwner.CssClass = "cssButtonMidDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteUserSectionOwnerButton()

    'Dim btnDeleteUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnDeleteUserSectionOwner"), Button)

    'If (UserManager.GetIsRestrictedAccess("USOW006", True)) Then
    '  btnDeleteUserSectionOwner.Enabled = False
    '  btnDeleteUserSectionOwner.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewUserSectionOwnerButton()

    'Dim btnAddNewUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnAddNewUserSectionOwner"), Button)

    'If (UserManager.GetIsRestrictedAccess("USOW004", True)) Then
    '  btnAddNewUserSectionOwner.Enabled = False
    '  btnAddNewUserSectionOwner.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditUserSectionOwnerButton()

    'Dim btnAuditUserSectionOwner As Button = CType(frmUserSectionOwner.FindControl("btnAuditUserSectionOwner"), Button)

    'If (UserManager.GetIsRestrictedAccess("USOW008", True)) Then
    '  btnAuditUserSectionOwner.Enabled = False
    '  btnAuditUserSectionOwner.CssClass = "cssButtonDisabled"
    'End If

  End Sub

#End Region

End Class


