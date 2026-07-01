
Partial Class ItemBankTokenBrowse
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
    Call SetObjectProperty()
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

    If Not Page.IsPostBack Then

    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblEntityGroup.Text = Resources.Caption.MasterBankTokenEntityGroupDescription
      lblBank.Text = Resources.Caption.Bank
      lblBankTokenRefNo.Text = Resources.Caption.TokenNumber & " / " & Resources.Caption.BankAccessCode
      lblStatus.Text = Resources.Caption.Status
      lblLocation.Text = Resources.Caption.BankLocation
      lblCompany.Text = Resources.Caption.Company

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
      cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
      btnSearch.Text = Resources.Caption.ButtonSearch
      btnAddNew.Text = Resources.Caption.ButtonAddNew
      lblPageTitle.Text = Resources.Caption.ScreenItemBankTokenBrowse
      Page.Title = Resources.Caption.ScreenItemBankTokenBrowse

      gvwList.Columns(0).HeaderText = Resources.Caption.MasterBankTokenEntityGroupDescription
      gvwList.Columns(1).HeaderText = Resources.Caption.Company
      gvwList.Columns(2).HeaderText = Resources.Caption.Bank
      gvwList.Columns(3).HeaderText = Resources.Caption.BankLocation
      gvwList.Columns(4).HeaderText = Resources.Caption.TokenNumber & " / " & Resources.Caption.BankAccessCode
      gvwList.Columns(5).HeaderText = Resources.Caption.Status
      gvwList.EmptyDataText = Resources.Message.GridNoRecord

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

  Private Sub SetObjectProperty()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely.                      ---
    '-----------------------------------------------------------------------------------------


  End Sub

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_BrowseMode_Screen()
    Call CheckRestriction_BrowseMode_AddNewButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwList.DataBind()
  End Sub

  Protected Sub btnAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("ItemBankTokenEntry.aspx")
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwList_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwList.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwList.Columns.Count - 1
      Dim objColumn As DataControlField = gvwList.Columns(i)

      objColumn.HeaderText = objColumn.HeaderText.Replace(" ▼", "").Replace(" ▲", "")

      If objColumn.SortExpression = e.SortExpression Then objColumn.HeaderText = objColumn.HeaderText + strDirection
    Next

  End Sub

  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Call GeneralManager.AddBlankDropDownAll(CType(sender, DropDownList), "")
  End Sub

  Protected Sub dtsList_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsList.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgBody)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IBTH001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewButton()

    If (UserManager.GetIsRestrictedAccess("IBTH004", True)) Then
      btnAddNew.Visible = False
      btnAddNew.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("IBTH003", True)) Then
      gvwList.Visible = False
    End If

  End Sub

#End Region

End Class
