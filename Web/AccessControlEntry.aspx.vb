Imports System.IO
Imports System.Data
Imports System.Collections.Generic
Imports System.Linq

Partial Class AccessControlEntry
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
            frmAccessControl.DefaultMode = FormViewMode.Edit
            frmAccessControl.DataBind()
          Else
            GeneralManager.RedirectToErrorPage()
          End If
        Else
          frmAccessControl.DefaultMode = FormViewMode.Insert
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
      If (frmAccessControl.DefaultMode = FormViewMode.Edit) And (frmAccessControl.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()

    '-----------------------------------------------------------------------------------------
    '---  1. This section loads init box.                                                  ---
    '-----------------------------------------------------------------------------------------

    If (frmAccessControl.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If

  End Sub

  Protected Sub frmAccessControl_DataBound() Handles frmAccessControl.DataBound

    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetObjectProperty()
    Call SetAuthorization()
    Call ExecutePageLoad()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmAccessControl.FindControl("lblPageTitle"), Label)
      Dim lblCode As Label = CType(frmAccessControl.FindControl("lblCode"), Label)
      Dim lblDescription As Label = CType(frmAccessControl.FindControl("lblDescription"), Label)
      Dim btnSaveAccessControl As Button = CType(frmAccessControl.FindControl("btnSaveAccessControl"), Button)
      Dim btnSaveNewAccessControl As Button = CType(frmAccessControl.FindControl("btnSaveNewAccessControl"), Button)
      Dim btnCloseAccessControl As Button = CType(frmAccessControl.FindControl("btnCloseAccessControl"), Button)
      
      '--- Set Language
      lblCode.Text = Resources.Caption.Code
      lblDescription.Text = Resources.Caption.Description

      btnSaveAccessControl.Text = Resources.Caption.ButtonSave
      btnSaveNewAccessControl.Text = Resources.Caption.ButtonSaveNew
      btnCloseAccessControl.Text = Resources.Caption.ButtonClose
      If Request.QueryString("t") = "G" Then
        lblPageTitle.Text = Resources.Caption.ScreenMasterUserGroupBrowse & " > " & Resources.Caption.ScreenMasterUserGroupEntry & " > " & Resources.Caption.ScreenAccessControlEntry
      Else
        lblPageTitle.Text = Resources.Caption.ScreenUserBrowse & " > " & Resources.Caption.ScreenUserEntry & " > " & Resources.Caption.ScreenAccessControlEntry
      End If

      If (frmAccessControl.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        '--- Control Declarations
        Dim litDeleteAccessControlConfirmation As Literal = CType(frmAccessControl.FindControl("litDeleteAccessControlConfirmation"), Literal)
        Dim btnDeleteAccessControl As Button = CType(frmAccessControl.FindControl("btnDeleteAccessControl"), Button)
        Dim btnAddNewAccessControl As Button = CType(frmAccessControl.FindControl("btnAddNewAccessControl"), Button)
        Dim btnDeleteAccessControlOK As Button = CType(frmAccessControl.FindControl("btnDeleteAccessControlOK"), Button)
        Dim btnDeleteAccessControlCancel As Button = CType(frmAccessControl.FindControl("btnDeleteAccessControlCancel"), Button)
        Dim btnAuditAccessControl As Button = CType(frmAccessControl.FindControl("btnAuditAccessControl"), Button)
        Dim btnPrintAccessControl As Button = CType(frmAccessControl.FindControl("btnPrintAccessControl"), Button)
        Dim lblDeleteAccessControlTitle As Label = CType(frmAccessControl.FindControl("lblDeleteAccessControlTitle"), Label)
        Dim lblType As Label = CType(frmAccessControl.FindControl("lblType"), Label)
        Dim lblActiveFrom As Label = CType(frmAccessControl.FindControl("lblActiveFrom"), Label)
        Dim lblActiveUntil As Label = CType(frmAccessControl.FindControl("lblActiveUntil"), Label)

        '--- Set Language
        lblType.Text = Resources.Caption.UserGroupType
        lblActiveFrom.Text = Resources.Caption.ActiveFrom
        lblActiveUntil.Text = Resources.Caption.ActiveUntil
        litDeleteAccessControlConfirmation.Text = Resources.Message.DeleteConfirmation
        btnDeleteAccessControl.Text = Resources.Caption.ButtonDelete
        btnAddNewAccessControl.Text = Resources.Caption.ButtonAddNew
        btnDeleteAccessControlOK.Text = Resources.Caption.ButtonDelete
        btnDeleteAccessControlCancel.Text = Resources.Caption.ButtonCancel
        btnAuditAccessControl.Text = Resources.Caption.ButtonAudit
        btnPrintAccessControl.Text = Resources.Caption.ButtonPrint
        lblDeleteAccessControlTitle.Text = Resources.Caption.Confirmation
        litDeleteAccessControlConfirmation.Text = Resources.Message.DeleteConfirmation
      Else '--- NEW

        '--- Control Declarations
        Dim rfvCode As RequiredFieldValidator = CType(frmAccessControl.FindControl("rfvCode"), RequiredFieldValidator)
        Dim revCode As RegularExpressionValidator = CType(frmAccessControl.FindControl("revCode"), RegularExpressionValidator)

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

    If (frmAccessControl.CurrentMode = FormViewMode.Edit) Then '--- EDIT
      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(False) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeAccessControlButton()
      Call CheckRestriction_EditMode_AddNewAccessControlButton()
      Call CheckRestriction_EditMode_AuditAccessControlButton()
      Call CheckRestriction_EditMode_PrintAccessControlButton()
      Call CheckRestriction_EditMode_DeleteAccessControlButton()
      Call CheckRestriction_EditMode_SaveAccessControlButton()
      Call CheckRestriction_EditMode_SaveNewAccessControlButton()
      If (blnEditMode) Then
        Call CheckLockedRecord()
      End If
    Else '--- NEW

      Call CheckRestriction_InsertMode_Screen()
      Call CheckRestriction_EditMode_SaveAccessControlButton()
      Call CheckRestriction_EditMode_SaveNewAccessControlButton()
      Call CheckLockedRecord()
    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
    Dim txtUserGroupTypeDesc As TextBox = CType(frmAccessControl.FindControl("txtUserGroupTypeDesc"), TextBox)
    Dim txtUserGroupName As TextBox = CType(frmAccessControl.FindControl("txtUserGroupName"), TextBox)
    Dim lstUserGroupType As DropDownList = CType(frmAccessControl.FindControl("lstUserGroupType"), DropDownList)
    If (frmAccessControl.CurrentMode = FormViewMode.Edit) Then '--- EDIT
      If Not IsPostBack Then
        'commented old tree
        'LoadTree()
        'Dim treMenu As TreeView = CType(frmAccessControl.FindControl("treMenu"), TreeView)
        'Dim btnCheck As Button = CType(frmAccessControl.FindControl("btnCheck"), Button)
        'treMenu.Attributes.Add("onclick", String.Format("document.getElementById('{0}').click();", btnCheck.ClientID))
        InitTree()

        'RestoreTreeView(treMenu, Me.GetType.ToString())
        Dim objMessage As MessageObject = New MessageObject

        If txtUserGroupID.Text = "" Then

          If Request.QueryString("t") = "G" Then
            Dim objUserGroup As Master
            objUserGroup = MasterManager.GetMaster(Request.QueryString("id"), "MASTERUSERGROUP", objMessage)
            If Not objUserGroup Is Nothing Then
              txtUserGroupID.Text = objUserGroup.Code
              txtUserGroupName.Text = objUserGroup.Description
            End If
          ElseIf Request.QueryString("t") = "U" Then
            Dim objUser As User
            objUser = UserManager.GetUser(Request.QueryString("id"), objMessage)
            If Not objUser Is Nothing Then
              txtUserGroupID.Text = objUser.User_ID
              txtUserGroupName.Text = objUser.User_Name
            End If
          End If
          txtUserGroupType.Value = Request.QueryString("t")
          If Not lstUserGroupType.Items.FindByValue(Request.QueryString("t")) Is Nothing Then
            txtUserGroupTypeDesc.Text = lstUserGroupType.Items.FindByValue(Request.QueryString("t")).Text
          End If
        End If

      End If

    Else '--- NEW

      '--- Control Declarations
      Dim revCode As RegularExpressionValidator = CType(frmAccessControl.FindControl("revCode"), RegularExpressionValidator)

      '--- Set expression
      revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

    End If

    '--- Collect all access control accessed by user then set to session

    'commented old tree
    'Dim lstAccessObjects As List(Of String) = AccessControlObjectManager.GetControlObjectListByUserGroup(txtUserGroupID.Text, txtUserGroupType.Value, GeneralManager.GetYesCode, New MessageObject)
    'ViewState("AccessControls") = lstAccessObjects

  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

 

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub dtsAccessControl_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsAccessControl.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseAccessControl_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewAccessControl_Click()
    Response.Redirect("AccessControlEntry.aspx?t=MASTERUSERGROUP")
  End Sub

  Protected Sub btnLockModeAccessControl_Click()

    Dim btnLockModeAccessControl As Button = CType(frmAccessControl.FindControl("btnLockModeAccessControl"), Button)

    If (btnLockModeAccessControl.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_AddNewAccessControlButton()
      Call CheckRestriction_EditMode_AuditAccessControlButton()
      Call CheckRestriction_EditMode_PrintAccessControlButton()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveAccessControlButton()
      Call CheckRestriction_EditMode_SaveNewAccessControlButton()
      Call CheckRestriction_EditMode_DeleteAccessControlButton()
    End If

  End Sub

  Protected Sub btnAuditAccessControl_Click()

    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)

    'Response.Redirect("MasterAudit.aspx?id=" & txtCode.Text & "&t=" & txtSourceTable.Value)


  End Sub

  Protected Sub btnPrintAccessControl_Click()
    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
    
  End Sub

  Protected Sub btnSaveAccessControl_Click()
    Dim objUser As User = New User
    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
    Dim objMessage As MessageObject = Nothing
    objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
    objUser.UserGroup_ID = txtUserGroupID.Text
    objUser.UserGroup_Type = txtUserGroupType.Value
    objMessage = UserManager.DeleteUserAccessControl(objUser)
    If objMessage.MsgCode = "" Then

      objMessage = SaveTree()

      'Dim lstAccessObjects As List(Of String) = CType(ViewState("AccessControls"), List(Of String))
      'If lstAccessObjects Is Nothing = False Then
      '  objMessage = SaveTree(lstAccessObjects)
      'End If
      If objMessage.MsgCode = "" Then
        If Request.QueryString("t") = "G" Then
          Response.Redirect("UserGroupAccessControlEntry.aspx?id=" & Request.QueryString("id") & "&t=MASTERUSERGROUP")
        Else
          Response.Redirect("UserEntry.aspx?id=" & Request.QueryString("id"))
        End If
      Else
        If (objMessage.MsgType = "W") Then '--- Duplication of Record
          Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        Else '--- Other Errors
          Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        End If
      End If
    Else
      If (objMessage.MsgType = "W") Then '--- Duplication of Record
        Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      End If
    End If
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub SetObjectProperty()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely.                      ---
    '-----------------------------------------------------------------------------------------


  End Sub

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------
    If Request.QueryString("t") = "G" Then
      Response.Redirect("UserGroupAccessControlEntry.aspx?id=" & Request.QueryString("id") & "&t=MASTERUSERGROUP")
    Else
      Response.Redirect("UserEntry.aspx?id=" & Request.QueryString("id"))
    End If



  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveAccessControl As Button = CType(frmAccessControl.FindControl("btnSaveAccessControl"), Button)
    Dim btnSaveNewAccessControl As Button = CType(frmAccessControl.FindControl("btnSaveNewAccessControl"), Button)
    Dim btnDeleteAccessControl As Button = CType(frmAccessControl.FindControl("btnDeleteAccessControl"), Button)
    Dim btnLockModeAccessControl As Button = CType(frmAccessControl.FindControl("btnLockModeAccessControl"), Button)
    Dim btnAddNewAccessControl As Button = CType(frmAccessControl.FindControl("btnAddNewAccessControl"), Button)
    Dim btnAuditAccessControl As Button = CType(frmAccessControl.FindControl("btnAuditAccessControl"), Button)
    Dim btnPrintAccessControl As Button = CType(frmAccessControl.FindControl("btnPrintAccessControl"), Button)
    Dim btnCloseAccessControl As Button = CType(frmAccessControl.FindControl("btnCloseAccessControl"), Button)

    btnSaveAccessControl.Enabled = rBlnValue
    btnSaveNewAccessControl.Enabled = rBlnValue
    btnDeleteAccessControl.Enabled = rBlnValue
    btnAddNewAccessControl.Enabled = Not rBlnValue
    btnAuditAccessControl.Enabled = Not rBlnValue
    btnPrintAccessControl.Enabled = Not rBlnValue
    'btnCloseAccessControl.Enabled = Not rBlnValue

    StandardLockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

    btnSaveAccessControl.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnSaveNewAccessControl.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
    btnDeleteAccessControl.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
    btnAddNewAccessControl.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnAuditAccessControl.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    btnPrintAccessControl.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    'btnCloseAccessControl.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeAccessControl.CommandArgument = "View"
      btnLockModeAccessControl.Text = Resources.Caption.ViewMode
    Else
      btnLockModeAccessControl.CommandArgument = "Edit"
      btnLockModeAccessControl.Text = Resources.Caption.EditMode
    End If

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Private Function SaveTree(ByVal rLstAccessControls As List(Of String)) As MessageObject

    '--- Loop through all checked from ViewState then save to DB
    Dim objMessage As MessageObject = New MessageObject
    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
    Dim txtActiveFrom As TextBox = CType(frmAccessControl.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmAccessControl.FindControl("txtActiveUntil"), TextBox)
    For Each strAccessControl In rLstAccessControls
      Dim objUser As User = New User
      objUser.Action = "INSERT"
      objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      objUser.UserGroup_ID = txtUserGroupID.Text
      objUser.UserGroup_Type = txtUserGroupType.Value
      objUser.Object_ID = strAccessControl
      objUser.Access_Value = GeneralManager.GetYesCode
      objUser.Status = GeneralManager.GetStatusActive
      objUser.Active_From = txtActiveFrom.Text
      objUser.Active_Until = txtActiveUntil.Text

      objMessage = UserManager.InsertUpdateAccessControl(objUser)
      If objMessage.MsgCode <> "" Then
       
        Exit For
      End If
    Next
    Return objMessage
  End Function

#End Region

#Region "New Tree Functions"
  ReadOnly Property lstAccess As List(Of User)
    Get
      Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
      Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
      Dim strSessionID As String = "lstAccess_" & txtUserGroupType.Value & "_" & txtUserGroupID.Text
      Dim lst As List(Of User) = Session(strSessionID)
      If lst Is Nothing Then
        lst = AccessControlObjectManager.GetUserAccessControlList(txtUserGroupID.Text, txtUserGroupType.Value, Nothing)
        Session(strSessionID) = lst
      End If
      Return lst
    End Get
  End Property

  Protected Sub InitTree()
    If Not IsPostBack Then
      Dim btnCheck As Button = CType(frmAccessControl.FindControl("btnCheck"), Button)
      CreateNode(Nothing, "")
      treAccess.Attributes.Add("onclick", String.Format("TreeViewCheckBoxClicked('{0}',event);", btnCheck.ClientID))
    End If
  End Sub

  Protected Sub CreateNode(ByVal rObjNode As TreeNode, ByVal rStrParent As String)
    Dim lst As List(Of User) = (From itm As User In lstAccess Where itm.Parent_ID = rStrParent Order By Val(itm.Sequence) Select itm).ToList()
    Dim strCurrentNode As String = ViewState("currentNode")

    For Each objUser As User In lst
      Dim objNode As TreeNode = New TreeNode()
      objNode.Checked = objUser.Access_Value = GeneralManager.GetYesCode
      objNode.Text = objUser.Object_Desc
      objNode.Value = objUser.Object_ID
      objNode.SelectAction = TreeNodeSelectAction.None
      objNode.PopulateOnDemand = True

      If objNode.Value = strCurrentNode Then
        objNode.Expand()
      Else
        objNode.Collapse()
      End If

      If rObjNode Is Nothing Then
        treAccess.Nodes.Add(objNode)
      Else
        rObjNode.ChildNodes.Add(objNode)
      End If

    Next

  End Sub

  Protected Sub treAccess_TreeNodeCheckChanged(sender As Object, e As TreeNodeEventArgs)
    Dim blnChecked As Boolean = e.Node.Checked
    Dim hdnAccessCheck As HiddenField = CType(frmAccessControl.FindControl("hdnAccessCheck"), HiddenField)
    Dim i As Integer = 0

    If hdnAccessCheck.Value <> "1" Then Exit Sub

    hdnAccessCheck.Value = ""

    'update tree
    Dim lstNode As List(Of TreeNode) = New List(Of TreeNode)()
    lstNode.Add(e.Node)

    While i < lstNode.Count
      Dim objNode = lstNode(i)
      objNode.Checked = blnChecked

      'add the children to check
      For Each objChild As TreeNode In objNode.ChildNodes
        lstNode.Add(objChild)
      Next

      i = i + 1
    End While

    'update data
    Dim lst As List(Of User) = New List(Of User)()
    Dim obj As User = (From itm As User In lstAccess Where itm.Object_ID = e.Node.Value Select itm).First()
    lst.Add(obj)
    i = 0

    While i < lst.Count
      obj = lst(i)
      obj.Access_Value = IIf(blnChecked, GeneralManager.GetYesCode, "")

      Dim child As List(Of User) = (From itm As User In lstAccess Where itm.Parent_ID = obj.Object_ID Select itm).ToList()
      lst.AddRange(child)

      i = i + 1
    End While

  End Sub

  Protected Sub treAccess_TreeNodePopulate(sender As Object, e As TreeNodeEventArgs)
    CreateNode(e.Node, e.Node.Value)
  End Sub

  Protected Sub treAccess_TreeNodeCollapsed(sender As Object, e As TreeNodeEventArgs)
    ViewState.Remove("currentNode")
  End Sub

  Protected Sub treAccess_TreeNodeExpanded(sender As Object, e As TreeNodeEventArgs)
    ViewState("currentNode") = e.Node.Value
  End Sub

  Protected Function SaveTree() As MessageObject
    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
    Dim txtActiveFrom As TextBox = CType(frmAccessControl.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmAccessControl.FindControl("txtActiveUntil"), TextBox)

    Dim objMessage As MessageObject = AccessControlObjectManager.UpdateUserAccessControlList(txtUserGroupID.Text, txtUserGroupType.Value, txtActiveFrom.Text, txtActiveUntil.Text, lstAccess)

    Return objMessage
  End Function

#End Region

#Region "Other Events"

  Protected Sub treMenu_OnTreeNodePopulate(ByVal source As Object, ByVal e As TreeNodeEventArgs)
    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
    If Not Page.IsPostBack Then
      Dim objMessage As MessageObject = Nothing
      If e.Node.Depth = 0 Then
        AccessControlObjectManager.GetPopulateControlObjects(e.Node, txtUserGroupID.Text, txtUserGroupType.Value, objMessage)
      ElseIf e.Node.Depth = 1 Then
        AccessControlObjectManager.GetPopulateHeaderControlObjects(e.Node, txtUserGroupID.Text, txtUserGroupType.Value, objMessage)
      ElseIf e.Node.Depth = 2 Then
        AccessControlObjectManager.GetPopulateDetailControlObjects(e.Node, txtUserGroupID.Text, txtUserGroupType.Value, objMessage)
      End If
    End If
  End Sub

  Protected Sub treMenu_OnLoad(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim treMenu As TreeView = CType(frmAccessControl.FindControl("treMenu"), TreeView)
    treMenu.ExpandDepth = 0

  End Sub

  Private Sub LoadTree()

    Dim treMenu As TreeView = CType(frmAccessControl.FindControl("treMenu"), TreeView)
    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
    Dim txtActiveFrom As TextBox = CType(frmAccessControl.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmAccessControl.FindControl("txtActiveUntil"), TextBox)
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = AccessControlObjectManager.GetAccessDateDetails(txtUserGroupID.Text, txtUserGroupType.Value, objMessage)

    If Not objUser Is Nothing Then
      txtActiveFrom.Text = objUser.Active_From
      txtActiveUntil.Text = objUser.Active_Until
    End If
    If Not Page.IsPostBack Then
      AccessControlObjectManager.GetPopulateParentControlObjects(treMenu, txtUserGroupID.Text, txtUserGroupType.Value, objMessage)

    End If
    'treMenu.ExpandDepth = "0"

  End Sub

  Protected Sub treMenu_OnTreeNodeExpanded(ByVal sender As Object, ByVal e As TreeNodeEventArgs)

    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
    Dim objMessage As MessageObject = Nothing

    If e.Node.Parent Is Nothing Then
      e.Node.ChildNodes.Clear()

      If e.Node.Depth = 0 Then
        AccessControlObjectManager.GetPopulateControlObjects(e.Node, txtUserGroupID.Text, txtUserGroupType.Value, objMessage)
      ElseIf e.Node.Depth = 1 Then
        AccessControlObjectManager.GetPopulateHeaderControlObjects(e.Node, txtUserGroupID.Text, txtUserGroupType.Value, objMessage)
      ElseIf e.Node.Depth = 2 Then
        AccessControlObjectManager.GetPopulateDetailControlObjects(e.Node, txtUserGroupID.Text, txtUserGroupType.Value, objMessage)
      End If

    Else
      Dim strNodeValue As String = e.Node.Value
      Dim strNodeText As String = e.Node.Text

      For Each node As TreeNode In e.Node.Parent.ChildNodes
        If node.Value = strNodeValue Then

          If e.Node.Depth = 0 Then
            AccessControlObjectManager.GetPopulateControlObjects(e.Node, txtUserGroupID.Text, txtUserGroupType.Value, objMessage)
          ElseIf e.Node.Depth = 1 Then
            AccessControlObjectManager.GetPopulateHeaderControlObjects(e.Node, txtUserGroupID.Text, txtUserGroupType.Value, objMessage)
          ElseIf e.Node.Depth = 2 Then
            AccessControlObjectManager.GetPopulateDetailControlObjects(e.Node, txtUserGroupID.Text, txtUserGroupType.Value, objMessage)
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

    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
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
      treNode.ShowCheckBox = True 'rBlnChecked
      If treNode.ChildNodes.Count > 0 Then
        SetTreeCheckBox(treNode.ChildNodes, treNode.Checked)
      End If
    Next
  End Sub

  Protected Sub treMenu_OnUnload()

  End Sub

  Private intRestoreTreeViewIndex As Integer

  Protected Sub txtActiveFrom_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim txtActiveFrom As TextBox = CType(frmAccessControl.FindControl("txtActiveFrom"), TextBox)
    Dim cvActiveFrom As CustomValidator = CType(frmAccessControl.FindControl("cvActiveFrom"), CustomValidator)
    If IsDate(txtActiveFrom.Text) Then
      txtActiveFrom.Text = Format(Convert.ToDateTime(txtActiveFrom.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    Else
      cvActiveFrom.ErrorMessage = Resources.Message.InvalidDate
    End If

  End Sub

  Protected Sub txtActiveUntil_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim txtActiveUntil As TextBox = CType(frmAccessControl.FindControl("txtActiveUntil"), TextBox)
    Dim cvActiveUntil As CustomValidator = CType(frmAccessControl.FindControl("cvActiveUntil"), CustomValidator)
    If IsDate(txtActiveUntil.Text) Then
      txtActiveUntil.Text = Format(Convert.ToDateTime(txtActiveUntil.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    Else
      cvActiveUntil.ErrorMessage = Resources.Message.InvalidDate
    End If

  End Sub

  Protected Sub cvDateSequence_ServerValidate(ByVal source As Object, ByVal args As System.Web.UI.WebControls.ServerValidateEventArgs)

    Dim txtActiveFrom As TextBox = CType(frmAccessControl.FindControl("txtActiveFrom"), TextBox)
    Dim txtActiveUntil As TextBox = CType(frmAccessControl.FindControl("txtActiveUntil"), TextBox)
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
    Dim txtDate As TextBox = CType(frmAccessControl.FindControl(cv.ControlToValidate), TextBox)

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

    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
    Dim txtUserGroupType As HiddenField = CType(frmAccessControl.FindControl("txtUserGroupType"), HiddenField)

    Dim lstUser As List(Of User) = New List(Of User)
    If rStrNodeDepth = 0 Then
      lstUser = AccessControlObjectManager.GetControlObjectList("", "", rStrNodeValue, GeneralManager.GetStatusActive, txtUserGroupID.Text, txtUserGroupType.Value, New MessageObject)
    ElseIf rStrNodeDepth = 1 Then
      lstUser = AccessControlObjectManager.GetHeaderControlObjectList(txtUserGroupID.Text, txtUserGroupType.Value, rStrNodeValue, GeneralManager.GetStatusActive, "", New MessageObject)
    ElseIf rStrNodeDepth = 2 Then
      lstUser = AccessControlObjectManager.GetDetailControlObjectList(txtUserGroupID.Text, txtUserGroupType.Value, rStrNodeValue, GeneralManager.GetStatusActive, "", New MessageObject)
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

    Dim txtCompanyCode As HiddenField = CType(frmAccessControl.FindControl("txtCompanyCode"), HiddenField)
    Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)

    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserGroupID.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
      Dim txtCompanyCode As HiddenField = CType(frmAccessControl.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = UserManager.GetUserObjectProperty().Section_ID
      If Request.QueryString("t") = "G" Then
        strSessionID = MasterManager.GetMasterObjectProperty("MASTERUSERGROUP").Section_ID
      End If
      Dim strRecordID As String = Request.QueryString("id") 'txtUserGroupID.Text


      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, strSessionID, txtUserGroupID.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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

      Dim txtCompanyCode As HiddenField = CType(frmAccessControl.FindControl("txtCompanyCode"), HiddenField)
      Dim txtUserGroupID As TextBox = CType(frmAccessControl.FindControl("txtUserGroupID"), TextBox)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, UserManager.GetUserObjectProperty().Section_ID, txtUserGroupID.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("USAC002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("USAC003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeAccessControlButton()

    Dim btnLockModeAccessControl As Button = CType(frmAccessControl.FindControl("btnLockModeAccessControl"), Button)

    If (UserManager.GetIsRestrictedAccess("USAC007", True)) Then
      btnLockModeAccessControl.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveAccessControlButton()

    Dim btnSaveAccessControl As Button = CType(frmAccessControl.FindControl("btnSaveAccessControl"), Button)

    If (UserManager.GetIsRestrictedAccess("USAC005", True)) Then
      btnSaveAccessControl.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveNewAccessControlButton()

    '-----------------------------------------------------------------------------------------
    '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
    '-----------------------------------------------------------------------------------------

    Dim btnSaveNewAccessControl As Button = CType(frmAccessControl.FindControl("btnSaveNewAccessControl"), Button)

    If (UserManager.GetIsRestrictedAccess("USAC004", True)) Or (UserManager.GetIsRestrictedAccess("USAC005", True)) Then
      btnSaveNewAccessControl.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_DeleteAccessControlButton()

    Dim btnDeleteAccessControl As Button = CType(frmAccessControl.FindControl("btnDeleteAccessControl"), Button)

    If (UserManager.GetIsRestrictedAccess("USAC006", True)) Then
      btnDeleteAccessControl.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AddNewAccessControlButton()

    Dim btnAddNewAccessControl As Button = CType(frmAccessControl.FindControl("btnAddNewAccessControl"), Button)

    If (UserManager.GetIsRestrictedAccess("USAC004", True)) Then
      btnAddNewAccessControl.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_EditMode_AuditAccessControlButton()

    'Dim btnAuditMaster As Button = CType(frmAccessControl.FindControl("btnAuditMaster"), Button)

    'If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonAudit, True)) Then
    '  btnAuditMaster.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_PrintAccessControlButton()

    'Dim btnPrintMaster As Button = CType(frmAccessControl.FindControl("btnPrintMaster"), Button)

    'If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ButtonPrint, True)) Then
    '  btnPrintMaster.Visible = False
    'End If

  End Sub



#End Region



End Class
