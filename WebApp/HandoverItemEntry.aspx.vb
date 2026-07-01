Imports System.IO
Imports System.Collections.Generic
Imports System.Data

Partial Class HandoverItemEntry
  Inherits BasePage

  Dim blnIsEditMode As Boolean = False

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
      txtUserID.Value = GeneralManager.GetCurrentUserID

      If Request.QueryString("id") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
          frmHandoverItem.DefaultMode = FormViewMode.Edit
          'dtsHandoverItemDetailStatusList.SelectParameters("rStrCode").DefaultValue = "%"

          frmHandoverItem.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      ElseIf Request.QueryString("rsn") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("rsn")) = Request.QueryString("rsn")) Then
          frmHandoverItem.DefaultMode = FormViewMode.Insert 
          LockingManager.SetEnableDisableMenu(Me.Master, False)
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else 
        GeneralManager.RedirectToErrorPage()
      End If
      If (frmHandoverItem.DefaultMode = FormViewMode.Edit) And (frmHandoverItem.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()
    If (frmHandoverItem.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If
  End Sub

  Protected Sub frmHandoverItem_DataBound() Handles frmHandoverItem.DataBound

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
      Dim lblPageTitle As Label = CType(frmHandoverItem.FindControl("lblPageTitle"), Label)
      Dim lblRequestRefNo As Label = CType(frmHandoverItem.FindControl("lblRequestRefNo"), Label)
      Dim lblItemProvider As Label = CType(frmHandoverItem.FindControl("lblItemProvider"), Label)
      Dim lblEmployeeID As Label = CType(frmHandoverItem.FindControl("lblEmployeeID"), Label)
      Dim lblEmployeeName As Label = CType(frmHandoverItem.FindControl("lblEmployeeName"), Label)
      Dim lblCompany As Label = CType(frmHandoverItem.FindControl("lblCompany"), Label)
      Dim lblDepartment As Label = CType(frmHandoverItem.FindControl("lblDepartment"), Label)
      Dim lblReportingTo As Label = CType(frmHandoverItem.FindControl("lblReportingTo"), Label)
      Dim lblHOD As Label = CType(frmHandoverItem.FindControl("lblHOD"), Label)
      Dim lblItemRequiredDate As Label = CType(frmHandoverItem.FindControl("lblItemRequiredDate"), Label)
      Dim lblPurchaseFormPrintedDate As Label = CType(frmHandoverItem.FindControl("lblPurchaseFormPrintedDate"), Label)
      Dim btnSaveHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveHandoverItem"), Button)
      Dim btnSaveNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveNewHandoverItem"), Button)
      Dim btnCloseHandoverItem As Button = CType(frmHandoverItem.FindControl("btnCloseHandoverItem"), Button)
      Dim btnViewApprovalHistory As Button = CType(frmHandoverItem.FindControl("btnViewApprovalHistory"), Button)
      Dim btnViewRequest As Button = CType(frmHandoverItem.FindControl("btnViewRequest"), Button)

      '--- Set Language
      If Request.QueryString("rsn") IsNot Nothing Then
        lblPageTitle.Text = Resources.Caption.ScreenProcessRequestEntry
      Else
        lblPageTitle.Text = Resources.Caption.ScreenHandoverItemEntry
      End If 
      Page.Title = Resources.Caption.ScreenHandoverItemEntry
      lblRequestRefNo.Text = Resources.Caption.RequestForm
      lblItemProvider.Text = Resources.Caption.ItemProvider
      lblEmployeeID.Text = Resources.Caption.EmployeeID
      lblEmployeeName.Text = Resources.Caption.EmployeeName
      lblCompany.Text = Resources.Caption.CompanyName
      lblDepartment.Text = Resources.Caption.Department
      lblReportingTo.Text = Resources.Caption.ReportingTo
      lblHOD.Text = Resources.Caption.HOD
      lblItemRequiredDate.Text = Resources.Caption.ItemRequiredDate
      lblPurchaseFormPrintedDate.Text = Resources.Caption.PurchaseFormPrintedDate

      btnSaveHandoverItem.Text = Resources.Caption.ButtonSave
      btnSaveNewHandoverItem.Text = Resources.Caption.ButtonSaveNew
      btnCloseHandoverItem.Text = Resources.Caption.ButtonClose
      btnViewApprovalHistory.Text = Resources.Caption.ButtonViewRequestFlow
      btnViewRequest.Text = Resources.Caption.ButtonViewRequest

      If (frmHandoverItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        Dim lblHandoverRefNo As Label = CType(frmHandoverItem.FindControl("lblHandoverRefNo"), Label)
        Dim lblDate As Label = CType(frmHandoverItem.FindControl("lblDate"), Label)
        Dim lblItemDetailsEdit As Label = CType(frmHandoverItem.FindControl("lblItemDetailsEdit"), Label)
        Dim lblStatus As Label = CType(frmHandoverItem.FindControl("lblStatus"), Label)
        Dim btnDeleteHandoverItem As Button = CType(frmHandoverItem.FindControl("btnDeleteHandoverItem"), Button)
        Dim btnAddNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAddNewHandoverItem"), Button)
        Dim btnAuditHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAuditHandoverItem"), Button)

        Dim lblDeleteHandoverItemTitle As Label = CType(frmHandoverItem.FindControl("lblDeleteHandoverItemTitle"), Label)
        Dim litDeleteEmployeeConfirmation As Literal = CType(frmHandoverItem.FindControl("litDeleteHandoverItemConfirmation"), Literal)
        Dim btnDeleteHandoverItemOK As Button = CType(frmHandoverItem.FindControl("btnDeleteHandoverItemOK"), Button)
        Dim btnDeleteHandoverItemCancel As Button = CType(frmHandoverItem.FindControl("btnDeleteHandoverItemCancel"), Button)
        Dim btnPrintHandoverForm As Button = CType(frmHandoverItem.FindControl("btnPrintHandoverForm"), Button)

        lblHandoverRefNo.Text = Resources.Caption.HandoverForm
        lblDate.Text = Resources.Caption._Date
        lblItemDetailsEdit.Text = Resources.Caption.ItemDetails
        lblStatus.Text = Resources.Caption.Status
        btnDeleteHandoverItem.Text = Resources.Caption.ButtonDelete
        btnAddNewHandoverItem.Text = Resources.Caption.ButtonAddNew
        btnAuditHandoverItem.Text = Resources.Caption.ButtonAudit

        lblDeleteHandoverItemTitle.Text = Resources.Caption.Confirmation
        litDeleteEmployeeConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteHandoverItemOK.Text = Resources.Caption.ButtonDelete
        btnDeleteHandoverItemCancel.Text = Resources.Caption.ButtonCancel
        btnPrintHandoverForm.Text = Resources.Caption.ButtonPrintHandoverForm

        Dim btnPrintPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnPrintPurchaseForm"), Button)
        Dim btnUnlockPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnUnlockPurchaseForm"), Button)

        btnPrintPurchaseForm.Text = Resources.Caption.PrintPurchaseForm
        btnUnlockPurchaseForm.Text = Resources.Caption.UnlockPurchaseForm

      Else '--- NEW

        Dim lblChangeItemProviderTitle As Label = CType(frmHandoverItem.FindControl("lblChangeItemProviderTitle"), Label)
        Dim lblItemDetails As Label = CType(frmHandoverItem.FindControl("lblItemDetails"), Label)
        Dim litChangeItemProviderConfirmation As Literal = CType(frmHandoverItem.FindControl("litChangeItemProviderConfirmation"), Literal)
        Dim btnChangeItemProviderOK As Button = CType(frmHandoverItem.FindControl("btnChangeItemProviderOK"), Button)
        Dim btnChangeItemProviderCancel As Button = CType(frmHandoverItem.FindControl("btnChangeItemProviderCancel"), Button)

        Dim lblMultipleDeleteTitle As Label = CType(frmHandoverItem.FindControl("lblMultipleDeleteTitle"), Label)
        Dim litMultipleDeleteConfirmation As Literal = CType(frmHandoverItem.FindControl("litMultipleDeleteConfirmation"), Literal)
        Dim btnMultipleDeleteOK As Button = CType(frmHandoverItem.FindControl("btnMultipleDeleteOK"), Button)
        Dim btnMultipleDeleteCancel As Button = CType(frmHandoverItem.FindControl("btnMultipleDeleteCancel"), Button)

        lblChangeItemProviderTitle.Text = Resources.Caption.Confirmation
        lblItemDetails.Text = Resources.Caption.ItemDetails
        litChangeItemProviderConfirmation.Text = Resources.Message.ChangeItemProviderConfirmation
        btnChangeItemProviderOK.Text = Resources.Caption.ButtonOK
        btnChangeItemProviderCancel.Text = Resources.Caption.ButtonCancel

        lblMultipleDeleteTitle.Text = Resources.Caption.Confirmation
        litMultipleDeleteConfirmation.Text = Resources.Message.MultipleDeleteConfirmation
        btnMultipleDeleteOK.Text = Resources.Caption.ButtonOK
        btnMultipleDeleteCancel.Text = Resources.Caption.ButtonCancel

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
    '---     Sub btnLockModeUser_Click                                                     ---
    '-----------------------------------------------------------------------------------------

    If (frmHandoverItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT

      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(blnEditMode) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeHandoverItemButton()
      Call CheckRestriction_EditMode_AddNewHandoverItemButton()
      Call CheckRestriction_EditMode_AuditHandoverItemButton()
      Call CheckRestriction_EditMode_PrintHandoverFormButton()
      Call CheckRestriction_EditMode_PrintPurchaseFormButton()
      Call CheckRestriction_EditMode_UnlockPurchaseFormButton()

      If (blnEditMode) Then
        Call CheckLockedRecord()
      End If

    Else '--- NEW

    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then

      If (frmHandoverItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        GetEmployeeInformation()

      Else '--- NEW

        '--- set popup
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField) 
        txtRequestSysNo.Value = Request.QueryString("rsn")
        GetRequestItem()
          'Dim gppRequestItem As TextBoxPopup = CType(frmHandoverItem.FindControl("gppRequestItem"), TextBoxPopup)
          'gppRequestItem.TargetControlID = txtRequestSysNo.ClientID

        End If


    End If



  End Sub

  Protected Sub Page_PreRender(sender As Object, e As EventArgs) Handles Me.PreRender
    Dim btnSaveHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveHandoverItem"), Button)
    Dim btnSaveNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveNewHandoverItem"), Button)
    btnSaveHandoverItem.Attributes.Add("onclick", "this.disabled=true; this.className='cssButtonDisabled';" + ClientScript.GetPostBackEventReference(btnSaveHandoverItem, btnSaveHandoverItem.ClientID) + ";")
    btnSaveNewHandoverItem.Attributes.Add("onclick", "this.disabled=true; this.className='cssButtonMidDisabled';" + ClientScript.GetPostBackEventReference(btnSaveNewHandoverItem, btnSaveNewHandoverItem.ClientID) + ";")

  End Sub
#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmHandoverItem_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmHandoverItem.ItemInserting

    'Item Validation
    If gvwHandoverItemDetails.Rows.Count <= 0 Then
      e.Cancel = True
      ShowPopupMessage(Resources.Message.HandoverItemRequired, "W")
      Exit Sub
    End If


    For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
      Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemCode"), HiddenField)
      Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
      Dim txtMobilePlanSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtMobilePlanSysNo"), HiddenField) 
      Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)

      If (txtItemCode.Value = GeneralManager.GetItemMobilePhone Or _
           txtItemCode.Value = GeneralManager.GetItemMobilePlan Or _
           txtItemCode.Value = GeneralManager.GetItemCorporateCard Or _
           txtItemCode.Value = GeneralManager.GetItemCarPark Or _
           txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical) And _
           txtItemSysNo.Value = "" And _
           lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusProcessing And _
           lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusCancel Then
        e.Cancel = True
        ShowPopupMessage(Resources.Message.AssetRequired, "W")
        Exit Sub
      End If
    Next

    Dim txtSaveNew As HiddenField = CType(frmHandoverItem.FindControl("txtSaveNew"), HiddenField)
    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
    Dim txtEmployeeName As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeName"), TextBox)
    Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
    Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)

    Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Request_SysNo") = txtRequestSysNo.Value
    e.Values("ItemProvider_Code") = lstItemProvider.SelectedValue
    e.Values("ItemProvider_Desc") = lstItemProvider.Items(lstItemProvider.SelectedIndex).ToString
    e.Values("Status") = GeneralManager.GetHandoverItemStatusActive
    e.Values("HandoverItem_Detail") = lstHandoverItemDetails
    e.Values("Employee_ID") = txtEmployeeID.Text
    e.Values("Employee_Name") = txtEmployeeName.Text
    e.Values("Request_RefNo") = txtRequestRefNo.Text
    e.Values("LastUpdated_Date") = Format(Convert.ToDateTime(Now), GeneralManager.GetDateTimeEntryFormatConfig)

  End Sub

  Protected Sub frmHandoverItem_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmHandoverItem.ItemUpdating

    For intRow As Integer = 0 To gvwHandoverItemDetailsEdit.Rows.Count - 1
      Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemCode"), HiddenField)
      Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
      Dim txtMobilePlanSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtMobilePlanSysNo"), HiddenField)
      Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)

      If (txtItemCode.Value = GeneralManager.GetItemMobilePhone Or _
           txtItemCode.Value = GeneralManager.GetItemMobilePlan Or _
           txtItemCode.Value = GeneralManager.GetItemCorporateCard Or _
           txtItemCode.Value = GeneralManager.GetItemCarPark Or _
           txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical) And _
           txtItemSysNo.Value = "" And _
           lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusProcessing And _
           lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusCancel Then
        e.Cancel = True
        ShowPopupMessage(Resources.Message.AssetRequired, "W")
        Exit Sub
      End If
    Next


    Dim txtSaveNew As HiddenField = CType(frmHandoverItem.FindControl("txtSaveNew"), HiddenField)

    txtSaveNew.Value = e.CommandArgument

    Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()
    Dim objHandoverItem As HandoverItem = Nothing
    Dim blnNoStatusFound As Boolean = False

    For i = 0 To lstHandoverItemDetails.Count - 1
      objHandoverItem = lstHandoverItemDetails.Item(i)
      If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingCollection Or _
          objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing Or _
           objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusIssued Then
        blnNoStatusFound = True
      End If

    Next

    e.NewValues("Action") = "UPDATE"
    e.NewValues("HandoverItem_Detail") = lstHandoverItemDetails
    e.NewValues("LastUpdated_Date") = Format(Convert.ToDateTime(Now), GeneralManager.GetDateTimeEntryFormatConfig)
    If blnNoStatusFound Then
      e.NewValues("Status") = GeneralManager.GetHandoverItemStatusActive
    Else
      e.NewValues("Status") = GeneralManager.GetHandoverItemStatusClosed
    End If

  End Sub

  Protected Sub frmHandoverItem_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmHandoverItem.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmHandoverItem.FindControl("txtCompanyCode"), HiddenField)
    Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
    Dim txtHandoverRefNo As TextBox = CType(frmHandoverItem.FindControl("txtHandoverRefNo"), TextBox)
    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    Dim txtSectionID As HiddenField = CType(frmHandoverItem.FindControl("txtSectionID"), HiddenField)
    Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
    Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)
    Dim txtItemProvider As TextBox = CType(frmHandoverItem.FindControl("txtItemProvider"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
    Dim txtEmployeeName As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeName"), TextBox)
    Dim txtCreationDate As TextBox = CType(frmHandoverItem.FindControl("txtCreationDate"), TextBox)
    Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()

    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("Handover_SysNo") = txtHandoverSysNo.Value
    e.Keys("Handover_RefNo") = txtHandoverRefNo.Text
    e.Keys("Request_SysNo") = txtRequestSysNo.Value
    e.Keys("Status") = GeneralManager.GetHandoverItemStatusInactive
    e.Keys("Section_ID") = txtSectionID.Value
    e.Keys("Employee_ID") = txtEmployeeID.Text
    e.Keys("Employee_Name") = txtEmployeeName.Text
    e.Keys("Request_RefNo") = txtRequestRefNo.Text
    e.Keys("ItemProvider_Code") = txtItemProviderCode.Value
    e.Keys("ItemProvider_Desc") = txtItemProvider.Text
    e.Keys("LastUpdated_Date") = txtCreationDate.Text

    e.Keys("HandoverItem_Detail") = lstHandoverItemDetails

  End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub frmHandoverItem_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmHandoverItem.ItemInserted

    GeneralManager.PreservedInsertedData(frmHandoverItem, e)

  End Sub

  Protected Sub frmHandoverItem_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmHandoverItem.ItemUpdated

    GeneralManager.PreservedUpdatedData(frmHandoverItem, e)

  End Sub

  Protected Sub dtsHandoverItem_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHandoverItem.Inserted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error

      'Popup Handover Form
      Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
      Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)
      Dim txtCanPrint As HiddenField = CType(frmHandoverItem.FindControl("txtCanPrint"), HiddenField)
      Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)
      txtHandoverSysNo.Value = e.ReturnValue.ReturnKey
      txtItemProviderCode.Value = lstItemProvider.SelectedValue


      If (e.ReturnValue.MsgNumber = "1") Then
        btnPrintHandoverForm_Click(Me, Nothing)
      ElseIf (e.ReturnValue.MsgNumber = "2") And txtItemProviderCode.Value = GeneralManager.GetItemProviderITCode Then 
        PrintPurchaseForm_show()
      End If
       
      Dim txtSaveNew As HiddenField = CType(frmHandoverItem.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Response.AddHeader("REFRESH", "2;URL=HandoverItemEntry.aspx")
        Call btnAddNewHandoverItem_Click()
      Else
        Response.AddHeader("REFRESH", "1;URL=HandoverItemEntry.aspx?id=" & txtHandoverSysNo.Value) 
        'Call BackToBrowsePage()
        
      End If
    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsHandoverItem_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHandoverItem.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmHandoverItem.FindControl("txtSaveNew"), HiddenField)

      If (e.ReturnValue.MsgNumber = "1") Then
        btnPrintHandoverForm_Click(Me, Nothing)
      ElseIf (e.ReturnValue.MsgNumber = "2") And UserManager.GetIsRestrictedAccess("IHHD006", True) Then
        PrintPurchaseForm_show()
      End If
       
      If (HttpUtility.UrlEncode(Request.QueryString("s")) = Request.QueryString("s")) And Request.QueryString("s") IsNot Nothing Then
        Response.Redirect("ExitClearanceEntry.aspx?id=" & Request.QueryString("s"))
      ElseIf (txtSaveNew.Value = "SaveNew") Then
        Response.AddHeader("REFRESH", "2;URL=HandoverItemEntry.aspx")
        Call btnAddNewHandoverItem_Click()
      Else
        Response.AddHeader("REFRESH", "1;URL=HandoverItemEntry.aspx?id=" & e.ReturnValue.ReturnKey)
        Call UnlockRecord()
        
      End If
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsHandoverItem_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHandoverItem.Deleted

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsHandoverItem_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHandoverItem.Selected
    If e.OutputParameters("rObjMessage").MsgCode = "NoDataIsRetrieved" Then
      GeneralManager.RedirectToErrorPage()
    ElseIf (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseHandoverItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewHandoverItem_Click()
    Response.Redirect("HandoverItemEntry.aspx")
  End Sub

  Protected Sub btnLockModeHandoverItem_Click()

    Dim btnLockModeHandoverItem As Button = CType(frmHandoverItem.FindControl("btnLockModeHandoverItem"), Button)

    If (btnLockModeHandoverItem.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewHandoverItemButton()
      Call CheckRestriction_EditMode_AuditHandoverItemButton()
      Call CheckRestriction_EditMode_PrintHandoverFormButton()
      Call CheckRestriction_EditMode_PrintPurchaseFormButton()
      Call CheckRestriction_EditMode_UnlockPurchaseFormButton()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveHandoverItemButton()
      Call CheckRestriction_EditMode_SaveNewHandoverItemButton()
      Call CheckRestriction_EditMode_DeleteHandoverItemButton()


    End If

  End Sub

  Protected Sub btnAuditHandoverItem_Click()

    Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
    Response.Redirect("HandoverItemAudit.aspx?id=" & txtHandoverSysNo.Value)

  End Sub

  Protected Sub btnPrintHandoverForm_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
    Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)

    Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=HANDOVERITEM_FORM" & "&para1=" & txtHandoverSysNo.Value.Trim & "&para2=" & GeneralManager.GetItemMobilePhone & "&para3=" & GeneralManager.GetItemProviderHRCode & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf


    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub

  Protected Sub btnPrintPurchaseForm_Click(sender As Object, e As EventArgs)
    If Not CheckAllProcessing() Then Exit Sub
    CheckLockedRecord()

    PrintPurchaseForm_show()

    frmHandoverItem.DataBind()
    GetEmployeeInformation()

  End Sub

  Protected Sub PrintPurchaseForm_show()
    Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)

    Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=PURCHASE_FORM" & "&para1=" & txtHandoverSysNo.Value.Trim & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf

    HandoverItemManager.UpdateHandoverPurchaseFormStatus(txtHandoverSysNo.Value, True)

    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)
  End Sub


  Protected Function CheckAllProcessing() As Boolean
    Dim gvw As GridView = CType(frmHandoverItem.FindControl("gvwHandoverItemDetailsEdit"), GridView)
    Dim blnResult As Boolean = True

    For Each row As GridViewRow In gvw.Rows
      Dim lst As DropDownList = CType(row.FindControl("lstItemDetailStatus"), DropDownList)
      If lst.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusProcessing Then
        blnResult = False
        Exit For
      End If
    Next

    If blnResult = False Then ShowPopupMessage(Resources.Message.PurchaseFormItemInvalid, "W")

    Return blnResult
  End Function


  Protected Function CheckAllProcessingOrPendingCollection() As Boolean
    Dim gvw As GridView = CType(frmHandoverItem.FindControl("gvwHandoverItemDetailsEdit"), GridView)
    Dim blnResult As Boolean = True

    If gvw IsNot Nothing Then
      For Each row As GridViewRow In gvw.Rows
        Dim lst As DropDownList = CType(row.FindControl("lstItemDetailStatus"), DropDownList)
        If lst.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusProcessing And lst.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusPendingCollection Then
          blnResult = False
          Exit For
        End If
      Next
    End If

    Return blnResult
  End Function

  Protected Sub btnUnlockPurchaseForm_Click(sender As Object, e As EventArgs)
    If Not CheckAllProcessing() Then Exit Sub
    CheckLockedRecord()

    Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)

    HandoverItemManager.UpdateHandoverPurchaseFormStatus(txtHandoverSysNo.Value, False)

    frmHandoverItem.DataBind()
    GetEmployeeInformation()

  End Sub

  Protected Sub btnAddNewItemDetails_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()

    'Insert new item / row
    Dim objHandoverItem As New HandoverItem
    objHandoverItem.Sequence = lstHandoverItemDetails.Count + 1
    objHandoverItem.Quantity = 1
    lstHandoverItemDetails.Add(objHandoverItem)

    ViewState("lstHandoverItemDetails") = lstHandoverItemDetails

    gvwHandoverItemDetails.DataSource = lstHandoverItemDetails
    gvwHandoverItemDetails.DataBind()

  End Sub

  Protected Sub btnMultipleDeleteItem_Click()

    '-----------------------------------------------------------------------------------------
    '---  1. Check if there is any record being selected.                                  ---
    '---  2. If there is, prompt for confirmation.                                         ---
    '---  3. If there isn't, prompt to select at least one record.                         ---
    '-----------------------------------------------------------------------------------------

    Dim blnDeleteSelected As Boolean = False

    For intRow = 0 To gvwHandoverItemDetails.Rows.Count - 1
      Dim chkDeleteSelected As CheckBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("chkDeleteSelected"), CheckBox)
      If chkDeleteSelected.Checked = True Then
        blnDeleteSelected = True
        Exit For
      End If
    Next

    If Not blnDeleteSelected Then
      ShowPopupMessage(Resources.Message.SelectOneRecord.Replace("(action)", "delete"), "W")
    Else
      mpeMultipleDeleteConfirmation.Show()
    End If

  End Sub

  Protected Sub btnMultipleDeleteOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()
    Dim objHandoverItem As HandoverItem = Nothing
    Dim intDeletedCount As Integer = 0

    'Delete selected rows
    For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
      Dim chkDeleteSelected As CheckBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("chkDeleteSelected"), CheckBox)

      If chkDeleteSelected.Checked = True Then
        lstHandoverItemDetails.RemoveAt(intRow - intDeletedCount)
        intDeletedCount += 1
      End If
    Next

    'Re-assign Sequence
    For intRow As Integer = 0 To lstHandoverItemDetails.Count - 1
      objHandoverItem = lstHandoverItemDetails.Item(intRow)
      objHandoverItem.Sequence = intRow + 1
    Next

    ViewState("lstHandoverItemDetails") = lstHandoverItemDetails

    gvwHandoverItemDetails.DataSource = lstHandoverItemDetails
    gvwHandoverItemDetails.DataBind()

  End Sub

  Protected Sub btnChangeItemProviderOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    GetRequestItemDetails()
  End Sub

  Protected Sub btnChangeItemProviderCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)
    lstItemProvider.SelectedValue = ViewState("ItemProvider")

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------
    If Request.QueryString("f") IsNot Nothing Then
      Response.Redirect("RequestItemFulFillment.aspx")
    ElseIf Request.QueryString("rsn") IsNot Nothing Then
      Response.Redirect("ProcessRequestBrowse.aspx")
    Else : Response.Redirect("HandoverItemBrowse.aspx")
    End If

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveHandoverItem"), Button)
    Dim btnSaveNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveNewHandoverItem"), Button)
    Dim btnDeleteHandoverItem As Button = CType(frmHandoverItem.FindControl("btnDeleteHandoverItem"), Button)
    Dim btnLockModeHandoverItem As Button = CType(frmHandoverItem.FindControl("btnLockModeHandoverItem"), Button)
    Dim btnAddNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAddNewHandoverItem"), Button)
    Dim btnAuditHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAuditHandoverItem"), Button)
    Dim btnCloseHandoverItem As Button = CType(frmHandoverItem.FindControl("btnCloseHandoverItem"), Button)
    Dim btnPrintHandoverForm As Button = CType(frmHandoverItem.FindControl("btnPrintHandoverForm"), Button)
    Dim btnPrintPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnPrintPurchaseForm"), Button)
    Dim btnUnlockPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnUnlockPurchaseForm"), Button)


    btnSaveHandoverItem.Visible = rBlnValue
    btnSaveNewHandoverItem.Visible = rBlnValue
    btnDeleteHandoverItem.Visible = rBlnValue
    btnAddNewHandoverItem.Visible = Not rBlnValue
    btnAuditHandoverItem.Visible = Not rBlnValue
    btnCloseHandoverItem.Visible = Not rBlnValue
    btnPrintHandoverForm.Visible = Not rBlnValue
    btnPrintPurchaseForm.Visible = Not rBlnValue
    btnUnlockPurchaseForm.Visible = Not rBlnValue

    btnSaveHandoverItem.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewHandoverItem.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteHandoverItem.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewHandoverItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditHandoverItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnCloseHandoverItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintHandoverForm.CssClass = IIf(rBlnValue, "cssButtonLongDisabled", "cssButtonLong")
    btnPrintPurchaseForm.CssClass = IIf(rBlnValue, "cssButtonLongDisabled", "cssButtonSemiLong")
    btnUnlockPurchaseForm.CssClass = IIf(rBlnValue, "cssButtonLongDisabled", "cssButtonLong")

    If (rBlnValue) Then
      btnLockModeHandoverItem.CommandArgument = "View"
      btnLockModeHandoverItem.Text = Resources.Caption.ViewMode
      btnLockModeHandoverItem.CssClass = "cssButtonMid"
    Else
      btnLockModeHandoverItem.CommandArgument = "Edit"
      btnLockModeHandoverItem.Text = Resources.Caption.EditMode
      btnLockModeHandoverItem.CssClass = "cssButton"
    End If
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)

    blnIsEditMode = rBlnValue

    gvwHandoverItemDetailsEdit.Enabled = True
    gvwHandoverItemDetailsEdit.AllowSorting = Not rBlnValue

    If rBlnValue Then
      For i = 0 To gvwHandoverItemDetailsEdit.Columns.Count - 1
        gvwHandoverItemDetailsEdit.Columns(i).HeaderText = _
          gvwHandoverItemDetailsEdit.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
      Next
    End If

    Dim txtPurchaseFormPrintedDate As TextBox = frmHandoverItem.FindControl("txtPurchaseFormPrintedDate")
    Dim txtItemRequiredDate As TextBox = frmHandoverItem.FindControl("txtItemRequiredDate")
    Dim cexItemRequiredDate As AjaxControlToolkit.CalendarExtender = frmHandoverItem.FindControl("cexItemRequiredDate")
    txtItemRequiredDate.Enabled = txtPurchaseFormPrintedDate.Text.Length <= 0
    cexItemRequiredDate.Enabled = txtPurchaseFormPrintedDate.Text.Length <= 0
     
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Private Sub GetEmployeeInformation()

    Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
    Dim txtEmployeeName As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeName"), TextBox)
    Dim txtCompanyName As TextBox = CType(frmHandoverItem.FindControl("txtCompanyName"), TextBox)
    Dim txtDepartmentName As TextBox = CType(frmHandoverItem.FindControl("txtDepartmentName"), TextBox)
    Dim txtReportingToName As TextBox = CType(frmHandoverItem.FindControl("txtReportingToName"), TextBox)
    Dim txtHODName As TextBox = CType(frmHandoverItem.FindControl("txtHODName"), TextBox)

    Dim objMessage As MessageObject = New MessageObject
    Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)

    If objMessage.MsgType <> "" Then
      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    Else
      If objEmployee IsNot Nothing Then
        txtEmployeeName.Text = objEmployee.Employee_Name
        txtCompanyName.Text = objEmployee.OrgStruct_Short_Name
        txtDepartmentName.Text = objEmployee.Department_Desc
        txtReportingToName.Text = objEmployee.ReportingTo_Name
        txtHODName.Text = objEmployee.HOD_Name
      End If
    End If

  End Sub

  Private Sub GetRequestItemDetails()

    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)
    Dim txtRequestItemStatus As HiddenField = CType(frmHandoverItem.FindControl("txtRequestItemStatus"), HiddenField)
    Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
    Dim btnAddNewItemDetails As Button = CType(frmHandoverItem.FindControl("btnAddNewItemDetails"), Button)

    Dim objMessage As MessageObject = New MessageObject 
    Dim lstHandoverItemDetails As List(Of HandoverItem) = RequestItemManager.GetRequestItemDetailsForHandover(txtRequestSysNo.Value, lstItemProvider.SelectedValue, txtRequestItemStatus.Value, txtEmployeeID.Text, objMessage)
    If objMessage.MsgType <> "" Then
      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    Else
      ViewState("ItemProvider") = lstItemProvider.SelectedValue
      ViewState("lstHandoverItemDetails") = lstHandoverItemDetails
      gvwHandoverItemDetails.DataSource = lstHandoverItemDetails 
      gvwHandoverItemDetails.DataBind()
    End If

    Dim intTotalItem As Integer = 0
    intTotalItem = RequestItemManager.GetTotalRequestItemDetailsForHandover(txtRequestSysNo.Value, lstItemProvider.SelectedValue, objMessage)
    If objMessage.MsgType <> "" Then
      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      'Else
      '  If intTotalItem > 0 Then
      '    btnAddNewItemDetails.Visible = True
      '  Else
      '    btnAddNewItemDetails.Visible = False
      '  End If
    End If

  End Sub

  Private Function SaveGridviewItemDetailsData() As List(Of HandoverItem)

    Dim lstHandoverItemDetails As New List(Of HandoverItem)
    Dim objHandoverItem As HandoverItem = Nothing
    Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)

    If frmHandoverItem.CurrentMode = FormViewMode.Insert Then
      lstHandoverItemDetails = CType(ViewState("lstHandoverItemDetails"), List(Of HandoverItem))

      For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
        Dim lblSequence As Label = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lblSequence"), Label)
        Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemCode"), HiddenField)
        Dim lblItemDescription As Label = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lblItemDescription"), Label)
        Dim txtItemRemarks As TextBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemRemarks"), TextBox)
        Dim txtQuantity As TextBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtQuantity"), TextBox)
        Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)
        Dim txtStatusDate As TextBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtStatusDate"), TextBox)
        Dim txtStatusRemarks As TextBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtStatusRemarks"), TextBox)
        'Dim lblItemInfo As Label = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lblItemInfo"), Label)
        Dim hdnItemInfo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("hdnItemInfo"), HiddenField)
        Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
        Dim txtMobilePlanSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtMobilePlanSysNo"), HiddenField)
        Dim txtEntityGroupCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtEntityGroupCode"), HiddenField)

        objHandoverItem = lstHandoverItemDetails.Item(intRow)
        objHandoverItem.Sequence = Convert.ToInt32(lblSequence.Text)
        objHandoverItem.Item_Code = txtItemCode.Value.Trim
        objHandoverItem.Item_Description = lblItemDescription.Text.Trim
        objHandoverItem.Item_Remark = txtItemRemarks.Text.Trim
        objHandoverItem.Quantity = Convert.ToInt32(txtQuantity.Text.Trim)
        objHandoverItem.Is_Dispose = ""
        objHandoverItem.ItemDetail_Status = lstItemDetailStatus.SelectedValue
        objHandoverItem.ItemDetail_Status_Desc = lstItemDetailStatus.Items(lstItemDetailStatus.SelectedIndex).ToString
        objHandoverItem.Status_Date = txtStatusDate.Text
        objHandoverItem.Status_Remark = txtStatusRemarks.Text.Trim
        objHandoverItem.Item_Info = hdnItemInfo.Value
        objHandoverItem.Item_SysNo = txtItemSysNo.Value
        objHandoverItem.MobilePlan_SysNo = txtMobilePlanSysNo.Value
        objHandoverItem.Entity_Group_Code = txtEntityGroupCode.Value
        If lstItemProvider.SelectedValue = GeneralManager.GetItemProviderITCode And objHandoverItem.Item_Info = "" Then  objHandoverItem.Item_Info = objHandoverItem.Item_Remark 

      Next
    Else
      For intRow As Integer = 0 To gvwHandoverItemDetailsEdit.Rows.Count - 1
        Dim lblSequence As Label = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lblSequence"), Label)
        Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemCode"), HiddenField)
        Dim lblItemDescription As Label = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lblItemDescription"), Label)
        Dim txtItemRemarks As TextBox = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemRemarks"), TextBox)
        Dim lblQuantity As Label = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lblQuantity"), Label)
        Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)
        Dim txtStatusDate As TextBox = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtStatusDate"), TextBox)
        Dim txtStatusRemarks As TextBox = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtStatusRemarks"), TextBox)
        'Dim lblItemInfo As Label = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lblItemInfo"), Label)
        Dim hdnItemInfo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("hdnItemInfo"), HiddenField)
        Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
        Dim txtMobilePlanSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtMobilePlanSysNo"), HiddenField)
        Dim txtEntityGroupCode As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtEntityGroupCode"), HiddenField)
        Dim chkDispose As CheckBox = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("chkDispose"), CheckBox)

        objHandoverItem = New HandoverItem
        objHandoverItem.Sequence = Convert.ToInt32(lblSequence.Text)
        objHandoverItem.Item_Code = txtItemCode.Value.Trim
        objHandoverItem.Item_Description = lblItemDescription.Text.Trim
        objHandoverItem.Item_Remark = txtItemRemarks.Text.Trim
        objHandoverItem.Quantity = Convert.ToInt32(lblQuantity.Text)
        If chkDispose.Checked Then
          objHandoverItem.Is_Dispose = GeneralManager.GetYesCode
        End If
        objHandoverItem.ItemDetail_Status = lstItemDetailStatus.SelectedValue
        objHandoverItem.ItemDetail_Status_Desc = lstItemDetailStatus.Items(lstItemDetailStatus.SelectedIndex).ToString
        objHandoverItem.Status_Date = txtStatusDate.Text
        objHandoverItem.Status_Remark = txtStatusRemarks.Text.Trim
        objHandoverItem.Item_Info = hdnItemInfo.Value
        objHandoverItem.Item_SysNo = txtItemSysNo.Value
        objHandoverItem.MobilePlan_SysNo = txtMobilePlanSysNo.Value
        objHandoverItem.Entity_Group_Code = txtEntityGroupCode.Value
        'If lstItemProvider.SelectedValue = GeneralManager.GetItemProviderITCode And objHandoverItem.Item_Info = "" Then objHandoverItem.Item_Info = objHandoverItem.Item_Remark

        lstHandoverItemDetails.Add(objHandoverItem)

      Next
    End If

    Return lstHandoverItemDetails

  End Function
   

#End Region

#Region "Other Events"

  Protected Sub GetRequestItem()

    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
    Dim btnViewRequest As Button = CType(frmHandoverItem.FindControl("btnViewRequest"), Button)
    Dim btnViewApprovalHistory As Button = CType(frmHandoverItem.FindControl("btnViewApprovalHistory"), Button)
    Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
    Dim objMessage As MessageObject = Nothing
    Dim objRequest As RequestItem

    If txtRequestSysNo.Value <> "" Then
      objRequest = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
      txtRequestRefNo.Text = objRequest.Request_RefNo
      txtEmployeeID.Text = objRequest.Employee_ID

      lstExitClearance = ExitClearanceManager.GetExitClearanceByEmployee(txtEmployeeID.Text, GeneralManager.GetStatusInactive, objMessage)
      If lstExitClearance.Count > 0 Then
        Call ShowPopupMessage(Resources.ErrorMsg.EmployeeInNoticePeriod, "W")
      End If

      GetEmployeeInformation()
      GetRequestItemDetails()

      btnViewRequest.CssClass = "cssButtonPopUp"
      btnViewRequest.Enabled = True
      btnViewApprovalHistory.CssClass = "cssButtonSemiLong"
      btnViewApprovalHistory.Enabled = True

    End If

  End Sub

  Protected Sub txtRequestSysNo_OnValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    'Dim gppRequestItem As TextBoxPopup = CType(frmHandoverItem.FindControl("gppRequestItem"), TextBoxPopup)
    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
    Dim txtRequestItemStatus As HiddenField = CType(frmHandoverItem.FindControl("txtRequestItemStatus"), HiddenField)
    Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
    Dim btnViewRequest As Button = CType(frmHandoverItem.FindControl("btnViewRequest"), Button)
    Dim btnViewApprovalHistory As Button = CType(frmHandoverItem.FindControl("btnViewApprovalHistory"), Button)
    Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
    Dim objMessage As MessageObject = Nothing
    Dim objRequest As RequestItem

    If txtRequestSysNo.Value <> "" Then
      'txtRequestRefNo.Text = gppRequestItem.SelectedDescription
      'txtEmployeeID.Text = gppRequestItem.SelectedCode
      'txtRequestItemStatus.Value = gppRequestItem.SelectedEmail
      objRequest = RequestItemManager.GetRequestItem("txtRequestSysNo.Value", objMessage) 
      txtRequestRefNo.Text = objRequest.Request_RefNo
      txtEmployeeID.Text = objRequest.Employee_ID


      lstExitClearance = ExitClearanceManager.GetExitClearanceByEmployee(txtEmployeeID.Text, GeneralManager.GetStatusInactive, objMessage)
      If lstExitClearance.Count > 0 Then
        Call ShowPopupMessage(Resources.ErrorMsg.EmployeeInNoticePeriod, "W")
      End If

      GetEmployeeInformation()
      GetRequestItemDetails()

      btnViewRequest.CssClass = "cssButtonPopUp"
      btnViewRequest.Enabled = True
      btnViewApprovalHistory.CssClass = "cssButtonSemiLong"
      btnViewApprovalHistory.Enabled = True
     
    End If

  End Sub

  Protected Sub btnViewRequest_Click()
    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
    Dim btnViewRequest As Button = CType(frmHandoverItem.FindControl("btnViewRequest"), Button)
    Dim strScript As String = "<script language='javascript'>" & vbCrLf
    strScript = strScript & "window.open("
    strScript = strScript & "'RequestItemEntry.aspx?"
    strScript = strScript & "id=" & txtRequestSysNo.Value & "&"
    strScript = strScript & "eid=" & txtEmployeeID.Text & "&"
    strScript = strScript & "sb=false',"
    strScript = strScript & "'Details',"
    strScript = strScript & "'width=800px,"
    strScript = strScript & "height=600px,"
    strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no,"
    strScript = strScript & "left=100px,"
    strScript = strScript & "top=100px');"

    strScript = strScript & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub


  Protected Sub btnViewHistory_Click()
    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)

    Dim btnViewApprovalHistory As Button = CType(frmHandoverItem.FindControl("btnViewApprovalHistory"), Button)
    Dim strScript As String = "<script language='javascript'>" & vbCrLf
    strScript = strScript & "window.open("
    strScript = strScript & "'popup_pages/ApprovalHistoryList.aspx?"
    strScript = strScript & "id=" & txtRequestSysNo.Value & "',"
    strScript = strScript & "'Details',"
    strScript = strScript & "'width=800px,"
    strScript = strScript & "height=600px,"
    strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no,"
    strScript = strScript & "left=100px,"
    strScript = strScript & "top=100px');"

    strScript = strScript & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub

  Protected Sub txtItemSysNo_OnValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
      Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
      Dim gppItem As TextBoxPopup = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("gppItem"), TextBoxPopup)
      Dim lblItemInfo As Label = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lblItemInfo"), Label)
      Dim hdnItemInfo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("hdnItemInfo"), HiddenField)

      If txtItemSysNo.Value <> "" And gppItem.SelectedEmail <> "" Then
        lblItemInfo.Text = gppItem.SelectedEmail  'Iteminfo in local
        hdnItemInfo.Value = gppItem.SelectedEmail 'ItemInfo in EN
      End If

      lblItemInfo.Text = GeneralManager.GetLocalizedItemInfo(lblItemInfo.Text, GeneralManager.GetUserCulture)
    Next
  End Sub

  Protected Sub txtItemSysNoEdit_OnValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    For intRow As Integer = 0 To gvwHandoverItemDetailsEdit.Rows.Count - 1
      Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
      Dim gppItem As TextBoxPopup = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("gppItem"), TextBoxPopup)
      Dim lblItemInfo As Label = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lblItemInfo"), Label)
      Dim hdnItemInfo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("hdnItemInfo"), HiddenField)

      If txtItemSysNo.Value <> "" And gppItem.SelectedEmail <> "" Then
        lblItemInfo.Text = gppItem.SelectedEmail  'Iteminfo in local
        hdnItemInfo.Value = gppItem.SelectedEmail 'ItemInfo in EN
      End If
      lblItemInfo.Text = GeneralManager.GetLocalizedItemInfo(lblItemInfo.Text, GeneralManager.GetUserCulture)

    Next
  End Sub

  Protected Sub lstItemProvider_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    If gvwHandoverItemDetails.Rows.Count > 0 Then
      mpeChangeItemProviderConfirmation.Show()
    Else
      GetRequestItemDetails()
    End If

  End Sub

  Protected Sub gvwHandoverItemDetails_PreRender(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim gvwHandoverItemDetails As GridView = CType(sender, GridView)

    If Not Page.IsPostBack Then
      If frmHandoverItem.CurrentMode = FormViewMode.Insert Then
        gvwHandoverItemDetails.Columns(0).HeaderText = Resources.Caption.Number
      Else
        gvwHandoverItemDetails.Columns(0).HeaderText = Resources.Caption.Number & " ▲"
      End If
      gvwHandoverItemDetails.Columns(1).HeaderText = Resources.Caption.Item
      gvwHandoverItemDetails.Columns(2).HeaderText = Resources.Caption.ItemRemark
      gvwHandoverItemDetails.Columns(3).HeaderText = Resources.Caption.ItemInfo
      gvwHandoverItemDetails.Columns(4).HeaderText = Resources.Caption.Quantity
      gvwHandoverItemDetails.Columns(5).HeaderText = Resources.Caption.Status
      gvwHandoverItemDetails.Columns(6).HeaderText = Resources.Caption._Date
      gvwHandoverItemDetails.Columns(7).HeaderText = Resources.Caption.StatusRemark
      gvwHandoverItemDetails.Columns(8).HeaderText = Resources.Caption.SelectAsset
    End If
  End Sub

  Protected Sub gvwHandoverItemDetailsEdit_PreRender(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim gvwHandoverItemDetails As GridView = CType(sender, GridView)

    If Not Page.IsPostBack Then
      If frmHandoverItem.CurrentMode = FormViewMode.Insert Then
        gvwHandoverItemDetails.Columns(0).HeaderText = Resources.Caption.Number
      Else
        gvwHandoverItemDetails.Columns(0).HeaderText = Resources.Caption.Number & " ▲"
      End If
      gvwHandoverItemDetails.Columns(1).HeaderText = Resources.Caption.Item
      gvwHandoverItemDetails.Columns(2).HeaderText = Resources.Caption.ItemRemark
      gvwHandoverItemDetails.Columns(3).HeaderText = Resources.Caption.ItemInfo
      gvwHandoverItemDetails.Columns(4).HeaderText = Resources.Caption.Quantity
      gvwHandoverItemDetails.Columns(5).HeaderText = Resources.Caption.Status
      gvwHandoverItemDetails.Columns(6).HeaderText = Resources.Caption._Date
      gvwHandoverItemDetails.Columns(7).HeaderText = Resources.Caption.StatusRemark
    End If

  End Sub

  Protected Sub gvwHandoverItemDetails_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwHandoverItemDetails.Load
    'Dim txtCanPrint As HiddenField = CType(frmHandoverItem.FindControl("txtCanPrint"), HiddenField)
    'Dim btnPrintHandoverForm As Button = CType(frmHandoverItem.FindControl("btnPrintHandoverForm"), Button)

    'If txtCanPrint IsNot Nothing Then
    '  txtCanPrint.Value = "0"
    'End If
    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
      Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
      Dim gppItems As TextBoxPopup = New TextBoxPopup
      Dim gppItem As TextBoxPopup = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("gppItem"), TextBoxPopup)
      Dim txtEntityGroupCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtEntityGroupCode"), HiddenField)
      Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemCode"), HiddenField)
      Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)

 
      gppItem.TargetControlID = txtItemSysNo.ClientID
      If txtItemCode.Value = GeneralManager.GetItemMobilePhone Then
        gppItem.Popup_URL = "popup_pages/MobilePhoneList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemMobilePlan Then
        gppItem.Popup_URL = "popup_pages/MobilePlanList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemCorporateCard Then
        gppItem.Popup_URL = "popup_pages/CorporateCardList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemCarPark Then
        gppItem.Popup_URL = "popup_pages/CarParkList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical Then
        gppItem.Popup_URL = "popup_pages/BankTokenList.aspx"
        gppItem.Parameter_Value1 = txtRequestSysNo.Value
        gppItem.Parameter_Value2 = txtEntityGroupCode.Value
        gppItem.Parameter_Value3 = ""
      Else
        gppItem.Visible = "False"
      End If
    Next

  End Sub

  Protected Sub gvwHandoverItemDetails_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwHandoverItemDetails.RowDataBound

    Dim txtItemSysNo As HiddenField = CType(e.Row.FindControl("txtItemSysNo"), HiddenField)
    Dim gppItem As TextBoxPopup = CType(e.Row.FindControl("gppItem"), TextBoxPopup)
    Dim txtItemCode As HiddenField = CType(e.Row.FindControl("txtItemCode"), HiddenField)
    Dim txtEntityGroupCode As HiddenField = CType(e.Row.FindControl("txtEntityGroupCode"), HiddenField)
    Dim txtItemRemarks As TextBox = CType(e.Row.FindControl("txtItemRemarks"), TextBox)
    Dim txtStatusRemarks As TextBox = CType(e.Row.FindControl("txtStatusRemarks"), TextBox)
    Dim lblItemInfo As Label = CType(e.Row.FindControl("lblItemInfo"), Label)
    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)


    If e.Row.RowType = DataControlRowType.Header Then
      Dim btnMultipleDelete As ImageButton = CType(e.Row.FindControl("btnMultipleDelete"), ImageButton)
      ScriptManager.GetCurrent(Me).RegisterPostBackControl(btnMultipleDelete)
      e.Row.Cells(1).Text = Resources.Caption.Item
      e.Row.Cells(2).Text = Resources.Caption.ItemRemarks
      e.Row.Cells(3).Text = Resources.Caption.ItemInfo
      e.Row.Cells(4).Text = Resources.Caption.Quantity
      e.Row.Cells(5).Text = Resources.Caption.Status
      e.Row.Cells(6).Text = Resources.Caption._Date
      e.Row.Cells(7).Text = Resources.Caption.StatusRemarks
      e.Row.Cells(8).Text = Resources.Caption.SelectAsset
    ElseIf e.Row.RowType = DataControlRowType.DataRow Then
      'change to localized item info
      If lblItemInfo IsNot Nothing Then
        lblItemInfo.Text = GeneralManager.GetLocalizedItemInfo(lblItemInfo.Text, GeneralManager.GetUserCulture)
      End If

      Dim txtQuantity As TextBox = CType(e.Row.FindControl("txtQuantity"), TextBox)
      If txtItemCode.Value <> "" Then
        txtQuantity.ReadOnly = True
        txtQuantity.CssClass = "cssTextBoxReadOnly"
      End If
      Dim cexStatusDate As AjaxControlToolkit.CalendarExtender = CType(frmHandoverItem.FindControl("cexStatusDate"), AjaxControlToolkit.CalendarExtender)
      If cexStatusDate IsNot Nothing Then cexStatusDate.Format = GeneralManager.GetDateTimeEntryFormatConfig

      If txtItemSysNo IsNot Nothing Then gppItem.TargetControlID = txtItemSysNo.ClientID
      If txtItemCode.Value = GeneralManager.GetItemMobilePhone Then
        gppItem.Popup_URL = "popup_pages/MobilePhoneList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemMobilePlan Then
        gppItem.Popup_URL = "popup_pages/MobilePlanList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemCorporateCard Then
        gppItem.Popup_URL = "popup_pages/CorporateCardList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemCarPark Then
        gppItem.Popup_URL = "popup_pages/CarParkList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical Then
        gppItem.Popup_URL = "popup_pages/BankTokenList.aspx"
        gppItem.Parameter_Value1 = txtRequestSysNo.Value
        gppItem.Parameter_Value2 = txtEntityGroupCode.Value
        gppItem.Parameter_Value3 = ""

        If txtEntityGroupCode.Value = "" Then e.Row.Visible = False
      Else
        gppItem.Visible = "False"
      End If
      gppItem.AddOnClickScript()
      txtItemRemarks.Height = 100%
      txtStatusRemarks.Height = 100%
    End If


  End Sub

  Protected Sub gvwHandoverItemDetailsEdit_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwHandoverItemDetailsEdit.Load
    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    For intRow As Integer = 0 To gvwHandoverItemDetailsEdit.Rows.Count - 1
      Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
      Dim gppItems As TextBoxPopup = New TextBoxPopup
      Dim gppItem As TextBoxPopup = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("gppItem"), TextBoxPopup)
      Dim txtEntityGroupCode As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtEntityGroupCode"), HiddenField)
      Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemCode"), HiddenField)
      Dim txtItemDetailStatus As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemDetailStatus"), HiddenField)
      Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)


      gppItem.TargetControlID = txtItemSysNo.ClientID
      If txtItemCode.Value = GeneralManager.GetItemMobilePhone Then
        gppItem.Popup_URL = "popup_pages/MobilePhoneList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemMobilePlan Then
        gppItem.Popup_URL = "popup_pages/MobilePlanList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemCorporateCard Then
        gppItem.Popup_URL = "popup_pages/CorporateCardList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemCarPark Then
        gppItem.Popup_URL = "popup_pages/CarParkList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical Then
        gppItem.Popup_URL = "popup_pages/BankTokenList.aspx"
        gppItem.Parameter_Value1 = txtRequestSysNo.Value
        gppItem.Parameter_Value2 = txtEntityGroupCode.Value
        gppItem.Parameter_Value3 = ""
      Else
        gppItem.Visible = "False"
      End If

      If txtItemDetailStatus.Value <> "" And txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusProcessing Then gppItem.Visible = "False"
      If Session("gSessionLogin").LockedSection_ID = "" Then gppItem.Visible = "False"
    Next


  End Sub

  Protected Sub gvwHandoverItemDetailsEdit_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwHandoverItemDetailsEdit.RowDataBound
    'Dim txtCanPrint As HiddenField = CType(frmHandoverItem.FindControl("txtCanPrint"), HiddenField)
    'Dim btnPrintHandoverForm As Button = CType(frmHandoverItem.FindControl("btnPrintHandoverForm"), Button)

    Dim txtItemSysNo As HiddenField = CType(e.Row.FindControl("txtItemSysNo"), HiddenField)
    Dim gppItem As TextBoxPopup = CType(e.Row.FindControl("gppItem"), TextBoxPopup)
    Dim txtItemCode As HiddenField = CType(e.Row.FindControl("txtItemCode"), HiddenField)
    Dim txtEntityGroupCode As HiddenField = CType(e.Row.FindControl("txtEntityGroupCode"), HiddenField)
    Dim cexStatusDate As AjaxControlToolkit.CalendarExtender = CType(e.Row.FindControl("cexStatusDate"), AjaxControlToolkit.CalendarExtender)
    Dim txtItemRemarks As TextBox = CType(e.Row.FindControl("txtItemRemarks"), TextBox)
    Dim txtItemDetailStatus As HiddenField = CType(e.Row.FindControl("txtItemDetailStatus"), HiddenField)
    Dim lstItemDetailStatus As DropDownList = CType(e.Row.FindControl("lstItemDetailStatus"), DropDownList)
    Dim chkDispose As CheckBox = CType(e.Row.FindControl("chkDispose"), CheckBox)
    Dim txtStatusRemarks As TextBox = CType(e.Row.FindControl("txtStatusRemarks"), TextBox)
    Dim lblItemInfo As Label = CType(e.Row.FindControl("lblItemInfo"), Label)
    Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)

    If e.Row.RowType = DataControlRowType.Header Then
      e.Row.Cells(1).Text = Resources.Caption.Item
      e.Row.Cells(2).Text = Resources.Caption.ItemRemarks
      e.Row.Cells(3).Text = Resources.Caption.ItemInfo
      e.Row.Cells(4).Text = Resources.Caption.Quantity
      e.Row.Cells(5).Text = Resources.Caption.Status
      e.Row.Cells(6).Text = Resources.Caption._Date
      e.Row.Cells(7).Text = Resources.Caption.StatusRemarks
      e.Row.Cells(8).Text = Resources.Caption.SelectAsset
    ElseIf e.Row.RowType = DataControlRowType.DataRow Then
      'change to localized item info
      If lblItemInfo IsNot Nothing Then
        lblItemInfo.Text = GeneralManager.GetLocalizedItemInfo(lblItemInfo.Text, GeneralManager.GetUserCulture)
      End If

      lstItemDetailStatus.Items.Clear()
      If lstItemDetailStatus.Items.Count < 1 Then
        dtsHandoverItemDetailStatusList.SelectParameters().Item("rStrCode").DefaultValue = txtItemDetailStatus.Value
        dtsHandoverItemDetailStatusList.DataBind()

        lstItemDetailStatus.DataSource = dtsHandoverItemDetailStatusList
        lstItemDetailStatus.DataTextField = "description"
        lstItemDetailStatus.DataValueField = "code"
        lstItemDetailStatus.DataBind()
        lstItemDetailStatus.SelectedValue = txtItemDetailStatus.Value
      End If

      cexStatusDate.Format = GeneralManager.GetDateTimeEntryFormatConfig

      If lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusProcessing Then
        txtItemRemarks.ReadOnly = True
        txtItemRemarks.CssClass = "cssTextBoxReadOnly"
      End If

      If lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusReturned And _
       (txtItemCode.Value = GeneralManager.GetItemMobilePhone Or _
                 txtItemCode.Value = GeneralManager.GetItemMobilePlan Or _
                 txtItemCode.Value = GeneralManager.GetItemCorporateCard Or _
                 txtItemCode.Value = GeneralManager.GetItemCarPark Or _
                 txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical) Then
        chkDispose.Visible = True
        chkDispose.Enabled = False
        If chkDispose.ToolTip = GeneralManager.GetYesCode Then chkDispose.Checked = True
      Else
        chkDispose.Visible = False
      End If

      If txtItemSysNo IsNot Nothing Then gppItem.TargetControlID = txtItemSysNo.ClientID
      If txtItemCode.Value = GeneralManager.GetItemMobilePhone Then
        gppItem.Popup_URL = "popup_pages/MobilePhoneList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemMobilePlan Then
        gppItem.Popup_URL = "popup_pages/MobilePlanList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemCorporateCard Then
        gppItem.Popup_URL = "popup_pages/CorporateCardList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemCarPark Then
        gppItem.Popup_URL = "popup_pages/CarParkList.aspx"
      ElseIf txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical Then
        gppItem.Popup_URL = "popup_pages/BankTokenList.aspx"
        gppItem.Parameter_Value1 = txtRequestSysNo.Value
        gppItem.Parameter_Value2 = txtEntityGroupCode.Value
        gppItem.Parameter_Value3 = ""
      Else
        gppItem.Visible = "False"
      End If
      gppItem.AddOnClickScript()

      If txtItemDetailStatus.Value <> "" And txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusProcessing Then gppItem.Visible = "False"
      If Session("gSessionLogin").LockedSection_ID = "" Then gppItem.Visible = "False"

      txtItemRemarks.Height = 100%
      txtStatusRemarks.Height = 100%
    End If
  End Sub

  Protected Sub gvwHandoverItemDetailsEdit_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvwHandoverItemDetailsEdit.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwHandoverItemDetailsEdit.Columns.Count - 1
      gvwHandoverItemDetailsEdit.Columns(i).HeaderText = _
        gvwHandoverItemDetailsEdit.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Sequence"
        gvwHandoverItemDetailsEdit.Columns(0).HeaderText = gvwHandoverItemDetailsEdit.Columns(0).HeaderText + strDirection
      Case "Item_Description"
        gvwHandoverItemDetailsEdit.Columns(1).HeaderText = gvwHandoverItemDetailsEdit.Columns(1).HeaderText + strDirection
      Case "Item_Remark"
        gvwHandoverItemDetailsEdit.Columns(2).HeaderText = gvwHandoverItemDetailsEdit.Columns(2).HeaderText + strDirection
      Case "Quantity"
        gvwHandoverItemDetailsEdit.Columns(3).HeaderText = gvwHandoverItemDetailsEdit.Columns(3).HeaderText + strDirection
      Case "ItemDetail_Status_Desc"
        gvwHandoverItemDetailsEdit.Columns(4).HeaderText = gvwHandoverItemDetailsEdit.Columns(4).HeaderText + strDirection
      Case "Status_Date"
        gvwHandoverItemDetailsEdit.Columns(5).HeaderText = gvwHandoverItemDetailsEdit.Columns(5).HeaderText + strDirection
      Case "Status_Remark"
        gvwHandoverItemDetailsEdit.Columns(6).HeaderText = gvwHandoverItemDetailsEdit.Columns(6).HeaderText + strDirection
      Case Else
        gvwHandoverItemDetailsEdit.Columns(0).HeaderText = gvwHandoverItemDetailsEdit.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstItemDetailStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstItemDetailStatus As DropDownList = CType(sender, DropDownList)
    Dim gvrRow As GridViewRow = CType(lstItemDetailStatus.NamingContainer, GridViewRow)
    Dim rfvStatusDate As RequiredFieldValidator = CType(gvrRow.FindControl("rfvStatusDate"), RequiredFieldValidator)
    Dim txtItemCode As HiddenField = CType(gvrRow.FindControl("txtItemCode"), HiddenField)

    Dim chkDispose As CheckBox = CType(gvrRow.FindControl("chkDispose"), CheckBox)
    If chkDispose IsNot Nothing Then
      If lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusReturned And _
         (txtItemCode.Value = GeneralManager.GetItemMobilePhone Or _
                   txtItemCode.Value = GeneralManager.GetItemMobilePlan Or _
                   txtItemCode.Value = GeneralManager.GetItemCorporateCard Or _
                   txtItemCode.Value = GeneralManager.GetItemCarPark Or _
                   txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical) Then
        chkDispose.Visible = True
      Else
        chkDispose.Visible = False
      End If
    End If

    If rfvStatusDate IsNot Nothing Then
      If lstItemDetailStatus.SelectedValue <> "" Then
        rfvStatusDate.Enabled = True
      Else
        rfvStatusDate.Enabled = False
      End If
    End If

  End Sub

  Protected Sub cvStatusDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim cvStatusDate As CustomValidator = CType(source, CustomValidator)
    Dim gvrRow As GridViewRow = CType(cvStatusDate.NamingContainer, GridViewRow)
    Dim txtStatusDate As TextBox = CType(gvrRow.FindControl("txtStatusDate"), TextBox)

    If IsDate(txtStatusDate.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If
  End Sub

  Protected Sub cvItemInfo_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim cvItemSysNo As CustomValidator = CType(source, CustomValidator)
    Dim gvrRow As GridViewRow = CType(cvItemSysNo.NamingContainer, GridViewRow)
    Dim txtItemSysNo As HiddenField = CType(gvrRow.FindControl("txtItemSysNo"), HiddenField)
    Dim txtItemCode As HiddenField = CType(gvrRow.FindControl("txtItemCode"), HiddenField)
    Dim lstItemDetailStatus As DropDownList = CType(gvrRow.FindControl("lstItemDetailStatus"), DropDownList)

    If txtItemSysNo.Value <> "" Then
      args.IsValid = True
    ElseIf lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusProcessing Then
      args.IsValid = True
    ElseIf txtItemCode.Value <> GeneralManager.GetItemMobilePhone And _
            txtItemCode.Value <> GeneralManager.GetItemMobilePlan And _
            txtItemCode.Value <> GeneralManager.GetItemCorporateCard And _
            txtItemCode.Value <> GeneralManager.GetItemCarPark And _
            txtItemCode.Value <> GeneralManager.GetItemBankTokenPhysical Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If
  End Sub

  Protected Sub txtStatusDate_OnTextChanged(ByVal sender As Object, ByVal e As System.EventArgs)


    Dim txtStatusDate As TextBox = CType(sender, TextBox)
    If IsDate(txtStatusDate.Text) Then
      txtStatusDate.Text = Format(Convert.ToDateTime(txtStatusDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    End If
  End Sub

  Protected Sub cvItemDetailStatus_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)

    Dim cvItemDetailStatus As CustomValidator = CType(source, CustomValidator)
    Dim gvrRow As GridViewRow = CType(cvItemDetailStatus.NamingContainer, GridViewRow)
    Dim txtItemDetailStatus As HiddenField = CType(gvrRow.FindControl("txtItemDetailStatus"), HiddenField)
    Dim lstItemDetailStatus As DropDownList = CType(gvrRow.FindControl("lstItemDetailStatus"), DropDownList)

    If txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusProcessing And lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusProcessing Then
      args.IsValid = False
    ElseIf txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusProcessing And _
            txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusPendingCollection And _
            lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusPendingCollection Then
      args.IsValid = False
    ElseIf txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusProcessing And _
            txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusPendingCollection And _
            txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusIssued And _
            lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusIssued Then
      args.IsValid = False
    Else
      args.IsValid = True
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

    Dim txtCompanyCode As HiddenField = CType(frmHandoverItem.FindControl("txtCompanyCode"), HiddenField)
    Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
    Dim objMessage As MessageObject = Nothing

    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, HandoverItemManager.GetHandoverItemObjectProperty().Section_ID, txtHandoverSysNo.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCompanyCode As HiddenField = CType(frmHandoverItem.FindControl("txtCompanyCode"), HiddenField)
      Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = HandoverItemManager.GetHandoverItemObjectProperty().Section_ID
      Dim strRecordID As String = txtHandoverSysNo.Value

      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, HandoverItemManager.GetHandoverItemObjectProperty().Section_ID, txtHandoverSysNo.Value, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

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

      Dim txtCompanyCode As HiddenField = CType(frmHandoverItem.FindControl("txtCompanyCode"), HiddenField)
      Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, HandoverItemManager.GetHandoverItemObjectProperty().Section_ID, txtHandoverSysNo.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IHHD003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeHandoverItemButton()

    Dim btnLockModeHandoverItem As Button = CType(frmHandoverItem.FindControl("btnLockModeHandoverItem"), Button)
    Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)

    'Not allow to edit if status is inactive
    If txtStatus.Value = GeneralManager.GetHandoverItemStatusInactive Or (UserManager.GetIsRestrictedAccess("IHHD007", True)) Then
      btnLockModeHandoverItem.Visible = False
      btnLockModeHandoverItem.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveHandoverItemButton()

    Dim btnSaveHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveHandoverItem"), Button)
    If (UserManager.GetIsRestrictedAccess("IHHD005", True)) Then
      btnSaveHandoverItem.Visible = False
      btnSaveHandoverItem.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewHandoverItemButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewHandoverItemButton and SaveHandoverItemButton.           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveNewHandoverItem"), Button)

    If (UserManager.GetIsRestrictedAccess("IHHD004", True)) Or (UserManager.GetIsRestrictedAccess("IHHD005", True)) Then
      btnSaveNewHandoverItem.Visible = False
      btnSaveNewHandoverItem.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteHandoverItemButton()

    Dim btnDeleteHandoverItem As Button = CType(frmHandoverItem.FindControl("btnDeleteHandoverItem"), Button)
    Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)
    Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
    Dim txtPurchaseFormPrintedDate As TextBox = CType(frmHandoverItem.FindControl("txtPurchaseFormPrintedDate"), TextBox)

    'Not allow to delete if status is closed or inactive
    If txtPurchaseFormPrintedDate.Text <> "" Or txtStatus.Value = GeneralManager.GetHandoverItemStatusClosed Or txtStatus.Value = GeneralManager.GetHandoverItemStatusInactive Or (UserManager.GetIsRestrictedAccess("IHHD006", True)) Then
      btnDeleteHandoverItem.Visible = False
      btnDeleteHandoverItem.CssClass = "cssButtonDisabled"
    End If

    Dim objMessage As MessageObject = Nothing
    Dim objEmp As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
    If objEmp IsNot Nothing Then
      If objEmp.PhysicalLast_Date <> "" Then
        btnDeleteHandoverItem.Visible = False
        btnDeleteHandoverItem.CssClass = "cssButtonDisabled"
      End If
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewHandoverItemButton()

    Dim btnAddNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAddNewHandoverItem"), Button)

    If (UserManager.GetIsRestrictedAccess("IHHD004", True)) Then
      btnAddNewHandoverItem.Visible = False
      btnAddNewHandoverItem.CssClass = "cssButtonDisabled"
    End If


  End Sub

  Private Sub CheckRestriction_EditMode_AuditHandoverItemButton()

    Dim btnAuditHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAuditHandoverItem"), Button)

    If (UserManager.GetIsRestrictedAccess("IHHD008", True)) Then
      btnAuditHandoverItem.Visible = False
      btnAuditHandoverItem.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintPurchaseFormButton()

    Dim btnPrintPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnPrintPurchaseForm"), Button)
    Dim txtPurchaseFormPrintedDate As TextBox = CType(frmHandoverItem.FindControl("txtPurchaseFormPrintedDate"), TextBox)
    Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)

    If UserManager.GetIsRestrictedAccess("IHHD010", True) Then
      btnPrintPurchaseForm.Visible = False
    ElseIf txtPurchaseFormPrintedDate.Text.Length > 0 Then
      btnPrintPurchaseForm.Visible = False
      btnPrintPurchaseForm.CssClass = "cssButtonLongDisabled"
    ElseIf txtStatus.Value = GeneralManager.GetHandoverItemStatusInactive Then
      btnPrintPurchaseForm.Visible = False
      btnPrintPurchaseForm.CssClass = "cssButtonLongDisabled"
    End If 

  End Sub


  Private Sub CheckRestriction_EditMode_PrintHandoverFormButton()

    Dim btnPrintHandoverForm As Button = CType(frmHandoverItem.FindControl("btnPrintHandoverForm"), Button)
    Dim txtCanPrint As HiddenField = CType(frmHandoverItem.FindControl("txtCanPrint"), HiddenField)
    Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)

    If (UserManager.GetIsRestrictedAccess("IHHD009", True)) Then
      btnPrintHandoverForm.Visible = False
      btnPrintHandoverForm.CssClass = "cssButtonLongDisabled"
    ElseIf CheckAllProcessingOrPendingCollection() Then
      btnPrintHandoverForm.Visible = False
      btnPrintHandoverForm.CssClass = "cssButtonLongDisabled"
    ElseIf txtStatus.Value = GeneralManager.GetHandoverItemStatusInactive Then
      btnPrintHandoverForm.Visible = False
      btnPrintHandoverForm.CssClass = "cssButtonLongDisabled"
    End If

  End Sub
  Private Sub CheckRestriction_EditMode_UnlockPurchaseFormButton()

    Dim btnUnlockPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnunlockPurchaseForm"), Button)
    Dim txtPurchaseFormPrintedDate As TextBox = CType(frmHandoverItem.FindControl("txtPurchaseFormPrintedDate"), TextBox)
    Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)

    If (UserManager.GetIsRestrictedAccess("IHHD011", True) Or txtPurchaseFormPrintedDate.Text.Length <= 0) Then
      btnUnlockPurchaseForm.Visible = False
    ElseIf txtStatus.Value = GeneralManager.GetHandoverItemStatusInactive Then
      btnUnlockPurchaseForm.Visible = False
    End If


  End Sub

#End Region

#Region "Properties"

  Public Property InEditMode() As Boolean
    Get
      Return Me.blnIsEditMode
    End Get
    Set(ByVal rBlnValue As Boolean)
      blnIsEditMode = rBlnValue
    End Set
  End Property

#End Region



End Class


