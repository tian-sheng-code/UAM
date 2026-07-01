
Partial Class MasterBrowse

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
      If (Request.QueryString("t") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      Else
        txtSourceTable.Value = Request.QueryString("t")
      End If
    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      Dim objMaster As Master = MasterManager.GetMasterObjectProperty(txtSourceTable.Value)

      '--- Set Language
      lblCode.Text = Resources.Caption.Code
      lblDescription.Text = Resources.Caption.ResourceManager.GetString(objMaster.Description_Caption)
      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblStatus.Text = Resources.Caption.Status

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
      cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
      btnSearchMaster.Text = Resources.Caption.ButtonSearch
      btnAddNewMaster.Text = Resources.Caption.ButtonAddNew
      lblPageTitle.Text = Resources.Caption.ResourceManager.GetString(objMaster.Screen_Browse)
      Page.Title = Resources.Caption.ResourceManager.GetString(objMaster.Screen_Browse)
      gvwMaster.Columns(0).HeaderText = Resources.Caption.Code
      gvwMaster.Columns(1).HeaderText = Resources.Caption.ResourceManager.GetString(objMaster.Description_Caption) & " ▲"
      gvwMaster.Columns(3).HeaderText = Resources.Caption.Status
      gvwMaster.Columns(4).HeaderText = Resources.Caption.Seq
      gvwMaster.Columns(4).Visible = objMaster.ShowSequence
      gvwMaster.EmptyDataText = Resources.Message.GridNoRecord
 
      If objMaster.Common1_TextBox_Flag = "Y" Then
        gvwMaster.Columns(1).ControlStyle.Width = 350
        With CType(gvwMaster.Columns(2), HyperLinkField)
          .ControlStyle.Width = 350
          .Visible = True
          .HeaderText = Resources.Caption.ResourceManager.GetString(objMaster.Common1_TextBox_Label)
          .SortExpression = objMaster.Common1_TextBox_Field
          .DataTextField = "Common1_TextBox"
        End With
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

  Private Sub SetObjectProperty()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely.                      ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster = MasterManager.GetMasterObjectProperty(txtSourceTable.Value)

    txtSearchCode.MaxLength = objMaster.Code_MaxLength
    txtSearchDescription.MaxLength = objMaster.Description_MaxLength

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

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchMaster_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwMaster.DataBind()
  End Sub

  Protected Sub btnAddNewMaster_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("MasterEntry.aspx?t=" & txtSourceTable.Value)
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwMaster_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwMaster.Sorting

     Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwMaster.Columns.Count - 1
      Dim objColumn As DataControlField = gvwMaster.Columns(i)

      objColumn.HeaderText = objColumn.HeaderText.Replace(" ▼", "").Replace(" ▲", "")

      If objColumn.SortExpression = e.SortExpression Then objColumn.HeaderText = objColumn.HeaderText + strDirection
    Next

  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetMasterBrowseStatusDefault)
  End Sub

  Protected Sub dtsMasters_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasters.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(txtSourceTable.Value).AccessControl_ScreenBrowse, False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewMasterButton()

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(txtSourceTable.Value).AccessControl_ButtonAddNew, True)) Then
      btnAddNewMaster.Enabled = False
      btnAddNewMaster.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(Request.QueryString("t")).AccessControl_ScreenEntryEdit, True)) Then
      gvwMaster.Enabled = False
    End If

  End Sub

#End Region

End Class
