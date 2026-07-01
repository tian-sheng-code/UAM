Imports System.Collections.Generic

Partial Class ExternalUserDatabaseBrowse
  Inherits System.Web.UI.UserControl

#Region "Control Parameters"

  Dim _system_code As String = ""
  Dim _user_id As String = ""
  Dim _source_table As String = ""
  Dim _lock_mode As Boolean = False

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
      Return Me._lock_mode
    End Get
    Set(ByVal value As Boolean)
      _lock_mode = value
      EnabledUserDatabaseControl()
    End Set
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
      btnAddNewUserDatabase.Text = Resources.Caption.ButtonAddNew
      lblUserDatabase.Text = Resources.ExternalCaption.UserDatabase
      gvwUserDatabaseBrowse.Columns(0).HeaderText = Resources.Caption.Code
      gvwUserDatabaseBrowse.Columns(1).HeaderText = Resources.Caption.Description
      gvwUserDatabaseBrowse.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_AddNewUserDatabaseButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then

      If User_ID = "" Then
        Session("UserDatabaseDataSource") = Nothing
      End If

      If Request.QueryString("sb") IsNot Nothing Then
        If Request.QueryString("sb") = "false" Then
          Dim objCLS As CLS = Nothing
          Dim lstExternalDatabaseLive As List(Of External) = New List(Of External)
          Dim lstExternalDatabaseTemp As List(Of External) = New List(Of External)
          Dim objMessage As MessageObject = Nothing
          Dim i As Integer = 0
          lstExternalDatabaseLive = ExternalManager.GetUserDatabases(Request.QueryString("t"), txtUserID.Value, "", objMessage, "")
          lstExternalDatabaseTemp = ExternalManager.GetUserDatabases(Request.QueryString("t"), txtUserID.Value, GeneralManager.GetTemporaryTable, objMessage, "")

          Dim objApproval As Approval
          objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Value, objMessage)
          If Not objApproval Is Nothing Then
            If objApproval.Request_Type = GeneralManager.GetRequestNew Then
              lblUserDatabaseValueChanged.CssClass = "cssLabelOK"
            Else
              lblUserDatabaseValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
              For i = 0 To lstExternalDatabaseLive.Count - 1
                lblUserDatabaseValueChanged.ToolTip = lblUserDatabaseValueChanged.ToolTip & vbCrLf & lstExternalDatabaseLive.Item(i).UserDatabase_Desc
              Next
            End If
          End If


          If lstExternalDatabaseTemp.Count <> lstExternalDatabaseLive.Count Then
            lblUserDatabaseValueChanged.Visible = True
          Else
            For i = 0 To lstExternalDatabaseLive.Count - 1
              If lstExternalDatabaseLive.Item(i).UserDatabase_Code <> lstExternalDatabaseTemp.Item(i).UserDatabase_Code Then
                lblUserDatabaseValueChanged.Visible = True
              End If
            Next
          End If
        End If
      End If
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnAddNewUserDatabase_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    EnabledAddNewUserDatabase(True)
    lstUserDatabase.DataBind()
  End Sub

  Protected Sub btnCancelUserDatabase_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    EnabledAddNewUserDatabase(False)
  End Sub

  Protected Sub btnAddUserDatabase_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstUserDatabaseDataSource As List(Of External) = CType(Session("UserDatabaseDataSource"), List(Of External))
    If lstUserDatabaseDataSource Is Nothing Then lstUserDatabaseDataSource = New List(Of External)
    If cvUserDatabaseNewDuplicate.IsValid = False Then Exit Sub
    Dim objUserDatabase As External = New External
    objUserDatabase.Company_Code = GeneralManager.GetCurrentCompanyCode
    objUserDatabase.System_Code = txtSystemCode.Value
    objUserDatabase.User_ID = txtUserID.Value
    objUserDatabase.UserDatabase_Code = lstUserDatabase.SelectedValue
    objUserDatabase.UserDatabase_Desc = lstUserDatabase.SelectedItem.Text
    lstUserDatabaseDataSource.Add(objUserDatabase)

    Lock_Mode = True
    BindGridview(lstUserDatabaseDataSource)
    EnabledAddNewUserDatabase(False)
    'DisabledAddNewButton(lstUserDatabaseDataSource.Count)

  End Sub

  Protected Sub btnDeleteUserDatabase_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstUserDatabaseDataSource As List(Of External) = CType(Session("UserDatabaseDataSource"), List(Of External))
    Dim lblUserDatabaseCode As Label = CType(sender.Parent.FindControl("lblUserDatabaseCode"), Label)

    For intIndex As Integer = 0 To lstUserDatabaseDataSource.Count - 1
      If lstUserDatabaseDataSource(intIndex).UserDatabase_Code = lblUserDatabaseCode.Text Then
        lstUserDatabaseDataSource.RemoveAt(intIndex)
        Exit For
      End If
    Next

    Lock_Mode = True
    BindGridview(lstUserDatabaseDataSource)

  End Sub

#End Region

#Region "Sub / Function"

  Private Sub EnabledAddNewUserDatabase(ByVal rBlnValue As Boolean)

    pnlAddNewUserDatabase.Visible = rBlnValue
    rfvUserDatabase.Enabled = rBlnValue

  End Sub

  Private Sub EnabledUserDatabaseControl()

    btnAddNewUserDatabase.Enabled = Lock_Mode
    btnAddNewUserDatabase.CssClass = IIf(Lock_Mode, "cssButton", "cssButtonDisabled")
    Dim lstUserDatabaseDataSource As List(Of External) = Session("UserDatabaseDataSource")
    BindGridview(lstUserDatabaseDataSource)
    If lstUserDatabaseDataSource IsNot Nothing Then
      'DisabledAddNewButton(lstUserDatabaseDataSource.Count)
    End If

  End Sub

  Public Sub BindGridview(ByVal lstUserDatabaseDataSource As List(Of External))

    Session("UserDatabaseDataSource") = lstUserDatabaseDataSource
    gvwUserDatabaseBrowse.DataSource = lstUserDatabaseDataSource
    gvwUserDatabaseBrowse.DataBind()

  End Sub

 

  Public Sub BindGridViewDB()

    Dim objMessage As MessageObject = Nothing
    Dim lstUserDatabaseDataSource As List(Of External) = ExternalManager.GetUserDatabases(System_Code, User_ID, Source_Table, objMessage, "")
    BindGridview(lstUserDatabaseDataSource)

  End Sub

  Public Sub SaveUserDatabases()

    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0

    Dim objUserDatabase As External
    Dim objMessage As MessageObject = Nothing

    objMessage = ExternalManager.DeleteUserDatabases(txtSystemCode.Value, txtUserID.Value, txtSourceTable.Value, objMessage)
    If objMessage.MsgCode = "" Then
      For intRow As Integer = 0 To gvwUserDatabaseBrowse.Rows.Count - 1
        Dim lblUserDatabaseCode As Label = CType(gvwUserDatabaseBrowse.Rows(intRow).Cells(0).FindControl("lblUserDatabaseCode"), Label)
        If lblUserDatabaseCode.Text = "" Then Continue For
        objUserDatabase = New External
        objUserDatabase.Action = "INSERT"
        objUserDatabase.Source_Table_Type = txtSourceTable.Value
        objUserDatabase.Company_Code = GeneralManager.GetCurrentCompanyCode
        objUserDatabase.System_Code = txtSystemCode.Value
        objUserDatabase.User_ID = txtUserID.Value
        objUserDatabase.UserDatabase_Code = lblUserDatabaseCode.Text
        objMessage = ExternalManager.InsertUserDatabase(objUserDatabase)

        If (objMessage.MsgCode = "") Then '--- Check For Error      
          intSuccess = intSuccess + 1
        Else
          intFail = intFail + 1
        End If
      Next
    End If

    If (intFail = 0) Then '--- Check For Error      
      Lock_Mode = False
      BindGridViewDB()
    Else
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

  End Sub

  Public Sub DeleteUserDatabases()

    Dim objMessage As MessageObject = Nothing

    objMessage = ExternalManager.DeleteUserDatabases(txtSystemCode.Value, txtUserID.Value, txtSourceTable.Value, objMessage)
    If objMessage.MsgCode <> "" Then
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

  End Sub

  Public Function GetSelectedDatabaseCount() As Integer

    Return gvwUserDatabaseBrowse.Rows.Count

  End Function

#End Region

#Region "Other Events"

  Protected Sub gvwUserDatabaseBrowse_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwUserDatabaseBrowse.DataBound

    For intRow = 0 To gvwUserDatabaseBrowse.Rows.Count - 1
      Dim btnDeleteUserDatabase As ImageButton = CType(gvwUserDatabaseBrowse.Rows(intRow).Cells(2).FindControl("btnDeleteUserDatabase"), ImageButton)
      btnDeleteUserDatabase.Visible = Lock_Mode
    Next

  End Sub

  Protected Sub lstUserDatabase_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstUserDatabase As DropDownList = CType(sender, DropDownList)

    If lstUserDatabase.Items.Count > 1 Then
      If lstUserDatabase.Items(0).Value <> "" Then
        GeneralManager.AddBlankDropDown(lstUserDatabase, "")
      End If
    End If

  End Sub

  Protected Sub cvUserDatabaseNewDuplicate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    args.IsValid = True
    Dim lstUserDatabaseDataSource As List(Of External) = CType(Session("UserDatabaseDataSource"), List(Of External))
    If lstUserDatabaseDataSource Is Nothing Then lstUserDatabaseDataSource = New List(Of External)
    Dim i As Integer
    For i = 0 To lstUserDatabaseDataSource.Count - 1
      If lstUserDatabaseDataSource(i).UserDatabase_Code = lstUserDatabase.SelectedValue Then
        args.IsValid = False
        Exit For
      End If
    Next
  End Sub
#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("EXDB001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewUserDatabaseButton()

    If (UserManager.GetIsRestrictedAccess("EXDB004", True)) Then
      btnAddNewUserDatabase.Enabled = False
      btnAddNewUserDatabase.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("EXDB003", True)) Then
      gvwUserDatabaseBrowse.Enabled = False
    End If

  End Sub

#End Region

End Class

