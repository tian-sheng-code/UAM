Imports System.IO
Imports System.Collections.Generic

Partial Class MasterItemCategoryEntry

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
      dtsMasterItemProvider.SelectParameters("rStrUserID").DefaultValue = GeneralManager.GetCurrentUserID
      If Request.QueryString("id") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
          frmItemCategory.DefaultMode = FormViewMode.Edit
          frmItemCategory.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        frmItemCategory.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)
      End If
      If (frmItemCategory.DefaultMode = FormViewMode.Edit) And (frmItemCategory.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()

    '-----------------------------------------------------------------------------------------
    '---  1. This section loads init box.                                                  ---
    '-----------------------------------------------------------------------------------------

    If (frmItemCategory.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If

  End Sub

  Protected Sub frmItemCategory_DataBound() Handles frmItemCategory.DataBound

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
      Dim lblPageTitle As Label = CType(frmItemCategory.FindControl("lblPageTitle"), Label)
      Dim lblCode As Label = CType(frmItemCategory.FindControl("lblCode"), Label)
      Dim lblDescription As Label = CType(frmItemCategory.FindControl("lblDescription"), Label)
      Dim lblDescriptionLocal As Label = CType(frmItemCategory.FindControl("lblDescriptionLocal"), Label)
      Dim lblRemarkExternal As Label = CType(frmItemCategory.FindControl("lblRemarkExternal"), Label)
      Dim lblRemarkInternal As Label = CType(frmItemCategory.FindControl("lblRemarkInternal"), Label)
      Dim lblItemProvider As Label = CType(frmItemCategory.FindControl("lblItemProvider"), Label)
      Dim lblItemForm As Label = CType(frmItemCategory.FindControl("lblItemForm"), Label)
      Dim lblItemColumn As Label = CType(frmItemCategory.FindControl("lblItemColumn"), Label)
      Dim lblControlType As Label = CType(frmItemCategory.FindControl("lblControlType"), Label)
      Dim lblRequestFilter As Label = CType(frmItemCategory.FindControl("lblRequestFilter"), Label)
      Dim lblSequence As Label = CType(frmItemCategory.FindControl("lblSequence"), Label)
      Dim lblStatus As Label = CType(frmItemCategory.FindControl("lblStatus"), Label)

      Dim btnSaveMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnSaveMasterItemCategory"), Button)
      Dim btnSaveNewMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnSaveNewMasterItemCategory"), Button)
      Dim btnCloseMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnCloseMasterItemCategory"), Button)
      Dim rfvDescription As RequiredFieldValidator = CType(frmItemCategory.FindControl("rfvDescription"), RequiredFieldValidator)
      Dim rfvItemProvider As RequiredFieldValidator = CType(frmItemCategory.FindControl("rfvItemProvider"), RequiredFieldValidator)
      Dim rfvItemForm As RequiredFieldValidator = CType(frmItemCategory.FindControl("rfvItemForm"), RequiredFieldValidator)
      Dim rfvItemColumn As RequiredFieldValidator = CType(frmItemCategory.FindControl("rfvItemColumn"), RequiredFieldValidator)
      Dim rfvControlType As RequiredFieldValidator = CType(frmItemCategory.FindControl("rfvControlType"), RequiredFieldValidator)
      Dim rfvRequestFilter As RequiredFieldValidator = CType(frmItemCategory.FindControl("rfvRequestFilter"), RequiredFieldValidator)
      Dim rfvStatus As RequiredFieldValidator = CType(frmItemCategory.FindControl("rfvStatus"), RequiredFieldValidator)

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenItemCategoryEntry
      lblCode.Text = Resources.Caption.Code
      lblDescription.Text = Resources.Caption.Description
      lblDescriptionLocal.Text = Resources.Caption.DescriptionLocal
      lblRemarkExternal.Text = Resources.Caption.Remark_External
      lblRemarkInternal.Text = Resources.Caption.Remark_Internal
      lblItemProvider.Text = Resources.Caption.ItemProvider
      lblItemForm.Text = Resources.Caption.ItemForm
      lblItemColumn.Text = Resources.Caption.ItemColumn
      lblControlType.Text = Resources.Caption.ItemControlType
      lblRequestFilter.Text = Resources.Caption.RequestFilter
      'lblSequence.Text = Resources.Caption.SequenceNo
      lblStatus.Text = Resources.Caption.Status

      btnSaveMasterItemCategory.Text = Resources.Caption.ButtonSave
      btnSaveNewMasterItemCategory.Text = Resources.Caption.ButtonSaveNew
      btnCloseMasterItemCategory.Text = Resources.Caption.ButtonClose
      rfvDescription.ErrorMessage = Resources.Message.DescriptionRequired
      rfvItemProvider.ErrorMessage = Resources.Message.ItemProviderRequired
      rfvItemForm.ErrorMessage = Resources.Message.ItemFormRequired
      rfvItemColumn.ErrorMessage = Resources.Message.ItemColumnRequired
      rfvControlType.ErrorMessage = Resources.Message.ContorlTypeRequired
      rfvRequestFilter.ErrorMessage = Resources.Message.RequestFilterRequired
      rfvStatus.ErrorMessage = Resources.Message.StatusRequired

      If (frmItemCategory.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteMasterConfirmation As Literal = CType(frmItemCategory.FindControl("litDeleteMasterConfirmation"), Literal)
        Dim btnDeleteMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnDeleteMasterItemCategory"), Button)
        Dim btnAddNewMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnAddNewMasterItemCategory"), Button)
        Dim btnDeleteMasterOK As Button = CType(frmItemCategory.FindControl("btnDeleteMasterOK"), Button)
        Dim btnDeleteMasterCancel As Button = CType(frmItemCategory.FindControl("btnDeleteMasterCancel"), Button)
        Dim btnAuditMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnAuditMasterItemCategory"), Button)
        Dim btnPrintMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnPrintMasterItemCategory"), Button)
        Dim rfvSequence As RequiredFieldValidator = CType(frmItemCategory.FindControl("rfvSequence"), RequiredFieldValidator)
        Dim rvdSequence As RangeValidator = CType(frmItemCategory.FindControl("rvdSequence"), RangeValidator)
        Dim lblDeleteMasterTitle As Label = CType(frmItemCategory.FindControl("lblDeleteMasterTitle"), Label)

        '--- Set Language
        litDeleteMasterConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteMasterItemCategory.Text = Resources.Caption.ButtonDelete
        btnAddNewMasterItemCategory.Text = Resources.Caption.ButtonAddNew
        btnDeleteMasterOK.Text = Resources.Caption.ButtonDelete
        btnDeleteMasterCancel.Text = Resources.Caption.ButtonCancel
        btnAuditMasterItemCategory.Text = Resources.Caption.ButtonAudit
        btnPrintMasterItemCategory.Text = Resources.Caption.ButtonPrint
        lblDeleteMasterTitle.Text = Resources.Caption.Confirmation
        rfvSequence.ErrorMessage = Resources.Message.SequenceNoRequired
        rvdSequence.ErrorMessage = Resources.Message.SequenceNoRequired
        lblSequence.Text = Resources.Caption.SequenceNo

      Else '--- NEW

        '--- Control Declarations
        Dim rfvCode As RequiredFieldValidator = CType(frmItemCategory.FindControl("rfvCode"), RequiredFieldValidator)
        Dim revCode As RegularExpressionValidator = CType(frmItemCategory.FindControl("revCode"), RegularExpressionValidator)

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

    If (frmItemCategory.CurrentMode = FormViewMode.Edit) Then '--- EDIT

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

    

    If (frmItemCategory.CurrentMode = FormViewMode.Edit) Then '--- EDIT

    Else '--- NEW

      '--- Control Declarations
      Dim revCode As RegularExpressionValidator = CType(frmItemCategory.FindControl("revCode"), RegularExpressionValidator)

      '--- Set expression
      revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

    End If

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmMaster_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmItemCategory.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmItemCategory.FindControl("txtSaveNew"), HiddenField)
    Dim txtCode As TextBox = CType(frmItemCategory.FindControl("txtCode"), TextBox)
    Dim txtDescription As TextBox = CType(frmItemCategory.FindControl("txtDescription"), TextBox)
    Dim txtDescriptionLocal As TextBox = CType(frmItemCategory.FindControl("txtDescriptionLocal"), TextBox)
    Dim txtRemarkExternal As TextBox = CType(frmItemCategory.FindControl("txtRemarkExternal"), TextBox)
    Dim txtRemarkInternal As TextBox = CType(frmItemCategory.FindControl("txtRemarkInternal"), TextBox)
    Dim lstItemProvider As DropDownList = CType(frmItemCategory.FindControl("lstItemProvider"), DropDownList)
    Dim lstItemForm As DropDownList = CType(frmItemCategory.FindControl("lstItemForm"), DropDownList)
    Dim lstItemColumn As DropDownList = CType(frmItemCategory.FindControl("lstItemColumn"), DropDownList)
    Dim lstControlType As DropDownList = CType(frmItemCategory.FindControl("lstControlType"), DropDownList)
    'Dim txtSequence As TextBox = CType(frmItemCategory.FindControl("txtSequence"), TextBox)


    Dim lstStatusCode As DropDownList = CType(frmItemCategory.FindControl("lstStatusCode"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode

    e.Values("Category_Code") = txtCode.Text
    e.Values("Category_Desc") = txtDescription.Text
    e.Values("Category_Desc_Local") = txtDescriptionLocal.Text
    e.Values("Category_Remark_External") = txtRemarkExternal.Text
    e.Values("Category_Remark_Internal") = txtRemarkInternal.Text
    e.Values("ItemProvider_Code") = lstItemProvider.SelectedValue
    e.Values("ItemForm_Code") = lstItemForm.SelectedValue
    e.Values("ItemColumn_Code") = lstItemColumn.SelectedValue
    e.Values("ControlType_Code") = lstControlType.SelectedValue
    e.Values("Status") = lstStatusCode.SelectedValue


  End Sub

  Protected Sub frmItemCategory_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmItemCategory.ItemUpdating


    Dim txtSaveNew As HiddenField = CType(frmItemCategory.FindControl("txtSaveNew"), HiddenField)
    Dim txtDescription As TextBox = CType(frmItemCategory.FindControl("txtDescription"), TextBox)
    Dim txtDescriptionLocal As TextBox = CType(frmItemCategory.FindControl("txtDescriptionLocal"), TextBox)
    Dim txtRemarkExternal As TextBox = CType(frmItemCategory.FindControl("txtRemarkExternal"), TextBox)
    Dim txtRemarkInternal As TextBox = CType(frmItemCategory.FindControl("txtRemarkInternal"), TextBox)
    Dim lstItemProvider As DropDownList = CType(frmItemCategory.FindControl("lstItemProvider"), DropDownList)
    Dim lstItemForm As DropDownList = CType(frmItemCategory.FindControl("lstItemForm"), DropDownList)
    Dim lstItemColumn As DropDownList = CType(frmItemCategory.FindControl("lstItemColumn"), DropDownList)
    Dim lstControlType As DropDownList = CType(frmItemCategory.FindControl("lstControlType"), DropDownList)
    Dim txtSequence As TextBox = CType(frmItemCategory.FindControl("txtSequence"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmItemCategory.FindControl("lstStatusCode"), DropDownList)

    'Dim lstItem As List(Of Item) = New List(Of Item)
    'Dim objMessage As MessageObject = New MessageObject
    'lstItem = ItemManager.GetItems(Nothing, Nothing, Request.QueryString("id"), GeneralManager.GetStatusActive, objMessage, "")
    'If lstItem.Count > 0 And lstStatusCode.SelectedValue = GeneralManager.GetStatusInactive Then
    '  Call ShowPopupMessage(Resources.ErrorMsg.ItemCategoryIsUsedInActiveItem, "E")
    '  e.Cancel = True 
    '  Exit Sub
    'End If

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Category_Desc") = txtDescription.Text
    e.NewValues("Category_Desc_Local") = txtDescriptionLocal.Text
    e.NewValues("Category_Remark_External") = txtRemarkExternal.Text
    e.NewValues("Category_Remark_Internal") = txtRemarkInternal.Text
    e.NewValues("ItemProvider_Code") = lstItemProvider.SelectedValue
    e.NewValues("ItemForm_Code") = lstItemForm.SelectedValue
    e.NewValues("ItemColumn_Code") = lstItemColumn.SelectedValue
    e.NewValues("ControlType_Code") = lstControlType.SelectedValue
    e.NewValues("Sequence") = txtSequence.Text
    e.NewValues("Status") = lstStatusCode.SelectedValue

  End Sub

  Protected Sub frmItemCategory_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmItemCategory.ItemDeleting


    Dim txtSourceTable As HiddenField = CType(frmItemCategory.FindControl("txtSourceTable"), HiddenField)
    Dim txtCompanyCode As HiddenField = CType(frmItemCategory.FindControl("txtCompanyCode"), HiddenField)
    Dim txtCode As TextBox = CType(frmItemCategory.FindControl("txtCode"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmItemCategory.FindControl("txtSectionID"), HiddenField)

    Dim lstItem As List(Of Item) = New List(Of Item)
    Dim objMessage As MessageObject = New MessageObject
    lstItem = ItemManager.GetItems(Nothing, Nothing, Request.QueryString("id"), Nothing, objMessage, "")
    If lstItem.Count > 0 Then
      Call ShowPopupMessage(Resources.ErrorMsg.ItemCategoryIsInUsed, "E")
      e.Cancel = True
      Exit Sub
    End If

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("Category_Code") = txtCode.Text
    e.Keys("Section_ID") = txtSectionID.Value

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmItemCategory_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmItemCategory.ItemInserted

    GeneralManager.PreservedInsertedData(frmItemCategory, e)

  End Sub

  Protected Sub frmItemCategory_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmItemCategory.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmItemCategory, e)

  End Sub

  Protected Sub dtsMasterItemCategory_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterItemCategory.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmItemCategory.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewMasterItemCategory_Click()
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

  Protected Sub dtsMasterItemCategory_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterItemCategory.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmItemCategory.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewMasterItemCategory_Click()
      Else
        Call BackToBrowsePage()
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMasterItemCategory_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterItemCategory.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      UnlockRecord()
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMasterItemCategory_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterItemCategory.Selected

    If e.OutputParameters("rObjMessage").MsgCode = "NoDataIsRetrieved" Then
      GeneralManager.RedirectToErrorPage()
    ElseIf (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Other Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseMasterItemCategory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewMasterItemCategory_Click()
    Response.Redirect("MasterItemCategoryEntry.aspx")
  End Sub

  Protected Sub btnLockModeMasterItemCategory_Click()

    Dim btnLockModeMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnLockModeMasterItemCategory"), Button)

    If (btnLockModeMasterItemCategory.CommandArgument = "View") Then

      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewMasterButton()
      Call CheckRestriction_EditMode_AuditMasterButton()
      Call CheckRestriction_EditMode_PrintMasterButton()
      frmItemCategory.DataBind()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveMasterButton()
      Call CheckRestriction_EditMode_SaveNewMasterButton()
      Call CheckRestriction_EditMode_DeleteMasterButton()
    End If

  End Sub

  Protected Sub btnAuditMasterItemCategory_Click()

    Dim txtCode As TextBox = CType(frmItemCategory.FindControl("txtCode"), TextBox)
    
    Response.Redirect("MasterItemCategoryAudit.aspx?id=" & txtCode.Text)

  End Sub

  Protected Sub btnPrintMasterItemCategory_Click()

    Dim txtCode As TextBox = CType(frmItemCategory.FindControl("txtCode"), TextBox)
    
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("MasterItemCategoryBrowse.aspx")

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnSaveMasterItemCategory"), Button)
    Dim btnSaveNewMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnSaveNewMasterItemCategory"), Button)
    Dim btnDeleteMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnDeleteMasterItemCategory"), Button)
    Dim btnLockModeMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnLockModeMasterItemCategory"), Button)
    Dim btnAddNewMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnAddNewMasterItemCategory"), Button)
    Dim btnAuditMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnAuditMasterItemCategory"), Button)
    Dim btnPrintMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnPrintMasterItemCategory"), Button)
    Dim btnCloseMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnCloseMasterItemCategory"), Button)

    btnSaveMasterItemCategory.Visible = rBlnValue
    btnSaveNewMasterItemCategory.Visible = rBlnValue
    btnDeleteMasterItemCategory.Visible = rBlnValue
    btnAddNewMasterItemCategory.Visible = Not rBlnValue
    btnAuditMasterItemCategory.Visible = Not rBlnValue
    btnPrintMasterItemCategory.Visible = Not rBlnValue
    btnCloseMasterItemCategory.Visible = Not rBlnValue

    btnSaveMasterItemCategory.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewMasterItemCategory.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteMasterItemCategory.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewMasterItemCategory.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditMasterItemCategory.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintMasterItemCategory.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCloseMasterItemCategory.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeMasterItemCategory.CommandArgument = "View"
      btnLockModeMasterItemCategory.Text = Resources.Caption.ViewMode
      btnLockModeMasterItemCategory.CssClass = "cssButtonMid"
    Else
      btnLockModeMasterItemCategory.CommandArgument = "Edit"
      btnLockModeMasterItemCategory.Text = Resources.Caption.EditMode
      btnLockModeMasterItemCategory.CssClass = "cssButton"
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

  Protected Sub lstItemProvider_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstItemProvider As DropDownList = CType(frmItemCategory.FindControl("lstItemProvider"), DropDownList)

    If frmItemCategory.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstItemProvider, lstItemProvider.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstItemProvider, String.Empty)
    End If

  End Sub

  Protected Sub lstItemForm_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstItemForm As DropDownList = CType(frmItemCategory.FindControl("lstItemForm"), DropDownList)

    If frmItemCategory.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstItemForm, lstItemForm.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstItemForm, String.Empty)
    End If

  End Sub

  Protected Sub lstItemColumn_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstItemColumn As DropDownList = CType(frmItemCategory.FindControl("lstItemColumn"), DropDownList)

    If frmItemCategory.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstItemColumn, lstItemColumn.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstItemColumn, String.Empty)
    End If

  End Sub

  Protected Sub lstControlType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstControlType As DropDownList = CType(frmItemCategory.FindControl("lstControlType"), DropDownList)

    If frmItemCategory.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstControlType, lstControlType.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstControlType, String.Empty)
    End If

  End Sub

  Protected Sub lstRequestFilter_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstRequestFilter As DropDownList = CType(frmItemCategory.FindControl("lstRequestFilter"), DropDownList)

    If frmItemCategory.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstRequestFilter, lstRequestFilter.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstRequestFilter, String.Empty)
    End If

  End Sub

  Protected Sub lstStatusCode_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstStatusCode As DropDownList = CType(frmItemCategory.FindControl("lstStatusCode"), DropDownList)

    If frmItemCategory.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstStatusCode, lstStatusCode.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstStatusCode, GeneralManager.GetMasterBrowseStatusDefault) 'String.Empty)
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

    Dim txtCompanyCode As HiddenField = CType(frmItemCategory.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSourceTable As HiddenField = CType(frmItemCategory.FindControl("txtSourceTable"), HiddenField)
    Dim txtCode As TextBox = CType(frmItemCategory.FindControl("txtCode"), TextBox)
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
      Dim txtCompanyCode As HiddenField = CType(frmItemCategory.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmItemCategory.FindControl("txtSourceTable"), HiddenField)
      Dim txtCode As TextBox = CType(frmItemCategory.FindControl("txtCode"), TextBox)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = ItemManager.GetMasterItemCategoryObjectProperty().Section_ID  'MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Section_ID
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

      Dim txtCompanyCode As HiddenField = CType(frmItemCategory.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmItemCategory.FindControl("txtSourceTable"), HiddenField)
      Dim txtCode As TextBox = CType(frmItemCategory.FindControl("txtCode"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, ItemManager.GetMasterItemCategoryObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)
    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ICHD002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ICHD003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeMasterButton()

    Dim btnLockModeMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnLockModeMasterItemCategory"), Button)

    If (UserManager.GetIsRestrictedAccess("ICHD007", True)) Then
      btnLockModeMasterItemCategory.Visible = False
      btnLockModeMasterItemCategory.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveMasterButton()

    Dim btnSaveMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnSaveMasterItemCategory"), Button)

    If (UserManager.GetIsRestrictedAccess("ICHD005", True)) Then
      btnSaveMasterItemCategory.Visible = False
      btnSaveMasterItemCategory.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewMasterButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnSaveNewMasterItemCategory"), Button)

    If (UserManager.GetIsRestrictedAccess("ICHD004", True)) Or (UserManager.GetIsRestrictedAccess("ICHD005", True)) Then
      btnSaveNewMasterItemCategory.Visible = False
      btnSaveNewMasterItemCategory.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteMasterButton()

    Dim btnDeleteMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnDeleteMasterItemCategory"), Button)

    If (UserManager.GetIsRestrictedAccess("ICHD006", True)) Then
      btnDeleteMasterItemCategory.Visible = False
      btnDeleteMasterItemCategory.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewMasterButton()

    Dim btnAddNewMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnAddNewMasterItemCategory"), Button)

    If (UserManager.GetIsRestrictedAccess("ICHD004", True)) Then
      btnAddNewMasterItemCategory.Visible = False
      btnAddNewMasterItemCategory.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditMasterButton()

    Dim btnAuditMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnAuditMasterItemCategory"), Button)

    If (UserManager.GetIsRestrictedAccess("ICHD008", True)) Then
      btnAuditMasterItemCategory.Visible = False
      btnAuditMasterItemCategory.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintMasterButton()

    Dim btnPrintMasterItemCategory As Button = CType(frmItemCategory.FindControl("btnPrintMaster"), Button)

    If (UserManager.GetIsRestrictedAccess("ICHD009", True)) Then
      btnPrintMasterItemCategory.Visible = False
      btnPrintMasterItemCategory.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region

End Class

