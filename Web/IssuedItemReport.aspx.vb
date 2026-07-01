
Partial Class report_IssuedItemReport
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
    '---  1. This section ensures parameters are correctly passed.                        ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      Dim objUser As User = Nothing

      objUser = UserManager.GetUserItemProvider(GeneralManager.GetCurrentUserID, "")
      If objUser Is Nothing Then
        GeneralManager.RedirectToErrorPage()
      End If

    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
      If Not IsPostBack Then

        '--- Set Language

        lblItemCategory.Text = Resources.Caption.ItemCategory
        lblItem.Text = Resources.Caption.Item
        btnPrint.Text = Resources.Caption.ButtonPrint
        Page.Title = Resources.Caption.ScreenIssuedItemReport
        lblPageTitle.Text = Resources.Caption.ScreenIssuedItemReport

        'rfvItem.ErrorMessage = Resources.Message.ItemRequired
        rfvItemCategory.ErrorMessage = Resources.Message.ItemCategoryRequired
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

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------


  End Sub

#End Region

#Region "Button Action"
  Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim strSelectedItems As String = ""

    If lstSearchItem.SelectedValue = "" Then
      strSelectedItems = String.Join(",", (From i As ListItem In lstSearchItem.Items Where i.Value <> "" Select i.Value).ToList())
    Else
      strSelectedItems = lstSearchItem.SelectedValue
    End If
    Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=ISSUEDITEM_REPORT" & "&para1=" & GeneralManager.GetHandoverItemDetailStatusIssued & "&para2=" & GeneralManager.GetHandoverItemStatusInactive & "&para3=" & lstSearchItemCategory.SelectedValue & "&para4=" & strSelectedItems & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub

#End Region

#Region "Others"
  Protected Sub lstSearchItemCategory_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstDropDown As DropDownList = CType(sender, DropDownList)
    If lstDropDown.Items.Count > 0 Then
      If (lstDropDown.Items(0).Value <> "") Then
        lstDropDown.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
      Else
        lstDropDown.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
      End If
    Else
      lstDropDown.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    End If
  End Sub

  Protected Sub lstSearchItem_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lst As DropDownList = New DropDownList
    lst = CType(sender, DropDownList)
    If lst.Items.Count > 0 Then
      If (lst.Items(0).Value <> "") Then
        Call GeneralManager.AddBlankDropDownAll(lst, "")
      End If
    Else
      Call GeneralManager.AddBlankDropDownAll(lst, "")
    End If

  End Sub
#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IIRP001", False)

  End Sub
#End Region


End Class
