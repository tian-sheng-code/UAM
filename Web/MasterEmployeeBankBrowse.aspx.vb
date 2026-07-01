
Partial Class MasterEmployeeBankBrowse
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call CheckParameter()
    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetAuthorization()
    Call ExecutePageLoad()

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

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
      If Not Page.IsPostBack Then
        txtUserID.Value = GeneralManager.GetCurrentUserID

        '--- Set Language

        lblSearchPanel.Text = Resources.Caption.SearchPanel

        lblCode.Text = Resources.Caption.Code
        lblDescription.Text = Resources.Caption.BankName


        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        btnSearchMasterEmployeeBank.Text = Resources.Caption.ButtonSearch
        btnAddNewMasterEmployeeBank.Text = Resources.Caption.ButtonAddNew
        lblPageTitle.Text = Resources.Caption.ScreenMasterEmployeeBankBrowse

        gvwMasterEmployeeBank.Columns(0).HeaderText = Resources.Caption.BankCode & " ▲"
        gvwMasterEmployeeBank.Columns(1).HeaderText = Resources.Caption.BankShortName
        gvwMasterEmployeeBank.Columns(2).HeaderText = Resources.Caption.BranchCode
        gvwMasterEmployeeBank.Columns(3).HeaderText = Resources.Caption.BankName
        gvwMasterEmployeeBank.Columns(4).HeaderText = Resources.Caption.ACHBankCode

        gvwMasterEmployeeBank.EmptyDataText = Resources.Message.GridNoRecord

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
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_BrowseMode_Screen()
    Call CheckRestriction_BrowseMode_AddNewMasterButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    '--- Set regular expression validation 
    If Not Page.IsPostBack Then
      gvwMasterEmployeeBank.Sort("Bank_Account_BankCode", SortDirection.Ascending)    'Set Default SortExpression & Sort Direction
    End If
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchMasterEmployeeBank_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwMasterEmployeeBank.Sort("Bank_Account_BankCode", SortDirection.Ascending)    'Set Default SortExpression & Sort Direction
    gvwMasterEmployeeBank.DataBind()
  End Sub

  Protected Sub btnAddNewMasterEmployeeBank_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("MasterEmployeeBankEntry.aspx")
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwMasterEmployeeBank_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwMasterEmployeeBank.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwMasterEmployeeBank.Columns(0).HeaderText = gvwMasterEmployeeBank.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterEmployeeBank.Columns(1).HeaderText = gvwMasterEmployeeBank.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterEmployeeBank.Columns(2).HeaderText = gvwMasterEmployeeBank.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterEmployeeBank.Columns(3).HeaderText = gvwMasterEmployeeBank.Columns(3).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterEmployeeBank.Columns(4).HeaderText = gvwMasterEmployeeBank.Columns(4).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Bank_Short_Name"
        gvwMasterEmployeeBank.Columns(1).HeaderText = gvwMasterEmployeeBank.Columns(1).HeaderText + strDirection
      Case "Bank_Name"
        gvwMasterEmployeeBank.Columns(3).HeaderText = gvwMasterEmployeeBank.Columns(3).HeaderText + strDirection
      Case "ACHBank_Code"
        gvwMasterEmployeeBank.Columns(4).HeaderText = gvwMasterEmployeeBank.Columns(4).HeaderText + strDirection

      Case Else
        gvwMasterEmployeeBank.Columns(0).HeaderText = gvwMasterEmployeeBank.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsMasterEmployeeBank_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterEmployeeBank.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MEBB001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewMasterButton()

    If (UserManager.GetIsRestrictedAccess("MEBB004", True)) Then
      btnAddNewMasterEmployeeBank.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("MEBB003", True)) Then
      gvwMasterEmployeeBank.Visible = False
    End If

  End Sub

#End Region

End Class
