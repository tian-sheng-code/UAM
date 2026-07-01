Imports System.IO

Partial Class MasterItemEntry 
  Inherits BasePage
   

  Dim objItemAttachment As Item = Nothing

  Public Property ItemAttachment As Item
    Get
      If HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id") Then
        objItemAttachment = ItemManager.GetItemAttachment(Request.QueryString("id"), New MessageObject)
      End If
      Return objItemAttachment
    End Get
    Set(value As Item)
      objItemAttachment = value
    End Set
  End Property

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
          frmItemEntry.DefaultMode = FormViewMode.Edit
          frmItemEntry.DataBind()

        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        frmItemEntry.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)
      End If
      If (frmItemEntry.DefaultMode = FormViewMode.Edit) And (frmItemEntry.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()

    '-----------------------------------------------------------------------------------------
    '---  1. This section loads init box.                                                  ---
    '-----------------------------------------------------------------------------------------

    If (frmItemEntry.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If

  End Sub

  Protected Sub frmItem_DataBound() Handles frmItemEntry.DataBound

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
      Dim lblPageTitle As Label = CType(frmItemEntry.FindControl("lblPageTitle"), Label)
      Dim lblItemCategory As Label = CType(frmItemEntry.FindControl("lblItemCategory"), Label)
      Dim lblCode As Label = CType(frmItemEntry.FindControl("lblCode"), Label)
      Dim lblDescription As Label = CType(frmItemEntry.FindControl("lblDescription"), Label)
      Dim lblRemarkExternal As Label = CType(frmItemEntry.FindControl("lblRemarkExternal"), Label)
      Dim lblRemarkInternal As Label = CType(frmItemEntry.FindControl("lblRemarkInternal"), Label)
      Dim lblItemApprovalMgt As Label = CType(frmItemEntry.FindControl("lblItemApprovalMgt"), Label)
      Dim lblTotalQuantity As Label = CType(frmItemEntry.FindControl("lblTotalQuantity"), Label)
      Dim lblSystem As Label = CType(frmItemEntry.FindControl("lblSystem"), Label)
      Dim lblSequence As Label = CType(frmItemEntry.FindControl("lblSequence"), Label)
      Dim lblStatus As Label = CType(frmItemEntry.FindControl("lblStatus"), Label)
      Dim lblBankToken As Label = CType(frmItemEntry.FindControl("lblBankToken"), Label)
      Dim lblCompany As Label = CType(frmItemEntry.FindControl("lblCompany"), Label)
      Dim lblBank As Label = CType(frmItemEntry.FindControl("lblBank"), Label)
      Dim lblRights As Label = CType(frmItemEntry.FindControl("lblRights"), Label)

      Dim btnSaveMasterItem As Button = CType(frmItemEntry.FindControl("btnSaveMasterItem"), Button)
      Dim btnSaveNewMasterItem As Button = CType(frmItemEntry.FindControl("btnSaveNewMasterItem"), Button)
      Dim btnCloseMasterItem As Button = CType(frmItemEntry.FindControl("btnCloseMasterItem"), Button)
       

      Dim rfvItemCategory As RequiredFieldValidator = CType(frmItemEntry.FindControl("rfvItemCategory"), RequiredFieldValidator)
      Dim rfvTotalQuantity As RequiredFieldValidator = CType(frmItemEntry.FindControl("rfvTotalQuantity"), RequiredFieldValidator)
      Dim rvdTotalQuantity As RangeValidator = CType(frmItemEntry.FindControl("rvdTotalQuantity"), RangeValidator)
      Dim rfvCompany As RequiredFieldValidator = CType(frmItemEntry.FindControl("rfvCompany"), RequiredFieldValidator)
      Dim rfvBank As RequiredFieldValidator = CType(frmItemEntry.FindControl("rfvBank"), RequiredFieldValidator)
      Dim rfvRights As RequiredFieldValidator = CType(frmItemEntry.FindControl("rfvRights"), RequiredFieldValidator)
      Dim rfvStatus As RequiredFieldValidator = CType(frmItemEntry.FindControl("rfvStatus"), RequiredFieldValidator)

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenItemEntry
      lblItemCategory.Text = Resources.Caption.ItemCategory
      lblCode.Text = Resources.Caption.Code
      lblDescription.Text = Resources.Caption.Description
      lblRemarkExternal.Text = Resources.Caption.Remark_External
      lblRemarkInternal.Text = Resources.Caption.Remark_Internal
      lblItemApprovalMgt.Text = Resources.Caption.ItemApprovalManager
      lblTotalQuantity.Text = Resources.Caption.TotalQuantity
      lblSystem.Text = Resources.Caption.System
      lblStatus.Text = Resources.Caption.Status

      btnSaveMasterItem.Text = Resources.Caption.ButtonSave
      btnSaveNewMasterItem.Text = Resources.Caption.ButtonSaveNew
      btnCloseMasterItem.Text = Resources.Caption.ButtonClose
      rfvTotalQuantity.ErrorMessage = Resources.Message.TotalQuantityRequired
      rvdTotalQuantity.ErrorMessage = Resources.Message.TotalQuantityRange
      rfvCompany.ErrorMessage = Resources.Message.BTCompanyRequired
      rfvBank.ErrorMessage = Resources.Message.BTBankRequired
      rfvRights.ErrorMessage = Resources.Message.BTRightsRequired
      rfvStatus.ErrorMessage = Resources.Message.StatusRequired
      

      If (frmItemEntry.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteMasterConfirmation As Literal = CType(frmItemEntry.FindControl("litDeleteMasterConfirmation"), Literal)
        Dim btnDeleteMasterItem As Button = CType(frmItemEntry.FindControl("btnDeleteMasterItem"), Button)
        Dim btnAddNewMasterItem As Button = CType(frmItemEntry.FindControl("btnAddNewMasterItem"), Button)
        Dim btnDeleteMasterOK As Button = CType(frmItemEntry.FindControl("btnDeleteMasterOK"), Button)
        Dim btnDeleteMasterCancel As Button = CType(frmItemEntry.FindControl("btnDeleteMasterCancel"), Button)
        Dim btnAuditMasterItem As Button = CType(frmItemEntry.FindControl("btnAuditMasterItem"), Button)
        Dim btnPrintMasterItem As Button = CType(frmItemEntry.FindControl("btnPrintMasterItem"), Button)
        Dim rfvSequence As RequiredFieldValidator = CType(frmItemEntry.FindControl("rfvSequence"), RequiredFieldValidator)
        Dim rvdSequence As RangeValidator = CType(frmItemEntry.FindControl("rvdSequence"), RangeValidator)
        Dim lblDeleteMasterTitle As Label = CType(frmItemEntry.FindControl("lblDeleteMasterTitle"), Label)

        Dim btnAttachmentAdd As Button = CType(frmItemEntry.FindControl("btnAttachmentAdd"), Button)
        Dim btnAttachmentDelete As Button = CType(frmItemEntry.FindControl("btnAttachmentDelete"), Button)

        '--- Set Language
        litDeleteMasterConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteMasterItem.Text = Resources.Caption.ButtonDelete
        btnAddNewMasterItem.Text = Resources.Caption.ButtonAddNew
        btnDeleteMasterOK.Text = Resources.Caption.ButtonDelete
        btnDeleteMasterCancel.Text = Resources.Caption.ButtonCancel
        btnAuditMasterItem.Text = Resources.Caption.ButtonAudit
        btnPrintMasterItem.Text = Resources.Caption.ButtonPrint
        lblDeleteMasterTitle.Text = Resources.Caption.Confirmation
        rfvSequence.ErrorMessage = Resources.Message.SequenceNoRequired
        rvdSequence.ErrorMessage = Resources.Message.SequenceNoRequired
        lblSequence.Text = Resources.Caption.SequenceNo 

        btnAttachmentAdd.Text = Resources.Caption.ButtonAddEditAttachment
        btnAttachmentDelete.Text = Resources.Caption.ButtonDeleteAttachment

      Else '--- NEW

        '--- Control Declarations
        Dim rfvCode As RequiredFieldValidator = CType(frmItemEntry.FindControl("rfvCode"), RequiredFieldValidator)
        Dim revCode As RegularExpressionValidator = CType(frmItemEntry.FindControl("revCode"), RegularExpressionValidator)

        '--- Set Language
        rfvCode.ErrorMessage = Resources.Message.CodeRequired
        revCode.ErrorMessage = Resources.Message.RegularExpressionValidatorURL
        rfvItemCategory.ErrorMessage = Resources.Message.ItemCategoryRequired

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

    If (frmItemEntry.CurrentMode = FormViewMode.Edit) Then '--- EDIT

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

    If (frmItemEntry.CurrentMode = FormViewMode.Edit) Then '--- EDIT
      'Dim txtItemCategory As TextBox = CType(frmItemEntry.FindControl("txtItemCategory"), TextBox)
      Dim txtItemCategoryCode As HiddenField = CType(frmItemEntry.FindControl("txtItemCategoryCode"), HiddenField)
      Dim pnlCustomDown As Panel = CType(frmItemEntry.FindControl("pnlCustomDown"), Panel)
      Dim pnlCustomCabKey As Panel = CType(frmItemEntry.FindControl("pnlCustomCabKey"), Panel)
      Dim txtDescription As TextBox = CType(frmItemEntry.FindControl("txtDescription"), TextBox)
      Dim lstSystem As DropDownList = CType(frmItemEntry.FindControl("lstSystem"), DropDownList)

      If txtItemCategoryCode.Value = ItemManager.Get_Bank_Token_Item_Category Then
        pnlCustomDown.Visible = True
        txtDescription.ReadOnly = True
        txtDescription.CssClass = "cssTextBoxReadOnly"
        pnlCustomCabKey.Visible = False
        SetBankTokenDescription()
      ElseIf txtItemCategoryCode.Value = ItemManager.Get_Key_Item_Category Then
        pnlCustomCabKey.Visible = True
        txtDescription.ReadOnly = True
        txtDescription.CssClass = "cssTextBoxReadOnly"
        pnlCustomDown.Visible = False
        SetCabinetKeyDescription()
      Else
        pnlCustomDown.Visible = False
        pnlCustomCabKey.Visible = False
        txtDescription.ReadOnly = False
        txtDescription.CssClass = "cssTextBox"
      End If

      If UserManager.GetUserItemProvider(GeneralManager.GetCurrentUserID, GeneralManager.GetItemProviderITCode) IsNot Nothing Then
        lstSystem.Enabled = True
        lstSystem.CssClass = "cssDropdown"
      Else
        lstSystem.Enabled = False
        lstSystem.CssClass = "cssDropdownReadOnly"
      End If

      OpenAttachmentPopup()

    Else '--- NEW
      Dim lstSystem As DropDownList = CType(frmItemEntry.FindControl("lstSystem"), DropDownList)
      If UserManager.GetUserItemProvider(GeneralManager.GetCurrentUserID, GeneralManager.GetItemProviderITCode) IsNot Nothing Then
        lstSystem.Enabled = True
        lstSystem.CssClass = "cssDropdown"
      Else
        lstSystem.Enabled = False
        lstSystem.CssClass = "cssDropdownReadOnly"
      End If
      '--- Control Declarations
      Dim revCode As RegularExpressionValidator = CType(frmItemEntry.FindControl("revCode"), RegularExpressionValidator)

      '--- Set expression
      revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

    End If



  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmItemEntry_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmItemEntry.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmItemEntry.FindControl("txtSaveNew"), HiddenField)
    Dim lstItemCategory As DropDownList = CType(frmItemEntry.FindControl("lstItemCategory"), DropDownList)
    Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)
    Dim txtDescription As TextBox = CType(frmItemEntry.FindControl("txtDescription"), TextBox)
    Dim txtRemarkExternal As TextBox = CType(frmItemEntry.FindControl("txtRemarkExternal"), TextBox)
    Dim txtRemarkInternal As TextBox = CType(frmItemEntry.FindControl("txtRemarkInternal"), TextBox)
    Dim lstItemApprovalMgt As DropDownList = CType(frmItemEntry.FindControl("lstItemApprovalMgt"), DropDownList)
    Dim lstSystem As DropDownList = CType(frmItemEntry.FindControl("lstSystem"), DropDownList)
    Dim txtTotalQuantity As TextBox = CType(frmItemEntry.FindControl("txtTotalQuantity"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmItemEntry.FindControl("lstStatusCode"), DropDownList)

    Dim lstCompany As DropDownList = CType(frmItemEntry.FindControl("lstCompany"), DropDownList)
    Dim lstBank As DropDownList = CType(frmItemEntry.FindControl("lstBank"), DropDownList)
    Dim lstRights As DropDownList = CType(frmItemEntry.FindControl("lstRights"), DropDownList)

    Dim lstLocation As DropDownList = CType(frmItemEntry.FindControl("lstLocation"), DropDownList)
    Dim lstName As DropDownList = CType(frmItemEntry.FindControl("lstName"), DropDownList)
    Dim lstType As DropDownList = CType(frmItemEntry.FindControl("lstType"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode

    e.Values("Code") = txtCode.Text
    e.Values("Category_Code") = lstItemCategory.SelectedValue
    e.Values("Desc") = txtDescription.Text
    e.Values("Remark_External") = txtRemarkExternal.Text
    e.Values("Remark_Internal") = txtRemarkInternal.Text
    e.Values("ItemApprovalMgt_Code") = lstItemApprovalMgt.SelectedValue
    e.Values("System_Code") = lstSystem.SelectedValue
    e.Values("Total_Quantity") = txtTotalQuantity.Text
    e.Values("Status") = lstStatusCode.SelectedValue

    e.Values("ItemCustom_Company_Value") = lstCompany.SelectedValue
    e.Values("ItemCustom_Bank_Value") = lstBank.SelectedValue
    e.Values("ItemCustom_Rights_Value") = lstRights.SelectedValue

    e.Values("ItemCustom_Location_Value") = lstLocation.SelectedValue
    e.Values("ItemCustom_Type_Value") = lstType.SelectedValue
    e.Values("ItemCustom_Name_Value") = lstName.SelectedValue

  End Sub

  Protected Sub frmItemEntry_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmItemEntry.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmItemEntry.FindControl("txtSaveNew"), HiddenField)
    Dim lstItemCategory As DropDownList = CType(frmItemEntry.FindControl("lstItemCategory"), DropDownList)
    Dim txtDescription As TextBox = CType(frmItemEntry.FindControl("txtDescription"), TextBox)
    Dim txtRemarkExternal As TextBox = CType(frmItemEntry.FindControl("txtRemarkExternal"), TextBox)
    Dim txtRemarkInternal As TextBox = CType(frmItemEntry.FindControl("txtRemarkInternal"), TextBox)
    Dim lstItemApprovalMgt As DropDownList = CType(frmItemEntry.FindControl("lstItemApprovalMgt"), DropDownList)
    Dim lstSystem As DropDownList = CType(frmItemEntry.FindControl("lstSystem"), DropDownList)
    Dim txtTotalQuantity As TextBox = CType(frmItemEntry.FindControl("txtTotalQuantity"), TextBox)
    Dim txtSequence As TextBox = CType(frmItemEntry.FindControl("txtSequence"), TextBox)
    Dim lstStatusCode As DropDownList = CType(frmItemEntry.FindControl("lstStatusCode"), DropDownList)
    Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)

    Dim lstCompany As DropDownList = CType(frmItemEntry.FindControl("lstCompany"), DropDownList)
    Dim lstBank As DropDownList = CType(frmItemEntry.FindControl("lstBank"), DropDownList)
    Dim lstRights As DropDownList = CType(frmItemEntry.FindControl("lstRights"), DropDownList)


    Dim lstLocation As DropDownList = CType(frmItemEntry.FindControl("lstLocation"), DropDownList)
    Dim lstName As DropDownList = CType(frmItemEntry.FindControl("lstName"), DropDownList)
    Dim lstType As DropDownList = CType(frmItemEntry.FindControl("lstType"), DropDownList)

    'Dim objMessage As MessageObject = New MessageObject
    'If RequestItemManager.CheckItemUsedInRequest(txtCode.Text, objMessage) = True And lstStatusCode.SelectedValue = GeneralManager.GetStatusInactive Then
    '  Call ShowPopupMessage(Resources.ErrorMsg.ItemIsUsedInTransaction, "E")
    '  e.Cancel = True
    '  Exit Sub
    'End If

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Desc") = txtDescription.Text
    e.NewValues("Remark_External") = txtRemarkExternal.Text
    e.NewValues("Remark_Internal") = txtRemarkInternal.Text
    e.NewValues("ItemApprovalMgt_Code") = lstItemApprovalMgt.SelectedValue
    e.NewValues("System_Code") = lstSystem.SelectedValue
    e.NewValues("Total_Quantity") = txtTotalQuantity.Text
    e.NewValues("Sequence") = txtSequence.Text
    e.NewValues("Status") = lstStatusCode.SelectedValue

    e.NewValues("ItemCustom_Company_Value") = lstCompany.SelectedValue
    e.NewValues("ItemCustom_Bank_Value") = lstBank.SelectedValue
    e.NewValues("ItemCustom_Rights_Value") = lstRights.SelectedValue

    e.NewValues("ItemCustom_Location_Value") = lstLocation.SelectedValue
    e.NewValues("ItemCustom_Type_Value") = lstType.SelectedValue
    e.NewValues("ItemCustom_Name_Value") = lstName.SelectedValue


  End Sub

  Protected Sub frmItemEntry_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmItemEntry.ItemDeleting

    Dim txtSourceTable As HiddenField = CType(frmItemEntry.FindControl("txtSourceTable"), HiddenField)
    Dim txtCompanyCode As HiddenField = CType(frmItemEntry.FindControl("txtCompanyCode"), HiddenField)
    Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)
    Dim txtSectionID As HiddenField = CType(frmItemEntry.FindControl("txtSectionID"), HiddenField)


    Dim objMessage As MessageObject = New MessageObject
    If RequestItemManager.CheckItemUsedInRequest(txtCode.Text, objMessage) = True Then
      Call ShowPopupMessage(Resources.ErrorMsg.ItemIsInUsed, "E")
      e.Cancel = True
      Exit Sub
    End If

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("Code") = txtCode.Text
    e.Keys("Section_ID") = txtSectionID.Value

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmItemEntry_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmItemEntry.ItemInserted

    GeneralManager.PreservedInsertedData(frmItemEntry, e)

  End Sub

  Protected Sub frmItemEntry_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmItemEntry.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmItemEntry, e)

  End Sub

  Protected Sub dtsMasterItem_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterItem.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
      Dim txtSaveNew As HiddenField = CType(frmItemEntry.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewMasterItem_Click()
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

  Protected Sub dtsMasterItem_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterItem.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmItemEntry.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNewMasterItem_Click()
      Else
        Call BackToBrowsePage()
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMasterItem_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterItem.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMasterItem_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterItem.Selected

    If e.OutputParameters("rObjMessage").MsgCode = "NoDataIsRetrieved" Then
      GeneralManager.RedirectToErrorPage()
    ElseIf (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For other Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseMasterItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewMasterItem_Click()
    Response.Redirect("MasterItemEntry.aspx")
  End Sub

  Protected Sub btnLockModeMasterItem_Click()
    Dim txtItemCategoryCode As HiddenField = CType(frmItemEntry.FindControl("txtItemCategoryCode"), HiddenField)
    Dim btnLockModeMasterItem As Button = CType(frmItemEntry.FindControl("btnLockModeMasterItem"), Button)
    Dim lstSystem As DropDownList = CType(frmItemEntry.FindControl("lstSystem"), DropDownList)

    If (btnLockModeMasterItem.CommandArgument = "View") Then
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

      If UserManager.GetUserItemProvider(GeneralManager.GetCurrentUserID, GeneralManager.GetItemProviderITCode) IsNot Nothing Then
        lstSystem.Enabled = True
        lstSystem.CssClass = "cssDropdown"
      Else
        lstSystem.Enabled = False
        lstSystem.CssClass = "cssDropdownReadOnly"
      End If
    End If

  End Sub

  Protected Sub btnAuditMasterItem_Click()

    Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)

    Response.Redirect("MasterItemAudit.aspx?id=" & txtCode.Text)

  End Sub

  Protected Sub btnPrintMasterItem_Click()

    Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)

  End Sub

  Protected Sub btnAttachmentAddSave_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)
    Dim fileUpload As FileUpload = CType(frmItemEntry.FindControl("fileUpload"), FileUpload)
    Dim obj As Item = New Item()
    Dim btnAttachmentView As LinkButton = CType(frmItemEntry.FindControl("btnAttachmentView"), LinkButton)
    obj.File_Content = fileUpload.FileBytes()
    obj.File_Name = fileUpload.FileName
    obj.Content_Type = "application/unknown"
    obj.Code = txtCode.Text

    Dim objMessage As MessageObject = ItemManager.InsertUpdateItemAttachment(obj, GeneralManager.GetConnectionString)
    btnAttachmentView.Text = fileUpload.FileName
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("MasterItemBrowse.aspx")

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveMasterItem As Button = CType(frmItemEntry.FindControl("btnSaveMasterItem"), Button)
    Dim btnSaveNewMasterItem As Button = CType(frmItemEntry.FindControl("btnSaveNewMasterItem"), Button)
    Dim btnDeleteMasterItem As Button = CType(frmItemEntry.FindControl("btnDeleteMasterItem"), Button)
    Dim btnLockModeMasterItem As Button = CType(frmItemEntry.FindControl("btnLockModeMasterItem"), Button)
    Dim btnAddNewMasterItem As Button = CType(frmItemEntry.FindControl("btnAddNewMasterItem"), Button)
    Dim btnAuditMasterItem As Button = CType(frmItemEntry.FindControl("btnAuditMasterItem"), Button)
    Dim btnPrintMasterItem As Button = CType(frmItemEntry.FindControl("btnPrintMasterItem"), Button)
    Dim btnCloseMasterItem As Button = CType(frmItemEntry.FindControl("btnCloseMasterItem"), Button)

    Dim btnAttachmentAdd As Button = CType(frmItemEntry.FindControl("btnAttachmentAdd"), Button)
    Dim btnAttachmentDelete As Button = CType(frmItemEntry.FindControl("btnAttachmentDelete"), Button)

    btnSaveMasterItem.Visible = rBlnValue
    btnSaveNewMasterItem.Visible = rBlnValue
    btnDeleteMasterItem.Visible = rBlnValue
    btnAddNewMasterItem.Visible = Not rBlnValue
    btnAuditMasterItem.Visible = Not rBlnValue
    btnPrintMasterItem.Visible = Not rBlnValue
    btnCloseMasterItem.Visible = Not rBlnValue

    btnAttachmentAdd.Visible = rBlnValue
    btnAttachmentDelete.Visible = rBlnValue

    btnSaveMasterItem.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewMasterItem.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteMasterItem.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewMasterItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditMasterItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintMasterItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCloseMasterItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeMasterItem.CommandArgument = "View"
      btnLockModeMasterItem.Text = Resources.Caption.ViewMode
      btnLockModeMasterItem.CssClass = "cssButtonMid"
      If ItemAttachment Is Nothing Then btnAttachmentDelete.Visible = False

    Else
      btnLockModeMasterItem.CommandArgument = "Edit"
      btnLockModeMasterItem.Text = Resources.Caption.EditMode
      btnLockModeMasterItem.CssClass = "cssButton"
    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub SetBankTokenDescription()
    Dim txtDescription As TextBox = CType(frmItemEntry.FindControl("txtDescription"), TextBox)
    Dim lstCompany As DropDownList = CType(frmItemEntry.FindControl("lstCompany"), DropDownList)
    Dim lstBank As DropDownList = CType(frmItemEntry.FindControl("lstBank"), DropDownList)
    Dim lstRights As DropDownList = CType(frmItemEntry.FindControl("lstRights"), DropDownList)


    Dim strDescription As String

    strDescription = ""

    If lstCompany.SelectedValue <> "" Then
      strDescription = strDescription + lstCompany.SelectedItem.Text + " "
    End If

    If lstBank.SelectedValue <> "" Then
      strDescription = strDescription + lstBank.SelectedItem.Text + " "
    End If

    If lstRights.SelectedValue <> "" Then
      strDescription = strDescription + lstRights.SelectedItem.Text
    End If

    txtDescription.Text = strDescription

  End Sub

  Protected Sub SetCabinetKeyDescription()
    Dim txtDescription As TextBox = CType(frmItemEntry.FindControl("txtDescription"), TextBox)

    Dim lstLocation As DropDownList = CType(frmItemEntry.FindControl("lstLocation"), DropDownList)
    Dim lstName As DropDownList = CType(frmItemEntry.FindControl("lstName"), DropDownList)
    Dim lstType As DropDownList = CType(frmItemEntry.FindControl("lstType"), DropDownList)

    Dim strDescription As String

    strDescription = ""


    If lstType.SelectedValue <> "" Then
      strDescription = strDescription + lstType.SelectedItem.Text + " "
    End If

    If lstName.SelectedValue <> "" Then
      strDescription = strDescription + lstName.SelectedItem.Text + " "
    End If

    If lstLocation.SelectedValue <> "" Then
      strDescription = strDescription + "- " + lstLocation.SelectedItem.Text
    End If

    txtDescription.Text = strDescription

  End Sub
#End Region

#Region "Other Events"

  Protected Sub lstSystem_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstSystem As DropDownList = CType(frmItemEntry.FindControl("lstSystem"), DropDownList)

    If frmItemEntry.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstSystem, lstSystem.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstSystem, "")
    End If
    txtSystem_OnValueChanged()

  End Sub

  Protected Sub lstItemCategory_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstItemCategory As DropDownList = CType(frmItemEntry.FindControl("lstItemCategory"), DropDownList)

    If frmItemEntry.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstItemCategory, lstItemCategory.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstItemCategory, String.Empty)
    End If

  End Sub

  Protected Sub lstItemApprovalMgt_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstItemApprovalMgt As DropDownList = CType(frmItemEntry.FindControl("lstItemApprovalMgt"), DropDownList)

    If frmItemEntry.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstItemApprovalMgt, lstItemApprovalMgt.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstItemApprovalMgt, String.Empty)
    End If
    txtItemApprovalMgt_OnValueChanged()
  End Sub

  Protected Sub lstCompany_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstCompany As DropDownList = CType(frmItemEntry.FindControl("lstCompany"), DropDownList)

    If frmItemEntry.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstCompany, lstCompany.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstCompany, String.Empty)
    End If
    txtCompany_OnValueChanged()
  End Sub

  Protected Sub lstBank_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstBank As DropDownList = CType(frmItemEntry.FindControl("lstBank"), DropDownList)

    If frmItemEntry.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstBank, lstBank.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstBank, String.Empty)
    End If

    txtBank_OnValueChanged()
  End Sub

  Protected Sub lstRights_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstRights As DropDownList = CType(frmItemEntry.FindControl("lstRights"), DropDownList)

    If frmItemEntry.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstRights, lstRights.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstRights, String.Empty)
    End If
    txtRights_OnValueChanged()
  End Sub

  Protected Sub lstLocation_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstLocation As DropDownList = CType(frmItemEntry.FindControl("lstLocation"), DropDownList)

    If frmItemEntry.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstLocation, lstLocation.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstLocation, String.Empty)
    End If
    txtLocation_OnValueChanged()
  End Sub

  Protected Sub lstName_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstName As DropDownList = CType(frmItemEntry.FindControl("lstName"), DropDownList)

    If frmItemEntry.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstName, lstName.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstName, String.Empty)
    End If
    txtName_OnValueChanged()
  End Sub

  Protected Sub lstType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstType As DropDownList = CType(frmItemEntry.FindControl("lstType"), DropDownList)

    If frmItemEntry.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstType, lstType.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstType, String.Empty)
    End If
    txtType_OnValueChanged()
  End Sub

  Protected Sub lstStatusCode_PreRender()

    Dim lstStatusCode As DropDownList = CType(frmItemEntry.FindControl("lstStatusCode"), DropDownList)

    If (lstStatusCode.Items(0).Value <> "") Then
      lstStatusCode.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    Else
      lstStatusCode.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    End If

  End Sub


  Protected Sub lstStatusCode_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstStatusCode As DropDownList = CType(frmItemEntry.FindControl("lstStatusCode"), DropDownList)

    If frmItemEntry.CurrentMode = FormViewMode.Edit Then
      GeneralManager.AddBlankDropDown(lstStatusCode, lstStatusCode.SelectedValue)
    Else
      GeneralManager.AddBlankDropDown(lstStatusCode, GeneralManager.GetMasterBrowseStatusDefault) 'String.Empty)
    End If

  End Sub

  Protected Sub lstItemCategory_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstItemCategory As DropDownList = CType(frmItemEntry.FindControl("lstItemCategory"), DropDownList)
    Dim pnlNewCustomDown As Panel = CType(frmItemEntry.FindControl("pnlNewCustomDown"), Panel)
    Dim pnlCustomCabKey As Panel = CType(frmItemEntry.FindControl("pnlCustomCabKey"), Panel)
    Dim txtDescription As TextBox = CType(frmItemEntry.FindControl("txtDescription"), TextBox)

    If lstItemCategory.Text = ItemManager.Get_Bank_Token_Item_Category Then
      pnlNewCustomDown.Visible = True
      txtDescription.ReadOnly = True
      txtDescription.CssClass = "cssTextBoxReadOnly"
    ElseIf lstItemCategory.Text = ItemManager.Get_Key_Item_Category Then
      pnlCustomCabKey.Visible = True
      txtDescription.ReadOnly = True
      txtDescription.CssClass = "cssTextBoxReadOnly"
    Else
      pnlNewCustomDown.Visible = False
      pnlCustomCabKey.Visible = False
      txtDescription.ReadOnly = False
      txtDescription.CssClass = "cssTextBox"
    End If


  End Sub

  Protected Sub lstItemApprovalMgt_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim objMsg As MessageObject = Nothing
    Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)
    Dim txtItemApprovalMgt As HiddenField = CType(frmItemEntry.FindControl("txtItemApprovalMgt"), HiddenField)
    If ApprovalManager.GetPendingTopMgtApproval(txtCode.Text, objMsg).Count > 0 Then
      If Not txtItemApprovalMgt Is Nothing Then
        If Not sender.Items.FindByValue(txtItemApprovalMgt.Value) Is Nothing Then
          sender.SelectedValue = txtItemApprovalMgt.Value
        End If
      End If
      Call ShowPopupMessage(Resources.ErrorMsg.TopMgtUsedInTransaction, "E")

    End If
  End Sub

  Protected Sub txtSystem_OnValueChanged()
    Dim lstSystem As DropDownList = CType(frmItemEntry.FindControl("lstSystem"), DropDownList)
    Dim txtSystem As HiddenField = CType(frmItemEntry.FindControl("txtSystem"), HiddenField)
    If Not txtSystem Is Nothing Then
      If Not lstSystem.Items.FindByValue(txtSystem.Value) Is Nothing Then
        lstSystem.SelectedValue = txtSystem.Value
      End If
    End If
  End Sub
  Protected Sub txtItemApprovalMgt_OnValueChanged()
    Dim lstItemApprovalMgt As DropDownList = CType(frmItemEntry.FindControl("lstItemApprovalMgt"), DropDownList)
    Dim txtItemApprovalMgt As HiddenField = CType(frmItemEntry.FindControl("txtItemApprovalMgt"), HiddenField)
    If Not txtItemApprovalMgt Is Nothing Then
      If Not lstItemApprovalMgt.Items.FindByValue(txtItemApprovalMgt.Value) Is Nothing Then
        lstItemApprovalMgt.SelectedValue = txtItemApprovalMgt.Value
      End If
    End If
  End Sub

  Protected Sub txtCompany_OnValueChanged()
    Dim lstCompany As DropDownList = CType(frmItemEntry.FindControl("lstCompany"), DropDownList)
    Dim txtCompany As HiddenField = CType(frmItemEntry.FindControl("txtCompany"), HiddenField)
    If Not txtCompany Is Nothing Then
      If Not lstCompany.Items.FindByValue(txtCompany.Value) Is Nothing Then
        lstCompany.SelectedValue = txtCompany.Value
      End If
    End If
  End Sub

  Protected Sub txtBank_OnValueChanged()
    Dim lstBank As DropDownList = CType(frmItemEntry.FindControl("lstBank"), DropDownList)
    Dim txtBank As HiddenField = CType(frmItemEntry.FindControl("txtBank"), HiddenField)
    If Not txtBank Is Nothing Then
      If Not lstBank.Items.FindByValue(txtBank.Value) Is Nothing Then
        lstBank.SelectedValue = txtBank.Value
      End If
    End If
  End Sub

  Protected Sub txtRights_OnValueChanged()
    Dim lstRights As DropDownList = CType(frmItemEntry.FindControl("lstRights"), DropDownList)
    Dim txtRights As HiddenField = CType(frmItemEntry.FindControl("txtRights"), HiddenField)
    If Not txtRights Is Nothing Then
      If Not lstRights.Items.FindByValue(txtRights.Value) Is Nothing Then
        lstRights.SelectedValue = txtRights.Value
      End If
    End If
  End Sub


  Protected Sub txtLocation_OnValueChanged()
    Dim lstLocation As DropDownList = CType(frmItemEntry.FindControl("lstLocation"), DropDownList)
    Dim txtLocation As HiddenField = CType(frmItemEntry.FindControl("txtLocation"), HiddenField)
    If Not txtLocation Is Nothing Then
      If Not lstLocation.Items.FindByValue(txtLocation.Value) Is Nothing Then
        lstLocation.SelectedValue = txtLocation.Value
      End If
    End If
  End Sub


  Protected Sub txtType_OnValueChanged()
    Dim lstType As DropDownList = CType(frmItemEntry.FindControl("lstType"), DropDownList)
    Dim txtType As HiddenField = CType(frmItemEntry.FindControl("txtType"), HiddenField)
    If Not txtType Is Nothing Then
      If Not lstType.Items.FindByValue(txtType.Value) Is Nothing Then
        lstType.SelectedValue = txtType.Value
      End If
    End If
  End Sub


  Protected Sub txtName_OnValueChanged()
    Dim lstName As DropDownList = CType(frmItemEntry.FindControl("lstName"), DropDownList)
    Dim txtName As HiddenField = CType(frmItemEntry.FindControl("txtName"), HiddenField)
    If Not txtName Is Nothing Then
      If Not lstName.Items.FindByValue(txtName.Value) Is Nothing Then
        lstName.SelectedValue = txtName.Value
      End If
    End If
  End Sub



#End Region

#Region "Item Attachment"


  Protected Sub OpenAttachmentPopup()
    'Dim btnAttachmentView As LinkButton = CType(frmItemEntry.FindControl("btnAttachmentView"), LinkButton)
    Dim btnAttachmentAdd As Button = CType(frmItemEntry.FindControl("btnAttachmentAdd"), Button)
    Dim btnAttachmentDelete As Button = CType(frmItemEntry.FindControl("btnAttachmentDelete"), Button)
    Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)

    btnAttachmentAdd.Attributes.Add("OnClick", AttachmentPopupScript("", txtCode.Text, 250, 500))
    'btnAttachmentView.Attributes.Add("OnClick", AttachmentPopupScript("download", txtCode.Text, 400, 500))
    btnAttachmentDelete.Attributes.Add("OnClick", AttachmentPopupScript("delete", txtCode.Text, 250, 500))






  End Sub

  Public Shared Function AttachmentPopupScript(ByVal strmethod As String, ByVal rstrCode As String, ByVal strHeight As String, ByVal strWidth As String) As String
    Dim strScript As String = ""


    strScript = ""
    strScript = strScript & "window.open("
    strScript = strScript & "'popup_pages/ItemAttachmentPopup.aspx?"
    strScript = strScript & "cd=" & rstrCode & "&"
    strScript = strScript & "method=" & strmethod & "',"
    strScript = strScript & "'Item Attachment',"
    strScript = strScript & "'width=" & strWidth & ","
    strScript = strScript & "height=" & strHeight & ","
    strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no, "
    strScript = strScript & "left=100px,"
    strScript = strScript & "top=100px');"

    Return strScript

  End Function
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

    Dim txtCompanyCode As HiddenField = CType(frmItemEntry.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSourceTable As HiddenField = CType(frmItemEntry.FindControl("txtSourceTable"), HiddenField)
    Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)
    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, ItemManager.GetMasterItemObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCompanyCode As HiddenField = CType(frmItemEntry.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmItemEntry.FindControl("txtSourceTable"), HiddenField)
      Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = ItemManager.GetMasterItemObjectProperty().Section_ID  'MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Section_ID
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

      Dim txtCompanyCode As HiddenField = CType(frmItemEntry.FindControl("txtCompanyCode"), HiddenField)
      Dim txtSourceTable As HiddenField = CType(frmItemEntry.FindControl("txtSourceTable"), HiddenField)
      Dim txtCode As TextBox = CType(frmItemEntry.FindControl("txtCode"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, ItemManager.GetMasterItemObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)
    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ITHD002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ITHD003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeMasterButton()

    Dim btnLockModeMasterItem As Button = CType(frmItemEntry.FindControl("btnLockModeMasterItem"), Button)

    If (UserManager.GetIsRestrictedAccess("ITHD007", True)) Then
      btnLockModeMasterItem.Enabled = False
      btnLockModeMasterItem.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveMasterButton()

    Dim btnSaveMasterItem As Button = CType(frmItemEntry.FindControl("btnSaveMasterItem"), Button)

    If (UserManager.GetIsRestrictedAccess("ITHD005", True)) Then
      btnSaveMasterItem.Enabled = False
      btnSaveMasterItem.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewMasterButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewMasterItem As Button = CType(frmItemEntry.FindControl("btnSaveNewMasterItem"), Button)

    If (UserManager.GetIsRestrictedAccess("ITHD004", True)) Or (UserManager.GetIsRestrictedAccess("ICHD005", True)) Then
      btnSaveNewMasterItem.Enabled = False
      btnSaveNewMasterItem.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteMasterButton()

    Dim btnDeleteMasterItem As Button = CType(frmItemEntry.FindControl("btnDeleteMasterItem"), Button)

    If (UserManager.GetIsRestrictedAccess("ITHD006", True)) Then
      btnDeleteMasterItem.Enabled = False
      btnDeleteMasterItem.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewMasterButton()

    Dim btnAddNewMasterItem As Button = CType(frmItemEntry.FindControl("btnAddNewMasterItem"), Button)

    If (UserManager.GetIsRestrictedAccess("ITHD004", True)) Then
      btnAddNewMasterItem.Enabled = False
      btnAddNewMasterItem.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditMasterButton()

    Dim btnAuditMasterItem As Button = CType(frmItemEntry.FindControl("btnAuditMasterItem"), Button)

    If (UserManager.GetIsRestrictedAccess("ITHD008", True)) Then
      btnAuditMasterItem.Enabled = False
      btnAuditMasterItem.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintMasterButton()

    Dim btnPrintMasterItem As Button = CType(frmItemEntry.FindControl("btnPrintMasterItem"), Button)

    If (UserManager.GetIsRestrictedAccess("ITHD009", True)) Then
      btnPrintMasterItem.Enabled = False
      btnPrintMasterItem.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region

End Class

