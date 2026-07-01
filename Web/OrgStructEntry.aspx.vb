Imports System.IO

Partial Class OrgStructEntry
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
          frmOrgStruct.DefaultMode = FormViewMode.Edit
          frmOrgStruct.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        frmOrgStruct.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)
      End If
      If (frmOrgStruct.DefaultMode = FormViewMode.Edit) And (frmOrgStruct.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()

    '-----------------------------------------------------------------------------------------
    '---  1. This section loads init box.                                                  ---
    '-----------------------------------------------------------------------------------------

    If (frmOrgStruct.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If

  End Sub

  Protected Sub frmOrgStruct_DataBound() Handles frmOrgStruct.DataBound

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
      Dim lblPageTitle As Label = CType(frmOrgStruct.FindControl("lblPageTitle"), Label)
      Dim lblCode As Label = CType(frmOrgStruct.FindControl("lblCode"), Label)
      Dim lblShortName As Label = CType(frmOrgStruct.FindControl("lblShortName"), Label)
      Dim lblDescription As Label = CType(frmOrgStruct.FindControl("lblDescription"), Label)
      Dim lblStatus As Label = CType(frmOrgStruct.FindControl("lblStatus"), Label)
      Dim lblProcCustCode As Label = CType(frmOrgStruct.FindControl("lblProcCustCode"), Label)
      Dim lblUEN As Label = CType(frmOrgStruct.FindControl("lblUEN"), Label)

      Dim lblParentOrgStruct As Label = CType(frmOrgStruct.FindControl("lblParentOrgStruct"), Label)
      Dim lblLevelCode As Label = CType(frmOrgStruct.FindControl("lblLevelCode"), Label)
      Dim lblEmailNotification As Label = CType(frmOrgStruct.FindControl("lblEmailNotification"), Label)
      Dim lblEmployeeCompany As Label = CType(frmOrgStruct.FindControl("lblEmployeeCompany"), Label)
      Dim lblBankTokenCompany As Label = CType(frmOrgStruct.FindControl("lblBankTokenCompany"), Label)
      Dim lblLocalOperationCompany As Label = CType(frmOrgStruct.FindControl("lblLocalOperationCompany"), Label)
      Dim btnSaveOrgStruct As Button = CType(frmOrgStruct.FindControl("btnSaveOrgStruct"), Button)
      Dim btnSaveNewOrgStruct As Button = CType(frmOrgStruct.FindControl("btnSaveNewOrgStruct"), Button)
      Dim btnCloseOrgStruct As Button = CType(frmOrgStruct.FindControl("btnCloseOrgStruct"), Button)
      Dim rfvDescription As RequiredFieldValidator = CType(frmOrgStruct.FindControl("rfvDescription"), RequiredFieldValidator)
      Dim rfvShortName As RequiredFieldValidator = CType(frmOrgStruct.FindControl("rfvShortName"), RequiredFieldValidator)
      Dim rfvLevelCode As RequiredFieldValidator = CType(frmOrgStruct.FindControl("rfvLevelCode"), RequiredFieldValidator)
      Dim rvdLevelCode As RangeValidator = CType(frmOrgStruct.FindControl("rvdLevelCode"), RangeValidator)

      Dim txtSourceTable As HiddenField = CType(frmOrgStruct.FindControl("txtSourceTable"), HiddenField)

      '--- Set Language
      lblCode.Text = Resources.Caption.Code
      lblShortName.Text = Resources.Caption.ShortName
      lblDescription.Text = Resources.Caption.Description
      lblStatus.Text = Resources.Caption.Status
      lblProcCustCode.Text = Resources.Caption.ProcurementCustomerCode
      lblUEN.Text = Resources.Caption.UEN
            lblParentOrgStruct.Text = "Country"
            lblLevelCode.Text = Resources.Caption.Level
      lblEmailNotification.Text = Resources.Caption.EmailNotification
      lblEmployeeCompany.Text = Resources.Caption.EmployeeCompanyList
      lblBankTokenCompany.Text = Resources.Caption.BankTokenCompanyList
      lblLocalOperationCompany.Text = Resources.Caption.LocalOperationCompanyList

      btnSaveOrgStruct.Text = Resources.Caption.ButtonSave
      btnSaveNewOrgStruct.Text = Resources.Caption.ButtonSaveNew
      btnCloseOrgStruct.Text = Resources.Caption.ButtonClose
      rfvDescription.ErrorMessage = Resources.Message.DescriptionRequired
      rfvShortName.ErrorMessage = Resources.Message.ShortNameRequired
      rfvLevelCode.ErrorMessage = Resources.Message.LevelRequired
      rvdLevelCode.ErrorMessage = Resources.Message.LevelRangeRequired
      lblPageTitle.Text = Resources.Caption.ScreenMasterOrgStructBrowse & " > " & Resources.Caption.ScreenMasterOrgStructEntry
      Page.Title = Resources.Caption.ScreenMasterOrgStructEntry
      If (frmOrgStruct.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteOrgStructConfirmation As Literal = CType(frmOrgStruct.FindControl("litDeleteOrgStructConfirmation"), Literal)
        Dim btnDeleteOrgStruct As Button = CType(frmOrgStruct.FindControl("btnDeleteOrgStruct"), Button)
        Dim btnAddNewOrgStruct As Button = CType(frmOrgStruct.FindControl("btnAddNewOrgStruct"), Button)
        Dim btnDeleteOrgStructOK As Button = CType(frmOrgStruct.FindControl("btnDeleteOrgStructOK"), Button)
        Dim btnDeleteOrgStructCancel As Button = CType(frmOrgStruct.FindControl("btnDeleteOrgStructCancel"), Button)
        Dim btnAuditOrgStruct As Button = CType(frmOrgStruct.FindControl("btnAuditOrgStruct"), Button)
        Dim btnPrintOrgStruct As Button = CType(frmOrgStruct.FindControl("btnPrintOrgStruct"), Button)
        Dim lblDeleteOrgStructTitle As Label = CType(frmOrgStruct.FindControl("lblDeleteOrgStructTitle"), Label)

        '--- Set Language
        litDeleteOrgStructConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteOrgStruct.Text = Resources.Caption.ButtonDelete
        btnAddNewOrgStruct.Text = Resources.Caption.ButtonAddNew
        btnDeleteOrgStructOK.Text = Resources.Caption.ButtonDelete
        btnDeleteOrgStructCancel.Text = Resources.Caption.ButtonCancel
        btnAuditOrgStruct.Text = Resources.Caption.ButtonAudit
        btnPrintOrgStruct.Text = Resources.Caption.ButtonPrint
        lblDeleteOrgStructTitle.Text = Resources.Caption.Confirmation
    


      Else '--- NEW

        '--- Control Declarations
        Dim rfvCode As RequiredFieldValidator = CType(frmOrgStruct.FindControl("rfvCode"), RequiredFieldValidator)
        Dim revCode As RegularExpressionValidator = CType(frmOrgStruct.FindControl("revCode"), RegularExpressionValidator)

        '--- Set Language
        rfvCode.ErrorMessage = Resources.Message.CodeRequired
        revCode.ErrorMessage = Resources.Message.RegularExpressionValidatorURL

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
    '---     Sub btnLockModeOrgStruct_Click                                                   ---
    '-----------------------------------------------------------------------------------------

    If (frmOrgStruct.CurrentMode = FormViewMode.Edit) Then '--- EDIT
      Dim txtCode As TextBox = CType(frmOrgStruct.FindControl("txtCode"), TextBox)
      Dim lstStatusCode As DropDownList = CType(frmOrgStruct.FindControl("lstStatusCode"), DropDownList)
      Dim objMessage As MessageObject = New MessageObject
      If OrgStructManager.IsOrgStructInUsed(txtCode.Text, objMessage) = True Then
        lstStatusCode.Enabled = False
        lstStatusCode.CssClass = "cssDropdownReadOnly"
      End If
      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(False) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeOrgStructButton()
      Call CheckRestriction_EditMode_AddNewOrgStructButton()
      Call CheckRestriction_EditMode_AuditOrgStructButton()
      Call CheckRestriction_EditMode_PrintOrgStructButton()

    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()

    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If (frmOrgStruct.CurrentMode = FormViewMode.Edit) Then '--- EDIT
      Dim txtCode As TextBox = CType(frmOrgStruct.FindControl("txtCode"), TextBox)
      Dim ctrOrgStructDeptBrowse As OrgStructDeptBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDeptBrowse"), OrgStructDeptBrowse)
      Dim ctrOrgStructDeptNotificationBrowse As OrgStructDeptNotificationBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDeptNotificationBrowse"), OrgStructDeptNotificationBrowse)
      Dim ctrOrgStructDefaultSysBrowse As OrgStructDefaultSysBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDefaultSysBrowse"), OrgStructDefaultSysBrowse)
      Dim chkEmailNotification As CheckBox = CType(frmOrgStruct.FindControl("chkEmailNotification"), CheckBox)
      Dim chkEmployeeCompany As CheckBox = CType(frmOrgStruct.FindControl("chkEmployeeCompany"), CheckBox)
      Dim chkBankTokenCompany As CheckBox = CType(frmOrgStruct.FindControl("chkBankTokenCompany"), CheckBox)
      Dim chkLocalOperationCompany As CheckBox = CType(frmOrgStruct.FindControl("chkLocalOperationCompany"), CheckBox)

      Dim txtEmailNotification As HiddenField = CType(frmOrgStruct.FindControl("txtEmailNotification"), HiddenField)
      Dim txtEmployeeCompany As HiddenField = CType(frmOrgStruct.FindControl("txtEmployeeCompany"), HiddenField)
      Dim txtBankTokenCompany As HiddenField = CType(frmOrgStruct.FindControl("txtBankTokenCompany"), HiddenField)
      Dim txtLocalOperationCompany As HiddenField = CType(frmOrgStruct.FindControl("txtLocalOperationCompany"), HiddenField)

      ctrOrgStructDeptBrowse.OrgStruct_Code = txtCode.Text
      ctrOrgStructDeptBrowse.SetOrgStructCode()

      ctrOrgStructDeptNotificationBrowse.OrgStruct_Code = txtCode.Text
      ctrOrgStructDeptNotificationBrowse.SetOrgStructCode()

      ctrOrgStructDefaultSysBrowse.OrgStruct_Code = txtCode.Text
      ctrOrgStructDefaultSysBrowse.SetOrgStructCode()

      Dim lstStatusCode As DropDownList = CType(frmOrgStruct.FindControl("lstStatusCode"), DropDownList)
      Dim objMessage As MessageObject = New MessageObject
      If OrgStructManager.IsOrgStructInUsed(txtCode.Text, objMessage) = True Then
        lstStatusCode.Enabled = False
        lstStatusCode.CssClass = "cssDropdownReadOnly"
      End If

      If txtEmailNotification.Value = GeneralManager.GetYesCode Then
        chkEmailNotification.Checked = True
      Else
        chkEmailNotification.Checked = False
      End If
      If txtEmployeeCompany.Value = GeneralManager.GetYesCode Then
        chkEmployeeCompany.Checked = True
      Else
        chkEmployeeCompany.Checked = False
      End If
      If txtBankTokenCompany.Value = GeneralManager.GetYesCode Then
        chkBankTokenCompany.Checked = True
      Else
        chkBankTokenCompany.Checked = False
      End If
      If txtLocalOperationCompany.Value = GeneralManager.GetYesCode Then
        chkLocalOperationCompany.Checked = True
      Else
        chkLocalOperationCompany.Checked = False
      End If
    Else '--- NEW

      '--- Control Declarations
      Dim revCode As RegularExpressionValidator = CType(frmOrgStruct.FindControl("revCode"), RegularExpressionValidator)

      '--- Set expression
      revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
      Dim txtLevelCode As TextBox = CType(frmOrgStruct.FindControl("txtLevelCode"), TextBox)
      txtLevelCode.Text = "1"
    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmOrgStruct_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmOrgStruct.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmOrgStruct.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmOrgStruct.FindControl("lstStatusCode"), DropDownList)
    Dim chkEmailNotification As CheckBox = CType(frmOrgStruct.FindControl("chkEmailNotification"), CheckBox)
    Dim chkEmployeeCompany As CheckBox = CType(frmOrgStruct.FindControl("chkEmployeeCompany"), CheckBox)
    Dim chkBankTokenCompany As CheckBox = CType(frmOrgStruct.FindControl("chkBankTokenCompany"), CheckBox)
    Dim chkLocalOperationCompany As CheckBox = CType(frmOrgStruct.FindControl("chkLocalOperationCompany"), CheckBox)
        Dim lsParentOrgStruct As DropDownList = CType(frmOrgStruct.FindControl("lsParentOrgStruct"), DropDownList)


        txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
        e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
        e.Values("Parent_OrgStruct_Code") = lsParentOrgStruct.SelectedValue
        e.Values("Status") = lstStatusCode.SelectedValue
    If chkEmailNotification.Checked = True Then
      e.Values("Email_Notification") = GeneralManager.GetYesCode
    Else
      e.Values("Email_Notification") = GeneralManager.GetNoCode
    End If
    If chkEmployeeCompany.Checked = True Then
      e.Values("Employee_Company") = GeneralManager.GetYesCode
    Else
      e.Values("Employee_Company") = GeneralManager.GetNoCode
    End If
    If chkBankTokenCompany.Checked = True Then
      e.Values("BankToken_Company") = GeneralManager.GetYesCode
    Else
      e.Values("BankToken_Company") = GeneralManager.GetNoCode
    End If
    If chkLocalOperationCompany.Checked = True Then
      e.Values("LocalOperation_Company") = GeneralManager.GetYesCode
    Else
      e.Values("LocalOperation_Company") = GeneralManager.GetNoCode
    End If
  End Sub

  Protected Sub frmOrgStruct_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmOrgStruct.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmOrgStruct.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmOrgStruct.FindControl("lstStatusCode"), DropDownList)
    Dim ctrOrgStructDeptBrowse As OrgStructDeptBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDeptBrowse"), OrgStructDeptBrowse)
    Dim ctrOrgStructDeptNotificationBrowse As OrgStructDeptNotificationBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDeptNotificationBrowse"), OrgStructDeptNotificationBrowse)
    Dim ctrOrgStructDefaultSysBrowse As OrgStructDefaultSysBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDefaultSysBrowse"), OrgStructDefaultSysBrowse)
    Dim txtCode As TextBox = CType(frmOrgStruct.FindControl("txtCode"), TextBox)
    Dim chkEmailNotification As CheckBox = CType(frmOrgStruct.FindControl("chkEmailNotification"), CheckBox)
    Dim chkEmployeeCompany As CheckBox = CType(frmOrgStruct.FindControl("chkEmployeeCompany"), CheckBox)
    Dim chkBankTokenCompany As CheckBox = CType(frmOrgStruct.FindControl("chkBankTokenCompany"), CheckBox)
    Dim chkLocalOperationCompany As CheckBox = CType(frmOrgStruct.FindControl("chkLocalOperationCompany"), CheckBox)
        Dim lsParentOrgStruct As DropDownList = CType(frmOrgStruct.FindControl("lsParentOrgStruct"), DropDownList)

        txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
        e.NewValues("Status") = lstStatusCode.SelectedValue
        e.NewValues("Parent_OrgStruct_Code") = lsParentOrgStruct.SelectedValue
        If chkEmailNotification.Checked = True Then
      e.NewValues("Email_Notification") = GeneralManager.GetYesCode
    Else
      e.NewValues("Email_Notification") = GeneralManager.GetNoCode
    End If
    If chkEmployeeCompany.Checked = True Then
      e.NewValues("Employee_Company") = GeneralManager.GetYesCode
    Else
      e.NewValues("Employee_Company") = GeneralManager.GetNoCode
    End If
    If chkBankTokenCompany.Checked = True Then
      e.NewValues("BankToken_Company") = GeneralManager.GetYesCode
    Else
      e.NewValues("BankToken_Company") = GeneralManager.GetNoCode
    End If
    If chkLocalOperationCompany.Checked = True Then
      e.NewValues("LocalOperation_Company") = GeneralManager.GetYesCode
    Else
      e.NewValues("LocalOperation_Company") = GeneralManager.GetNoCode
    End If
    ctrOrgStructDefaultSysBrowse.SaveDepartments()
    ctrOrgStructDeptNotificationBrowse.SaveDeptNotifications()
    ctrOrgStructDeptBrowse.SaveDepartments()
  End Sub

  Protected Sub frmOrgStruct_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmOrgStruct.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmOrgStruct.FindControl("txtCompanyCode"), HiddenField)
    Dim txtCode As TextBox = CType(frmOrgStruct.FindControl("txtCode"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmOrgStruct.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("OrgStruct_Code") = txtCode.Text
    e.Keys("Section_ID") = txtSectionID.Value

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmOrgStruct_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmOrgStruct.ItemInserted

    GeneralManager.PreservedInsertedData(frmOrgStruct, e)

  End Sub

  Protected Sub frmOrgStruct_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmOrgStruct.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmOrgStruct, e)

  End Sub

  Protected Sub dtsOrgStruct_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsOrgStruct.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmOrgStruct.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewOrgStruct_Click()
      Else
        'Call BackToBrowsePage()
        Dim txtCode As TextBox = CType(frmOrgStruct.FindControl("txtCode"), TextBox)
        Response.Redirect("OrgStructEntry.aspx?id=" & txtCode.Text)
      End If
    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsOrgStruct_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsOrgStruct.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmOrgStruct.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewOrgStruct_Click()
      Else
        'Call BackToBrowsePage()
        Response.Redirect("OrgStructEntry.aspx?id=" & Request.QueryString("id"))
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsOrgStruct_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsOrgStruct.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsOrgStruct_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsOrgStruct.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseOrgStruct_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewOrgStruct_Click()
    Dim strSourceTable As String = HttpUtility.UrlEncode(Request.QueryString("t"))
    Response.Redirect("OrgStructEntry.aspx")
  End Sub

  Protected Sub btnLockModeOrgStruct_Click()

    Dim btnLockModeOrgStruct As Button = CType(frmOrgStruct.FindControl("btnLockModeOrgStruct"), Button)
    Dim ctrOrgStructDeptBrowse As OrgStructDeptBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDeptBrowse"), OrgStructDeptBrowse)
    Dim ctrOrgStructDeptNotificationBrowse As OrgStructDeptNotificationBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDeptNotificationBrowse"), OrgStructDeptNotificationBrowse)
    Dim ctrOrgStructDefaultSysBrowse As OrgStructDefaultSysBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDefaultSysBrowse"), OrgStructDefaultSysBrowse)
    If (btnLockModeOrgStruct.CommandArgument = "View") Then

      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewOrgStructButton()
      Call CheckRestriction_EditMode_AuditOrgStructButton()
      Call CheckRestriction_EditMode_PrintOrgStructButton()
      ctrOrgStructDeptBrowse.Lock_Mode = False
      ctrOrgStructDeptNotificationBrowse.Lock_Mode = False
      ctrOrgStructDefaultSysBrowse.Lock_Mode = False
      frmOrgStruct.DataBind()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveOrgStructButton()
      Call CheckRestriction_EditMode_SaveNewOrgStructButton()
      Call CheckRestriction_EditMode_DeleteOrgStructButton()
      ctrOrgStructDeptBrowse.Lock_Mode = True
      ctrOrgStructDeptNotificationBrowse.Lock_Mode = True
      ctrOrgStructDefaultSysBrowse.Lock_Mode = True
    End If

  End Sub

  Protected Sub btnAuditOrgStruct_Click()

    Dim txtCode As TextBox = CType(frmOrgStruct.FindControl("txtCode"), TextBox)
    Dim txtSourceTable As HiddenField = CType(frmOrgStruct.FindControl("txtSourceTable"), HiddenField)

    Response.Redirect("OrgStructAudit.aspx?id=" & txtCode.Text)

  End Sub

  Protected Sub btnPrintOrgStruct_Click()

    Dim txtCode As TextBox = CType(frmOrgStruct.FindControl("txtCode"), TextBox)
    Dim txtSourceTable As HiddenField = CType(frmOrgStruct.FindControl("txtSourceTable"), HiddenField)

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim txtSourceTable As HiddenField = CType(frmOrgStruct.FindControl("txtSourceTable"), HiddenField)
    Response.Redirect("OrgStructBrowse.aspx")

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveOrgStruct As Button = CType(frmOrgStruct.FindControl("btnSaveOrgStruct"), Button)
    Dim btnSaveNewOrgStruct As Button = CType(frmOrgStruct.FindControl("btnSaveNewOrgStruct"), Button)
    Dim btnDeleteOrgStruct As Button = CType(frmOrgStruct.FindControl("btnDeleteOrgStruct"), Button)
    Dim btnLockModeOrgStruct As Button = CType(frmOrgStruct.FindControl("btnLockModeOrgStruct"), Button)
    Dim btnAddNewOrgStruct As Button = CType(frmOrgStruct.FindControl("btnAddNewOrgStruct"), Button)
    Dim btnAuditOrgStruct As Button = CType(frmOrgStruct.FindControl("btnAuditOrgStruct"), Button)
    Dim btnPrintOrgStruct As Button = CType(frmOrgStruct.FindControl("btnPrintOrgStruct"), Button)
    Dim btnCloseOrgStruct As Button = CType(frmOrgStruct.FindControl("btnCloseOrgStruct"), Button)
    Dim ctrOrgStructDeptBrowse As OrgStructDeptBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDeptBrowse"), OrgStructDeptBrowse)
    Dim ctrOrgStructDeptNotificationBrowse As OrgStructDeptNotificationBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDeptNotificationBrowse"), OrgStructDeptNotificationBrowse)
    Dim ctrOrgStructDefaultSysBrowse As OrgStructDefaultSysBrowse = CType(frmOrgStruct.FindControl("ctrOrgStructDefaultSysBrowse"), OrgStructDefaultSysBrowse)

    btnSaveOrgStruct.Visible = rBlnValue
    btnSaveNewOrgStruct.Visible = rBlnValue
    btnDeleteOrgStruct.Visible = rBlnValue
    btnAddNewOrgStruct.Visible = Not rBlnValue
    btnAuditOrgStruct.Visible = Not rBlnValue
    btnPrintOrgStruct.Visible = Not rBlnValue
    btnCloseOrgStruct.Visible = Not rBlnValue

    btnSaveOrgStruct.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewOrgStruct.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteOrgStruct.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewOrgStruct.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditOrgStruct.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintOrgStruct.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCloseOrgStruct.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeOrgStruct.CommandArgument = "View"
      btnLockModeOrgStruct.Text = Resources.Caption.ViewMode
      btnLockModeOrgStruct.CssClass = "cssButtonMid"

    Else
      btnLockModeOrgStruct.CommandArgument = "Edit"
      btnLockModeOrgStruct.Text = Resources.Caption.EditMode
      btnLockModeOrgStruct.CssClass = "cssButton"
      LockingManager.SetEnableDisableObjectOnForm(ctrOrgStructDeptBrowse, True)

    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

  End Sub

  Public Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

#Region "Other Events"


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

    Dim txtCompanyCode As HiddenField = CType(frmOrgStruct.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSourceTable As HiddenField = CType(frmOrgStruct.FindControl("txtSourceTable"), HiddenField)
    Dim txtCode As TextBox = CType(frmOrgStruct.FindControl("txtCode"), TextBox)
    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, OrgStructManager.GetOrgStructObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCompanyCode As HiddenField = CType(frmOrgStruct.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmOrgStruct.FindControl("txtSourceTable"), HiddenField)
      Dim txtCode As TextBox = CType(frmOrgStruct.FindControl("txtCode"), TextBox)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = OrgStructManager.GetOrgStructObjectProperty().Section_ID
      Dim strRecordID As String = txtCode.Text


      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, OrgStructManager.GetOrgStructObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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

      Dim txtCompanyCode As HiddenField = CType(frmOrgStruct.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmOrgStruct.FindControl("txtSourceTable"), HiddenField)
      Dim txtCode As TextBox = CType(frmOrgStruct.FindControl("txtCode"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, OrgStructManager.GetOrgStructObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)
    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("OSHD002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("OSHD002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeOrgStructButton()

    Dim btnLockModeOrgStruct As Button = CType(frmOrgStruct.FindControl("btnLockModeOrgStruct"), Button)

    If (UserManager.GetIsRestrictedAccess("OSHD007", True)) Then
      btnLockModeOrgStruct.Visible = False
      btnLockModeOrgStruct.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveOrgStructButton()

    Dim btnSaveOrgStruct As Button = CType(frmOrgStruct.FindControl("btnSaveOrgStruct"), Button)

    If (UserManager.GetIsRestrictedAccess("OSHD005", True)) Then
      btnSaveOrgStruct.Visible = False
      btnSaveOrgStruct.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewOrgStructButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewOrgStructButton and SaveOrgStructButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewOrgStruct As Button = CType(frmOrgStruct.FindControl("btnSaveNewOrgStruct"), Button)

    If (UserManager.GetIsRestrictedAccess("OSHD004", True)) Or (UserManager.GetIsRestrictedAccess("OSHD005", True)) Then
      btnSaveNewOrgStruct.Visible = False
      btnSaveNewOrgStruct.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteOrgStructButton()

    Dim btnDeleteOrgStruct As Button = CType(frmOrgStruct.FindControl("btnDeleteOrgStruct"), Button)

    If (UserManager.GetIsRestrictedAccess("OSHD006", True)) Then
      btnDeleteOrgStruct.Visible = False
      btnDeleteOrgStruct.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewOrgStructButton()

    Dim btnAddNewOrgStruct As Button = CType(frmOrgStruct.FindControl("btnAddNewOrgStruct"), Button)

    If (UserManager.GetIsRestrictedAccess("OSHD004", True)) Then
      btnAddNewOrgStruct.Visible = False
      btnAddNewOrgStruct.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditOrgStructButton()

    Dim btnAuditOrgStruct As Button = CType(frmOrgStruct.FindControl("btnAuditOrgStruct"), Button)

    If (UserManager.GetIsRestrictedAccess("OSHD008", True)) Then
      btnAuditOrgStruct.Visible = False
      btnAuditOrgStruct.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintOrgStructButton()

    Dim btnPrintOrgStruct As Button = CType(frmOrgStruct.FindControl("btnPrintOrgStruct"), Button)

    If (UserManager.GetIsRestrictedAccess("OSHD009", True)) Then
      btnPrintOrgStruct.Visible = False
      btnPrintOrgStruct.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region
End Class
