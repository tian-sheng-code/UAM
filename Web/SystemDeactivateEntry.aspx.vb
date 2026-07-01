Imports System.IO

Partial Class SystemDeactivateEntry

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
          frmData.DefaultMode = FormViewMode.Edit
          frmData.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        frmData.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)
      End If
      If (frmData.DefaultMode = FormViewMode.Edit) And (frmData.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()
    If (frmData.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If
  End Sub

  Protected Sub frmData_DataBound() Handles frmData.DataBound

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
      Dim lblPageTitle As Label = CType(frmData.FindControl("lblPageTitle"), Label)
      Dim lblSystemCode As Label = CType(frmData.FindControl("lblSystemCode"), Label)
      Dim lblSystemDescription As Label = CType(frmData.FindControl("lblSystemDescription"), Label)
      Dim lblConnServerName As Label = CType(frmData.FindControl("lblConnServerName"), Label)
      Dim lblConnDatabaseName As Label = CType(frmData.FindControl("lblConnDatabaseName"), Label)
      Dim lblConnUserID As Label = CType(frmData.FindControl("lblConnUserID"), Label)
      Dim lblConnPassword As Label = CType(frmData.FindControl("lblConnPassword"), Label)
      Dim lblSystemTemplate As Label = CType(frmData.FindControl("lblSystemTemplate"), Label)
      Dim lblRemark As Label = CType(frmData.FindControl("lblRemark"), Label)
      Dim lblStatus As Label = CType(frmData.FindControl("lblStatus"), Label)
      Dim btnSave As Button = CType(frmData.FindControl("btnSave"), Button)
      Dim btnSaveNew As Button = CType(frmData.FindControl("btnSaveNew"), Button)
      Dim btnClose As Button = CType(frmData.FindControl("btnClose"), Button)
      Dim rfvSystemDescription As RequiredFieldValidator = CType(frmData.FindControl("rfvSystemDescription"), RequiredFieldValidator)

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenSystemDeactivateEntry
      Page.Title = Resources.Caption.ScreenSystemDeactivateEntry
      lblSystemCode.Text = Resources.Caption.SystemCode
      lblSystemDescription.Text = Resources.Caption.SystemDescription
      lblConnServerName.Text = Resources.Caption.Server
      lblConnDatabaseName.Text = Resources.Caption.Database
      lblConnUserID.Text = Resources.Caption.ConnUserID
      lblConnPassword.Text = Resources.Caption.ConnPassword
      lblSystemTemplate.Text = Resources.Caption.SystemTemplate
      lblRemark.Text = Resources.Caption.Remark
      lblStatus.Text = Resources.Caption.Status
      btnSave.Text = Resources.Caption.ButtonSave
      btnSaveNew.Text = Resources.Caption.ButtonSaveNew
      btnClose.Text = Resources.Caption.ButtonClose

      'rfvSystemDescription.ErrorMessage = Resources.Message.SystemDescriptionRequired

      If (frmData.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim btnDelete As Button = CType(frmData.FindControl("btnDelete"), Button)
        Dim btnAddNew As Button = CType(frmData.FindControl("btnAddNew"), Button)
        Dim btnDeleteOK As Button = CType(frmData.FindControl("btnDeleteOK"), Button)
        Dim btnDeleteCancel As Button = CType(frmData.FindControl("btnDeleteCancel"), Button)
        Dim btnAudit As Button = CType(frmData.FindControl("btnAudit"), Button)
        Dim btnPrint As Button = CType(frmData.FindControl("btnPrint"), Button)
        Dim lblDeleteTitle As Label = CType(frmData.FindControl("lblDeleteTitle"), Label)
        Dim litDeleteConfirmation As Literal = CType(frmData.FindControl("litDeleteConfirmation"), Literal)

        '--- Set Language
        btnDelete.Text = Resources.Caption.ButtonDelete
        btnAddNew.Text = Resources.Caption.ButtonAddNew
        btnDeleteOK.Text = Resources.Caption.ButtonDelete
        btnDeleteCancel.Text = Resources.Caption.ButtonCancel
        btnAudit.Text = Resources.Caption.ButtonAudit
        btnPrint.Text = Resources.Caption.ButtonPrint
        lblDeleteTitle.Text = Resources.Caption.Confirmation
        litDeleteConfirmation.Text = Resources.Message.DeleteConfirmation

      Else '--- NEW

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
    '---     Sub btnLockMode_Click                                                     ---
    '-----------------------------------------------------------------------------------------

    If (frmData.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(blnEditMode) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeButton()
      Call CheckRestriction_EditMode_AddNewButton()
      Call CheckRestriction_EditMode_AuditButton()
      Call CheckRestriction_EditMode_PrintButton()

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

    If (frmData.CurrentMode = FormViewMode.Edit) Then '--- EDIT

    Else '--- NEW

    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmData_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmData.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmData.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatus As DropDownList = CType(frmData.FindControl("lstStatus"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Values("Status") = lstStatus.SelectedValue
    e.Values("Section_ID") = SystemDeactivateManager.GetSystemDeactivateObjectProperty().Section_ID


  End Sub

  Protected Sub frmData_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmData.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmData.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatus As DropDownList = CType(frmData.FindControl("lstStatus"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Status") = lstStatus.SelectedValue
    e.NewValues("Section_ID") = SystemDeactivateManager.GetSystemDeactivateObjectProperty().Section_ID

  End Sub

  Protected Sub frmData_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmData.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmData.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSystemCode As TextBox = CType(frmData.FindControl("txtSystemCode"), TextBox)

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("System_Code") = txtSystemCode.Text
    e.Keys("Section_ID") = SystemDeactivateManager.GetSystemDeactivateObjectProperty().Section_ID

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmData_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmData.ItemInserted

    GeneralManager.PreservedInsertedData(frmData, e)

  End Sub

  Protected Sub frmData_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmData.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmData, e)

  End Sub

  Protected Sub dtsData_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsData.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmData.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNew_Click()
      Else
        Response.Redirect("SystemDeactivateEntry.aspx?id=" & e.ReturnValue.ReturnKey)
      End If
    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsData_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsData.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmData.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNew_Click()
      Else
        Call BackToBrowsePage()
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsData_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsData.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsData_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsData.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNew_Click()
    Response.Redirect("SystemDeactivateEntry.aspx")
  End Sub

  Protected Sub btnLockMode_Click()

    Dim btnLockMode As Button = CType(frmData.FindControl("btnLockMode"), Button)

    frmData.DataBind()

    If (btnLockMode.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewButton()
      Call CheckRestriction_EditMode_AuditButton()
      Call CheckRestriction_EditMode_PrintButton()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveButton()
      Call CheckRestriction_EditMode_SaveNewButton()
      Call CheckRestriction_EditMode_DeleteButton()
    End If

  End Sub

  Protected Sub btnAudit_Click()

    Dim txtSystemCode As TextBox = CType(frmData.FindControl("txtSystemCode"), TextBox)

    Response.Redirect("SystemDeactivateAudit.aspx?id=" & txtSystemCode.Text)

  End Sub

  Protected Sub btnPrint_Click()

    Dim txtUserID As TextBox = CType(frmData.FindControl("txtUserID"), TextBox)
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.print();" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("SystemDeactivateBrowse.aspx")

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSave As Button = CType(frmData.FindControl("btnSave"), Button)
    Dim btnSaveNew As Button = CType(frmData.FindControl("btnSaveNew"), Button)
    Dim btnDelete As Button = CType(frmData.FindControl("btnDelete"), Button)
    Dim btnLockMode As Button = CType(frmData.FindControl("btnLockMode"), Button)
    Dim btnAddNew As Button = CType(frmData.FindControl("btnAddNew"), Button)
    Dim btnAudit As Button = CType(frmData.FindControl("btnAudit"), Button)
    Dim btnPrint As Button = CType(frmData.FindControl("btnPrint"), Button)
    Dim btnClose As Button = CType(frmData.FindControl("btnClose"), Button)

    btnSave.Visible = rBlnValue
    btnSaveNew.Visible = rBlnValue
    btnDelete.Visible = rBlnValue
    btnAddNew.Visible = Not rBlnValue
    btnAudit.Visible = Not rBlnValue
    btnPrint.Visible = Not rBlnValue
    btnClose.Visible = Not rBlnValue

    btnSave.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNew.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDelete.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNew.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAudit.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrint.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnClose.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockMode.CommandArgument = "View"
      btnLockMode.Text = Resources.Caption.ViewMode
      btnLockMode.CssClass = "cssButtonMid"
    Else
      btnLockMode.CommandArgument = "Edit"
      btnLockMode.Text = Resources.Caption.EditMode
      btnLockMode.CssClass = "cssButton"
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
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

    Dim txtCompanyCode As HiddenField = CType(frmData.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSystemCode As TextBox = CType(frmData.FindControl("txtSystemCode"), TextBox)
    Dim objMessage As MessageObject = Nothing

    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, SystemDeactivateManager.GetSystemDeactivateObjectProperty().Section_ID, txtSystemCode.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCompanyCode As HiddenField = CType(frmData.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSystemCode As TextBox = CType(frmData.FindControl("txtSystemCode"), TextBox)
      Dim strLockedMessage As String = ""


      Dim strSessionID As String = SystemDeactivateManager.GetSystemDeactivateObjectProperty().Section_ID
      Dim strRecordID As String = txtSystemCode.Text

      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, SystemDeactivateManager.GetSystemDeactivateObjectProperty().Section_ID, strRecordID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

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

      Dim txtCompanyCode As HiddenField = CType(frmData.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSystemCode As TextBox = CType(frmData.FindControl("txtSystemCode"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, SystemDeactivateManager.GetSystemDeactivateObjectProperty().Section_ID, txtSystemCode.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MSDA002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MSDA003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeButton()

    Dim btnLockMode As Button = CType(frmData.FindControl("btnLockMode"), Button)

    If (UserManager.GetIsRestrictedAccess("MSDA007", True)) Then
      btnLockMode.Enabled = False
      btnLockMode.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveButton()

    Dim btnSave As Button = CType(frmData.FindControl("btnSave"), Button)

    If (UserManager.GetIsRestrictedAccess("MSDA005", True)) Then
      btnSave.Enabled = False
      btnSave.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNew As Button = CType(frmData.FindControl("btnSaveNew"), Button)

    If (UserManager.GetIsRestrictedAccess("MSDA004", True)) Or (UserManager.GetIsRestrictedAccess("MSDA005", True)) Then
      btnSaveNew.Enabled = False
      btnSaveNew.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteButton()

    Dim btnDelete As Button = CType(frmData.FindControl("btnDelete"), Button)

    If (UserManager.GetIsRestrictedAccess("MSDA006", True)) Then
      btnDelete.Enabled = False
      btnDelete.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewButton()

    Dim btnAddNew As Button = CType(frmData.FindControl("btnAddNew"), Button)

    If (UserManager.GetIsRestrictedAccess("MSDA004", True)) Then
      btnAddNew.Enabled = False
      btnAddNew.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditButton()

    Dim btnAudit As Button = CType(frmData.FindControl("btnAudit"), Button)

    If (UserManager.GetIsRestrictedAccess("MSDA008", True)) Then
      btnAudit.Enabled = False
      btnAudit.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintButton()

    Dim btnPrint As Button = CType(frmData.FindControl("btnPrint"), Button)

    If (UserManager.GetIsRestrictedAccess("MSDA009", True)) Then
      btnPrint.Enabled = False
      btnPrint.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region

End Class

