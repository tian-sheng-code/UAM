
Partial Class ProcItemList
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
    If Not Page.IsPostBack Then
      hdnUAMItemCode.Value = Request.QueryString("code")
      hdnUAMSeq.Value = Request.QueryString("seq")
    End If

  End Sub
  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenItemSelectionBrowse

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblSearchItemCode.Text = Resources.Caption.ItemCode
      lblSearchItemName.Text = Resources.Caption.ItemName
      lblSearchGroupName.Text = Resources.Caption.GroupName
      lblSearchCategory.Text = Resources.Caption.Category

      gvwItems.Columns(0).HeaderText = Resources.Caption.ItemCode & " ▼"
      gvwItems.Columns(1).HeaderText = Resources.Caption.ItemName
      gvwItems.Columns(2).HeaderText = Resources.Caption.UOM
      gvwItems.EmptyDataText = Resources.Message.GridNoRecord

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

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not IsPostBack Then
      txtUserID.Value = GeneralManager.GetCurrentUserID
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwItems.DataBind()
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwItems_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwItems.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwItems.Columns.Count - 1
      gvwItems.Columns(i).HeaderText = gvwItems.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Item_Name"
        gvwItems.Columns(1).HeaderText = gvwItems.Columns(1).HeaderText + strDirection
      Case "UOM"
        gvwItems.Columns(2).HeaderText = gvwItems.Columns(2).HeaderText + strDirection
      Case Else
        gvwItems.Columns(0).HeaderText = gvwItems.Columns(0).HeaderText + strDirection
    End Select

  End Sub
  Protected Sub gvwItems_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwItems.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim objProcItem As ProcurementItem = e.Row.DataItem
      Dim btnSelect As Button = DirectCast(e.Row.FindControl("btnSelect"), Button)
      Dim strScript As String = ""
      strScript = "javascript:window.opener.SetProcItem('" & hdnUAMSeq.Value & "', '" & hdnUAMItemCode.Value & "','" & objProcItem.Item_ID & "','" & HttpUtility.JavaScriptStringEncode(objProcItem.Item_Name) & "');"
      strScript = strScript & "self.close();"
      btnSelect.Attributes.Add("onclick", strScript)
    End If
  End Sub

  Protected Sub lst_DataBound(sender As Object, e As EventArgs)
    Dim lst As DropDownList = DirectCast(sender, DropDownList)
    GeneralManager.AddBlankDropDown(lst, "")
  End Sub

#End Region

End Class

