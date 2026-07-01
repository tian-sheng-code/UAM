Imports System.IO

Partial Class MasterEntry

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
      If (Request.QueryString("t") IsNot Nothing) Then
        If Request.QueryString("id") IsNot Nothing And Request.QueryString("t") IsNot Nothing Then
          If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id") And HttpUtility.UrlEncode(Request.QueryString("t")) = Request.QueryString("t")) Then
            frmMaster.DefaultMode = FormViewMode.Edit
            frmMaster.DataBind()
          Else
            GeneralManager.RedirectToErrorPage()
          End If
        Else
          frmMaster.DefaultMode = FormViewMode.Insert
          LockingManager.SetEnableDisableMenu(Me.Master, False)
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
      If (frmMaster.DefaultMode = FormViewMode.Edit) And (frmMaster.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()

    '-----------------------------------------------------------------------------------------
    '---  1. This section loads init box.                                                  ---
    '-----------------------------------------------------------------------------------------

    If (frmMaster.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If

  End Sub

  Protected Sub frmMaster_DataBound() Handles frmMaster.DataBound

    '--- To Set-Up Source Table for the First Time
    Dim strSourceTable As String = HttpUtility.UrlEncode(Request.QueryString("t"))
    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
    txtSourceTable.Value = strSourceTable
    '--- End of Setting-up Source Table for the First Time

    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetObjectProperty(strSourceTable)
    Call SetAuthorization()
    Call ExecutePageLoad()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
      Dim objMaster As Master = MasterManager.GetMasterObjectProperty(txtSourceTable.Value)

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmMaster.FindControl("lblPageTitle"), Label)
      Dim lblCode As Label = CType(frmMaster.FindControl("lblCode"), Label)
      Dim lblDescription As Label = CType(frmMaster.FindControl("lblDescription"), Label)
      Dim lblDescriptionLocal As Label = CType(frmMaster.FindControl("trDescriptionLocal").FindControl("lblDescriptionLocal"), Label)
      Dim btnSaveMaster As Button = CType(frmMaster.FindControl("btnSaveMaster"), Button)
      Dim btnSaveNewMaster As Button = CType(frmMaster.FindControl("btnSaveNewMaster"), Button)
      Dim btnCloseMaster As Button = CType(frmMaster.FindControl("btnCloseMaster"), Button)
      Dim rfvDescription As RequiredFieldValidator = CType(frmMaster.FindControl("rfvDescription"), RequiredFieldValidator)
      Dim lblStatus As Label = CType(frmMaster.FindControl("lblStatus"), Label)

      '--- Set Language
      lblCode.Text = Resources.Caption.Code
      lblDescription.Text = Resources.Caption.ResourceManager.GetString(objMaster.Description_Caption)
      lblDescriptionLocal.Text = Resources.Caption.DescriptionLocal
      lblStatus.Text = Resources.Caption.Status
      btnSaveMaster.Text = Resources.Caption.ButtonSave
      btnSaveNewMaster.Text = Resources.Caption.ButtonSaveNew
      btnCloseMaster.Text = Resources.Caption.ButtonClose
      rfvDescription.ErrorMessage = Resources.Message.ResourceManager.GetString(objMaster.Description_Required)
      'lblPageTitle.Text = Resources.Caption.ResourceManager.GetString(objMaster.Screen_Browse) & " > " & Resources.Caption.ResourceManager.GetString(objMaster.Screen_Entry)
      lblPageTitle.Text = Resources.Caption.ResourceManager.GetString(objMaster.Screen_Entry)
      Page.Title = Resources.Caption.ResourceManager.GetString(objMaster.Screen_Entry)
      If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteMasterConfirmation As Literal = CType(frmMaster.FindControl("litDeleteMasterConfirmation"), Literal)
        Dim btnDeleteMaster As Button = CType(frmMaster.FindControl("btnDeleteMaster"), Button)
        Dim btnAddNewMaster As Button = CType(frmMaster.FindControl("btnAddNewMaster"), Button)
        Dim btnDeleteMasterOK As Button = CType(frmMaster.FindControl("btnDeleteMasterOK"), Button)
        Dim btnDeleteMasterCancel As Button = CType(frmMaster.FindControl("btnDeleteMasterCancel"), Button)
        Dim btnAuditMaster As Button = CType(frmMaster.FindControl("btnAuditMaster"), Button)
        Dim btnPrintMaster As Button = CType(frmMaster.FindControl("btnPrintMaster"), Button)
        Dim rfvSequence As RequiredFieldValidator = CType(frmMaster.FindControl("trSequence").FindControl("rfvSequence"), RequiredFieldValidator)
        Dim rvdSequence As RangeValidator = CType(frmMaster.FindControl("trSequence").FindControl("rvdSequence"), RangeValidator)
        Dim lblSequence As Label = CType(frmMaster.FindControl("trSequence").FindControl("lblSequence"), Label)
        Dim lblDeleteMasterTitle As Label = CType(frmMaster.FindControl("lblDeleteMasterTitle"), Label)

        '--- Set Language
        litDeleteMasterConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteMaster.Text = Resources.Caption.ButtonDelete
        btnAddNewMaster.Text = Resources.Caption.ButtonAddNew
        btnDeleteMasterOK.Text = Resources.Caption.ButtonDelete
        btnDeleteMasterCancel.Text = Resources.Caption.ButtonCancel
        btnAuditMaster.Text = Resources.Caption.ButtonAudit
        btnPrintMaster.Text = Resources.Caption.ButtonPrint
        lblDeleteMasterTitle.Text = Resources.Caption.Confirmation
        rfvSequence.ErrorMessage = Resources.Message.SequenceNoRequired
        rvdSequence.ErrorMessage = Resources.Message.SequenceNoRequired
        lblSequence.Text = Resources.Caption.SequenceNo

      Else '--- NEW

        '--- Control Declarations
        Dim rfvCode As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCode"), RequiredFieldValidator)
        Dim revCode As RegularExpressionValidator = CType(frmMaster.FindControl("revCode"), RegularExpressionValidator)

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
    '---     Sub btnLockModeMaster_Click                                                   ---
    '-----------------------------------------------------------------------------------------

    If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(False) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeMasterButton()
      Call CheckRestriction_EditMode_AddNewMasterButton()
      Call CheckRestriction_EditMode_AuditMasterButton()
      Call CheckRestriction_EditMode_PrintMasterButton()

    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()

    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

    Else '--- NEW

      '--- Control Declarations
      Dim revCode As RegularExpressionValidator = CType(frmMaster.FindControl("revCode"), RegularExpressionValidator)

      '--- Set expression
      revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmMaster_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmMaster.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmMaster.FindControl("lstStatusCode"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Values("Source_Table") = Request.QueryString("t")
    e.Values("Status") = lstStatusCode.SelectedValue

    Dim txtCommon1_TextBoxField As HiddenField = CType(frmMaster.FindControl("txtCommon1_TextBoxField"), HiddenField)
    Dim txtCommon1_TextBoxFlag As HiddenField = CType(frmMaster.FindControl("txtCommon1_TextBoxFlag"), HiddenField)
    e.Values("Common1_TextBox_Field") = txtCommon1_TextBoxField.Value
    e.Values("Common1_TextBox_Flag") = txtCommon1_TextBoxFlag.Value

    Dim lstCommon1_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon1_DropDownCode"), DropDownList)
    Dim txtCommon1_DropDownCodeField As HiddenField = CType(frmMaster.FindControl("txtCommon1_DropDownCodeField"), HiddenField)
    Dim txtCommon1_DropDownCodeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon1_DropDownCodeFlag"), HiddenField)
    e.Values("Common1_DropDown_Code") = lstCommon1_DropDownCode.SelectedValue
    e.Values("Common1_DropDown_Code_Field") = txtCommon1_DropDownCodeField.Value
    e.Values("Common1_DropDown_Code_Flag") = txtCommon1_DropDownCodeFlag.Value

    Dim txtCommon1_DateTimeField As HiddenField = CType(frmMaster.FindControl("txtCommon1_DateTimeField"), HiddenField)
    Dim txtCommon1_DateTimeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon1_DateTimeFlag"), HiddenField)
    e.Values("Common1_DateTime_Field") = txtCommon1_DateTimeField.Value
    e.Values("Common1_DateTime_Flag") = txtCommon1_DateTimeFlag.Value

    Dim txtCommon2_TextBoxField As HiddenField = CType(frmMaster.FindControl("txtCommon2_TextBoxField"), HiddenField)
    Dim txtCommon2_TextBoxFlag As HiddenField = CType(frmMaster.FindControl("txtCommon2_TextBoxFlag"), HiddenField)
    e.Values("Common2_TextBox_Field") = txtCommon2_TextBoxField.Value
    e.Values("Common2_TextBox_Flag") = txtCommon2_TextBoxFlag.Value

    Dim lstCommon2_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon2_DropDownCode"), DropDownList)
    Dim txtCommon2_DropDownCodeField As HiddenField = CType(frmMaster.FindControl("txtCommon2_DropDownCodeField"), HiddenField)
    Dim txtCommon2_DropDownCodeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon2_DropDownCodeFlag"), HiddenField)
    e.Values("Common2_DropDown_Code") = lstCommon2_DropDownCode.SelectedValue
    e.Values("Common2_DropDown_Code_Field") = txtCommon2_DropDownCodeField.Value
    e.Values("Common2_DropDown_Code_Flag") = txtCommon2_DropDownCodeFlag.Value

    Dim txtCommon2_DateTimeField As HiddenField = CType(frmMaster.FindControl("txtCommon2_DateTimeField"), HiddenField)
    Dim txtCommon2_DateTimeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon2_DateTimeFlag"), HiddenField)
    e.Values("Common2_DateTime_Field") = txtCommon2_DateTimeField.Value
    e.Values("Common2_DateTime_Flag") = txtCommon2_DateTimeFlag.Value

  End Sub

  Protected Sub frmMaster_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmMaster.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmMaster.FindControl("lstStatusCode"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Status") = lstStatusCode.SelectedValue

    Dim txtCommon1_TextBoxField As HiddenField = CType(frmMaster.FindControl("txtCommon1_TextBoxField"), HiddenField)
    Dim txtCommon1_TextBoxFlag As HiddenField = CType(frmMaster.FindControl("txtCommon1_TextBoxFlag"), HiddenField)
    e.NewValues("Common1_TextBox_Field") = txtCommon1_TextBoxField.Value
    e.NewValues("Common1_TextBox_Flag") = txtCommon1_TextBoxFlag.Value

    Dim lstCommon1_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon1_DropDownCode"), DropDownList)
    Dim txtCommon1_DropDownCodeField As HiddenField = CType(frmMaster.FindControl("txtCommon1_DropDownCodeField"), HiddenField)
    Dim txtCommon1_DropDownCodeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon1_DropDownCodeFlag"), HiddenField)
    e.NewValues("Common1_DropDown_Code") = lstCommon1_DropDownCode.SelectedValue
    e.NewValues("Common1_DropDown_Code_Field") = txtCommon1_DropDownCodeField.Value
    e.NewValues("Common1_DropDown_Code_Flag") = txtCommon1_DropDownCodeFlag.Value

    Dim txtCommon1_DateTimeField As HiddenField = CType(frmMaster.FindControl("txtCommon1_DateTimeField"), HiddenField)
    Dim txtCommon1_DateTimeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon1_DateTimeFlag"), HiddenField)
    e.NewValues("Common1_DateTime_Field") = txtCommon1_DateTimeField.Value
    e.NewValues("Common1_DateTime_Flag") = txtCommon1_DateTimeFlag.Value

    Dim txtCommon2_TextBoxField As HiddenField = CType(frmMaster.FindControl("txtCommon2_TextBoxField"), HiddenField)
    Dim txtCommon2_TextBoxFlag As HiddenField = CType(frmMaster.FindControl("txtCommon2_TextBoxFlag"), HiddenField)
    e.NewValues("Common2_TextBox_Field") = txtCommon2_TextBoxField.Value
    e.NewValues("Common2_TextBox_Flag") = txtCommon2_TextBoxFlag.Value

    Dim lstCommon2_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon2_DropDownCode"), DropDownList)
    Dim txtCommon2_DropDownCodeField As HiddenField = CType(frmMaster.FindControl("txtCommon2_DropDownCodeField"), HiddenField)
    Dim txtCommon2_DropDownCodeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon2_DropDownCodeFlag"), HiddenField)
    e.NewValues("Common2_DropDown_Code") = lstCommon2_DropDownCode.SelectedValue
    e.NewValues("Common2_DropDown_Code_Field") = txtCommon2_DropDownCodeField.Value
    e.NewValues("Common2_DropDown_Code_Flag") = txtCommon2_DropDownCodeFlag.Value

    Dim txtCommon2_DateTimeField As HiddenField = CType(frmMaster.FindControl("txtCommon2_DateTimeField"), HiddenField)
    Dim txtCommon2_DateTimeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon2_DateTimeFlag"), HiddenField)
    e.NewValues("Common2_DateTime_Field") = txtCommon2_DateTimeField.Value
    e.NewValues("Common2_DateTime_Flag") = txtCommon2_DateTimeFlag.Value

  End Sub

  Protected Sub frmMaster_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmMaster.ItemDeleting

    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
    Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmMaster.FindControl("txtSectionID"), HiddenField)

    e.Keys("Action") = "DELETE"
    e.Keys("Source_Table") = txtSourceTable.Value
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("Code") = txtCode.Text
    e.Keys("Section_ID") = txtSectionID.Value

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmMaster_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmMaster.ItemInserted

    GeneralManager.PreservedInsertedData(frmMaster, e)

  End Sub

  Protected Sub frmMaster_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmMaster.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmMaster, e)

  End Sub

  Protected Sub dtsMaster_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewMaster_Click()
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

  Protected Sub dtsMaster_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewMaster_Click()
      Else
        Call BackToBrowsePage()
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMaster_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMaster_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseMaster_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewMaster_Click()
    Dim strSourceTable As String = HttpUtility.UrlEncode(Request.QueryString("t"))
    Response.Redirect("MasterEntry.aspx?t=" & strSourceTable)
  End Sub

  Protected Sub btnLockModeMaster_Click()

    Dim btnLockModeMaster As Button = CType(frmMaster.FindControl("btnLockModeMaster"), Button)

    If (btnLockModeMaster.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewMasterButton()
      Call CheckRestriction_EditMode_AuditMasterButton()
      Call CheckRestriction_EditMode_PrintMasterButton()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveMasterButton()
      Call CheckRestriction_EditMode_SaveNewMasterButton()
      Call CheckRestriction_EditMode_DeleteMasterButton()
    End If

  End Sub

  Protected Sub btnAuditMaster_Click()

    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)

    Response.Redirect("MasterAudit.aspx?id=" & txtCode.Text & "&t=" & txtSourceTable.Value)

  End Sub

  Protected Sub btnPrintMaster_Click()

    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub SetObjectProperty(ByVal rStrSourceTable As String)

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely.                      ---
    '-----------------------------------------------------------------------------------------

    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim txtDescription As TextBox = CType(frmMaster.FindControl("txtDescription"), TextBox)
    Dim trDescriptionLocal As HtmlControl = CType(frmMaster.FindControl("trDescriptionLocal"), HtmlControl)
    Dim txtDescriptionLocal As TextBox = CType(trDescriptionLocal.FindControl("txtDescriptionLocal"), TextBox)
    Dim trSequence As HtmlControl = CType(frmMaster.FindControl("trSequence"), HtmlControl)
    Dim btnAddNewMaster As Button = CType(frmMaster.FindControl("btnAddNewMaster"), Button)

    Dim objMaster = MasterManager.GetMasterObjectProperty(rStrSourceTable)

    trDescriptionLocal.Visible = objMaster.ShowDescriptionLocal
    If Not trSequence Is Nothing Then
      trSequence.Visible = objMaster.ShowSequence
    End If

    If (objMaster.Common1_TextBox_Flag = "Y") Then
      Dim pnlCommon1_TextBox As Panel = CType(frmMaster.FindControl("pnlCommon1_TextBox"), Panel)
      Dim lblCommon1_TextBox As Label = CType(frmMaster.FindControl("lblCommon1_TextBox"), Label)
      Dim txtCommon1_TextBoxField As HiddenField = CType(frmMaster.FindControl("txtCommon1_TextBoxField"), HiddenField)
      Dim txtCommon1_TextBoxFlag As HiddenField = CType(frmMaster.FindControl("txtCommon1_TextBoxFlag"), HiddenField)
      Dim rfvCommon1_TextBox As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCommon1_TextBox"), RequiredFieldValidator)
      Dim txtCommon1_TextBox As TextBox = CType(frmMaster.FindControl("txtCommon1_TextBox"), TextBox)
      pnlCommon1_TextBox.Visible = True
      lblCommon1_TextBox.Text = Resources.Caption.ResourceManager.GetString(objMaster.Common1_TextBox_Label)
      txtCommon1_TextBoxField.Value = objMaster.Common1_TextBox_Field
      txtCommon1_TextBoxFlag.Value = objMaster.Common1_TextBox_Flag
      rfvCommon1_TextBox.Enabled = IIf(objMaster.Common1_TextBox_Mandatory = "Y", True, False)
      txtCommon1_TextBox.CssClass = IIf(objMaster.Common1_TextBox_Mandatory = "Y", "cssTextBoxMandatory", "cssTextBox")
      rfvCommon1_TextBox.ErrorMessage = IIf(objMaster.Common1_TextBox_Mandatory = "Y", Resources.Message.ResourceManager.GetString(objMaster.Common1_TextBox_Mandatory_Text), "")
      txtCommon1_TextBox.MaxLength = objMaster.Common1_TextBox_MaxLength
      txtCommon1_TextBox.Width = objMaster.Common1_TextBox_Width
    End If

    If (objMaster.Common1_DropDown_Code_Flag = "Y") Then
      Dim pnlCommon1_DropDownCode As Panel = CType(frmMaster.FindControl("pnlCommon1_DropDownCode"), Panel)
      Dim lblCommon1_DropDownCode As Label = CType(frmMaster.FindControl("lblCommon1_DropDownCode"), Label)
      Dim txtCommon1_DropDownCodeTable As HiddenField = CType(frmMaster.FindControl("txtCommon1_DropDownCodeTable"), HiddenField)
      Dim txtCommon1_DropDownCodeField As HiddenField = CType(frmMaster.FindControl("txtCommon1_DropDownCodeField"), HiddenField)
      Dim txtCommon1_DropDownCodeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon1_DropDownCodeFlag"), HiddenField)
      Dim rfvCommon1_DropDownCode As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCommon1_DropDownCode"), RequiredFieldValidator)
      Dim lstCommon1_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon1_DropDownCode"), DropDownList)
      pnlCommon1_DropDownCode.Visible = True
      lblCommon1_DropDownCode.Text = Resources.Caption.ResourceManager.GetString(objMaster.Common1_DropDown_Code_Label)
      txtCommon1_DropDownCodeTable.Value = objMaster.Common1_DropDown_Code_Table
      txtCommon1_DropDownCodeField.Value = objMaster.Common1_DropDown_Code_Field
      txtCommon1_DropDownCodeFlag.Value = objMaster.Common1_DropDown_Code_Flag
      rfvCommon1_DropDownCode.Enabled = IIf(objMaster.Common1_DropDown_Code_Mandatory = "Y", True, False)
      lstCommon1_DropDownCode.CssClass = IIf(objMaster.Common1_DropDown_Code_Mandatory = "Y", "cssDropdownMandatory", "cssDropdown")
      rfvCommon1_DropDownCode.ErrorMessage = IIf(objMaster.Common1_DropDown_Code_Mandatory = "Y", Resources.Message.ResourceManager.GetString(objMaster.Common1_DropDown_Code_Mandatory_Text), "")
      lstCommon1_DropDownCode.Width = objMaster.Common1_DropDown_Code_Width
    End If


    If (objMaster.Common1_DateTime_Flag = "Y") Then
      Dim pnlCommon1_DateTime As Panel = CType(frmMaster.FindControl("pnlCommon1_DateTime"), Panel)
      Dim lblCommon1_DateTime As Label = CType(frmMaster.FindControl("lblCommon1_DateTime"), Label)
      Dim txtCommon1_DateTimeField As HiddenField = CType(frmMaster.FindControl("txtCommon1_DateTimeField"), HiddenField)
      Dim txtCommon1_DateTimeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon1_DateTimeFlag"), HiddenField)
      Dim rfvCommon1_DateTime As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCommon1_DateTime"), RequiredFieldValidator)
      Dim cvCommon1_DateTime As CustomValidator = CType(frmMaster.FindControl("cvCommon1_DateTime"), CustomValidator)
      Dim txtCommon1_DateTime As TextBox = CType(frmMaster.FindControl("txtCommon1_DateTime"), TextBox)
      pnlCommon1_DateTime.Visible = True
      lblCommon1_DateTime.Text = Resources.Caption.ResourceManager.GetString(objMaster.Common1_DateTime_Label)
      txtCommon1_DateTimeField.Value = objMaster.Common1_DateTime_Field
      txtCommon1_DateTimeFlag.Value = objMaster.Common1_DateTime_Flag
      rfvCommon1_DateTime.Enabled = IIf(objMaster.Common1_DateTime_Mandatory = "Y", True, False)
      txtCommon1_DateTime.CssClass = IIf(objMaster.Common1_DateTime_Mandatory = "Y", "cssTextBoxMandatory", "cssTextBox")
      rfvCommon1_DateTime.ErrorMessage = IIf(objMaster.Common1_DateTime_Mandatory = "Y", Resources.Message.ResourceManager.GetString(objMaster.Common1_DateTime_Mandatory_Text), "")
      cvCommon1_DateTime.ErrorMessage = Resources.Message.ResourceManager.GetString(objMaster.Common1_DateTime_Format_Text)
    End If

    If (objMaster.Common2_TextBox_Flag = "Y") Then
      Dim pnlCommon2_TextBox As Panel = CType(frmMaster.FindControl("pnlCommon2_TextBox"), Panel)
      Dim lblCommon2_TextBox As Label = CType(frmMaster.FindControl("lblCommon2_TextBox"), Label)
      Dim txtCommon2_TextBoxField As HiddenField = CType(frmMaster.FindControl("txtCommon2_TextBoxField"), HiddenField)
      Dim txtCommon2_TextBoxFlag As HiddenField = CType(frmMaster.FindControl("txtCommon2_TextBoxFlag"), HiddenField)
      Dim rfvCommon2_TextBox As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCommon2_TextBox"), RequiredFieldValidator)
      Dim txtCommon2_TextBox As TextBox = CType(frmMaster.FindControl("txtCommon2_TextBox"), TextBox)
      pnlCommon2_TextBox.Visible = True
      lblCommon2_TextBox.Text = Resources.Caption.ResourceManager.GetString(objMaster.Common2_TextBox_Label)
      txtCommon2_TextBoxField.Value = objMaster.Common2_TextBox_Field
      txtCommon2_TextBoxFlag.Value = objMaster.Common2_TextBox_Flag
      rfvCommon2_TextBox.Enabled = IIf(objMaster.Common2_TextBox_Mandatory = "Y", True, False)
      txtCommon2_TextBox.CssClass = IIf(objMaster.Common2_TextBox_Mandatory = "Y", "cssTextBoxMandatory", "cssTextBox")
      rfvCommon2_TextBox.ErrorMessage = IIf(objMaster.Common2_TextBox_Mandatory = "Y", Resources.Message.ResourceManager.GetString(objMaster.Common2_TextBox_Mandatory_Text), "")
      txtCommon2_TextBox.MaxLength = objMaster.Common2_TextBox_MaxLength
      txtCommon2_TextBox.Width = objMaster.Common2_TextBox_Width
    End If

    If (objMaster.Common2_DropDown_Code_Flag = "Y") Then
      Dim pnlCommon2_DropDownCode As Panel = CType(frmMaster.FindControl("pnlCommon2_DropDownCode"), Panel)
      Dim lblCommon2_DropDownCode As Label = CType(frmMaster.FindControl("lblCommon2_DropDownCode"), Label)
      Dim txtCommon2_DropDownCodeTable As HiddenField = CType(frmMaster.FindControl("txtCommon2_DropDownCodeTable"), HiddenField)
      Dim txtCommon2_DropDownCodeField As HiddenField = CType(frmMaster.FindControl("txtCommon2_DropDownCodeField"), HiddenField)
      Dim txtCommon2_DropDownCodeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon2_DropDownCodeFlag"), HiddenField)
      Dim rfvCommon2_DropDownCode As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCommon2_DropDownCode"), RequiredFieldValidator)
      Dim lstCommon2_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon2_DropDownCode"), DropDownList)
      pnlCommon2_DropDownCode.Visible = True
      lblCommon2_DropDownCode.Text = Resources.Caption.ResourceManager.GetString(objMaster.Common2_DropDown_Code_Label)
      txtCommon2_DropDownCodeTable.Value = objMaster.Common2_DropDown_Code_Table
      txtCommon2_DropDownCodeField.Value = objMaster.Common2_DropDown_Code_Field
      txtCommon2_DropDownCodeFlag.Value = objMaster.Common2_DropDown_Code_Flag
      rfvCommon2_DropDownCode.Enabled = IIf(objMaster.Common2_DropDown_Code_Mandatory = "Y", True, False)
      lstCommon2_DropDownCode.CssClass = IIf(objMaster.Common2_DropDown_Code_Mandatory = "Y", "cssDropdownMandatory", "cssDropdown")
      rfvCommon2_DropDownCode.ErrorMessage = IIf(objMaster.Common2_DropDown_Code_Mandatory = "Y", Resources.Message.ResourceManager.GetString(objMaster.Common2_DropDown_Code_Mandatory_Text), "")
      lstCommon2_DropDownCode.Width = objMaster.Common2_DropDown_Code_Width
    End If


    If (objMaster.Common2_DateTime_Flag = "Y") Then
      Dim pnlCommon2_DateTime As Panel = CType(frmMaster.FindControl("pnlCommon2_DateTime"), Panel)
      Dim lblCommon2_DateTime As Label = CType(frmMaster.FindControl("lblCommon2_DateTime"), Label)
      Dim txtCommon2_DateTimeField As HiddenField = CType(frmMaster.FindControl("txtCommon2_DateTimeField"), HiddenField)
      Dim txtCommon2_DateTimeFlag As HiddenField = CType(frmMaster.FindControl("txtCommon2_DateTimeFlag"), HiddenField)
      Dim rfvCommon2_DateTime As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCommon2_DateTime"), RequiredFieldValidator)
      Dim cvCommon2_DateTime As CustomValidator = CType(frmMaster.FindControl("cvCommon2_DateTime"), CustomValidator)
      Dim txtCommon2_DateTime As TextBox = CType(frmMaster.FindControl("txtCommon2_DateTime"), TextBox)
      Dim cvCommon_DateTime_Compare As CustomValidator = CType(frmMaster.FindControl("cvCommon_DateTime_Compare"), CustomValidator)
      pnlCommon2_DateTime.Visible = True
      lblCommon2_DateTime.Text = Resources.Caption.ResourceManager.GetString(objMaster.Common2_DateTime_Label)
      txtCommon2_DateTimeField.Value = objMaster.Common2_DateTime_Field
      txtCommon2_DateTimeFlag.Value = objMaster.Common2_DateTime_Flag
      rfvCommon2_DateTime.Enabled = IIf(objMaster.Common2_DateTime_Mandatory = "Y", True, False)
      txtCommon2_DateTime.CssClass = IIf(objMaster.Common2_DateTime_Mandatory = "Y", "cssTextBoxMandatory", "cssTextBox")
      rfvCommon2_DateTime.ErrorMessage = IIf(objMaster.Common2_DateTime_Mandatory = "Y", Resources.Message.ResourceManager.GetString(objMaster.Common2_DateTime_Mandatory_Text), "")
      cvCommon2_DateTime.ErrorMessage = Resources.Message.ResourceManager.GetString(objMaster.Common2_DateTime_Format_Text)
      cvCommon_DateTime_Compare.ErrorMessage = Resources.Message.ResourceManager.GetString(objMaster.Common_DateTime_Compare_Text)
      If objMaster.Common_DateTime_Compare_Flag = "Y" Then cvCommon_DateTime_Compare.Enabled = True
    End If

    txtCode.MaxLength = objMaster.Code_MaxLength
    txtDescription.MaxLength = objMaster.Description_MaxLength
    txtDescriptionLocal.MaxLength = objMaster.Description_Local_MaxLength
 
   
  End Sub

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
    Response.Redirect("MasterBrowse.aspx?t=" + txtSourceTable.Value)

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveMaster As Button = CType(frmMaster.FindControl("btnSaveMaster"), Button)
    Dim btnSaveNewMaster As Button = CType(frmMaster.FindControl("btnSaveNewMaster"), Button)
    Dim btnDeleteMaster As Button = CType(frmMaster.FindControl("btnDeleteMaster"), Button)
    Dim btnLockModeMaster As Button = CType(frmMaster.FindControl("btnLockModeMaster"), Button)
    Dim btnAddNewMaster As Button = CType(frmMaster.FindControl("btnAddNewMaster"), Button)
    Dim btnAuditMaster As Button = CType(frmMaster.FindControl("btnAuditMaster"), Button)
    Dim btnPrintMaster As Button = CType(frmMaster.FindControl("btnPrintMaster"), Button)
    Dim btnCloseMaster As Button = CType(frmMaster.FindControl("btnCloseMaster"), Button)

    btnSaveMaster.Visible = rBlnValue
    btnSaveNewMaster.Visible = rBlnValue
    btnDeleteMaster.Visible = rBlnValue
    btnAddNewMaster.Visible = Not rBlnValue
    btnAuditMaster.Visible = Not rBlnValue
    btnPrintMaster.Visible = Not rBlnValue
    btnCloseMaster.Visible = Not rBlnValue

    btnSaveMaster.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewMaster.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteMaster.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewMaster.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditMaster.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintMaster.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCloseMaster.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeMaster.CommandArgument = "View"
      btnLockModeMaster.Text = Resources.Caption.ViewMode
      btnLockModeMaster.CssClass = "cssButtonMid"
    Else
      btnLockModeMaster.CommandArgument = "Edit"
      btnLockModeMaster.Text = Resources.Caption.EditMode
      btnLockModeMaster.CssClass = "cssButton"
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

#Region "Other Events"

  Protected Sub dtsMasterCommon1_DropDownCodeList_Selecting(ByVal sender As Object, ByVal e As ObjectDataSourceSelectingEventArgs) Handles dtsMasterCommon1_DropDownCodeList.Selecting

    Dim strSourceTable As String = HttpUtility.UrlEncode(Request.QueryString("t"))
    Dim objMaster = MasterManager.GetMasterObjectProperty(strSourceTable)
    Dim lstCommon1_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon1_DropDownCode"), DropDownList)

    If (objMaster.Common1_DropDown_Code_Flag <> "Y") Then
      e.Cancel = True
    Else
      e.InputParameters("rStrSourceTable") = objMaster.Common1_DropDown_Code_Table
    End If

  End Sub

  Protected Sub lstCommon1_DropDownCode_DataBound()

    Dim lstCommon1_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon1_DropDownCode"), DropDownList)

    If (lstCommon1_DropDownCode.Items.Count > 0) Then
      If (lstCommon1_DropDownCode.Items(0).Value <> "") Then
        lstCommon1_DropDownCode.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
      Else
        lstCommon1_DropDownCode.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
      End If
    End If

  End Sub

  Protected Sub lblCommon1_DropDownCode_PreRender()

    Dim lstCommon1_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon1_DropDownCode"), DropDownList)

    If (lstCommon1_DropDownCode.Items(0).Value <> "") Then
      lstCommon1_DropDownCode.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    Else
      lstCommon1_DropDownCode.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    End If

  End Sub

  Protected Sub cvCommon1_DateTime_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtCommon1_DateTime As TextBox = CType(frmMaster.FindControl("txtCommon1_DateTime"), TextBox)

    If IsDate(txtCommon1_DateTime.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

  Protected Sub dtsMasterCommon2_DropDownCodeList_Selecting(ByVal sender As Object, ByVal e As ObjectDataSourceSelectingEventArgs) Handles dtsMasterCommon2_DropDownCodeList.Selecting

    Dim strSourceTable As String = HttpUtility.UrlEncode(Request.QueryString("t"))
    Dim objMaster = MasterManager.GetMasterObjectProperty(strSourceTable)
    Dim lstCommon2_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon2_DropDownCode"), DropDownList)

    If (objMaster.Common2_DropDown_Code_Flag <> "Y") Then
      e.Cancel = True
    Else
      e.InputParameters("rStrSourceTable") = objMaster.Common2_DropDown_Code_Table
    End If

  End Sub

  Protected Sub lstCommon2_DropDownCode_DataBound()

    Dim lstCommon2_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon2_DropDownCode"), DropDownList)

    If (lstCommon2_DropDownCode.Items.Count > 0) Then
      If (lstCommon2_DropDownCode.Items(0).Value <> "") Then
        lstCommon2_DropDownCode.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
      Else
        lstCommon2_DropDownCode.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
      End If
    End If

  End Sub

  Protected Sub lblCommon2_DropDownCode_PreRender()

    Dim lstCommon2_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon2_DropDownCode"), DropDownList)

    If (lstCommon2_DropDownCode.Items(0).Value <> "") Then
      lstCommon2_DropDownCode.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    Else
      lstCommon2_DropDownCode.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    End If

  End Sub

  Protected Sub cvCommon2_DateTime_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)

    Dim txtCommon2_DateTime As TextBox = CType(frmMaster.FindControl("txtCommon2_DateTime"), TextBox)

    If IsDate(txtCommon2_DateTime.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

  Protected Sub cvCommon_DateTime_Compare_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)

    Dim txtCommon2_DateTime As TextBox = CType(frmMaster.FindControl("txtCommon2_DateTime"), TextBox)
    Dim txtCommon1_DateTime As TextBox = CType(frmMaster.FindControl("txtCommon1_DateTime"), TextBox)

    If txtCommon1_DateTime.Text <> "" And txtCommon2_DateTime.Text <> "" Then
      If IsDate(txtCommon1_DateTime.Text) And IsDate(txtCommon2_DateTime.Text) Then
        If DateDiff(DateInterval.Second, CDate(txtCommon1_DateTime.Text), CDate(txtCommon2_DateTime.Text)) > 0 Then
          args.IsValid = True
        Else
          args.IsValid = False
        End If
      Else
        args.IsValid = False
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

    Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Section_ID, txtCode.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
      Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Section_ID
      Dim strRecordID As String = txtCode.Text


      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Section_ID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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

      Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
      Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Section_ID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)
    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ScreenEntryInsert, False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ScreenEntryEdit, False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeMasterButton()

    Dim btnLockModeMaster As Button = CType(frmMaster.FindControl("btnLockModeMaster"), Button)
    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
    Dim objMPhone As ItemMobilePhone = Nothing
    Dim objMPlan As ItemMobilePlan = Nothing

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonLockMode, True)) Then
      btnLockModeMaster.Visible = False
      btnLockModeMaster.CssClass = "cssButtonDisabledMid"
    End If

    If txtSourceTable.Value = "MASTERMOBILEPHONEBRAND" Then
      If ItemMobilePhoneManager.GetItemMobilePhoneList(Nothing, Nothing, Request.QueryString("id"), Nothing, Nothing, GeneralManager.GetItemMobilePhoneStatusIssued, Nothing, Nothing, "").Count > 0 Then
        btnLockModeMaster.Visible = False
        btnLockModeMaster.CssClass = "cssButtonDisabledMid"
      End If
    ElseIf txtSourceTable.Value = "MASTERMOBILEPROVIDER" Then
      If ItemMobilePhoneManager.GetItemMobilePhoneList(Nothing, Nothing, Nothing, Nothing, Request.QueryString("id"), GeneralManager.GetItemMobilePhoneStatusIssued, Nothing, Nothing, "").Count > 0 Then
        btnLockModeMaster.Visible = False
        btnLockModeMaster.CssClass = "cssButtonDisabledMid"
      ElseIf ItemMobilePlanManager.GetItemMobilePlanList(Nothing, Nothing, Nothing, Request.QueryString("id"), GeneralManager.GetItemMobilePlanStatusIssued, Nothing, Nothing, "").Count > 0 Then
        btnLockModeMaster.Visible = False
        btnLockModeMaster.CssClass = "cssButtonDisabledMid"
      End If
    End If
  End Sub

  Private Sub CheckRestriction_EditMode_SaveMasterButton()

    Dim btnSaveMaster As Button = CType(frmMaster.FindControl("btnSaveMaster"), Button)

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonSave, True)) Then
      btnSaveMaster.Visible = False
      btnSaveMaster.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewMasterButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewMaster As Button = CType(frmMaster.FindControl("btnSaveNewMaster"), Button)

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonAddNew, True)) Or (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonSave, True)) Then
      btnSaveNewMaster.Visible = False
      btnSaveNewMaster.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteMasterButton()

    Dim btnDeleteMaster As Button = CType(frmMaster.FindControl("btnDeleteMaster"), Button)

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonDelete, True)) Then
      btnDeleteMaster.Visible = False
      btnDeleteMaster.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewMasterButton()

    Dim btnAddNewMaster As Button = CType(frmMaster.FindControl("btnAddNewMaster"), Button)

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonAddNew, True)) Then
      btnAddNewMaster.Visible = False
      btnAddNewMaster.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditMasterButton()

    Dim btnAuditMaster As Button = CType(frmMaster.FindControl("btnAuditMaster"), Button)

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonAudit, True)) Then
      btnAuditMaster.Visible = False
      btnAuditMaster.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintMasterButton()

    Dim btnPrintMaster As Button = CType(frmMaster.FindControl("btnPrintMaster"), Button)

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonPrint, True)) Then
      btnPrintMaster.Visible = False
      btnPrintMaster.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region

End Class

