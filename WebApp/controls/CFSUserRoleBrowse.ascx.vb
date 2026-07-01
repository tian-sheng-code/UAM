Imports System.Collections.Generic

Partial Class CFSUserRoleBrowse
  Inherits System.Web.UI.UserControl

#Region "Control Parameters"

  Dim _system_code As String = ""
  Dim _user_id As String = ""
  Dim _source_table As String = ""
  Dim _lock_mode As Boolean = False
  Dim _objSystemAccess As SystemAccess

  Public Property System_Code() As String
    Get
      Return _system_code
    End Get
    Set(ByVal value As String)
      _system_code = value
      txtSystemCode.Value = System_Code
    End Set
  End Property

  Public Property User_ID() As String
    Get
      Return _user_id
    End Get
    Set(ByVal value As String)
      _user_id = value
      txtUserID.Value = User_ID
    End Set
  End Property

  Public Property Source_Table() As String
    Get
      Return _source_table
    End Get
    Set(ByVal value As String)
      _source_table = value
      txtSourceTable.Value = Source_Table
    End Set
  End Property

  Public Property Lock_Mode() As Boolean
    Get
      Return ViewState("LockMode")
    End Get
    Set(ByVal value As Boolean)
      _lock_mode = value
      ViewState("LockMode") = value
      GetUserRoleFromControl(0)
    End Set
  End Property

  Public ReadOnly Property objSystemAccess() As SystemAccess
    Get
      If _objSystemAccess Is Nothing Then
        Dim objMessage As MessageObject = New MessageObject()
        _objSystemAccess = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)
      End If
      Return _objSystemAccess
    End Get
  End Property



#End Region

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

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

      '--- Set Language
      btnAddNewUserRole.Text = Resources.Caption.ButtonAddNew
      lblUserRole.Text = Resources.Caption.UserRole
      gvwUserRoleBrowse.Columns(0).HeaderText = Resources.Caption.Code
      gvwUserRoleBrowse.Columns(1).HeaderText = Resources.Caption.Description
      gvwUserRoleBrowse.EmptyDataText = Resources.Message.GridNoRecord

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
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_BrowseMode_Screen()
    Call CheckRestriction_BrowseMode_AddNewUserRoleButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then

      If User_ID = "" Then
        ViewState("CFSUserRoleDataSource") = Nothing
      End If

      If Request.QueryString("sb") IsNot Nothing Then
        If Request.QueryString("sb") = "false" Then

          Dim lstCFSRoleLive As List(Of CFS) = New List(Of CFS)
          Dim lstCFSRoleTemp As List(Of CFS) = New List(Of CFS)
          Dim objMessage As MessageObject = Nothing
          Dim i As Integer = 0
          lstCFSRoleLive = CFSManager.GetUserRoles(Request.QueryString("t"), txtUserID.Value, "", objMessage)
          lstCFSRoleTemp = CFSManager.GetUserRoles(Request.QueryString("t"), txtUserID.Value, GeneralManager.GetTemporaryTable, objMessage)

          Dim objApproval As Approval
          objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Value, objMessage)
          If Not objApproval Is Nothing Then
            If objApproval.Request_Type = GeneralManager.GetRequestNew Then
              lblUserRoleValueChanged.CssClass = "cssLabelOK"
            Else
              lblUserRoleValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
              For i = 0 To lstCFSRoleLive.Count - 1
                lblUserRoleValueChanged.ToolTip = lblUserRoleValueChanged.ToolTip & vbCrLf & lstCFSRoleLive.Item(i).User_Role_Name
              Next
            End If
          End If

          If lstCFSRoleTemp.Count <> lstCFSRoleLive.Count Then
            lblUserRoleValueChanged.Visible = True
          Else
            For i = 0 To lstCFSRoleLive.Count - 1
              If lstCFSRoleLive.Item(i).User_Role_Id <> lstCFSRoleTemp.Item(i).User_Role_Id Then
                lblUserRoleValueChanged.Visible = True
              End If
            Next
          End If
        End If
      End If

      If System_Code() <> "" Then GetUserRoleFromControl(0)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnAddNewUserRole_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    GetUserRoleFromControl(-1)
  End Sub

  Protected Sub btnDeleteUserRole_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstUserRoleDataSource As List(Of CFS) = CType(ViewState("CFSUserRoleDataSource"), List(Of CFS))
    Dim lblUserRoleCode As Label = CType(sender.Parent.FindControl("lblUserRoleCode"), Label)

    For intIndex As Integer = 0 To lstUserRoleDataSource.Count - 1
      If lstUserRoleDataSource(intIndex).User_Role_Id = lblUserRoleCode.Text Then
        lstUserRoleDataSource.RemoveAt(intIndex)
        Exit For
      End If
    Next

    BindGridview(lstUserRoleDataSource)

  End Sub

#End Region

#Region "Sub / Function"

  Public Function GetUserRoles() As List(Of CFS)
    Dim lstUserRoleDataSource As List(Of CFS) = ViewState("CFSUserRoleDataSource")
    Return lstUserRoleDataSource
  End Function

  Public Function Count() As Integer
    Dim lstUserRoleDataSource As List(Of CFS) = ViewState("CFSUserRoleDataSource")
    Return lstUserRoleDataSource.Count
  End Function


  Private Sub GetUserRoleFromControl(ByRef i As Integer)
    btnAddNewUserRole.Visible = Lock_Mode
    Dim lstUserRoleDataSource As List(Of CFS) = ViewState("CFSUserRoleDataSource")
    If lstUserRoleDataSource Is Nothing Then lstUserRoleDataSource = New List(Of CFS)
    If i < 0 Then
      AddNewRow(i, lstUserRoleDataSource)
    Else : AddNewRow(lstUserRoleDataSource.Count, lstUserRoleDataSource)
    End If
  End Sub


  Public Sub BindGridview(ByVal lstUserRoleDataSource As List(Of CFS))

    ViewState("CFSUserRoleDataSource") = lstUserRoleDataSource
    gvwUserRoleBrowse.DataSource = lstUserRoleDataSource
    gvwUserRoleBrowse.DataBind()

  End Sub

  Private Sub AddNewRow(ByVal intListCount As Integer, ByVal lstUserRoleDataSource As List(Of CFS))
    If objSystemAccess.MultipleRole = GeneralManager.GetNoCode Then
      If intListCount < 1 Then
        lstUserRoleDataSource.Add(New CFS())
      End If
      btnAddNewUserRole.Visible = False
    Else
      If intListCount = -1 Then
        lstUserRoleDataSource.Add(New CFS())
      End If
    End If
    BindGridview(lstUserRoleDataSource)
  End Sub

  Public Sub BindGridViewDB()

    Dim objMessage As MessageObject = Nothing
    Dim lstUserRoleDataSource As List(Of CFS) = CFSManager.GetUserRoles(System_Code, Source_Table, User_ID, objMessage)
    BindGridview(lstUserRoleDataSource)

  End Sub

  Public Sub SaveUserRoles(Optional ByVal saveDB As Boolean = True)
    Dim lstUserRoleAdded As List(Of CFS) = New List(Of CFS)
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0
    Dim isValid As Boolean

    Dim objUserRole As CFS
    Dim objMessage As MessageObject = Nothing

    objMessage = CFSManager.DeleteUserRoles(txtSystemCode.Value, txtUserID.Value, txtSourceTable.Value, objMessage)
    If objMessage.MsgCode = "" Then
      For intRow As Integer = 0 To gvwUserRoleBrowse.Rows.Count - 1
        Dim lstUserRole As DropDownList = CType(gvwUserRoleBrowse.Rows(intRow).Cells(0).FindControl("lstUserRole"), DropDownList)
        Dim lblUserRoleCode As Label = CType(gvwUserRoleBrowse.Rows(intRow).Cells(0).FindControl("lblUserRoleCode"), Label)

        isValid = True
        If lstUserRole.Visible = False Then
          lstUserRole.SelectedValue = lblUserRoleCode.Text
        Else
          If lstUserRole.SelectedValue = "" Then isValid = False
        End If

        If isValid And lstUserRoleAdded IsNot Nothing Then
          For Each ObjRole In lstUserRoleAdded
            If ObjRole.User_Role_Id = lstUserRole.SelectedValue Then
              isValid = False
              Exit For
            End If
          Next
        End If
        If Not isValid Then Continue For

        objUserRole = New CFS
        objUserRole.Action = "INSERT"
        objUserRole.Source_Table_Type = txtSourceTable.Value
        objUserRole.Company_Code = GeneralManager.GetCurrentCompanyCode
        objUserRole.System_Code = txtSystemCode.Value
        objUserRole.User_ID = txtUserID.Value
        objUserRole.User_Role_Id = lstUserRole.SelectedValue

        If saveDB Then
          objMessage = CFSManager.InsertUserRole(objUserRole)

          If (objMessage.MsgCode = "") Then '--- Check For Error      
            intSuccess = intSuccess + 1
          Else
            intFail = intFail + 1
          End If
        End If

        lstUserRoleAdded.Add(objUserRole)

      Next

      BindGridview(lstUserRoleAdded)
    End If
    If saveDB Then
      If (intFail = 0) Then '--- Check For Error      
        Lock_Mode = False
        'BindGridViewDB()
      Else
        Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
      End If
    End If
  End Sub

  Public Sub DeleteUserRoles()

    Dim objMessage As MessageObject = Nothing

    objMessage = CFSManager.DeleteUserRoles(txtSystemCode.Value, txtUserID.Value, txtSourceTable.Value, objMessage)
    If objMessage.MsgCode <> "" Then
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

  End Sub

#End Region

#Region "Other Events"

  Protected Sub gvwUserRoleBrowse_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwUserRoleBrowse.DataBound
    For intRow = 0 To gvwUserRoleBrowse.Rows.Count - 1
      Dim btnDeleteUserRole As ImageButton = CType(gvwUserRoleBrowse.Rows(intRow).Cells(2).FindControl("btnDeleteUserRole"), ImageButton)
      If objSystemAccess.MultipleRole = GeneralManager.GetNoCode Then
        gvwUserRoleBrowse.Columns(2).Visible = False
      Else
        btnDeleteUserRole.Visible = Lock_Mode
      End If
      Dim lblUserRoleCode As Label = CType(gvwUserRoleBrowse.Rows(intRow).Cells(2).FindControl("lblUserRoleCode"), Label)
      Dim lblUserRoleDesc As Label = CType(gvwUserRoleBrowse.Rows(intRow).Cells(2).FindControl("lblUserRoleDesc"), Label)
      Dim lstUserRole As DropDownList = CType(gvwUserRoleBrowse.Rows(intRow).Cells(2).FindControl("lstUserRole"), DropDownList)

      lblUserRoleDesc.Visible = Not Lock_Mode
      lstUserRole.Visible = Lock_Mode

      If lstUserRole.Visible Then lstUserRole.SelectedValue = lblUserRoleCode.Text
    Next

  End Sub

  Protected Sub lstUserRole_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstUserRole As DropDownList = CType(sender, DropDownList)
    GeneralManager.AddBlankDropDown(lstUserRole, "")
  End Sub



  Protected Sub lstUserRole_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstUserRole As DropDownList = CType(sender, DropDownList)
    Dim gvrRow As GridViewRow = CType(lstUserRole.NamingContainer, GridViewRow)
    Dim lblUserRoleCode As Label = CType(gvrRow.FindControl("lblUserRoleCode"), Label)
    Dim lblUserRoleDesc As Label = CType(gvrRow.FindControl("lblUserRoleDesc"), Label)

    lblUserRoleCode.Text = lstUserRole.SelectedValue.ToString
    lblUserRoleDesc.Text = lstUserRole.Text

    SaveUserRoles(False)
  End Sub


#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("CFUH001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewUserRoleButton()

    'If (UserManager.GetIsRestrictedAccess("CFUH004", True)) Then
    '  btnAddNewUserRole.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("CFUH003", True)) Then
      gvwUserRoleBrowse.Visible = False
    End If

  End Sub

#End Region

End Class
