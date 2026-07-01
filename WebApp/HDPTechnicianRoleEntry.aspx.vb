Imports System.IO
Partial Class HDPTechnicianUserRoleEntry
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
      Dim btnSaveTechnicianRole As Button = CType(frmUserGroup.FindControl("btnSaveTechnicianRole"), Button)
      Dim btnSaveNewTechnicianRole As Button = CType(frmUserGroup.FindControl("btnSaveNewTechnicianRole"), Button)
      Dim btnCloseTechnicianRole As Button = CType(frmUserGroup.FindControl("btnCloseTechnicianRole"), Button)
      Dim lblRole As Label = CType(frmUserGroup.FindControl("lblRole"), Label)

      '--- Set Language
      btnSaveTechnicianRole.Text = Resources.Caption.ButtonSave
      btnSaveNewTechnicianRole.Text = Resources.Caption.ButtonSaveNew
      btnCloseTechnicianRole.Text = Resources.Caption.ButtonClose

      lblRole.Text = Resources.HDPCaption.Role

      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry & " > " & objSystemAccess.System_Description & " " & Resources.HDPCaption.ScreenUserRoleEntry
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserGroupEntry


      If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then '--- EDIT
        '--- Control Declarations

        Dim litDeleteTechnicianRoleConfirmation As Literal = CType(frmUserGroup.FindControl("litDeleteTechnicianRoleConfirmation"), Literal)
        Dim btnDeleteTechnicianRole As Button = CType(frmUserGroup.FindControl("btnDeleteTechnicianRole"), Button)
        Dim btnAddNewTechnicianRole As Button = CType(frmUserGroup.FindControl("btnAddNewTechnicianRole"), Button)
        Dim btnDeleteTechnicianRoleOK As Button = CType(frmUserGroup.FindControl("btnDeleteTechnicianRoleOK"), Button)
        Dim btnDeleteTechnicianRoleCancel As Button = CType(frmUserGroup.FindControl("btnDeleteTechnicianRoleCancel"), Button)
        Dim btnAuditTechnicianRole As Button = CType(frmUserGroup.FindControl("btnAuditTechnicianRole"), Button)
        Dim lblDeleteTechnicianRoleTitle As Label = CType(frmUserGroup.FindControl("lblDeleteTechnicianRoleTitle"), Label)

        '--- Set Language
       
        litDeleteTechnicianRoleConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteTechnicianRole.Text = Resources.Caption.ButtonDelete
        btnAddNewTechnicianRole.Text = Resources.Caption.ButtonAddNew
        btnDeleteTechnicianRoleOK.Text = Resources.Caption.ButtonDelete
        btnDeleteTechnicianRoleCancel.Text = Resources.Caption.ButtonCancel
        btnAuditTechnicianRole.Text = Resources.Caption.ButtonAudit
        lblDeleteTechnicianRoleTitle.Text = Resources.Caption.Confirmation

      Else '--- NEW

        '--- Control Declarations
        Dim rfvRole As RequiredFieldValidator = CType(frmUserGroup.FindControl("rfvRole"), RequiredFieldValidator)

        '--- Set Language
        rfvRole.ErrorMessage = Resources.HDPMessage.RoleRequired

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
      Call CheckRestriction_EditMode_AuditTechnicianRoleButton()
      Call CheckRestriction_EditMode_LockModeTechnicianRoleButton()
      Call CheckRestriction_EditMode_AddNewTechnicianRoleButton()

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

    If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      CheckRestriction_EditMode_SaveNewTechnicianRoleButton()
      CheckRestriction_EditMode_SaveTechnicianRoleButton()
      CheckRestriction_EditMode_DeleteTechnicianRoleButton()

    Else '--- NEW

      Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
      txtUserID.Value = Request.QueryString("uid")

      SetLimitedAdminAccess()
    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmUserGroup_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmUserGroup.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
    Dim lstRole As DropDownList = CType(frmUserGroup.FindControl("lstRole"), DropDownList)
    Dim objMessage As MessageObject = New MessageObject()

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Role_ID") = lstRole.SelectedValue
    e.Values("System_Code") = Request.QueryString("t")


    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.Values("Source_Table_Type") = ""
    End If

  End Sub

  Protected Sub frmUserGroup_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUserGroup.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
    Dim lstRole As DropDownList = CType(frmUserGroup.FindControl("lstRole"), DropDownList)


    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"


    e.NewValues("System_Code") = Request.QueryString("t")
    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.NewValues("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.NewValues("Source_Table_Type") = ""
    End If
  End Sub

  Protected Sub frmUserGroup_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmUserGroup.ItemDeleting

    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Dim txtRoleID As HiddenField = CType(frmUserGroup.FindControl("txtRoleID"), HiddenField)
    Dim txtRole As TextBox = CType(frmUserGroup.FindControl("txtRole"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmUserGroup.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Keys("User_ID") = txtUserID.Value
    e.Keys("Role_ID") = txtRoleID.Value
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

  Protected Sub dtsTechnicianRole_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsTechnicianRole.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewTechnicianRole_Click()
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

  Protected Sub dtsTechnicianRole_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsTechnicianRole.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewTechnicianRole_Click()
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

  Protected Sub dtsTechnicianRole_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsTechnicianRole.Deleted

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

  Protected Sub dtsTechnicianRole_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsTechnicianRole.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseTechnicianRole_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewTechnicianRole_Click()
    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Response.Redirect("HDPTechnicianRoleEntry.aspx?t=" & Request.QueryString("t") & "&uid=" & txtUserID.Value & "&sourceTable=" & Request.QueryString("sourceTable") & strTransType)
  End Sub

  Protected Sub btnAuditTechnicianRole_Click()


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
    Response.Redirect("HDPTechnicianEntry.aspx?t=" & Request.QueryString("t") & "&id=" & txtUserID.Value & "&sourceTable=" & Request.QueryString("sourceTable") & strTransType)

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
    Response.Redirect("HDPTechnicianEntry.aspx?t=" & Request.QueryString("t") & "&id=" & txtUserID.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable & strTransType)

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveTechnicianRole As Button = CType(frmUserGroup.FindControl("btnSaveTechnicianRole"), Button)
    Dim btnSaveNewTechnicianRole As Button = CType(frmUserGroup.FindControl("btnSaveNewTechnicianRole"), Button)
    Dim btnDeleteTechnicianRole As Button = CType(frmUserGroup.FindControl("btnDeleteTechnicianRole"), Button)
    Dim btnAddNewTechnicianRole As Button = CType(frmUserGroup.FindControl("btnAddNewTechnicianRole"), Button)
    Dim btnAuditTechnicianRole As Button = CType(frmUserGroup.FindControl("btnAuditTechnicianRole"), Button)

    If btnSaveTechnicianRole IsNot Nothing Then
      btnSaveTechnicianRole.Enabled = rBlnValue
      btnSaveTechnicianRole.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnSaveNewTechnicianRole IsNot Nothing Then
      btnSaveNewTechnicianRole.Enabled = rBlnValue
      btnSaveNewTechnicianRole.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    End If
    If btnDeleteTechnicianRole IsNot Nothing Then
      btnDeleteTechnicianRole.Enabled = rBlnValue
      btnDeleteTechnicianRole.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnAddNewTechnicianRole IsNot Nothing Then
      btnAddNewTechnicianRole.Enabled = rBlnValue
      btnAddNewTechnicianRole.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnAuditTechnicianRole IsNot Nothing Then
      btnAuditTechnicianRole.Enabled = Not rBlnValue
      btnAuditTechnicianRole.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub lstRole_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstRole As DropDownList = CType(frmUserGroup.FindControl("lstRole"), DropDownList)
    Call GeneralManager.AddBlankDropDown(lstRole, "")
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
    Dim lstRole As DropDownList = CType(frmUserGroup.FindControl("lstRole"), DropDownList)
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject
    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    If objUser IsNot Nothing Then
      If Not lstRole.Items.FindByText("SDAdmin") Is Nothing Then
        lstRole.Items.Remove(lstRole.Items.FindByText("SDAdmin"))
      End If
      'If Not lstRole.Items.FindByText("SDGuest") Is Nothing Then
      '  lstRole.Items.Remove(lstRole.Items.FindByText("SDGuest"))
      'End If
      'If Not lstRole.Items.FindByText("SDReport") Is Nothing Then
      '  lstRole.Items.Remove(lstRole.Items.FindByText("SDReport"))
      'End If
      If Not lstRole.Items.FindByText("LimitedAdmin") Is Nothing Then
        lstRole.Items.Remove(lstRole.Items.FindByText("LimitedAdmin"))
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

    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Dim objMessage As MessageObject = Nothing
    objMessage = New MessageObject()
    If tmrSessionExpiration IsNot Nothing Then
      Call LockingManager.ExtendLockRecord(GeneralManager.GetCurrentCompanyCode, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)
    Else
      Call LockingManager.ExtendLockRecord(GeneralManager.GetCurrentCompanyCode, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpirationInsert, txtStartSessionExpirationInsert, objMessage)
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
      Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
      Dim strLockedMessage As String = ""
      Dim strSessionID As String = UserManager.GetUserObjectProperty().Section_ID
      If txtUserID.Value = "" Then
        txtUserID.Value = Session("gSessionLogin").LockedSection_Key
      End If
      objLocking = LockingManager.GetLocking(strSessionID, txtUserID.Value, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        If tmrSessionExpiration Is Nothing Then
          Call LockingManager.LockRecord(GeneralManager.GetCurrentCompanyCode, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpirationInsert, tmrSessionExtensionInsert, txtStartSessionExpirationInsert, objMessage)
        Else
          Call LockingManager.LockRecord(GeneralManager.GetCurrentCompanyCode, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
        End If

      Else '--- Reactivate previous locked-record
        If (objLocking.Using_Previous_Session = "Y") Then

          Call SetEnableLockUnlockButton(True)


          If tmrSessionExpiration IsNot Nothing Then
            Call LockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
          Else
            Call LockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpirationInsert, tmrSessionExtensionInsert, txtStartSessionExpirationInsert, objMessage)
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

      Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)

      If tmrSessionExpiration IsNot Nothing Then
        Call LockingManager.UnlockRecord(GeneralManager.GetCurrentCompanyCode, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)
      Else
        Call LockingManager.UnlockRecord(GeneralManager.GetCurrentCompanyCode, UserManager.GetUserObjectProperty().Section_ID, txtUserID.Value, tmrSessionExpirationInsert, tmrSessionExtensionInsert, objMessage)
      End If


    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("HDUH002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("HDUH003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeTechnicianRoleButton()

    'Dim btnLockModeUserGroup As Button = CType(frmUserGroup.FindControl("btnLockModeUserGroup"), Button)

    'If (UserManager.GetIsRestrictedAccess("HDUH007", True)) Then
    '  btnLockModeUserGroup.Enabled = False
    '  btnLockModeUserGroup.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveTechnicianRoleButton()

    Dim btnSaveTechnicianRole As Button = CType(frmUserGroup.FindControl("btnSaveTechnicianRole"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH005", True)) Then
      btnSaveTechnicianRole.Enabled = False
      btnSaveTechnicianRole.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewTechnicianRoleButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserGroupButton and SaveUserGroupButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewTechnicianRole As Button = CType(frmUserGroup.FindControl("btnSaveNewTechnicianRole"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH004", True)) Or (UserManager.GetIsRestrictedAccess("HDUH005", True)) Then
      btnSaveNewTechnicianRole.Enabled = False
      btnSaveNewTechnicianRole.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteTechnicianRoleButton()

    Dim btnDeleteTechnicianRole As Button = CType(frmUserGroup.FindControl("btnDeleteTechnicianRole"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH006", True)) Then
      btnDeleteTechnicianRole.Enabled = False
      btnDeleteTechnicianRole.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewTechnicianRoleButton()

    Dim btnAddNewTechnicianRole As Button = CType(frmUserGroup.FindControl("btnAddNewTechnicianRole"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH004", True)) Then
      btnAddNewTechnicianRole.Enabled = False
      btnAddNewTechnicianRole.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditTechnicianRoleButton()

    'Dim btnAuditTechnicianRole As Button = CType(frmUserGroup.FindControl("btnAuditTechnicianRole"), Button)

    'If (UserManager.GetIsRestrictedAccess("HDUH008", True)) Then
    '  btnAuditTechnicianRole.Enabled = False
    '  btnAuditTechnicianRole.CssClass = "cssButtonDisabled"
    'End If

  End Sub

#End Region


End Class

