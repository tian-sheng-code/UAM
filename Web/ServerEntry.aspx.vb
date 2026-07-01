Imports System.IO
Partial Class SystemEntryScreen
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
          frmSystem.DefaultMode = FormViewMode.Edit
          frmSystem.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        frmSystem.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)
      End If
      If (frmSystem.DefaultMode = FormViewMode.Edit) And (frmSystem.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()

    '-----------------------------------------------------------------------------------------
    '---  1. This section loads init box.                                                  ---
    '-----------------------------------------------------------------------------------------

    If (frmSystem.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If

  End Sub

  Protected Sub frmSystem_DataBound() Handles frmSystem.DataBound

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
      Dim lblPageTitle As Label = CType(frmSystem.FindControl("lblPageTitle"), Label)
      Dim lblSystemCode As Label = CType(frmSystem.FindControl("lblSystemCode"), Label)
      Dim lblSystemName As Label = CType(frmSystem.FindControl("lblSystemName"), Label)
      Dim lblSystemDescription As Label = CType(frmSystem.FindControl("lblSystemDescription"), Label)
      Dim lblSystemOwner As Label = CType(frmSystem.FindControl("lblSystemOwner"), Label)
      Dim lblTemplateURL As Label = CType(frmSystem.FindControl("lblTemplateURL"), Label)
      Dim lblSummary As Label = CType(frmSystem.FindControl("lblSummary"), Label)
      Dim btnSaveSystem As Button = CType(frmSystem.FindControl("btnSaveSystem"), Button)
      Dim btnSaveNewSystem As Button = CType(frmSystem.FindControl("btnSaveNewSystem"), Button)
      Dim btnCloseSystem As Button = CType(frmSystem.FindControl("btnCloseSystem"), Button)
     
      Dim txtSourceTable As HiddenField = CType(frmSystem.FindControl("txtSourceTable"), HiddenField)

      '--- Set Language
      lblSystemCode.Text = Resources.Caption.Code
      lblSystemName.Text = Resources.Caption.ShortName
      lblSystemDescription.Text = Resources.Caption.Description
      lblSystemOwner.Text = Resources.Caption.ApplicationOwner
      lblTemplateURL.Text = Resources.Caption.TemplateURL
      lblSummary.Text = Resources.Caption.Summary
      btnSaveSystem.Text = Resources.Caption.ButtonSave
      btnSaveNewSystem.Text = Resources.Caption.ButtonSaveNew
      btnCloseSystem.Text = Resources.Caption.ButtonClose

      lblPageTitle.Text = Resources.Caption.ScreenServerSetup & " > " & Resources.Caption.ScreenSystemEntry
      Page.Title = Resources.Caption.ScreenSystemEntry
      If (frmSystem.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteSystemConfirmation As Literal = CType(frmSystem.FindControl("litDeleteSystemConfirmation"), Literal)
        Dim btnDeleteSystem As Button = CType(frmSystem.FindControl("btnDeleteSystem"), Button)
        Dim btnAddNewSystem As Button = CType(frmSystem.FindControl("btnAddNewSystem"), Button)
        Dim btnDeleteSystemOK As Button = CType(frmSystem.FindControl("btnDeleteSystemOK"), Button)
        Dim btnDeleteSystemCancel As Button = CType(frmSystem.FindControl("btnDeleteSystemCancel"), Button)
        Dim btnAuditSystem As Button = CType(frmSystem.FindControl("btnAuditSystem"), Button)
        Dim btnPrintSystem As Button = CType(frmSystem.FindControl("btnPrintSystem"), Button)
        Dim lblDeleteSystemTitle As Label = CType(frmSystem.FindControl("lblDeleteSystemTitle"), Label)
        Dim lblMultipleRole As Label = CType(frmSystem.FindControl("lblMultipleRole"), Label)

        '--- Set Language
        litDeleteSystemConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteSystem.Text = Resources.Caption.ButtonDelete
        btnAddNewSystem.Text = Resources.Caption.ButtonAddNew
        btnDeleteSystemOK.Text = Resources.Caption.ButtonDelete
        btnDeleteSystemCancel.Text = Resources.Caption.ButtonCancel
        btnAuditSystem.Text = Resources.Caption.ButtonAudit
        btnPrintSystem.Text = Resources.Caption.ButtonPrint
        lblDeleteSystemTitle.Text = Resources.Caption.Confirmation
        lblMultipleRole.Text = Resources.Caption.MultipleRole
      Else '--- NEW

        '--- Control Declarations

        '--- Set Language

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
    '---     Sub btnLockModeSystem_Click                                                   ---
    '-----------------------------------------------------------------------------------------

    If (frmSystem.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(False) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeSystemButton()


    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()

    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If (frmSystem.CurrentMode = FormViewMode.Edit) Then '--- EDIT
      Dim txtSystemCode As TextBox = CType(frmSystem.FindControl("txtSystemCode"), TextBox)
      Dim ctrSystemDeptBrowse As SystemDeptBrowse = CType(frmSystem.FindControl("ctrSystemDeptBrowse"), SystemDeptBrowse)

      ctrSystemDeptBrowse.System_Code = txtSystemCode.Text
      ctrSystemDeptBrowse.SetSystemAccessCode()

      Dim txtMasterSystemGroup As HiddenField = CType(frmSystem.FindControl("txtMasterSystemGroup"), HiddenField)
      Dim lstMasterSystemGroup As DropDownList = CType(frmSystem.FindControl("lstMasterSystemGroup"), DropDownList)
      If Not lstMasterSystemGroup.Items.FindByValue(txtMasterSystemGroup.Value) Is Nothing Then
        lstMasterSystemGroup.SelectedValue = txtMasterSystemGroup.Value
      End If

    Else '--- NEW

      '--- Control Declarations

      '--- Set expression

    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmSystem_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmSystem.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmSystem.FindControl("txtSaveNew"), HiddenField)
    Dim lstMasterSystemGroup As DropDownList = CType(frmSystem.FindControl("lstMasterSystemGroup"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Values("System_GroupCode") = lstMasterSystemGroup.SelectedValue
  End Sub

  Protected Sub frmSystem_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmSystem.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmSystem.FindControl("txtSaveNew"), HiddenField)
    Dim ctrSystemDeptBrowse As SystemDeptBrowse = CType(frmSystem.FindControl("ctrSystemDeptBrowse"), SystemDeptBrowse)
    Dim txtSystemCode As TextBox = CType(frmSystem.FindControl("txtSystemCode"), TextBox)
    Dim lstMasterSystemGroup As DropDownList = CType(frmSystem.FindControl("lstMasterSystemGroup"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("System_GroupCode") = lstMasterSystemGroup.SelectedValue
  End Sub

  Protected Sub frmSystem_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmSystem.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmSystem.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSystemCode As TextBox = CType(frmSystem.FindControl("txtSystemCode"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmSystem.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("System_Code") = txtSystemCode.Text
    e.Keys("Section_ID") = txtSectionID.Value

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmSystem_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmSystem.ItemInserted

    GeneralManager.PreservedInsertedData(frmSystem, e)

  End Sub

  Protected Sub frmSystem_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmSystem.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmSystem, e)

  End Sub

  Protected Sub dtsSystem_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsSystem.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmSystem.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewSystem_Click()
      Else
        'Call BackToBrowsePage()
        Dim txtSystemCode As TextBox = CType(frmSystem.FindControl("txtSystemCode"), TextBox)
        Response.Redirect("ServerEntry.aspx?id=" & txtSystemCode.Text)
      End If
    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsSystem_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsSystem.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmSystem.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewSystem_Click()
      Else
        'Call BackToBrowsePage()
        Response.Redirect("ServerEntry.aspx?id=" & Request.QueryString("id"))
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsSystem_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsSystem.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsSystem_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsSystem.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseSystem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewSystem_Click()
    Dim strSourceTable As String = HttpUtility.UrlEncode(Request.QueryString("t"))
    Response.Redirect("ServerEntry.aspx")
  End Sub

  Protected Sub btnLockModeSystem_Click()

    Dim btnLockModeSystem As Button = CType(frmSystem.FindControl("btnLockModeSystem"), Button)
    Dim ctrSystemDeptBrowse As SystemDeptBrowse = CType(frmSystem.FindControl("ctrSystemDeptBrowse"), SystemDeptBrowse)

    If (btnLockModeSystem.CommandArgument = "View") Then

      'Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      'Call CheckRestriction_EditMode_AddNewSystemButton()
      'Call CheckRestriction_EditMode_AuditSystemButton()
      'Call CheckRestriction_EditMode_PrintSystemButton()
      'ctrSystemDeptBrowse.Lock_Mode = False
      'frmSystem.DataBind()
      Dim txtSystemCode As TextBox = CType(frmSystem.FindControl("txtSystemCode"), TextBox)
      Response.Redirect("ServerEntry.aspx?id=" & txtSystemCode.Text)
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveSystemButton()

      ctrSystemDeptBrowse.Lock_Mode = True

    End If

  End Sub

  Protected Sub btnAuditSystem_Click()

    Dim txtSystemCode As TextBox = CType(frmSystem.FindControl("txtSystemCode"), TextBox)
    Dim txtSourceTable As HiddenField = CType(frmSystem.FindControl("txtSourceTable"), HiddenField)

    Response.Redirect("SystemAudit.aspx?id=" & txtSystemCode.Text)

  End Sub

  Protected Sub btnPrintSystem_Click()

    Dim txtSystemCode As TextBox = CType(frmSystem.FindControl("txtSystemCode"), TextBox)
    Dim txtSourceTable As HiddenField = CType(frmSystem.FindControl("txtSourceTable"), HiddenField)

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim txtSourceTable As HiddenField = CType(frmSystem.FindControl("txtSourceTable"), HiddenField)
    Response.Redirect("ServerBrowse.aspx")

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveSystem As Button = CType(frmSystem.FindControl("btnSaveSystem"), Button)
    Dim btnSaveNewSystem As Button = CType(frmSystem.FindControl("btnSaveNewSystem"), Button)
    Dim btnDeleteSystem As Button = CType(frmSystem.FindControl("btnDeleteSystem"), Button)
    Dim btnLockModeSystem As Button = CType(frmSystem.FindControl("btnLockModeSystem"), Button)
    Dim btnAddNewSystem As Button = CType(frmSystem.FindControl("btnAddNewSystem"), Button)
    Dim btnAuditSystem As Button = CType(frmSystem.FindControl("btnAuditSystem"), Button)
    Dim btnPrintSystem As Button = CType(frmSystem.FindControl("btnPrintSystem"), Button)
    Dim btnCloseSystem As Button = CType(frmSystem.FindControl("btnCloseSystem"), Button)
    Dim ctrSystemDeptBrowse As SystemDeptBrowse = CType(frmSystem.FindControl("ctrSystemDeptBrowse"), SystemDeptBrowse)

    btnSaveSystem.Visible = rBlnValue
    btnSaveNewSystem.Visible = rBlnValue
    btnDeleteSystem.Visible = rBlnValue
    btnAddNewSystem.Visible = Not rBlnValue
    btnAuditSystem.Visible = Not rBlnValue
    btnPrintSystem.Visible = Not rBlnValue
    btnCloseSystem.Visible = Not rBlnValue

    btnSaveSystem.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewSystem.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteSystem.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewSystem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditSystem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintSystem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButtonMid")
    btnCloseSystem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeSystem.CommandArgument = "View"
      btnLockModeSystem.Text = Resources.Caption.ViewMode
      btnLockModeSystem.CssClass = "cssButtonMid"
    Else
      btnLockModeSystem.CommandArgument = "Edit"
      btnLockModeSystem.Text = Resources.Caption.EditMode
      ' LockingManager.SetEnableDisableObjectOnForm(ctrSystemDeptBrowse, rBlnValue)
      ctrSystemDeptBrowse.Lock_Mode = rBlnValue
      btnLockModeSystem.CssClass = "cssButton"
    End If

    'LockingManager.SetEnableDisableObjectOnForm(ctrSystemDeptBrowse, rBlnValue)
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

#Region "Other Events"

  Protected Sub lstMasterSystemGroup_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Call GeneralManager.AddBlankDropDownAll(CType(sender, DropDownList), "")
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

    Dim txtCompanyCode As HiddenField = CType(frmSystem.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSourceTable As HiddenField = CType(frmSystem.FindControl("txtSourceTable"), HiddenField)
    Dim txtSystemCode As TextBox = CType(frmSystem.FindControl("txtSystemCode"), TextBox)
    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, SystemAccessManager.GetSystemObjectProperty().Section_ID, txtSystemCode.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

  End Sub

  Private Sub CheckLockedRecord()

    '--------------------------------------------------------------------------------------------
    '---  1. This section checks whether or not record is being locked.                       ---
    '---  2. If not locked, then lock the record now.                                         ---
    '---  3. If locked, check whether was it locked by the same user. if yes then reactivate. ---
    '---  4. If locked by other people then check the expiration, if expire then release.     ---
    '---  5. If locked by other people and not expire, then pop-up a message.                 ---
    '--------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      Dim objLocking As Locking = Nothing
      Dim txtCompanyCode As HiddenField = CType(frmSystem.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmSystem.FindControl("txtSourceTable"), HiddenField)
      Dim txtSystemCode As TextBox = CType(frmSystem.FindControl("txtSystemCode"), TextBox)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = SystemAccessManager.GetSystemObjectProperty().Section_ID
      Dim strRecordID As String = txtSystemCode.Text


      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, SystemAccessManager.GetSystemObjectProperty().Section_ID, txtSystemCode.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
      Else '--- Reactivate previous locked-record
        If (objLocking.Using_Previous_Session = "Y") Then
          Call SetEnableLockUnlockButton(True)
          Call LockingManager.ReactivatePreviousLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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

      Dim txtCompanyCode As HiddenField = CType(frmSystem.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmSystem.FindControl("txtSourceTable"), HiddenField)
      Dim txtSystemCode As TextBox = CType(frmSystem.FindControl("txtSystemCode"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, SystemAccessManager.GetSystemObjectProperty().Section_ID, txtSystemCode.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)
    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MSYS003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MSYS003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeSystemButton()

    Dim btnLockModeSystem As Button = CType(frmSystem.FindControl("btnLockModeSystem"), Button)

    If (UserManager.GetIsRestrictedAccess("MSYS007", True)) Then
      btnLockModeSystem.Visible = False
      btnLockModeSystem.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveSystemButton()

    Dim btnSaveSystem As Button = CType(frmSystem.FindControl("btnSaveSystem"), Button)

    If (UserManager.GetIsRestrictedAccess("MSYS004", True)) Then
      btnSaveSystem.Visible = False
      btnSaveSystem.CssClass = "cssButtonDisabled"
    End If

  End Sub


#End Region

End Class

