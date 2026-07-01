Imports System.IO
Imports System.Collections.Generic
Imports AjaxControlToolkit

Partial Class ItemBankTokenEntry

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
                    frmMaster.DefaultMode = FormViewMode.Edit
                    frmMaster.DataBind()

                    Dim txtBanktoken_type As HiddenField = CType(frmMaster.FindControl("txtBanktoken_type"), HiddenField)

                    bindBankTokenType(txtBanktoken_type.Value, "U")



                Else
                    GeneralManager.RedirectToErrorPage()
                End If
            Else
                frmMaster.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)

        'default status is available
        Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
        lstStatus.SelectedValue = GeneralManager.GetItemBankTokenStatusAvailable
        lstStatus.Enabled = False
                lstStatus.CssClass = "cssDropdownReadOnly"

                bindBankTokenType("", "N")

            End If
      If (frmMaster.DefaultMode = FormViewMode.Edit) Then
        If (frmMaster.DataItemCount = 0) Then
          GeneralManager.RedirectToErrorPage() 
        End If
      End If
    End If

  End Sub
    Private Sub bindBankTokenType(ByVal defaultValue As String, ByVal type As String)
        Dim lsBankTokenType As DropDownList = CType(frmMaster.FindControl("lsBankTokenType"), DropDownList)
        If lsBankTokenType Is Nothing Then Exit Sub

        lsBankTokenType.Items.Clear()

        Dim showPayroll As Boolean = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTPayroll, Nothing) IsNot Nothing
        Dim showNonPayroll As Boolean = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTNonePayroll, Nothing) IsNot Nothing

        ' Add blank item at the top if it's a new request
        If type = "N" Then
            lsBankTokenType.Items.Add(New ListItem("", ""))
        End If

        ' Add token types based on user group, Non-Payroll first
        If showNonPayroll Then lsBankTokenType.Items.Add(New ListItem("Non-Payroll", "Non-Payroll"))
        If showPayroll Then lsBankTokenType.Items.Add(New ListItem("Payroll", "Payroll"))

        If Not String.IsNullOrEmpty(defaultValue) Then
            Dim exists = lsBankTokenType.Items.Cast(Of ListItem).Any(Function(i) i.Value = defaultValue)
            If Not exists Then
                lsBankTokenType.Items.Add(New ListItem(defaultValue, defaultValue))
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
      Dim lblPageTitle As Label = CType(frmMaster.FindControl("lblPageTitle"), Label)
      Dim lblItem As Label = CType(frmMaster.FindControl("lblItem"), Label)
      Dim txtItem As TextBox = CType(frmMaster.FindControl("txtItem"), TextBox)

      Dim lblEntityGroup As Label = CType(frmMaster.FindControl("lblEntityGroup"), Label)
      Dim lblBankTokenRefNo As Label = CType(frmMaster.FindControl("lblBankTokenRefNo"), Label)
      Dim lblStatus As Label = CType(frmMaster.FindControl("lblStatus"), Label)
       
      Dim chkPassword As CheckBox = CType(frmMaster.FindControl("chkPassword"), CheckBox)

      Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)
      Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)
      Dim btnClose As Button = CType(frmMaster.FindControl("btnClose"), Button)


      Dim rfvEntityGroup As RequiredFieldValidator = CType(frmMaster.FindControl("rfvEntityGroup"), RequiredFieldValidator)
      Dim rfvBankTokenRefNo As RequiredFieldValidator = CType(frmMaster.FindControl("rfvBankTokenRefNo"), RequiredFieldValidator)
      Dim rfvStatus As RequiredFieldValidator = CType(frmMaster.FindControl("rfvStatus"), RequiredFieldValidator)
      Dim gvwDetail As GridView = CType(frmMaster.FindControl("gvwDetail"), GridView)

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenItemBankTokenEntry
      lblItem.Text = Resources.Caption.Item
      txtItem.Text = Resources.Caption.ItemBankTokenDescription
      lblEntityGroup.Text = Resources.Caption.MasterBankTokenEntityGroupDescription

      chkPassword.Text = Resources.Caption.BankAccessCode

      lblStatus.Text = Resources.Caption.Status
      btnSave.Text = Resources.Caption.ButtonSave
      btnSaveNew.Text = Resources.Caption.ButtonSaveNew
      btnClose.Text = Resources.Caption.ButtonClose


      rfvEntityGroup.ErrorMessage = Resources.Message.ItemBankTokenEntityGroupRequired
      rfvBankTokenRefNo.ErrorMessage = Resources.Message.ItemBankTokenSerialNumberRequired
      rfvStatus.ErrorMessage = Resources.Message.ItemBankTokenStatusRequired

      If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        gvwDetail.Columns(0).HeaderText = Resources.Caption.Company
        gvwDetail.Columns(1).HeaderText = Resources.Caption.Bank
        gvwDetail.Columns(2).HeaderText = Resources.Caption.BankLocation
        gvwDetail.Columns(3).HeaderText = Resources.Caption.Access
        gvwDetail.EmptyDataText = Resources.Message.GridNoRecord

        '--- Control Declarations
        Dim lblIssuedTo As Label = CType(frmMaster.FindControl("lblIssuedTo"), Label)
        Dim litDeleteConfirmation As Literal = CType(frmMaster.FindControl("litDeleteConfirmation"), Literal)
        Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)
        Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)
        Dim btnDeleteOK As Button = CType(frmMaster.FindControl("btnDeleteOK"), Button)
        Dim btnDeleteCancel As Button = CType(frmMaster.FindControl("btnDeleteCancel"), Button)
        Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)
        Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)
        Dim lblDeleteTitle As Label = CType(frmMaster.FindControl("lblDeleteTitle"), Label)

        '--- Set Language
        lblIssuedTo.Text = Resources.Caption.IssuedTo
        litDeleteConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDelete.Text = Resources.Caption.ButtonDelete
        btnAddNew.Text = Resources.Caption.ButtonAddNew
        btnDeleteOK.Text = Resources.Caption.ButtonDelete
        btnDeleteCancel.Text = Resources.Caption.ButtonCancel
        btnAudit.Text = Resources.Caption.ButtonAudit
        btnPrint.Text = Resources.Caption.ButtonPrint
        lblDeleteTitle.Text = Resources.Caption.Confirmation

      Else '--- NEW
        If chkPassword.Checked Then
          lblBankTokenRefNo.Text = Resources.Caption.BankAccessCode
        Else
          lblBankTokenRefNo.Text = Resources.Caption.TokenNumber
        End If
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
      Call CheckRestriction_EditMode_LockModeButton()
      Call CheckRestriction_EditMode_AddNewButton()
      Call CheckRestriction_EditMode_AuditButton()
      Call CheckRestriction_EditMode_PrintButton()
      Call CheckRestriction_EditMode_SaveButton()
      Call CheckRestriction_EditMode_SaveNewButton()
      Call CheckRestriction_EditMode_DeleteButton()

    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()
      Call CheckRestriction_EditMode_SaveButton()
      Call CheckRestriction_EditMode_SaveNewButton()
    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
  
    If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT


    Else '--- NEW


    End If
    lstEntityGroup_OnSelectedIndexChanged(Nothing, Nothing)

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmMaster_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmMaster.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    Dim lstEntityGroup As DropDownList = CType(frmMaster.FindControl("lstEntityGroup"), DropDownList)
    Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
    Dim chkPassword As CheckBox = CType(frmMaster.FindControl("chkPassword"), CheckBox)
        Dim lsBankTokenType As DropDownList = CType(frmMaster.FindControl("lsBankTokenType"), DropDownList)

        txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Values("EntityGroup_Code") = lstEntityGroup.SelectedValue
        e.Values("Status") = lstStatus.SelectedValue
        e.Values("Banktoken_type") = lsBankTokenType.SelectedValue

        If chkPassword.Checked Then
      e.Values("isPassword") = GeneralManager.GetYesCode
    Else 
      e.Values("isPassword") = GeneralManager.GetNoCode
    End If
  End Sub

  Protected Sub frmMaster_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmMaster.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    Dim lstEntityGroup As DropDownList = CType(frmMaster.FindControl("lstEntityGroup"), DropDownList)
    Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
        Dim chkPassword As CheckBox = CType(frmMaster.FindControl("chkPassword"), CheckBox)
        Dim lsBankTokenType As DropDownList = CType(frmMaster.FindControl("lsBankTokenType"), DropDownList)

        If lstStatus.SelectedValue <> GeneralManager.GetItemBankTokenStatusReturn And _
       lstStatus.SelectedValue <> GeneralManager.GetItemBankTokenStatusDamaged And _
       lstStatus.SelectedValue <> GeneralManager.GetItemBankTokenStatusAvailable And _
        lstStatus.SelectedValue <> GeneralManager.GetItemBankTokenStatusLost Then
      e.Cancel = True
      ShowPopupMessage(Resources.Message.UpdateBankTokenStatus, "E")
      Exit Sub
    End If

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("EntityGroup_Code") = lstEntityGroup.SelectedValue
        e.NewValues("Status") = lstStatus.SelectedValue
        e.NewValues("Banktoken_type") = lsBankTokenType.SelectedValue
        If chkPassword.Checked Then
      e.NewValues("isPassword") = GeneralManager.GetYesCode
    Else
      e.NewValues("isPassword") = GeneralManager.GetNoCode
    End If
  End Sub

  Protected Sub frmMaster_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmMaster.ItemDeleting

    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
    Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
    Dim txtSysNo As HiddenField = CType(frmMaster.FindControl("txtSysNo"), HiddenField)
    Dim txtSectionID As HiddenField = CType(frmMaster.FindControl("txtSectionID"), HiddenField)

    Dim objMessage As MessageObject = New MessageObject
    If HandoverItemManager.CheckItemUsedInHandover(txtSysNo.Value, objMessage) = True Then
      Call ShowPopupMessage(Resources.ErrorMsg.ItemIsInUsed, "E")
      e.Cancel = True
      Exit Sub
    End If

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("BankToken_SysNo") = txtSysNo.Value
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
        Call btnAddNew_Click()
      Else
        Call BackToBrowsePage()
      End If
    Else
      If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode) & e.ReturnValue.MsgBody, e.ReturnValue.MsgType)
      End If
    End If

  End Sub

  Protected Sub dtsMaster_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Updated

    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
      If (txtSaveNew.Value = "SaveNew") Then
        Call btnAddNew_Click()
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

  Protected Sub dtsMaster_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Deleted
    Call ShowPopupMessage(e.ReturnValue.MsgCode, "W")
    If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
      UnlockRecord()
      Call BackToBrowsePage()
    Else
      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    End If

  End Sub

  Protected Sub dtsMaster_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Selected

    If e.OutputParameters("rObjMessage").MsgCode = "NoDataIsRetrieved" Then
      GeneralManager.RedirectToErrorPage()
    ElseIf (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Other Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    
    End If

  End Sub

 

#End Region

#Region "Button Action"

  Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNew_Click()
    Response.Redirect("ItemBankTokenEntry.aspx")
  End Sub

  Protected Sub btnLockMode_Click()

    Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)

    If (btnLockMode.CommandArgument = "View") Then

      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewButton()
      Call CheckRestriction_EditMode_AuditButton()
      Call CheckRestriction_EditMode_PrintButton()
      frmMaster.DataBind()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveButton()
      Call CheckRestriction_EditMode_SaveNewButton()
      Call CheckRestriction_EditMode_DeleteButton()
    End If

  End Sub

  Protected Sub btnAudit_Click()

    Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)

    Response.Redirect("ItemBankTokenAudit.aspx?id=" & txtCode.Value & "&sysno=" & Request.Params("sysno"))

  End Sub

  Protected Sub btnPrint_Click()

    Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("ItemBankTokenBrowse.aspx")

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)
    Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)
    Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)
    Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)
    Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)
    Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)
    Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)
    Dim btnClose As Button = CType(frmMaster.FindControl("btnClose"), Button)
    Dim gppEntityGroup As TextBoxPopup = CType(frmMaster.FindControl("gppEntityGroup"), TextBoxPopup)
    Dim txtEntityGroup As TextBox = CType(frmMaster.FindControl("txtEntityGroup"), TextBox)

    Dim chkPassword As CheckBox = CType(frmMaster.FindControl("chkPassword"), CheckBox)
    Dim lblBankTokenRefNo As Label = CType(frmMaster.FindControl("lblBankTokenRefNo"), Label)

    btnSave.Visible = rBlnValue
    btnSaveNew.Visible = rBlnValue
    btnDelete.Visible = rBlnValue
    btnAddNew.Visible = Not rBlnValue
    btnAudit.Visible = Not rBlnValue
    btnPrint.Visible = Not rBlnValue
    btnClose.Visible = Not rBlnValue

    gppEntityGroup.TargetControlID = txtEntityGroup.ClientID
    gppEntityGroup.Popup_URL = "popup_pages/bankTokenGroupList.aspx"
    gppEntityGroup.Button_Text = "..."
    gppEntityGroup.Visible = rBlnValue
    gppEntityGroup.AddOnClickScript()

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

    'disable head if status is issued
    Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
    If rBlnValue And lstStatus.SelectedValue <> GeneralManager.GetItemBankTokenStatusAvailable Then LockingManager.LockInput(Me.Master)

    Dim obj As ItemBankToken = Nothing
    obj = CType(frmMaster.DataItem, ItemBankToken)

    If obj IsNot Nothing Then
      If obj.IsPassword = GeneralManager.GetYesCode Then 
        chkPassword.Checked = True
      End If

      If chkPassword.Checked Then
        lblBankTokenRefNo.Text = Resources.Caption.BankAccessCode
      Else
        lblBankTokenRefNo.Text = Resources.Caption.TokenNumber
      End If
    End If

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub gvwDetail_RowDataBound(sender As Object, e As GridViewRowEventArgs)
    If e.Row.RowType = DataControlRowType.Header Then
      e.Row.Cells(0).Text = Resources.Caption.Company
      e.Row.Cells(1).Text = Resources.Caption.Bank
      e.Row.Cells(2).Text = Resources.Caption.BankLocation
      e.Row.Cells(3).Text = Resources.Caption.Access
    End If
  End Sub
#End Region

#Region "Other Events"
   

  Protected Sub txtEntityGroup_OnValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim txtEntityGroup As TextBox = CType(sender, TextBox)
    Dim lstEntityGroup As DropDownList = CType(frmMaster.FindControl("lstEntityGroup"), DropDownList)
    Dim gppEntityGroup As TextBoxPopup = CType(frmMaster.FindControl("gppEntityGroup"), TextBoxPopup)

    If lstEntityGroup.Items.FindByValue(txtEntityGroup.Text) IsNot Nothing Then
      lstEntityGroup.SelectedValue = txtEntityGroup.Text
      lstEntityGroup_OnSelectedIndexChanged(Nothing, Nothing)
    End If


  End Sub


  Protected Sub lstEntityGroup_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim gvwDetail As GridView = CType(frmMaster.FindControl("gvwDetail"), GridView)
    Dim txtSysNo As HiddenField = CType(frmMaster.FindControl("txtSysNo"), HiddenField)
    Dim lstEntityGroup As DropDownList = CType(frmMaster.FindControl("lstEntityGroup"), DropDownList)
    Dim lstBankTokenDetail As List(Of ItemBankTokenDetail)

    If lstEntityGroup.SelectedValue <> "" Then 
      lstBankTokenDetail = ItemBankTokenManager.GetItemBankTokenDetailList(txtSysNo.Value, lstEntityGroup.SelectedValue, Nothing, "")
      gvwDetail.DataSource = lstBankTokenDetail
      gvwDetail.DataBind()
    End If
  End Sub

  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lst As DropDownList = CType(sender, DropDownList)

    If frmMaster.CurrentMode = FormViewMode.Edit Then
      Dim txt As HiddenField = CType(lst.Parent.FindControl("txt" & lst.ID), HiddenField)
      If txt Is Nothing Then
        GeneralManager.AddBlankDropDown(lst, lst.SelectedValue)
      Else
        Try
          GeneralManager.AddBlankDropDown(lst, txt.Value)
        Catch ex As Exception
          Dim strDesc As String = String.Empty

          If lst.ID = "lstEntityGroup" Then strDesc = MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroup(txt.Value, Nothing).Description
          If lst.ID = "lstStatus" Then strDesc = MasterManager.GetMaster(txt.Value, "SYSITEMBANKTOKENHEADSTATUS", Nothing).Description
          lst.Items.Add(New ListItem(strDesc, txt.Value))
          lst.SelectedIndex = lst.Items.Count - 1
        End Try
      End If
    Else
      GeneralManager.AddBlankDropDown(lst, String.Empty)
    End If

  End Sub

  'Protected Sub lstBank_SelectedIndexChanged(sender As Object, e As EventArgs)
  '  Dim strBank As String = CType(sender, DropDownList).SelectedValue
  '  Dim lstData As List(Of MasterBankTokenEntityGroup) = MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupList("", strBank, "", "", GeneralManager.GetStatusActive, Nothing, "")

  '  Dim txtlstEntityGroup As HiddenField = CType(frmMaster.FindControl("txtlstEntityGroup"), HiddenField)
  '  If Not txtlstEntityGroup Is Nothing Then
  '    txtlstEntityGroup.Value = ""
  '  End If

  '  Dim lstEntityGroup As DropDownList = CType(frmMaster.FindControl("lstEntityGroup"), DropDownList)
  '  lstEntityGroup.DataSource = lstData
  '  lstEntityGroup.DataBind()
  'End Sub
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
    Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)
    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, ItemBankTokenManager.GetItemBankTokenObjectProperty().Section_ID, txtCode.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = ItemBankTokenManager.GetItemBankTokenObjectProperty().Section_ID
      Dim strRecordID As String = txtCode.Value


      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, strSessionID, txtCode.Value, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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
      Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, ItemBankTokenManager.GetItemBankTokenObjectProperty().Section_ID, txtCode.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)
    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IBTH002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IBTH003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeButton()

    Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)

    If (UserManager.GetIsRestrictedAccess("IBTH007", True)) Then
      btnLockMode.Visible = False
      btnLockMode.CssClass = "cssButtonDisabledMid"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveButton()

    Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)

    If (UserManager.GetIsRestrictedAccess("IBTH005", True)) Then
      btnSave.Visible = False
      btnSave.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)

    If (UserManager.GetIsRestrictedAccess("IBTH004", True)) Or (UserManager.GetIsRestrictedAccess("IBTH005", True)) Then
      btnSaveNew.Visible = False
      btnSaveNew.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteButton()

    Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)

    If (UserManager.GetIsRestrictedAccess("IBTH006", True)) Then
      btnDelete.Visible = False
      btnDelete.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewButton()

    Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)

    If (UserManager.GetIsRestrictedAccess("IBTH004", True)) Then
      btnAddNew.Visible = False
      btnAddNew.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditButton()

    Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)

    If (UserManager.GetIsRestrictedAccess("IBTH008", True)) Then
      btnAudit.Visible = False
      btnAudit.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintButton()

    Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)

    If (UserManager.GetIsRestrictedAccess("IBTH009", True)) Then
      btnPrint.Visible = False
      btnPrint.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DetailScreen()

    frmMaster.FindControl("gvwDetail").Visible = Not (UserManager.GetIsRestrictedAccess("IBTD001", True))

  End Sub


#End Region

End Class

