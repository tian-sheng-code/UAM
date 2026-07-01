Imports System.IO
Imports System.Collections.Generic
Imports AjaxControlToolkit

Partial Class MasterBankTokenEntityGroupEntry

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
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        frmMaster.DefaultMode = FormViewMode.Insert
        LockingManager.SetEnableDisableMenu(Me.Master, False)

        'default status is available
        Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
        lstStatus.SelectedValue = "A"
        lstStatus.Enabled = False
        lstStatus.CssClass = "cssDropdownReadOnly"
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
      Dim lblDescription As Label = CType(frmMaster.FindControl("lblDescription"), Label)
      Dim lblStatus As Label = CType(frmMaster.FindControl("lblStatus"), Label)

      Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)
      Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)
      Dim btnClose As Button = CType(frmMaster.FindControl("btnClose"), Button)
       
      Dim rfvDescription As RequiredFieldValidator = CType(frmMaster.FindControl("rfvDescription"), RequiredFieldValidator)
      Dim rfvStatus As RequiredFieldValidator = CType(frmMaster.FindControl("rfvStatus"), RequiredFieldValidator)

      Dim gvwDetail As GridView = frmMaster.FindControl("gvwDetail")

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenMasterBankTokenEntityGroupEntry

      lblDescription.Text = Resources.Caption.MasterBankTokenEntityGroupDescription
      lblStatus.Text = Resources.Caption.Status

      btnSave.Text = Resources.Caption.ButtonSave
      btnSaveNew.Text = Resources.Caption.ButtonSaveNew
      btnClose.Text = Resources.Caption.ButtonClose
       
      rfvDescription.ErrorMessage = Resources.Message.MasterBankTokenEntityGroupDescriptionRequired
      rfvStatus.ErrorMessage = Resources.Message.MasterBankTokenEntityGroupStatusRequired

      gvwDetail.Columns(0).Visible = False
      gvwDetail.Columns(1).HeaderText = Resources.Caption.Company
      gvwDetail.Columns(2).HeaderText = Resources.Caption.Bank
      gvwDetail.Columns(3).HeaderText = Resources.Caption.BankLocation
      gvwDetail.Columns(4).HeaderText = Resources.Caption.Status
      gvwDetail.Columns(5).HeaderText = Resources.Caption.Action

      gvwDetail.EmptyDataText = Resources.Message.GridNoRecord

      If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteConfirmation As Literal = CType(frmMaster.FindControl("litDeleteConfirmation"), Literal)
        Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)
        Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)
        Dim btnDeleteOK As Button = CType(frmMaster.FindControl("btnDeleteOK"), Button)
        Dim btnDeleteCancel As Button = CType(frmMaster.FindControl("btnDeleteCancel"), Button)
        Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)
        Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)
        Dim lblDeleteTitle As Label = CType(frmMaster.FindControl("lblDeleteTitle"), Label)

        '--- Set Language
        litDeleteConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDelete.Text = Resources.Caption.ButtonDelete
        btnAddNew.Text = Resources.Caption.ButtonAddNew
        btnDeleteOK.Text = Resources.Caption.ButtonDelete
        btnDeleteCancel.Text = Resources.Caption.ButtonCancel
        btnAudit.Text = Resources.Caption.ButtonAudit
        btnPrint.Text = Resources.Caption.ButtonPrint
        lblDeleteTitle.Text = Resources.Caption.Confirmation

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
      gvwDetail_RowDataBound(False)
      Call CheckRestriction_InsertMode_Screen()
      Call CheckRestriction_EditMode_SaveButton()
      Call CheckRestriction_EditMode_SaveNewButton()
    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    Dim objDetailList As List(Of MasterBankTokenEntityGroup.EntityDetail) = Nothing

    If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT 
      objDetailList = CType(frmMaster.DataItem(), MasterBankTokenEntityGroup).EntityDetail_List
      Session("detail") = objDetailList

    Else '--- NEW
      Session("detail") = Nothing 
    End If
     
    GetDetailFromSession(0)

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmMaster_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmMaster.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    SaveDetails(False)
    Dim objList As List(Of MasterBankTokenEntityGroup.EntityDetail) = Session("detail")
    e.Values("EntityDetail_List") = objList.GetRange(0, objList.Count)

    'If Not CheckDuplicate(objList) Then e.Cancel = True
  End Sub

  Protected Sub frmMaster_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmMaster.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    Dim lstCompany As DropDownList = CType(frmMaster.FindControl("lstCompany"), DropDownList)
    Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Status") = lstStatus.SelectedValue
    SaveDetails(False)
    Dim objList As List(Of MasterBankTokenEntityGroup.EntityDetail) = Session("detail")
    e.NewValues("EntityDetail_List") = objList.GetRange(0, objList.Count)

    'If Not CheckDuplicate(objList) Then e.Cancel = True
  End Sub

  Protected Sub frmMaster_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmMaster.ItemDeleting

    Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
    Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)
    Dim txtSectionID As HiddenField = CType(frmMaster.FindControl("txtSectionID"), HiddenField)

    Dim objMessage As MessageObject = New MessageObject
    If MasterBankTokenEntityGroupManager.CheckEntityGroupInUsed(txtCode.Value, objMessage) = True Then
      Call ShowPopupMessage(Resources.ErrorMsg.ItemIsInUsed, "E")
      e.Cancel = True
      Exit Sub
    End If

    e.Keys("Action") = "DELETE"
    e.Keys("Company_Code") = txtCompanyCode.Value
    e.Keys("Code") = txtCode.Value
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
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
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
    Response.Redirect("MasterBankTokenEntityGroupEntry.aspx")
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

    Response.Redirect("MasterBankTokenEntityGroupAudit.aspx?id=" & txtCode.Value)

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

    Response.Redirect("MasterBankTokenEntityGroupBrowse.aspx")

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
    Dim btnDetailAddNew As Button = CType(frmMaster.FindControl("btnDetailAddNew"), Button)

    btnSave.Visible = rBlnValue
    btnSaveNew.Visible = rBlnValue
    btnDelete.Visible = rBlnValue
    btnAddNew.Visible = Not rBlnValue
    btnAudit.Visible = Not rBlnValue
    btnPrint.Visible = Not rBlnValue
    btnClose.Visible = Not rBlnValue
    btnDetailAddNew.Visible = rBlnValue

    If (rBlnValue) Then
      btnLockMode.CommandArgument = "View"
      btnLockMode.Text = Resources.Caption.ViewMode
      btnLockMode.CssClass = "cssButtonMid"
    Else
      btnLockMode.CommandArgument = "Edit"
      btnLockMode.Text = Resources.Caption.EditMode
      btnLockMode.CssClass = "cssButton"
    End If

    GetDetailFromSession(0)
    gvwDetail_RowDataBound(rBlnValue)

    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

    'disable head if status is issued
    'Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
    'If rBlnValue And lstStatus.SelectedValue = "I" Then LockingManager.LockInput(Me.Master)
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

#Region "Detail Grid"

  Protected Sub btnDetailAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    SaveDetails(False)
    GetDetailFromSession(-1)
  End Sub

  Protected Sub btnDeleteDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim btndeletedetail As LinkButton = CType(sender, LinkButton)
    Dim lblBankCode As HiddenField = CType(sender.Parent.FindControl("lblBankCode"), HiddenField)
    Dim lblLocationCode As HiddenField = CType(sender.Parent.FindControl("lblLocationCode"), HiddenField)
    Dim lblOrgStructCode As HiddenField = CType(sender.Parent.FindControl("lblOrgStructCode"), HiddenField)
    Dim objBankTokenEntityGroup As MasterBankTokenEntityGroup = New MasterBankTokenEntityGroup

    SaveDetails(False)
    objBankTokenEntityGroup.EntityDetail_List = Session("detail")
    If objBankTokenEntityGroup.EntityDetail_List Is Nothing Then
      objBankTokenEntityGroup.EntityDetail_List = New List(Of MasterBankTokenEntityGroup.EntityDetail)
    End If
    For intIndex As Integer = 0 To objBankTokenEntityGroup.EntityDetail_List.Count - 1
      If objBankTokenEntityGroup.EntityDetail_List(intIndex).Bank_Code = lblBankCode.Value And _
        objBankTokenEntityGroup.EntityDetail_List(intIndex).Location_Code = lblLocationCode.Value And _
        objBankTokenEntityGroup.EntityDetail_List(intIndex).OrgStruct_Code = lblOrgStructCode.Value Then

        If btndeletedetail.Text = Resources.Caption.ButtonDelete Then
          objBankTokenEntityGroup.EntityDetail_List.RemoveAt(intIndex)
        ElseIf btndeletedetail.Text = Resources.Caption.ButtonDeactivate Then
          objBankTokenEntityGroup.EntityDetail_List(intIndex).Status_Code = GeneralManager.GetStatusInactive
          objBankTokenEntityGroup.EntityDetail_List(intIndex).Status_Desc = Resources.Caption.Inactive
        ElseIf btndeletedetail.Text = Resources.Caption.ButtonReactivate Then
          objBankTokenEntityGroup.EntityDetail_List(intIndex).Status_Code = GeneralManager.GetStatusActive
          objBankTokenEntityGroup.EntityDetail_List(intIndex).Status_Desc = Resources.Caption.Active

        End If

        Exit For
      End If
    Next

    BindGridview(objBankTokenEntityGroup)

  End Sub

  Protected Sub lstBank_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstBank As DropDownList = CType(sender, DropDownList)
    Dim gvrRow As GridViewRow = CType(lstBank.NamingContainer, GridViewRow)
    Dim lblBankCode As HiddenField = CType(gvrRow.FindControl("lblBankCode"), HiddenField)
    Dim lblBankDesc As Label = CType(gvrRow.FindControl("lblBankDesc"), Label)

    lblBankCode.Value = lstBank.SelectedValue.ToString
    lblBankDesc.Text = lstBank.Text

    SaveDetails(False)
  End Sub

  Protected Sub lstLocation_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstLocation As DropDownList = CType(sender, DropDownList)
    Dim gvrRow As GridViewRow = CType(lstLocation.NamingContainer, GridViewRow)
    Dim lblLocationCode As HiddenField = CType(gvrRow.FindControl("lblLocationCode"), HiddenField)
    Dim lblLocationDesc As Label = CType(gvrRow.FindControl("lblLocationDesc"), Label)

    lblLocationCode.Value = lstLocation.SelectedValue.ToString
    lblLocationDesc.Text = lstLocation.Text

    SaveDetails(False)
  End Sub

  Protected Sub lstOrgStruct_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstOrgStruct As DropDownList = CType(sender, DropDownList)
    Dim gvrRow As GridViewRow = CType(lstOrgStruct.NamingContainer, GridViewRow)
    Dim lblOrgStructCode As HiddenField = CType(gvrRow.FindControl("lblOrgStructCode"), HiddenField)
    Dim lblOrgStructDesc As Label = CType(gvrRow.FindControl("lblOrgStructDesc"), Label)

    lblOrgStructCode.Value = lstOrgStruct.SelectedValue.ToString
    lblOrgStructDesc.Text = lstOrgStruct.Text

    SaveDetails(False)
  End Sub

  Private Sub GetDetailFromSession(ByRef i As Integer) 
    Dim objBankTokenEntityGroup As MasterBankTokenEntityGroup = New MasterBankTokenEntityGroup
    objBankTokenEntityGroup.EntityDetail_List = Session("detail")
    If objBankTokenEntityGroup.EntityDetail_List Is Nothing Then
      objBankTokenEntityGroup.EntityDetail_List = New List(Of MasterBankTokenEntityGroup.EntityDetail)
    End If
    If i < 0 Then
      AddNewRow(i, objBankTokenEntityGroup)
    Else : AddNewRow(objBankTokenEntityGroup.EntityDetail_List.Count, objBankTokenEntityGroup)
    End If

  End Sub

  Public Sub BindGridview(ByVal objDetails As MasterBankTokenEntityGroup)
    Dim gvw As GridView = frmMaster.FindControl("gvwDetail")
    Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)
    Session("detail") = objDetails.EntityDetail_List
    If objDetails.EntityDetail_List IsNot Nothing Then
      gvw.DataSource = objDetails.EntityDetail_List
      gvw.DataBind()

      If btnLockMode IsNot Nothing Then
        If btnLockMode.CommandArgument = "Edit" Then
          gvwDetail_RowDataBound(False)
          Exit Sub
        End If
      End If
      gvwDetail_RowDataBound(True)

    End If
  End Sub

  Private Sub AddNewRow(ByVal intListCount As Integer, ByVal objDetails As MasterBankTokenEntityGroup)
    If intListCount = -1 Then
      Dim objEntityDetailNew As MasterBankTokenEntityGroup.EntityDetail = New MasterBankTokenEntityGroup.EntityDetail
      objDetails.EntityDetail_List.Add(objEntityDetailNew)
    End If
    BindGridview(objDetails)
  End Sub

  Public Sub BindGridViewDB()
    Dim objMessage As MessageObject = Nothing
    Dim objDetails As MasterBankTokenEntityGroup = CType(frmMaster.DataItem(), MasterBankTokenEntityGroup)
    BindGridview(objDetails)
  End Sub

  Public Sub SaveDetails(Optional ByVal saveDB As Boolean = True)
    Dim objDetails As MasterBankTokenEntityGroup = New MasterBankTokenEntityGroup
    Dim objDetailsAdded As MasterBankTokenEntityGroup = New MasterBankTokenEntityGroup
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0
    Dim isValid As Boolean
    Dim gvwDetail As GridView = frmMaster.FindControl("gvwDetail")
    Dim grw As GridViewRow

    Dim objEntityDetail_List As MasterBankTokenEntityGroup.EntityDetail
    Dim objMessage As MessageObject = Nothing
     
    For intRow As Integer = 0 To gvwDetail.Rows.Count - 1
      Dim lstBankTokenDept As DropDownList = CType(gvwDetail.Rows(intRow).Cells(0).FindControl("lstBankTokenDept"), DropDownList)
      grw = gvwDetail.Rows(intRow)
      Dim btnDeleteDetail As LinkButton = CType(grw.FindControl("btnDeleteDetail"), LinkButton)
      Dim lblGroupDetailRefNo As Label = CType(grw.FindControl("lblGroupDetailRefNo"), Label)
      Dim lblStatusCode As HiddenField = CType(grw.FindControl("lblStatusCode"), HiddenField)
      Dim lblStatusDesc As Label = CType(grw.FindControl("lblStatusDesc"), Label)
      Dim lblBankCode As HiddenField = CType(grw.FindControl("lblBankCode"), HiddenField)
      Dim lblBankDesc As Label = CType(grw.FindControl("lblBankDesc"), Label)
      Dim lstBank As DropDownList = CType(grw.FindControl("lstBank"), DropDownList)
      Dim lblLocationCode As HiddenField = CType(grw.FindControl("lblLocationCode"), HiddenField)
      Dim lblLocationDesc As Label = CType(grw.FindControl("lblLocationDesc"), Label)
      Dim lstLocation As DropDownList = CType(grw.FindControl("lstLocation"), DropDownList)
      Dim lblOrgStructCode As HiddenField = CType(grw.FindControl("lblOrgStructCode"), HiddenField)
      Dim lblOrgStructDesc As Label = CType(grw.FindControl("lblOrgStructDesc"), Label)
      Dim lstOrgStruct As DropDownList = CType(grw.FindControl("lstOrgStruct"), DropDownList)

      isValid = True
      If lstBank.SelectedValue = "" And _
        lstLocation.SelectedValue = "" And _
          lstOrgStruct.SelectedValue = "" Then
        isValid = False
      End If


      If isValid And objDetailsAdded.EntityDetail_List IsNot Nothing Then
        For Each objEntityDetail_List In objDetailsAdded.EntityDetail_List
          If objEntityDetail_List.Bank_Code = lstBank.SelectedValue And _
            objEntityDetail_List.Location_Code = lstLocation.SelectedValue And _
            objEntityDetail_List.OrgStruct_Code = lstOrgStruct.SelectedValue Then
            isValid = False
            Exit For
          End If
        Next
      End If
      If Not isValid Then Continue For

      objEntityDetail_List = New MasterBankTokenEntityGroup.EntityDetail

      If lstBank.Visible Then
        objEntityDetail_List.GroupDetail_SysNo = lblGroupDetailRefNo.Text
        objEntityDetail_List.Bank_Code = lstBank.SelectedValue
        objEntityDetail_List.Bank_Desc = lstBank.Text
        objEntityDetail_List.Location_Code = lstLocation.SelectedValue
        objEntityDetail_List.Location_Desc = lstLocation.Text
        objEntityDetail_List.OrgStruct_Code = lstOrgStruct.SelectedValue
        objEntityDetail_List.OrgStruct_Desc = lstOrgStruct.Text
        objEntityDetail_List.Status_Code = lblStatusCode.Value
        objEntityDetail_List.Status_Desc = lblStatusDesc.Text
      Else
        objEntityDetail_List.GroupDetail_SysNo = lblGroupDetailRefNo.Text
        objEntityDetail_List.Bank_Code = lblBankCode.Value
        objEntityDetail_List.Bank_Desc = lblBankDesc.Text
        objEntityDetail_List.Location_Code = lblLocationCode.Value
        objEntityDetail_List.Location_Desc = lblLocationDesc.Text
        objEntityDetail_List.OrgStruct_Code = lblOrgStructCode.Value
        objEntityDetail_List.OrgStruct_Desc = lblOrgStructDesc.Text
        objEntityDetail_List.Status_Code = lblStatusCode.Value
        objEntityDetail_List.Status_Desc = lblStatusDesc.Text
      End If

      'If saveDB Then
      '  objMessage = MasterBankTokenEntityGroupManager.InsertUpdateMasterBankTokenDept(objBankTokenDept)

      '  If (objMessage.MsgCode = "") Then '--- Check For Error      
      '    intSuccess = intSuccess + 1
      '  Else
      '    intFail = intFail + 1
      '  End If
      'End If

      objDetailsAdded.EntityDetail_List.Add(objEntityDetail_List)

    Next

    BindGridview(objDetailsAdded)
    'End If
    'If saveDB Then
    '  If (intFail = 0) Then '--- Check For Error  
    '    BindGridViewDB()
    '    gvwDetail_RowDataBound(False)
    '    Call SetEnableLockUnlockButton(False)
    '  Else
    '    Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    '  End If
    'End If
  End Sub

  Private Function CheckDuplicate(ByRef rLst As List(Of MasterBankTokenEntityGroup.EntityDetail)) As Boolean
    For i As Integer = 0 To rLst.Count - 1
      For j As Integer = i + 1 To rLst.Count - 1
        If i <> j AndAlso rLst(i).OrgStruct_Code.ToUpper() = rLst(j).OrgStruct_Code.ToUpper() Then
          Call ShowPopupMessage(Resources.Message.MasterBankTokenEntityDetailEntityDuplicate, "I")
          Return False
        End If
      Next
    Next

    Return True
  End Function

  Protected Sub gvwDetail_RowDataBound(ByVal rblnLockMode As Boolean)
    Dim gvw As GridView = frmMaster.FindControl("gvwDetail")
    Dim grw As GridViewRow
    Dim blnLockMode As Boolean = rblnLockMode

    'detail 
    For intRow = 0 To gvw.Rows.Count - 1
      grw = gvw.Rows(intRow)

      Dim btnDeleteDetail As LinkButton = CType(grw.FindControl("btnDeleteDetail"), LinkButton)
      Dim lblGroupDetailRefNo As Label = CType(grw.FindControl("lblGroupDetailRefNo"), Label)
      Dim lblStatusCode As HiddenField = CType(grw.FindControl("lblStatusCode"), HiddenField)
      Dim lblStatusDesc As Label = CType(grw.FindControl("lblStatusDesc"), Label)
      Dim lblBankCode As HiddenField = CType(grw.FindControl("lblBankCode"), HiddenField)
      Dim lblBankDesc As Label = CType(grw.FindControl("lblBankDesc"), Label)
      Dim lstBank As DropDownList = CType(grw.FindControl("lstBank"), DropDownList)
      Dim lblLocationCode As HiddenField = CType(grw.FindControl("lblLocationCode"), HiddenField)
      Dim lblLocationDesc As Label = CType(grw.FindControl("lblLocationDesc"), Label)
      Dim lstLocation As DropDownList = CType(grw.FindControl("lstLocation"), DropDownList)
      Dim lblOrgStructCode As HiddenField = CType(grw.FindControl("lblOrgStructCode"), HiddenField)
      Dim lblOrgStructDesc As Label = CType(grw.FindControl("lblOrgStructDesc"), Label)
      Dim lstOrgStruct As DropDownList = CType(grw.FindControl("lstOrgStruct"), DropDownList)

      If rblnLockMode Then
        If GeneralManager.AllowEditMasterBankTokenGroupDetail Then
          blnLockMode = rblnLockMode
          btnDeleteDetail.Visible = rblnLockMode
        Else 
          If MasterBankTokenEntityGroupManager.CheckGroupDetailInUsed(lblGroupDetailRefNo.Text, New MessageObject) Then
            blnLockMode = Not rblnLockMode
            btnDeleteDetail.Visible = blnLockMode
          Else
            blnLockMode = rblnLockMode
            btnDeleteDetail.Visible = rblnLockMode
          End If
        End If
      Else
        blnLockMode = rblnLockMode
        btnDeleteDetail.Visible = rblnLockMode
      End If

      If String.IsNullOrEmpty(lblGroupDetailRefNo.Text) Then
        lblStatusCode.Value = GeneralManager.GetStatusActive
        lblStatusDesc.Text = Resources.Caption.Active
        btnDeleteDetail.Text = Resources.Caption.ButtonDelete
      Else
        If lblStatusCode.Value = GeneralManager.GetStatusActive Then
          btnDeleteDetail.Text = Resources.Caption.ButtonDeactivate
        ElseIf lblStatusCode.Value = GeneralManager.GetStatusInactive Then
          btnDeleteDetail.Text = Resources.Caption.ButtonReactivate
        End If
      End If

      lblBankDesc.Visible = Not blnLockMode
      lstBank.Visible = blnLockMode
      If lstBank.Visible Then lstBank.SelectedValue = lblBankCode.Value

      lblLocationDesc.Visible = Not blnLockMode
      lstLocation.Visible = blnLockMode
      If lstLocation.Visible Then lstLocation.SelectedValue = lblLocationCode.Value

      lblOrgStructDesc.Visible = Not blnLockMode
      lstOrgStruct.Visible = blnLockMode
      If lstOrgStruct.Visible Then lstOrgStruct.SelectedValue = lblOrgStructCode.Value

    Next


  End Sub

#End Region

#Region "Other Events"

  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lst As DropDownList = CType(sender, DropDownList)

    If frmMaster.CurrentMode = FormViewMode.Edit Or lst.ID = "lstEntity" Then
      Dim txt As HiddenField = CType(lst.Parent.FindControl("txt" & lst.ID), HiddenField)
      If txt Is Nothing Then
        GeneralManager.AddBlankDropDown(lst, lst.SelectedValue)
      Else
        Try
          GeneralManager.AddBlankDropDown(lst, txt.Value)
        Catch ex As Exception
          Dim strDesc As String = String.Empty
          If lst.ID = "lstLocation" Then strDesc = MasterManager.GetMaster(txt.Value, "MASTERBANKTOKENLOCATION", Nothing).Description
          If lst.ID = "lstBank" Then strDesc = MasterManager.GetMaster(txt.Value, "MASTERBANKTOKENBANK", Nothing).Description
          If lst.ID = "lstStatus" Then strDesc = MasterManager.GetMaster(txt.Value, "SYSMASTERSTATUS", Nothing).Description
          lst.Items.Add(New ListItem(strDesc, txt.Value))
          lst.SelectedIndex = lst.Items.Count - 1
        End Try
      End If
    Else
      GeneralManager.AddBlankDropDown(lst, String.Empty)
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
    Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)
    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID, txtCode.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID
      Dim strRecordID As String = txtCode.Value


      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, strSessionID, strRecordID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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
      Dim txtCode As HiddenField = CType(frmMaster.FindControl("txtCode"), HiddenField)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID, txtCode.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)
    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MBTG002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MBTG003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeButton()

    Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)

    If (UserManager.GetIsRestrictedAccess("MBTG007", True)) Then
      btnLockMode.Visible = False
      btnLockMode.CssClass = "cssButtonDisabledMid"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveButton()

    Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)

    If (UserManager.GetIsRestrictedAccess("MBTG005", True)) Then
      btnSave.Visible = False
      btnSave.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)

    If (UserManager.GetIsRestrictedAccess("MBTG004", True)) Or (UserManager.GetIsRestrictedAccess("MBTG005", True)) Then
      btnSaveNew.Visible = False
      btnSaveNew.CssClass = "cssButtonMidDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteButton()

    Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)

    If (UserManager.GetIsRestrictedAccess("MBTG006", True)) Then
      btnDelete.Visible = False
      btnDelete.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewButton()

    Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)

    If (UserManager.GetIsRestrictedAccess("MBTG004", True)) Then
      btnAddNew.Visible = False
      btnAddNew.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditButton()

    Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)

    If (UserManager.GetIsRestrictedAccess("MBTG008", True)) Then
      btnAudit.Visible = False
      btnAudit.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintButton()

    Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)

    If (UserManager.GetIsRestrictedAccess("MBTG009", True)) Then
      btnPrint.Visible = False
      btnPrint.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DetailScreen()

    frmMaster.FindControl("gvwDetail").Visible = Not (UserManager.GetIsRestrictedAccess("MBTD001", True))

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewDetailButton()

    frmMaster.FindControl("btnDetailAddNew").Visible = Not (UserManager.GetIsRestrictedAccess("MBTD001", True)) And Not (UserManager.GetIsRestrictedAccess("MBTD002", True))

  End Sub

#End Region


End Class

