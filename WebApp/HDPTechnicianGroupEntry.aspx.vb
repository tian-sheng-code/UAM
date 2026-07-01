Imports System.IO
Partial Class HDPTechnicianGroupEntry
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
      Dim btnSaveTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnSaveTechnicianGroup"), Button)
      Dim btnSaveNewTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnSaveNewTechnicianGroup"), Button)
      Dim btnCloseTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnCloseTechnicianGroup"), Button)
      Dim lblGroup As Label = CType(frmUserGroup.FindControl("lblGroup"), Label)

      '--- Set Language
      btnSaveTechnicianGroup.Text = Resources.Caption.ButtonSave
      btnSaveNewTechnicianGroup.Text = Resources.Caption.ButtonSaveNew
      btnCloseTechnicianGroup.Text = Resources.Caption.ButtonClose

      lblGroup.Text = Resources.HDPCaption.Group

      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry & " > " & objSystemAccess.System_Description & " " & Resources.HDPCaption.ScreenUserGroupEntry
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserGroupEntry


      If (frmUserGroup.CurrentMode = FormViewMode.Edit) Then '--- EDIT
        '--- Control Declarations

        Dim litDeleteTechnicianGroupConfirmation As Literal = CType(frmUserGroup.FindControl("litDeleteTechnicianGroupConfirmation"), Literal)
        Dim btnDeleteTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnDeleteTechnicianGroup"), Button)
        Dim btnAddNewTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnAddNewTechnicianGroup"), Button)
        Dim btnDeleteTechnicianGroupOK As Button = CType(frmUserGroup.FindControl("btnDeleteTechnicianGroupOK"), Button)
        Dim btnDeleteTechnicianGroupCancel As Button = CType(frmUserGroup.FindControl("btnDeleteTechnicianGroupCancel"), Button)
        Dim btnAuditTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnAuditTechnicianGroup"), Button)
        Dim lblDeleteTechnicianGroupTitle As Label = CType(frmUserGroup.FindControl("lblDeleteTechnicianGroupTitle"), Label)

        '--- Set Language

        litDeleteTechnicianGroupConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteTechnicianGroup.Text = Resources.Caption.ButtonDelete
        btnAddNewTechnicianGroup.Text = Resources.Caption.ButtonAddNew
        btnDeleteTechnicianGroupOK.Text = Resources.Caption.ButtonDelete
        btnDeleteTechnicianGroupCancel.Text = Resources.Caption.ButtonCancel
        btnAuditTechnicianGroup.Text = Resources.Caption.ButtonAudit
        lblDeleteTechnicianGroupTitle.Text = Resources.Caption.Confirmation

      Else '--- NEW

        '--- Control Declarations
        Dim rfvGroup As RequiredFieldValidator = CType(frmUserGroup.FindControl("rfvGroup"), RequiredFieldValidator)

        '--- Set Language
        rfvGroup.ErrorMessage = Resources.HDPMessage.GroupRequired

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
      Call CheckRestriction_EditMode_AuditTechnicianGroupButton()
      Call CheckRestriction_EditMode_LockModeTechnicianGroupButton()
      Call CheckRestriction_EditMode_AddNewTechnicianGroupButton()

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

      CheckRestriction_EditMode_SaveNewTechnicianGroupButton()
      CheckRestriction_EditMode_SaveTechnicianGroupButton()
      CheckRestriction_EditMode_DeleteTechnicianGroupButton()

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
    Dim lstGroup As DropDownList = CType(frmUserGroup.FindControl("lstGroup"), DropDownList)
    Dim objMessage As MessageObject = New MessageObject()

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Group_ID") = lstGroup.SelectedValue
    e.Values("System_Code") = Request.QueryString("t")


    If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
      e.Values("Source_Table_Type") = GeneralManager.GetTemporaryTable
    Else
      e.Values("Source_Table_Type") = ""
    End If

  End Sub

  Protected Sub frmUserGroup_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmUserGroup.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
    Dim lstGroup As DropDownList = CType(frmUserGroup.FindControl("lstGroup"), DropDownList)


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
    Dim txtGroupID As HiddenField = CType(frmUserGroup.FindControl("txtGroupID"), HiddenField)
    Dim txtGroup As TextBox = CType(frmUserGroup.FindControl("txtGroup"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmUserGroup.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Keys("User_ID") = txtUserID.Value
    e.Keys("Group_ID") = txtGroupID.Value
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

  Protected Sub dtsTechnicianGroup_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsTechnicianGroup.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewTechnicianGroup_Click()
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

  Protected Sub dtsTechnicianGroup_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsTechnicianGroup.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmUserGroup.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewTechnicianGroup_Click()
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

  Protected Sub dtsTechnicianGroup_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsTechnicianGroup.Deleted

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

  Protected Sub dtsTechnicianGroup_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsTechnicianGroup.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseTechnicianGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewTechnicianGroup_Click()
    Dim txtUserID As HiddenField = CType(frmUserGroup.FindControl("txtUserID"), HiddenField)
    Dim strTransType As String = String.Empty
    If Request.QueryString("type") IsNot Nothing Then
      strTransType = "&type=" & Request.QueryString("type")
    End If
    Response.Redirect("HDPTechnicianGroupEntry.aspx?t=" & Request.QueryString("t") & "&uid=" & txtUserID.Value & "&sourceTable=" & Request.QueryString("sourceTable") & strTransType)
  End Sub

  Protected Sub btnAuditTechnicianGroup_Click()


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

    Dim btnSaveTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnSaveTechnicianGroup"), Button)
    Dim btnSaveNewTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnSaveNewTechnicianGroup"), Button)
    Dim btnDeleteTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnDeleteTechnicianGroup"), Button)
    Dim btnAddNewTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnAddNewTechnicianGroup"), Button)
    Dim btnAuditTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnAuditTechnicianGroup"), Button)

    If btnSaveTechnicianGroup IsNot Nothing Then
      btnSaveTechnicianGroup.Enabled = rBlnValue
      btnSaveTechnicianGroup.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnSaveNewTechnicianGroup IsNot Nothing Then
      btnSaveNewTechnicianGroup.Enabled = rBlnValue
      btnSaveNewTechnicianGroup.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    End If
    If btnDeleteTechnicianGroup IsNot Nothing Then
      btnDeleteTechnicianGroup.Enabled = rBlnValue
      btnDeleteTechnicianGroup.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnAddNewTechnicianGroup IsNot Nothing Then
      btnAddNewTechnicianGroup.Enabled = rBlnValue
      btnAddNewTechnicianGroup.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    End If
    If btnAuditTechnicianGroup IsNot Nothing Then
      btnAuditTechnicianGroup.Enabled = Not rBlnValue
      btnAuditTechnicianGroup.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub lstGroup_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstGroup As DropDownList = CType(frmUserGroup.FindControl("lstGroup"), DropDownList)
    Call GeneralManager.AddBlankDropDown(lstGroup, "")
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
    Dim lstGroup As DropDownList = CType(frmUserGroup.FindControl("lstGroup"), DropDownList)
    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject
    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    If objUser IsNot Nothing Then
      If Not lstGroup.Items.FindByText("SDAdmin") Is Nothing Then
        lstGroup.Items.Remove(lstGroup.Items.FindByText("SDAdmin"))
      End If
      'If Not lstGroup.Items.FindByText("SDGuest") Is Nothing Then
      '  lstGroup.Items.Remove(lstGroup.Items.FindByText("SDGuest"))
      'End If
      'If Not lstGroup.Items.FindByText("SDReport") Is Nothing Then
      '  lstGroup.Items.Remove(lstGroup.Items.FindByText("SDReport"))
      'End If
      If Not lstGroup.Items.FindByText("LimitedAdmin") Is Nothing Then
        lstGroup.Items.Remove(lstGroup.Items.FindByText("LimitedAdmin"))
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

  Private Sub CheckRestriction_EditMode_LockModeTechnicianGroupButton()

    'Dim btnLockModeUserGroup As Button = CType(frmUserGroup.FindControl("btnLockModeUserGroup"), Button)

    'If (UserManager.GetIsRestrictedAccess("HDUH007", True)) Then
    '  btnLockModeUserGroup.Enabled = False
    '  btnLockModeUserGroup.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveTechnicianGroupButton()

    Dim btnSaveTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnSaveTechnicianGroup"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH005", True)) Then
      btnSaveTechnicianGroup.Enabled = False
      btnSaveTechnicianGroup.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewTechnicianGroupButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserGroupButton and SaveUserGroupButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnSaveNewTechnicianGroup"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH004", True)) Or (UserManager.GetIsRestrictedAccess("HDUH005", True)) Then
      btnSaveNewTechnicianGroup.Enabled = False
      btnSaveNewTechnicianGroup.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteTechnicianGroupButton()

    Dim btnDeleteTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnDeleteTechnicianGroup"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH006", True)) Then
      btnDeleteTechnicianGroup.Enabled = False
      btnDeleteTechnicianGroup.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewTechnicianGroupButton()

    Dim btnAddNewTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnAddNewTechnicianGroup"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUH004", True)) Then
      btnAddNewTechnicianGroup.Enabled = False
      btnAddNewTechnicianGroup.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditTechnicianGroupButton()

    'Dim btnAuditTechnicianGroup As Button = CType(frmUserGroup.FindControl("btnAuditTechnicianGroup"), Button)

    'If (UserManager.GetIsRestrictedAccess("HDUH008", True)) Then
    '  btnAuditTechnicianGroup.Enabled = False
    '  btnAuditTechnicianGroup.CssClass = "cssButtonDisabled"
    'End If

  End Sub

#End Region

End Class
