Imports System.IO
Imports System.Data
Imports System.Collections.Generic
Partial Class StandardUserGroup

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
            Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
            txtSourceTable.Value = "MASTERUSERGROUP"
            frmMaster.DataBind()

          Else
            GeneralManager.RedirectToErrorPage()
          End If
        Else
          frmMaster.DefaultMode = FormViewMode.Insert
          Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
          txtSourceTable.Value = "MASTERUSERGROUP"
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
    Dim strSourceTable As String = "MASTERUSERGROUP"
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

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmMaster.FindControl("lblPageTitle"), Label)
      Dim lblCode As Label = CType(frmMaster.FindControl("lblCode"), Label)
      Dim lblDescription As Label = CType(frmMaster.FindControl("lblDescription"), Label)
      Dim lblDescriptionLocal As Label = CType(frmMaster.FindControl("lblDescriptionLocal"), Label)
      Dim btnSaveMaster As Button = CType(frmMaster.FindControl("btnSaveMaster"), Button)
      Dim btnSaveNewMaster As Button = CType(frmMaster.FindControl("btnSaveNewMaster"), Button)
      Dim btnCloseMaster As Button = CType(frmMaster.FindControl("btnCloseMaster"), Button)
      Dim rfvDescription As RequiredFieldValidator = CType(frmMaster.FindControl("rfvDescription"), RequiredFieldValidator)
      Dim lblStatus As Label = CType(frmMaster.FindControl("lblStatus"), Label)
      Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)

      '--- Set Language
      lblCode.Text = Resources.Caption.Code
      lblDescription.Text = Resources.Caption.Description
      lblDescriptionLocal.Text = Resources.Caption.DescriptionLocal
      lblStatus.Text = Resources.Caption.Status
      btnSaveMaster.Text = Resources.Caption.ButtonSave
      btnSaveNewMaster.Text = Resources.Caption.ButtonSaveNew
      btnCloseMaster.Text = Resources.Caption.ButtonClose
      rfvDescription.ErrorMessage = Resources.Message.DescriptionRequired
      lblPageTitle.Text = Resources.Caption.ResourceManager.GetString(MasterManager.GetMasterObjectProperty(txtSourceTable.Value).Screen_Entry)

      If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteMasterConfirmation As Literal = CType(frmMaster.FindControl("litDeleteMasterConfirmation"), Literal)
        Dim btnDeleteMaster As Button = CType(frmMaster.FindControl("btnDeleteMaster"), Button)
        Dim btnAddNewMaster As Button = CType(frmMaster.FindControl("btnAddNewMaster"), Button)
        Dim btnDeleteMasterOK As Button = CType(frmMaster.FindControl("btnDeleteMasterOK"), Button)
        Dim btnDeleteMasterCancel As Button = CType(frmMaster.FindControl("btnDeleteMasterCancel"), Button)
        Dim btnAuditMaster As Button = CType(frmMaster.FindControl("btnAuditMaster"), Button)
        Dim btnPrintMaster As Button = CType(frmMaster.FindControl("btnPrintMaster"), Button)
        Dim rfvSequence As RequiredFieldValidator = CType(frmMaster.FindControl("rfvSequence"), RequiredFieldValidator)
        Dim rvdSequence As RangeValidator = CType(frmMaster.FindControl("rvdSequence"), RangeValidator)
        Dim lblSequence As Label = CType(frmMaster.FindControl("lblSequence"), Label)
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
      Call CheckRestriction_EditMode_DeleteMasterButton()
      Call CheckRestriction_EditMode_SaveMasterButton()
      Call CheckRestriction_EditMode_SaveNewMasterButton()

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

    If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT
      If Not IsPostBack Then
        LoadTree()
        Dim treMenu As TreeView = CType(frmMaster.FindControl("treMenu"), TreeView)
        Dim btnCheck As Button = CType(frmMaster.FindControl("btnCheck"), Button)
        treMenu.Attributes.Add("onclick", String.Format("document.getElementById('{0}').click();", btnCheck.ClientID))

        'RestoreTreeView(treMenu, Me.GetType.ToString())

      End If
      Dim ctrUserBrowse As UserListBrowse = CType(frmMaster.FindControl("ctrUserBrowse"), UserListBrowse)
      ctrUserBrowse.UserGroup_ID = Request.QueryString("id")

    Else '--- NEW

      '--- Control Declarations
      Dim revCode As RegularExpressionValidator = CType(frmMaster.FindControl("revCode"), RegularExpressionValidator)

      '--- Set expression
      revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

    End If

    '--- Collect all access control accessed by user then set to session
    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim lstAccessObjects As List(Of String) = AccessControlObjectManager.GetControlObjectListByUserGroup(txtCode.Text, "G", GeneralManager.GetYesCode, New MessageObject)
    ViewState("AccessControls") = lstAccessObjects

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Protected Sub frmMaster_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmMaster.ItemInserting

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmMaster.FindControl("lstStatusCode"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.Values("Action") = "INSERT"
    e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
    e.Values("Group_Status") = lstStatusCode.SelectedValue

  End Sub

  Protected Sub frmMaster_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmMaster.ItemUpdating

    Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
    Dim lstStatusCode As DropDownList = CType(frmMaster.FindControl("lstStatusCode"), DropDownList)

    txtSaveNew.Value = e.CommandArgument

    e.NewValues("Action") = "UPDATE"
    e.NewValues("Status") = lstStatusCode.SelectedValue

   
    Dim objUser As User = New User
    Dim objMessage As MessageObject = Nothing
    objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
    objUser.UserGroup_ID = e.NewValues("Code")
    objUser.UserGroup_Type = "G"
    objMessage = UserManager.DeleteUserAccessControl(objUser)
    If objMessage.MsgCode = "" Then
      'Dim treMenu As TreeView = CType(frmMaster.FindControl("treMenu"), TreeView)
      'SaveTreeNode(treMenu.Nodes)

      Dim lstAccessObjects As List(Of String) = CType(ViewState("AccessControls"), List(Of String))
      If lstAccessObjects Is Nothing = False Then
        SaveTree(lstAccessObjects)
      End If

    Else
      e.Cancel = True
      If (objMessage.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      End If
    End If

  End Sub

  Private Sub SaveTree(ByVal rLstAccessControls As List(Of String))

    '--- Loop through all checked from ViewState then save to DB
    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim txtActiveFrom As TextBox = CType(frmMaster.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmMaster.FindControl("txtActiveUntil"), TextBox)
    For Each strAccessControl In rLstAccessControls
      Dim objUser As User = New User
      objUser.Action = "INSERT"
      objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      objUser.UserGroup_ID = txtCode.Text
      objUser.UserGroup_Type = "G"
      objUser.Object_ID = strAccessControl
      objUser.Access_Value = GeneralManager.GetYesCode
      objUser.Status = GeneralManager.GetStatusActive
      objUser.Active_From = txtActiveFrom.Text
      objUser.Active_Until = txtActiveUntil.Text

      UserManager.InsertUpdateAccessControl(objUser)
    Next

  End Sub

  Protected Sub frmMaster_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmMaster.ItemDeleting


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

      '--- Delete user access
      Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
      Dim objMessage As MessageObject = New MessageObject()
      Dim objUser As User = New User
      objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      objUser.UserGroup_ID = txtCode.Text
      objUser.UserGroup_Type = "G"
      objMessage = UserManager.DeleteUserAccessControl(objUser)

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
    Response.Redirect("UserGroupAccessControlEntry.aspx?t=MASTERUSERGROUP")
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

    'Response.Redirect("MasterAudit.aspx?id=" & txtCode.Text & "&t=" & txtSourceTable.Value)
    Response.Redirect("UserGroupAccessControlAudit.aspx?id=" & txtCode.Text & "&t=" & txtSourceTable.Value)

  End Sub

  Protected Sub btnPrintMaster_Click()

    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub SetObjectProperty(ByVal rStrSourceTable As String)

   
  End Sub

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("UserGroupAccessControlBrowse.aspx")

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

    btnSaveMaster.Enabled = rBlnValue
    btnSaveNewMaster.Enabled = rBlnValue
    btnDeleteMaster.Enabled = rBlnValue
    btnAddNewMaster.Enabled = Not rBlnValue
    btnAuditMaster.Enabled = Not rBlnValue
    btnPrintMaster.Enabled = Not rBlnValue
    btnCloseMaster.Enabled = Not rBlnValue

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
    Else
      btnLockModeMaster.CommandArgument = "Edit"
      btnLockModeMaster.Text = Resources.Caption.EditMode
    End If

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

#Region "Other Events"

  Protected Sub dtsMasterCommon_DropDownCodeList_Selecting(ByVal sender As Object, ByVal e As ObjectDataSourceSelectingEventArgs) Handles dtsMasterCommon_DropDownCodeList.Selecting

    Dim strSourceTable As String = "MASTERUSERGROUP"
    Dim objMaster = MasterManager.GetMasterObjectProperty(strSourceTable)
    Dim lstCommon_DropDownCode As DropDownList = CType(frmMaster.FindControl("lstCommon_DropDownCode"), DropDownList)

    If (objMaster.Common1_DropDown_Code_Flag <> "Y") Then
      e.Cancel = True
    Else
      e.InputParameters("rStrSourceTable") = objMaster.Common1_DropDown_Code_Table
    End If

  End Sub

 

  Protected Sub treMenu_OnTreeNodePopulate(ByVal source As Object, ByVal e As TreeNodeEventArgs)
    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    If Not Page.IsPostBack Then
      Dim objMessage As MessageObject = Nothing
      If e.Node.Depth = 0 Then
        AccessControlObjectManager.GetPopulateControlObjects(e.Node, txtCode.Text, "G", objMessage)
      ElseIf e.Node.Depth = 1 Then
        AccessControlObjectManager.GetPopulateHeaderControlObjects(e.Node, txtCode.Text, "G", objMessage)
      ElseIf e.Node.Depth = 2 Then
        AccessControlObjectManager.GetPopulateDetailControlObjects(e.Node, txtCode.Text, "G", objMessage)
      End If
    End If
  End Sub

  Protected Sub treMenu_OnLoad(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim treMenu As TreeView = CType(frmMaster.FindControl("treMenu"), TreeView)
    treMenu.ExpandDepth = 0

  End Sub

  Private Sub LoadTree()

    Dim treMenu As TreeView = CType(frmMaster.FindControl("treMenu"), TreeView)
    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim txtActiveFrom As TextBox = CType(frmMaster.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmMaster.FindControl("txtActiveUntil"), TextBox)
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = AccessControlObjectManager.GetAccessDateDetails(txtCode.Text, "G", objMessage)

    If Not objUser Is Nothing Then
      txtActiveFrom.Text = objUser.Active_From
      txtActiveUntil.Text = objUser.Active_Until
    End If
    If Not Page.IsPostBack Then
      AccessControlObjectManager.GetPopulateParentControlObjects(treMenu, txtCode.Text, "G", objMessage)

    End If
    'treMenu.ExpandDepth = "0"

  End Sub

  Protected Sub treMenu_OnTreeNodeExpanded(ByVal sender As Object, ByVal e As TreeNodeEventArgs)

    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim objMessage As MessageObject = Nothing

    If e.Node.Parent Is Nothing Then
      e.Node.ChildNodes.Clear()

      If e.Node.Depth = 0 Then
        AccessControlObjectManager.GetPopulateControlObjects(e.Node, txtCode.Text, "G", objMessage)
      ElseIf e.Node.Depth = 1 Then
        AccessControlObjectManager.GetPopulateHeaderControlObjects(e.Node, txtCode.Text, "G", objMessage)
      ElseIf e.Node.Depth = 2 Then
        AccessControlObjectManager.GetPopulateDetailControlObjects(e.Node, txtCode.Text, "G", objMessage)
      End If

    Else
      Dim strNodeValue As String = e.Node.Value
      Dim strNodeText As String = e.Node.Text

      For Each node As TreeNode In e.Node.Parent.ChildNodes
        If node.Value = strNodeValue Then

          If e.Node.Depth = 0 Then
            AccessControlObjectManager.GetPopulateControlObjects(e.Node, txtCode.Text, "G", objMessage)
          ElseIf e.Node.Depth = 1 Then
            AccessControlObjectManager.GetPopulateHeaderControlObjects(e.Node, txtCode.Text, "G", objMessage)
          ElseIf e.Node.Depth = 2 Then
            AccessControlObjectManager.GetPopulateDetailControlObjects(e.Node, txtCode.Text, "G", objMessage)
          End If

        Else
          node.Collapse()
        End If
      Next
    End If

    '--- Retain Checkbox state when opening node
    Dim lstAccessObjects As List(Of String) = CType(ViewState("AccessControls"), List(Of String))
    If lstAccessObjects Is Nothing Then
      lstAccessObjects = New List(Of String)
    End If

    '--- Parent Node
    e.Node.Checked = IIf(lstAccessObjects.Contains(e.Node.Value), True, False)

    '--- Child Nodes
    For Each childNode As TreeNode In e.Node.ChildNodes
      childNode.Checked = IIf(lstAccessObjects.Contains(childNode.Value), True, False)
    Next

  End Sub

  Protected Sub treMenu_OnTreeNodeCollapsed(ByVal sender As Object, ByVal e As TreeNodeEventArgs)

  End Sub

  Protected Sub treMenu_OnTreeNodeCheckChanged(ByVal sender As Object, ByVal e As TreeNodeEventArgs)

    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
    Dim lstAccessObjects As List(Of String) = CType(ViewState("AccessControls"), List(Of String))
    If lstAccessObjects Is Nothing Then
      lstAccessObjects = New List(Of String)
    End If

    '--- Update ViewState list
    If e.Node.Checked Then
      If lstAccessObjects.Contains(e.Node.Value) = False Then
        lstAccessObjects.Add(e.Node.Value)
      End If
    Else
      If lstAccessObjects.Count > 0 Then
        lstAccessObjects.Remove(e.Node.Value)
      End If
    End If

    '--- update child nodes also
    Call GetVisibleDescendants(e.Node, lstAccessObjects, e.Node.Checked)
    Call GetInvisibleDescendants(e.Node.Value, e.Node.Depth, lstAccessObjects, e.Node.Checked)

    Dim lstNodes As TreeNodeCollection = e.Node.ChildNodes
    If e.Node.ChildNodes.Count > 0 Then
      'If e.Node.Checked = False Then
      '  SetTreeCheckBox(e.Node.ChildNodes, e.Node.Checked)
      'Else
      '  'For Each treNode As TreeNode In lstNodes
      '  '  treNode.ShowCheckBox = True
      '  '  treNode.Checked = True
      '  'Next
      '  SetTreeCheckBox(e.Node.ChildNodes, e.Node.Checked)
      'End If

      SetTreeCheckBox(e.Node.ChildNodes, e.Node.Checked)

    End If

    ViewState("AccessControls") = lstAccessObjects

  End Sub

  Private Sub SetTreeCheckBox(ByVal rLstNodes As TreeNodeCollection, ByVal rBlnChecked As Boolean)
    For Each treNode As TreeNode In rLstNodes
      treNode.Checked = rBlnChecked
      treNode.ShowCheckBox = rBlnChecked
      If treNode.ChildNodes.Count > 0 Then
        SetTreeCheckBox(treNode.ChildNodes, treNode.Checked)
      End If
    Next
  End Sub

  Protected Sub treMenu_OnUnload()

  End Sub

  Private intRestoreTreeViewIndex As Integer

  Protected Sub txtActiveFrom_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim txtActiveFrom As TextBox = CType(frmMaster.FindControl("txtActiveFrom"), TextBox)
    Dim cvActiveFrom As CustomValidator = CType(frmMaster.FindControl("cvActiveFrom"), CustomValidator)
    If IsDate(txtActiveFrom.Text) Then
      txtActiveFrom.Text = Format(Convert.ToDateTime(txtActiveFrom.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    Else
      cvActiveFrom.ErrorMessage = Resources.Message.InvalidDate
    End If

  End Sub

  Protected Sub txtActiveUntil_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim txtActiveUntil As TextBox = CType(frmMaster.FindControl("txtActiveUntil"), TextBox)
    Dim cvActiveUntil As CustomValidator = CType(frmMaster.FindControl("cvActiveUntil"), CustomValidator)
    If IsDate(txtActiveUntil.Text) Then
      txtActiveUntil.Text = Format(Convert.ToDateTime(txtActiveUntil.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    Else
      cvActiveUntil.ErrorMessage = Resources.Message.InvalidDate
    End If

  End Sub

  Protected Sub cvDateSequence_ServerValidate(ByVal source As Object, ByVal args As System.Web.UI.WebControls.ServerValidateEventArgs)

    Dim txtActiveFrom As TextBox = CType(frmMaster.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmMaster.FindControl("txtActiveUntil"), TextBox)
    Dim dtActiveFrom As DateTime
    Dim dtActiveUntil As DateTime
    If txtActiveFrom.Text IsNot String.Empty And txtActiveUntil.Text IsNot String.Empty Then

      Try
        Dim objCultureInfo As New System.Globalization.CultureInfo(GeneralManager.GetCultureCode)
        dtActiveFrom = Convert.ToDateTime(txtActiveFrom.Text, objCultureInfo)
        dtActiveUntil = Convert.ToDateTime(txtActiveUntil.Text, objCultureInfo)

        If dtActiveUntil < dtActiveFrom Then
          args.IsValid = False
        Else
          args.IsValid = True
        End If
      Catch ex As Exception
        args.IsValid = False
      End Try
    Else
      args.IsValid = True
    End If

  End Sub

  Protected Sub cvDate_ServerValidate(ByVal source As Object, ByVal args As System.Web.UI.WebControls.ServerValidateEventArgs)

    Dim cv As CustomValidator = CType(source, CustomValidator)
    Dim txtDate As TextBox = CType(frmMaster.FindControl(cv.ControlToValidate), TextBox)

    If txtDate IsNot Nothing Then
      If IsDate(txtDate.Text) Then
        Dim dtEffectiveDate As DateTime
        Try
          ' "en-NZ" treat 09/02/2012 as 9 February 2012
          ' "zh-CN" treat 09/02/2012 as 2 September 2012
          Dim objCultureInfo As New System.Globalization.CultureInfo(GeneralManager.GetCultureCode)
          dtEffectiveDate = Convert.ToDateTime(txtDate.Text, objCultureInfo)
          txtDate.Text = dtEffectiveDate.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
          args.IsValid = True

        Catch ex As Exception
          args.IsValid = False
        End Try

      Else
        ' text input is not date
        args.IsValid = IsDate(txtDate.Text)
      End If
    Else
      args.IsValid = True
    End If

  End Sub

  Private Sub GetVisibleDescendants(ByVal rParentNode As TreeNode, ByVal rLstAccessControls As List(Of String), ByVal rBlnChecked As Boolean)

    For Each childNode As TreeNode In rParentNode.ChildNodes

      If rBlnChecked Then
        If rLstAccessControls.Contains(childNode.Value) = False Then
          rLstAccessControls.Add(childNode.Value)
        End If

      Else
        If rLstAccessControls.Contains(childNode.Value) Then
          rLstAccessControls.Remove(childNode.Value)
        End If

      End If

      Call GetVisibleDescendants(childNode, rLstAccessControls, rBlnChecked)
    Next

  End Sub

  Private Sub GetInvisibleDescendants(ByVal rStrNodeValue As String, ByVal rStrNodeDepth As Integer, ByVal rLstAccessControls As List(Of String), ByVal rBlnChecked As Boolean)

    Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)

    Dim lstUser As List(Of User) = New List(Of User)
    If rStrNodeDepth = 0 Then
      lstUser = AccessControlObjectManager.GetControlObjectList("", "", rStrNodeValue, GeneralManager.GetStatusActive, txtCode.Text, "G", New MessageObject)
    ElseIf rStrNodeDepth = 1 Then
      lstUser = AccessControlObjectManager.GetHeaderControlObjectList(txtCode.Text, "G", rStrNodeValue, GeneralManager.GetStatusActive, "", New MessageObject)
    ElseIf rStrNodeDepth = 2 Then
      lstUser = AccessControlObjectManager.GetDetailControlObjectList(txtCode.Text, "G", rStrNodeValue, GeneralManager.GetStatusActive, "", New MessageObject)
    End If

    If rBlnChecked Then
      '--- get inner children not visible in nodes
      For Each objUser As User In lstUser
        If rLstAccessControls.Contains(objUser.Object_ID) = False Then
          rLstAccessControls.Add(objUser.Object_ID)
        End If

        Call GetInvisibleDescendants(objUser.Object_ID, rStrNodeDepth + 1, rLstAccessControls, rBlnChecked)
      Next

    Else
      '--- get inner children not visible in nodes
      For Each objUser As User In lstUser
        If rLstAccessControls.Contains(objUser.Object_ID) Then
          rLstAccessControls.Remove(objUser.Object_ID)
        End If

        Call GetInvisibleDescendants(objUser.Object_ID, rStrNodeDepth + 1, rLstAccessControls, rBlnChecked)
      Next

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
    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, "MASTERUSERGROUP", txtCode.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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

      Dim strSessionID As String = "MASTERUSERGROUP"
      Dim strRecordID As String = txtCode.Text


      objLocking = StandardLockingManager.GetLocking(Request.QueryString("t"), strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, "MASTERUSERGROUP", txtCode.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, "MASTERUSERGROUP", txtCode.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    'Call UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ScreenEntryInsert, False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    'Call UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ScreenEntryEdit, False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeMasterButton()

    'Dim btnLockModeMaster As Button = CType(frmMaster.FindControl("btnLockModeMaster"), Button)

    'If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonLockMode, True)) Then
    '  btnLockModeMaster.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveMasterButton()

    'Dim btnSaveMaster As Button = CType(frmMaster.FindControl("btnSaveMaster"), Button)

    'If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonSave, True)) Then
    '  btnSaveMaster.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewMasterButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
    '-----------------------------------------------------------------------------------------

    'Dim btnSaveNewMaster As Button = CType(frmMaster.FindControl("btnSaveNewMaster"), Button)

    'If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonAddNew, True)) Or (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonSave, True)) Then
    '  btnSaveNewMaster.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteMasterButton()

    'Dim btnDeleteMaster As Button = CType(frmMaster.FindControl("btnDeleteMaster"), Button)

    'If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonDelete, True)) Then
    '  btnDeleteMaster.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewMasterButton()

    'Dim btnAddNewMaster As Button = CType(frmMaster.FindControl("btnAddNewMaster"), Button)

    'If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonAddNew, True)) Then
    '  btnAddNewMaster.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditMasterButton()

    'Dim btnAuditMaster As Button = CType(frmMaster.FindControl("btnAuditMaster"), Button)

    'If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonAudit, True)) Then
    '  btnAuditMaster.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintMasterButton()

    'Dim btnPrintMaster As Button = CType(frmMaster.FindControl("btnPrintMaster"), Button)

    'If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonPrint, True)) Then
    '  btnPrintMaster.Visible = False
    'End If

  End Sub

#End Region


End Class

