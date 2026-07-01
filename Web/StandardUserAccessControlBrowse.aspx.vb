
Partial Class StandardUserAccessControlBrowse
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_PreInit(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreInit
    Dim mstCommonPage As CommonMasterPage = Me.Master

    'Handles the Masterpage-ShowPopup-Ok button click event
    AddHandler mstCommonPage.ShowPopup_btnOK_Click, AddressOf Master_ShowPopup_BtnOk_Click

  End Sub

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
   
      End If
    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language

      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenAccessControlBrowse
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenAccessControlBrowse

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblObject.Text = Resources.Caption._Object
      lblType.Text = Resources.Caption.UserGroupType
      lblUserGroupID.Text = Resources.Caption.UserGroupID
      lblUserGroupName.Text = Resources.Caption.UserGroupName
      lblAccessValue.Text = Resources.Caption.Access

      btnSearchAccessControl.Text = Resources.Caption.ButtonSearch
      btnAddNewAccessControl.Text = Resources.Caption.ButtonAssign
      btnSetActiveDate.Text = Resources.Caption.ButtonSetActiveDate
      btnRevoke.Text = Resources.Caption.ButtonRevoke

      cvActiveFrom.ErrorMessage = Resources.Message.ActiveFromFormat
      cvActiveUntil.ErrorMessage = Resources.Message.ActiveUntilFormat

      'Merge Columns headertext
      gvwAccessControl.Columns(0).HeaderText = Resources.Caption._Object & " ▲"
      gvwAccessControl.Columns(1).HeaderText = Resources.Caption.UserGroupType
      gvwAccessControl.Columns(2).HeaderText = Resources.Caption.UserGroupID & "<br>" & Resources.Caption.UserGroupName
      gvwAccessControl.Columns(3).HeaderText = Resources.Caption.ActiveFrom & "<br>" & Resources.Caption.ActiveUntil
      gvwAccessControl.Columns(4).HeaderText = Resources.Caption.Access
      gvwAccessControl.EmptyDataText = Resources.Message.GridNoRecord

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

    Call CheckRestriction()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    cexActiveFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexActiveUntil.Format = GeneralManager.GetDateTimeEntryFormatConfig

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchAccessControl_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearchAccessControl.Click
    gvwAccessControl.DataBind()
  End Sub

  Protected Sub btnAddNewAccessControl_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddNewAccessControl.Click
    Response.Redirect("StandardUserAccessControlEntry.aspx?t=" & Request.QueryString("t"))
  End Sub

  Protected Sub btnSetActiveDate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSetActiveDate.Click
    If GridHasSelectedRows() Then
      mpeSetActiveDate.Show()
    Else
      Call ShowPopupMessage(Resources.Message.SelectObject, "I")
    End If
  End Sub

  Protected Sub btnSetActiveDateSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSetActiveDateSave.Click
    lblValActiveDates.Text = ""
    If txtActiveFrom.Text <> "" Then
      If Not IsDate(txtActiveFrom.Text) Then
        lblValActiveDates.Text = Resources.Message.ActiveFromFormat
        mpeSetActiveDate.Show()
        Exit Sub
      End If
    End If
    If txtActiveUntil.Text <> "" Then
      If Not IsDate(txtActiveUntil.Text) Then
        lblValActiveDates.Text = Resources.Message.ActiveUntilFormat
        mpeSetActiveDate.Show()
        Exit Sub
      End If
    End If

    UpdateAccessControls()
    gvwAccessControl.DataBind()
  End Sub

  Protected Sub btnSetActiveDateCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSetActiveDateCancel.Click
    lblValActiveDates.Text = ""
    mpeSetActiveDate.Hide()
  End Sub

  Protected Sub btnRevoke_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRevoke.Click
    If GridHasSelectedRows() Then
      Call ShowPopupMessage(Resources.Message.RevokeConfirmation, "C")
      GeneralManager.CustomMessage("REVOKE", "I")
    Else
      Call ShowPopupMessage(Resources.Message.SelectObject, "I")
    End If
  End Sub

  Protected Sub Master_ShowPopup_BtnOk_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    'Handles the ok event of the popup control
    If (Session("gSessionLogin").PopupMessage_Content = "REVOKE") Then
      DeleteAccessControls()
      gvwAccessControl.DataBind()
    End If
  End Sub

  Protected Sub gvwAccessControl_CheckAll(ByVal sender As Object, ByVal e As System.EventArgs)
    'HeaderRow CheckAll-Checkbox
    Dim chkSelectAll As CheckBox = CType(sender, CheckBox)

    'Check the checkbox in every row
    For Each gvr As GridViewRow In gvwAccessControl.Rows
      If gvr.RowType = DataControlRowType.DataRow Then
        Dim chkSelect As CheckBox = CType(gvr.FindControl("chkSelect"), CheckBox)
        chkSelect.Checked = chkSelectAll.Checked
      End If
    Next
  End Sub

  Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub
#End Region

#Region "Item Inserting, Updating, Deleting"

  Private Function UpdateAccessControls() As String

    'Loop through grid
    For Each gvr As GridViewRow In gvwAccessControl.Rows

      If gvr.RowType = DataControlRowType.DataRow Then
        Dim chkSelect As CheckBox = CType(gvr.FindControl("chkSelect"), CheckBox)

        'If selected, then update active dates..
        If chkSelect.Checked Then

          Dim objStandardUser As New StandardUser
          objStandardUser.System_Code = Request.QueryString("t")
          objStandardUser.Company_Code = gvwAccessControl.DataKeys(gvr.DataItemIndex).Values("Company_Code")
          objStandardUser.UserGroup_ID = gvwAccessControl.DataKeys(gvr.DataItemIndex).Values("UserGroup_ID")
          objStandardUser.UserGroup_Type = gvwAccessControl.DataKeys(gvr.DataItemIndex).Values("UserGroup_Type")
          objStandardUser.Object_ID = gvwAccessControl.DataKeys(gvr.DataItemIndex).Values("Object_ID")
          objStandardUser.Access_Value = gvwAccessControl.DataKeys(gvr.DataItemIndex).Values("Access_Value")

          objStandardUser.Active_From = txtActiveFrom.Text
          objStandardUser.Active_Until = txtActiveUntil.Text

          StandardUserManager.InsertUpdateAccessControl(objStandardUser)
        End If
      End If
    Next
    Return ""
  End Function

  Private Function DeleteAccessControls() As String
    'Loop through grid
    For Each gvr As GridViewRow In gvwAccessControl.Rows

      If gvr.RowType = DataControlRowType.DataRow Then
        Dim chkSelect As CheckBox = CType(gvr.FindControl("chkSelect"), CheckBox)

        'If selected, then delete the access controls 
        If chkSelect.Checked Then

          Dim objStandardUser As New StandardUser
          objStandardUser.System_Code = Request.QueryString("t")
          objStandardUser.Company_Code = gvwAccessControl.DataKeys(gvr.DataItemIndex).Values("Company_Code")
          objStandardUser.UserGroup_ID = gvwAccessControl.DataKeys(gvr.DataItemIndex).Values("UserGroup_ID")
          objStandardUser.UserGroup_Type = gvwAccessControl.DataKeys(gvr.DataItemIndex).Values("UserGroup_Type")
          objStandardUser.Object_ID = gvwAccessControl.DataKeys(gvr.DataItemIndex).Values("Object_ID")
          objStandardUser.Access_Value = gvwAccessControl.DataKeys(gvr.DataItemIndex).Values("Access_Value")

          StandardUserManager.DeleteAccessControl(objStandardUser)
        End If
      End If
    Next
    Return ""
  End Function

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("StandardUserBrowse.aspx?t=" & Request.QueryString("t"))

  End Sub


  Protected Sub dtsAccessControl_Selecting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs) Handles dtsAccessControl.Selecting
    'Prevent initial binding.
    'If Not Page.IsPostBack Then
    'e.Cancel = True
    'End If
  End Sub

  Protected Sub gvwAccessControl_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvwAccessControl.Sorting
    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    'Default sorting column
    gvwAccessControl.Columns(0).HeaderText = gvwAccessControl.Columns(0).HeaderText + strDirection

    For i As Integer = 0 To gvwAccessControl.Columns.Count - 2
      gvwAccessControl.Columns(i).HeaderText = gvwAccessControl.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
      If gvwAccessControl.Columns(i).SortExpression = e.SortExpression Then
        gvwAccessControl.Columns(i).HeaderText = gvwAccessControl.Columns(i).HeaderText + strDirection
      End If
    Next

  End Sub

  Protected Sub lstSearchType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchType.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchType, GeneralManager.GetAccessControlBrowseTypeDefault)
  End Sub

  Protected Sub lstSearchAccessValue_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchAccessValue.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchAccessValue, GeneralManager.GetAccessControlBrowseAccessDefault)
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Private Function GridHasSelectedRows() As Boolean
    'Check if there is at least 1 selected row
    For Each gvr As GridViewRow In gvwAccessControl.Rows
      If gvr.RowType = DataControlRowType.DataRow Then
        Dim chkSelect As CheckBox = CType(gvr.FindControl("chkSelect"), CheckBox)
        If chkSelect.Checked Then
          Return True
        End If
      End If
    Next
    Return False
  End Function

  Protected Sub dtsAccessControl_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsAccessControl.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Protected Sub cvActiveFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)

    If IsDate(txtActiveFrom.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

  Protected Sub cvActiveUntil_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)

    If IsDate(txtActiveUntil.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction()

    Call UserManager.GetIsRestrictedAccess("SDUA001", False)

    'If UserManager.GetIsRestrictedAccess("USAC004", True) Then
    '  btnAddNewAccessControl.Enabled = False
    '  btnAddNewAccessControl.CssClass = "cssButtonDisabled"
    'End If

    'If UserManager.GetIsRestrictedAccess("USAC005", True) Then
    '  btnRevoke.Enabled = False
    '  btnRevoke.CssClass = "cssButtonDisabled"
    'End If

    'If UserManager.GetIsRestrictedAccess("USAC006", True) Then
    '  btnSetActiveDate.Enabled = False
    '  btnSetActiveDate.CssClass = "cssButtonMidDisabled"
    'End If

  End Sub

#End Region

End Class

