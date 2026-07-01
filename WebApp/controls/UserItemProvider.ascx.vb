
Partial Class UserItemProvider
  Inherits System.Web.UI.UserControl


#Region "Control Parameters"

  Dim _user_id As String = ""
  Dim _lock_mode As Boolean = False

  Public Property User_ID() As String
    Get
      Return _user_id
    End Get
    Set(ByVal value As String)
      _user_id = value
    End Set
  End Property

  Public Property Lock_Mode() As Boolean
    Get
      Return _lock_mode
    End Get
    Set(ByVal value As Boolean)
      _lock_mode = value
      btnAddNewUserItemProvider.Enabled = Lock_Mode
      btnAddNewUserItemProvider.CssClass = IIf(Lock_Mode, "cssButton", "cssButtonDisabled")
      If Not Lock_Mode Then pnlAddNewUserItemProvider.Visible = "False"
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
      lblItemProviderTitle.Text = Resources.Caption.UserItemProviderSection
      btnAddNewUserItemProvider.Text = Resources.Caption.ButtonAddNew
      gvwUserItemProviderBrowse.Columns(0).HeaderText = Resources.Caption.ItemProviderCode
      gvwUserItemProviderBrowse.Columns(1).HeaderText = Resources.Caption.ItemProviderDescription '& " ▲"
      gvwUserItemProviderBrowse.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_SaveNewUserItemProvider()
    Call CheckRestriction_InsertMode_AddNewUserItemProvider()
    Call CheckRestriction_BrowseMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then

      txtUserID.Value = User_ID
    End If

  End Sub

#End Region

#Region "Button Action"


  Protected Sub btnAddNewUserItemProvider_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    pnlAddNewUserItemProvider.Visible = True
    btnAddNewUserItemProvider.Enabled = False
    btnAddNewUserItemProvider.CssClass = "cssButtonDisabled"
  End Sub

  Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not pnlAddNewUserItemProvider Is Nothing Then
      pnlAddNewUserItemProvider.Visible = False
      btnAddNewUserItemProvider.Enabled = True
    End If 
  End Sub

  Protected Sub btnAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim objUser As New User 
    Dim objMessage As MessageObject = Nothing

    objUser.User_ID = txtUserID.Value
    objUser.Company_Code = GeneralManager.GetCurrentCompanyCode 
    objUser.ItemProvider_Code = lstItemProvider.SelectedValue
    objUser.Action = "INSERT"

    objMessage = UserManager.InsertNewUserItemProvider(objUser) 
    If objMessage.MsgCode = "" Then
      gvwUserItemProviderBrowse.DataBind() 
      btnAddNewUserItemProvider.Enabled = True
    Else 
      ShowMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), "E")
    End If
  End Sub

  Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim objUser As New User 
    Dim lblItemProvider_Code As Label
    Dim objMessage As MessageObject = Nothing

    objUser.User_ID = txtUserID.Value
    objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
    lblItemProvider_Code = CType(CType(sender, ImageButton).Parent.Parent.FindControl("lblItemProvider_Code"), Label) 
    objUser.ItemProvider_Code = lblItemProvider_Code.Text

    objMessage = UserManager.DeleteUserItemProvider(objUser)
    If objMessage.MsgCode = "" Then
      gvwUserItemProviderBrowse.DataBind() 
    Else 
      ShowMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), "E")
    End If
  End Sub

  Protected Sub lstItemProvider_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Call GeneralManager.AddBlankDropDown(lstItemProvider, "")

  End Sub

 

#End Region

#Region "Sub / Function"

  Protected Sub dtsUserItemProviderBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwUserItemProviderBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwUserItemProviderBrowse.Columns(0).HeaderText = gvwUserItemProviderBrowse.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwUserItemProviderBrowse.Columns(1).HeaderText = gvwUserItemProviderBrowse.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Group_Code"
        gvwUserItemProviderBrowse.Columns(0).HeaderText = gvwUserItemProviderBrowse.Columns(0).HeaderText + strDirection
      Case "Group_Desc"
        gvwUserItemProviderBrowse.Columns(1).HeaderText = gvwUserItemProviderBrowse.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Private Sub ShowMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim lblErrorMessage As Label = CType(pnlErrorMessage.FindControl("lblPopupMessage"), Label)
    lblErrorMessage.Text = rStrMessage
    mpeErrorMessage.Show()
  End Sub
 
#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("UTMP001", False)

  End Sub

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("UTMP002", False)

  End Sub


  Private Sub CheckRestriction_InsertMode_AddNewUserItemProvider()
    If (UserManager.GetIsRestrictedAccess("UTMP003", True)) Then
      btnAddNewUserItemProvider.Enabled = False
      btnAddNewUserItemProvider.CssClass = "cssButtonDisabled"
    End If
  End Sub


  Private Sub CheckRestriction_BrowseMode_SaveNewUserItemProvider()
    If (UserManager.GetIsRestrictedAccess("UTMP004", True)) Then
      btnAddNew.Enabled = False
      btnAddNewUserItemProvider.CssClass = "cssButtonDisabled"
    End If
  End Sub

#End Region



End Class
