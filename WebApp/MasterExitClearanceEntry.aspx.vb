Imports System.IO
Imports System.Collections.Generic

Partial Class MasterExitClearanceEntry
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
          frmExitClearance.DefaultMode = FormViewMode.Edit
          frmExitClearance.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        frmExitClearance.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)
      End If
      If (frmExitClearance.DefaultMode = FormViewMode.Edit) And (frmExitClearance.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()

    '-----------------------------------------------------------------------------------------
    '---  1. This section loads init box.                                                  ---
    '-----------------------------------------------------------------------------------------

    If (frmExitClearance.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If

  End Sub

  Protected Sub frmExitClearance_DataBound() Handles frmExitClearance.DataBound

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
      txtUserID.Value = GeneralManager.GetCurrentUserID

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmExitClearance.FindControl("lblPageTitle"), Label)
      Dim lblCode As Label = CType(frmExitClearance.FindControl("lblCode"), Label)
      Dim lblDescription As Label = CType(frmExitClearance.FindControl("lblDescription"), Label)
      Dim lblDescriptionLocal As Label = CType(frmExitClearance.FindControl("lblDescriptionLocal"), Label)
      Dim lblExitClearanceHandler As Label = CType(frmExitClearance.FindControl("lblExitClearanceHandler"), Label)
      Dim lblMandatory As Label = CType(frmExitClearance.FindControl("lblMandatory"), Label)
      Dim lblSequence As Label = CType(frmExitClearance.FindControl("lblSequence"), Label)
      Dim lblStatus As Label = CType(frmExitClearance.FindControl("lblStatus"), Label)

      Dim btnSaveMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnSaveMasterExitClearance"), Button)
      Dim btnSaveNewMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnSaveNewMasterExitClearance"), Button)
      Dim btnCloseMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnCloseMasterExitClearance"), Button)
      Dim rfvDescription As RequiredFieldValidator = CType(frmExitClearance.FindControl("rfvDescription"), RequiredFieldValidator)

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenMasterExitClearanceChecklistEntry
      lblCode.Text = Resources.Caption.Code
      lblDescription.Text = Resources.Caption.Description
      lblDescriptionLocal.Text = Resources.Caption.DescriptionLocal
      lblExitClearanceHandler.Text = Resources.Caption.Handler
      lblMandatory.Text = Resources.Caption.Mandatory
      If Not lblSequence Is Nothing Then
        lblSequence.Text = Resources.Caption.SequenceNo
      End If
      lblStatus.Text = Resources.Caption.Status

      btnSaveMasterExitClearance.Text = Resources.Caption.ButtonSave
      btnSaveNewMasterExitClearance.Text = Resources.Caption.ButtonSaveNew
      btnCloseMasterExitClearance.Text = Resources.Caption.ButtonClose
      If Not rfvDescription Is Nothing Then
        rfvDescription.ErrorMessage = Resources.Message.DescriptionRequired
      End If



      If (frmExitClearance.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteMasterConfirmation As Literal = CType(frmExitClearance.FindControl("litDeleteMasterConfirmation"), Literal)
        Dim btnDeleteMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnDeleteMasterExitClearance"), Button)
        Dim btnAddNewMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnAddNewMasterExitClearance"), Button)
        Dim btnDeleteMasterOK As Button = CType(frmExitClearance.FindControl("btnDeleteMasterOK"), Button)
        Dim btnDeleteMasterCancel As Button = CType(frmExitClearance.FindControl("btnDeleteMasterCancel"), Button)
        Dim btnAuditMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnAuditMasterExitClearance"), Button)
        Dim btnPrintMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnPrintMasterExitClearance"), Button)
        Dim rfvSequence As RequiredFieldValidator = CType(frmExitClearance.FindControl("rfvSequence"), RequiredFieldValidator)
        Dim rvdSequence As RangeValidator = CType(frmExitClearance.FindControl("rvdSequence"), RangeValidator)
        Dim lblDeleteMasterTitle As Label = CType(frmExitClearance.FindControl("lblDeleteMasterTitle"), Label)

        '--- Set Language
        litDeleteMasterConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteMasterExitClearance.Text = Resources.Caption.ButtonDelete
        btnAddNewMasterExitClearance.Text = Resources.Caption.ButtonAddNew
        btnDeleteMasterOK.Text = Resources.Caption.ButtonDelete
        btnDeleteMasterCancel.Text = Resources.Caption.ButtonCancel
        btnAuditMasterExitClearance.Text = Resources.Caption.ButtonAudit
        btnPrintMasterExitClearance.Text = Resources.Caption.ButtonPrint
        lblDeleteMasterTitle.Text = Resources.Caption.Confirmation
        rfvSequence.ErrorMessage = Resources.Message.SequenceNoRequired
        rvdSequence.ErrorMessage = Resources.Message.SequenceNoRequired
        lblSequence.Text = Resources.Caption.SequenceNo

      Else '--- NEW

        '--- Control Declarations
        Dim rfvCode As RequiredFieldValidator = CType(frmExitClearance.FindControl("rfvCode"), RequiredFieldValidator)
        Dim revCode As RegularExpressionValidator = CType(frmExitClearance.FindControl("revCode"), RegularExpressionValidator)
        Dim rfvExitClearanceHandler As RequiredFieldValidator = CType(frmExitClearance.FindControl("rfvExitClearanceHandler"), RequiredFieldValidator)

        '--- Set Language
        rfvCode.ErrorMessage = Resources.Message.CodeRequired
        revCode.ErrorMessage = Resources.Message.RegularExpressionValidatorURL
        rfvExitClearanceHandler.ErrorMessage = Resources.Message.HandlerRequired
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
    '---     Sub btnLockModeMaster_Click                                                   ---
    '-----------------------------------------------------------------------------------------

    If (frmExitClearance.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(False) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeMasterButton()
      Call CheckRestriction_EditMode_AddNewMasterButton()
      Call CheckRestriction_EditMode_AuditMasterButton()
      Call CheckRestriction_EditMode_PrintMasterButton()
      Call CheckRestriction_EditMode_SaveMasterButton()
      Call CheckRestriction_EditMode_SaveNewMasterButton()
      Call CheckRestriction_EditMode_DeleteMasterButton()

    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()
      Call CheckRestriction_EditMode_SaveMasterButton()
      Call CheckRestriction_EditMode_SaveNewMasterButton()
    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If (frmExitClearance.CurrentMode = FormViewMode.Edit) Then '--- EDIT

    Else '--- NEW

      '--- Control Declarations
      Dim revCode As RegularExpressionValidator = CType(frmExitClearance.FindControl("revCode"), RegularExpressionValidator)

      '--- Set expression
      revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

    End If

  End Sub

#End Region

#Region "Button Action"
  Protected Sub btnCloseMasterExitClearance_Click()
    Call BackToBrowsePage()
  End Sub


  Protected Sub btnLockModeMasterExitClearance_Click()

    Dim btnLockModeMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnLockModeMasterExitClearance"), Button)

    If (btnLockModeMasterExitClearance.CommandArgument = "View") Then

      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewMasterButton()
      Call CheckRestriction_EditMode_AuditMasterButton()
      Call CheckRestriction_EditMode_PrintMasterButton()
      frmExitClearance.DataBind()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveMasterButton()
      Call CheckRestriction_EditMode_SaveNewMasterButton()
      Call CheckRestriction_EditMode_DeleteMasterButton()
    End If
  End Sub


  Protected Sub btnAddNewMasterExitClearance_Click()
    Response.Redirect("MasterExitClearanceEntry.aspx")
  End Sub

  Protected Sub btnAuditMasterExitClearance_Click()

    Dim txtCode As TextBox = CType(frmExitClearance.FindControl("txtCode"), TextBox)

    Response.Redirect("MasterExitClearanceAudit.aspx?id=" & txtCode.Text)

  End Sub

  Protected Sub btnPrintMasterExitClearance_Click()
    'empty
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("MasterExitClearanceBrowse.aspx")

  End Sub
   
  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnSaveMasterExitClearance"), Button)
    Dim btnSaveNewMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnSaveNewMasterExitClearance"), Button)
    Dim btnDeleteMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnDeleteMasterExitClearance"), Button)
    Dim btnLockModeMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnLockModeMasterExitClearance"), Button)
    Dim btnAddNewMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnAddNewMasterExitClearance"), Button)
    Dim btnAuditMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnAuditMasterExitClearance"), Button)
    Dim btnPrintMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnPrintMasterExitClearance"), Button)
    Dim btnCloseMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnCloseMasterExitClearance"), Button)

    btnSaveMasterExitClearance.Visible = rBlnValue
    btnSaveNewMasterExitClearance.Visible = rBlnValue
    btnDeleteMasterExitClearance.Visible = rBlnValue
    btnAddNewMasterExitClearance.Visible = Not rBlnValue
    btnAuditMasterExitClearance.Visible = Not rBlnValue
    btnPrintMasterExitClearance.Visible = Not rBlnValue
    btnCloseMasterExitClearance.Visible = Not rBlnValue

    btnSaveMasterExitClearance.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewMasterExitClearance.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteMasterExitClearance.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewMasterExitClearance.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditMasterExitClearance.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintMasterExitClearance.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCloseMasterExitClearance.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeMasterExitClearance.CommandArgument = "View"
      btnLockModeMasterExitClearance.Text = Resources.Caption.ViewMode
      btnLockModeMasterExitClearance.CssClass = "cssButtonMid"
    Else
      btnLockModeMasterExitClearance.CommandArgument = "Edit"
      btnLockModeMasterExitClearance.Text = Resources.Caption.EditMode
      btnLockModeMasterExitClearance.CssClass = "cssButton"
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

    Dim txtCompanyCode As HiddenField = CType(frmExitClearance.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSourceTable As HiddenField = CType(frmExitClearance.FindControl("txtSourceTable"), HiddenField)
    Dim txtCode As TextBox = CType(frmExitClearance.FindControl("txtCode"), TextBox)
    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Section_ID, txtCode.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

  End Sub

  Private Sub CheckLockedRecord()

    ''--------------------------------------------------------------------------------------------
    ''---  1. This section checks whether or not record is being locked.                       ---
    ''---  2. If not locked, then lock the record now.                                         ---
    ''---  3. If locked, check whether was it locked by the same user. if yes then reactivate. ---
    ''---  4. If locked by other people then check the expiration, if expire then release.     ---
    ''---  5. If locked by other people and not expire, then pop-up a message.                 ---
    ''--------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      Dim objLocking As Locking = Nothing
      Dim txtCompanyCode As HiddenField = CType(frmExitClearance.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmExitClearance.FindControl("txtSourceTable"), HiddenField)
      Dim txtCode As TextBox = CType(frmExitClearance.FindControl("txtCode"), TextBox)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = ExitClearanceDetailManager.GetMasterExitClearanceObjectProperty().Section_ID  'MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Section_ID
      Dim strRecordID As String = txtCode.Text


      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, strSessionID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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

      Dim txtCompanyCode As HiddenField = CType(frmExitClearance.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmExitClearance.FindControl("txtSourceTable"), HiddenField)
      Dim txtCode As TextBox = CType(frmExitClearance.FindControl("txtCode"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, ExitClearanceDetailManager.GetMasterExitClearanceObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)
    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Other Event"

  Protected Sub lstExitClearanceHandler_DataBound()
    Dim lstExitClearanceHandler As DropDownList = CType(frmExitClearance.FindControl("lstExitClearanceHandler"), DropDownList)

    If frmExitClearance.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstExitClearanceHandler, lstExitClearanceHandler.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstExitClearanceHandler, String.Empty)
    End If
  End Sub
  Protected Sub lstMandatory_DataBound()
    Dim lstMandatory As DropDownList = CType(frmExitClearance.FindControl("lstMandatory"), DropDownList)

    'lstMandatory.SelectedValue = GeneralManager.GetYesCode

  End Sub

  Protected Sub lstStatusCode_DataBound()
    Dim lstStatusCode As DropDownList = CType(frmExitClearance.FindControl("lstStatusCode"), DropDownList)

    'If frmExitClearance.CurrentMode = FormViewMode.Edit Then
    '  GeneralManager.AddBlankDropDown(lstStatusCode, lstStatusCode.SelectedValue)
    'Else
    '  GeneralManager.AddBlankDropDown(lstStatusCode, String.Empty)
    'End If
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MECH002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MECH003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeMasterButton()

    Dim btnLockModeMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnLockModeMasterExitClearance"), Button)

    If (UserManager.GetIsRestrictedAccess("MECH007", True)) Then
      btnLockModeMasterExitClearance.Visible = False
      btnLockModeMasterExitClearance.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveMasterButton()

    Dim btnSaveMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnSaveMasterExitClearance"), Button)

    If (UserManager.GetIsRestrictedAccess("MECH005", True)) Then
      btnSaveMasterExitClearance.Visible = False
      btnSaveMasterExitClearance.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewMasterButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnSaveNewMasterExitClearance"), Button)

    If (UserManager.GetIsRestrictedAccess("MECH004", True)) Or (UserManager.GetIsRestrictedAccess("MECH005", True)) Then
      btnSaveNewMasterExitClearance.Visible = False
      btnSaveNewMasterExitClearance.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteMasterButton()

    Dim btnDeleteMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnDeleteMasterExitClearance"), Button)

    If (UserManager.GetIsRestrictedAccess("MECH006", True)) Then
      btnDeleteMasterExitClearance.Visible = False
      btnDeleteMasterExitClearance.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewMasterButton()

    Dim btnAddNewMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnAddNewMasterExitClearance"), Button)

    If (UserManager.GetIsRestrictedAccess("MECH004", True)) Then
      btnAddNewMasterExitClearance.Visible = False
      btnAddNewMasterExitClearance.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditMasterButton()

    Dim btnAuditMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnAuditMasterExitClearance"), Button)

    If (UserManager.GetIsRestrictedAccess("MECH008", True)) Then
      btnAuditMasterExitClearance.Visible = False
      btnAuditMasterExitClearance.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintMasterButton()

    Dim btnPrintMasterExitClearance As Button = CType(frmExitClearance.FindControl("btnPrintMaster"), Button)

    If (UserManager.GetIsRestrictedAccess("MECH009", True)) Then
      btnPrintMasterExitClearance.Visible = False
      btnPrintMasterExitClearance.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmExitClearance_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmExitClearance.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmExitClearance.FindControl("txtSaveNew"), HiddenField)
    Dim txtCode As TextBox = CType(frmExitClearance.FindControl("txtCode"), TextBox)
    Dim txtDescription As TextBox = CType(frmExitClearance.FindControl("txtDescription"), TextBox)
    Dim txtDescriptionLocal As TextBox = CType(frmExitClearance.FindControl("txtDescriptionLocal"), TextBox)
    Dim lstExitClearanceHandler As DropDownList = CType(frmExitClearance.FindControl("lstExitClearanceHandler"), DropDownList)
    Dim txtSequence As TextBox = CType(frmExitClearance.FindControl("txtSequence"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmExitClearance.FindControl("lstStatusCode"), DropDownList)
    Dim lstMandatory As DropDownList = CType(frmExitClearance.FindControl("lstMandatory"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode

    e.Values("ExitClearanceCheckList_Code") = txtCode.Text
    e.Values("ExitClearanceCheckList_Desc") = txtDescription.Text
    e.Values("ExitClearanceCheckList_DescLocal") = txtDescriptionLocal.Text
    e.Values("ExitClearanceCheckList_HandlerCode") = lstExitClearanceHandler.SelectedValue
    e.Values("Mandatory") = lstMandatory.SelectedValue
    e.Values("Status") = lstStatusCode.SelectedValue


  End Sub

  Protected Sub frmExitClearance_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmExitClearance.ItemUpdating


    Dim txtSaveNew As HiddenField = CType(frmExitClearance.FindControl("txtSaveNew"), HiddenField)
    Dim txtDescription As TextBox = CType(frmExitClearance.FindControl("txtDescription"), TextBox)
    Dim txtDescriptionLocal As TextBox = CType(frmExitClearance.FindControl("txtDescriptionLocal"), TextBox)
    Dim txtExitClearanceHandler As TextBox = CType(frmExitClearance.FindControl("txtExitClearanceHandler"), TextBox)
    Dim txtSequence As TextBox = CType(frmExitClearance.FindControl("txtSequence"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmExitClearance.FindControl("lstStatusCode"), DropDownList)
    Dim lstMandatory As DropDownList = CType(frmExitClearance.FindControl("lstMandatory"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("ExitClearanceCheckList_Desc") = txtDescription.Text
    e.NewValues("ExitClearanceCheckList_DescLocal") = txtDescriptionLocal.Text
    e.NewValues("ExitClearanceCheckList_HandlerCode") = txtExitClearanceHandler.Text
    e.NewValues("Mandatory") = lstMandatory.SelectedValue
    e.NewValues("Sequence") = txtSequence.Text
    e.NewValues("Status") = lstStatusCode.SelectedValue

  End Sub

  Protected Sub frmExitClearance_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmExitClearance.ItemDeleting


    Dim txtSourceTable As HiddenField = CType(frmExitClearance.FindControl("txtSourceTable"), HiddenField)
    Dim txtCompanyCode As HiddenField = CType(frmExitClearance.FindControl("txtCompanyCode"), HiddenField)
    Dim txtCode As TextBox = CType(frmExitClearance.FindControl("txtCode"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmExitClearance.FindControl("txtSectionID"), HiddenField)

    Dim blnFlag As Boolean = True
    Dim objMessage As MessageObject = New MessageObject
    blnFlag = ExitClearanceDetailManager.IsExitClearanceChecklistUsed(txtCode.Text, objMessage)
    If blnFlag Then
      Call ShowPopupMessage(Resources.ErrorMsg.ExitClearanceChecklistIsInUsed, "E")
      e.Cancel = True
      Exit Sub
    End If

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("ExitClearanceCheckList_Code") = txtCode.Text
    e.Keys("Section_ID") = txtSectionID.Value

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmExitClearance_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmExitClearance.ItemInserted

    GeneralManager.PreservedInsertedData(frmExitClearance, e)

  End Sub

  Protected Sub frmExitClearance_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmExitClearance.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmExitClearance, e)

  End Sub

  Protected Sub dtsMasterExitClearance_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterExitClearance.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmExitClearance.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewMasterExitClearance_Click()
      Else
        Call BackToBrowsePage()
      End If
    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsMasterExitClearance_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterExitClearance.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmExitClearance.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewMasterExitClearance_Click()
      Else
        Call BackToBrowsePage()
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMasterExitClearance_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterExitClearance.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      UnlockRecord()
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMasterExitClearance_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterExitClearance.Selected

    If e.OutputParameters("rObjMessage").MsgCode = "NoDataIsRetrieved" Then
      GeneralManager.RedirectToErrorPage()
    ElseIf (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For other Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region


End Class
