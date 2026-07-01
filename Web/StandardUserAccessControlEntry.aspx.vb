
Partial Class StandardUserAccessControlEntry
  Inherits BasePage

#Region "Common Variables"
  ReadOnly insertTypeAccessible As String = "Accessible"
  ReadOnly insertTypeRestriction As String = "Restriction"
#End Region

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
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenAccessControlBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenAccessControlEntry
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenAccessControlEntry

      lblSearchFunctions.Text = Resources.Caption.SearchFunctions
      lblSearchUserOrGroup.Text = Resources.Caption.SearchUserGroup
      lblResultFunctions.Text = Resources.Caption.Functions
      lblResultUserOrGroup.Text = Resources.Caption.UserGroups
      lblObject.Text = Resources.Caption._Object
      lblType.Text = Resources.Caption.UserGroupType
      lblUserGroupID.Text = Resources.Caption.UserGroupID
      lblUserGroupName.Text = Resources.Caption.UserGroupName
      lblStatus.Text = Resources.Caption.Status

      btnSearchFunctions.Text = Resources.Caption.ButtonSearch
      btnSearchUserOrGroup.Text = Resources.Caption.ButtonSearch
      btnAccessible.Text = Resources.Caption.ButtonAccessible
      btnRestriction.Text = Resources.Caption.ButtonRestriction
      btnClose.Text = Resources.Caption.ButtonClose

      cvActiveFrom.ErrorMessage = Resources.Message.ActiveFromFormat
      cvActiveUntil.ErrorMessage = Resources.Message.ActiveUntilFormat

      gvwFunctions.Columns(0).HeaderText = Resources.Caption._Object & " ▲"
      gvwFunctions.EmptyDataText = Resources.Message.GridNoRecord

      gvwUserOrGroup.Columns(0).HeaderText = Resources.Caption.UserGroupType & " ▲"
      gvwUserOrGroup.Columns(1).HeaderText = Resources.Caption.UserGroupID
      gvwUserOrGroup.Columns(2).HeaderText = Resources.Caption.UserGroupName
      gvwUserOrGroup.Columns(3).HeaderText = Resources.Caption.Status
      gvwUserOrGroup.EmptyDataText = Resources.Message.GridNoRecord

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



  End Sub

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '-----------------------------------------------------------------------------------------

    CheckRestriction()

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

  Protected Sub btnSearchFunctions_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearchFunctions.Click
    gvwFunctions.DataBind()
  End Sub

  Protected Sub btnSearchUserOrGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearchUserOrGroup.Click
    gvwUserOrGroup.DataBind()
  End Sub

  Protected Sub gvwFunctions_CheckAll(ByVal sender As Object, ByVal e As System.EventArgs)
    'HeaderRow CheckAll-Checkbox
    Dim chkSelectAll As CheckBox = CType(sender, CheckBox)

    'Check the checkbox in every row
    For Each gvr As GridViewRow In gvwFunctions.Rows
      If gvr.RowType = DataControlRowType.DataRow Then
        Dim chkSelect As CheckBox = CType(gvr.FindControl("chkSelect"), CheckBox)
        chkSelect.Checked = chkSelectAll.Checked
      End If
    Next
  End Sub

  Protected Sub gvwUserOrGroup_CheckAll(ByVal sender As Object, ByVal e As System.EventArgs)
    'HeaderRow CheckAll-Checkbox
    Dim chkSelectAll As CheckBox = CType(sender, CheckBox)

    'Check the checkbox in every row
    For Each gvr As GridViewRow In gvwUserOrGroup.Rows
      If gvr.RowType = DataControlRowType.DataRow Then
        Dim chkSelect As CheckBox = CType(gvr.FindControl("chkSelect"), CheckBox)
        chkSelect.Checked = chkSelectAll.Checked
      End If
    Next
  End Sub

  Protected Sub btnAccessible_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAccessible.Click
    If GridHasSelectedRows(gvwFunctions) And GridHasSelectedRows(gvwUserOrGroup) Then
      hdfInsertType.Value = Me.insertTypeAccessible
      mpeSetActiveDate.Show()
    Else
      Call ShowPopupMessage(Resources.Message.SelectObjectAndUserOrGroup, "I")
    End If
  End Sub

  Protected Sub btnRestriction_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRestriction.Click
    If GridHasSelectedRows(gvwFunctions) And GridHasSelectedRows(gvwUserOrGroup) Then
      hdfInsertType.Value = Me.insertTypeRestriction
      mpeSetActiveDate.Show()
    Else
      Call ShowPopupMessage(Resources.Message.SelectObjectAndUserOrGroup, "I")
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

    Select Case hdfInsertType.Value
      Case Me.insertTypeAccessible
        InsertAccessible()
      Case Me.insertTypeRestriction
        InsertRestriction()
    End Select

  End Sub

  Protected Sub btnSetActiveDateCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSetActiveDateCancel.Click
    lblValActiveDates.Text = ""
    mpeSetActiveDate.Hide()
  End Sub

  Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.Click
    Response.Redirect("StandardUserAccessControlBrowse.aspx?t=" & Request.QueryString("t"))
  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

  Private Function InsertAccessible() As String

    'Loop thru user/group grid
    For Each gvrUserOrGroup As GridViewRow In gvwUserOrGroup.Rows
      If gvrUserOrGroup.RowType = DataControlRowType.DataRow Then
        Dim chkSelect As CheckBox = CType(gvrUserOrGroup.FindControl("chkSelect"), CheckBox)

        If chkSelect.Checked Then
          Dim objMessage As New MessageObject
          Dim objStandardUser As New StandardUser
          objStandardUser.UserGroup_Type = gvwUserOrGroup.DataKeys(gvrUserOrGroup.DataItemIndex).Values("UserGroup_Type")
          objStandardUser.UserGroup_ID = gvwUserOrGroup.DataKeys(gvrUserOrGroup.DataItemIndex).Values("UserGroup_ID")

          'Loop thru functions grid
          For Each gvrFunctions As GridViewRow In gvwFunctions.Rows
            If gvrFunctions.RowType = DataControlRowType.DataRow Then
              Dim chkSelectFunction As CheckBox = CType(gvrFunctions.FindControl("chkSelect"), CheckBox)
              'If selected, then insert access control
              If chkSelectFunction.Checked Then
                objStandardUser.Company_Code = StandardUserDB.GetCurrentCompanyCode(Request.QueryString("t"), objMessage) 'GeneralManager.GetCurrentCompanyCode
                objStandardUser.Object_ID = gvwFunctions.DataKeys(gvrFunctions.DataItemIndex).Values("Code")
                objStandardUser.Access_Value = "Y"
                objStandardUser.Active_From = txtActiveFrom.Text
                objStandardUser.Active_Until = txtActiveUntil.Text
                objStandardUser.Action = "INSERT"
                objStandardUser.System_Code = Request.QueryString("t")
                If StandardUserManager.IsAccessControlExist(objStandardUser) Then
                  objStandardUser.Action = "UPDATE"
                End If
                StandardUserManager.InsertUpdateAccessControl(objStandardUser)
              End If 'end if checked
            End If ' end if datarow
          Next 'end gvwFunctions loop
        End If 'end if checked
      End If ' end if datarow
    Next 'end gvwUserOrGroup loop
    Return ""

  End Function

  Private Function InsertRestriction() As String

    'Loop thru user/group grid
    For Each gvrUserOrGroup As GridViewRow In gvwUserOrGroup.Rows
      If gvrUserOrGroup.RowType = DataControlRowType.DataRow Then
        Dim chkSelect As CheckBox = CType(gvrUserOrGroup.FindControl("chkSelect"), CheckBox)

        'If selected, 
        If chkSelect.Checked Then

          Dim objStandardUser As New StandardUser
          Dim objMessage As New MessageObject
          objStandardUser.UserGroup_Type = gvwUserOrGroup.DataKeys(gvrUserOrGroup.DataItemIndex).Values("UserGroup_Type")
          objStandardUser.UserGroup_ID = gvwUserOrGroup.DataKeys(gvrUserOrGroup.DataItemIndex).Values("UserGroup_ID")

          'Loop thru functions grid
          For Each gvrFunctions As GridViewRow In gvwFunctions.Rows
            If gvrFunctions.RowType = DataControlRowType.DataRow Then
              Dim chkSelectFunction As CheckBox = CType(gvrFunctions.FindControl("chkSelect"), CheckBox)

              'If selected, then insert access control
              If chkSelectFunction.Checked Then
                objStandardUser.Company_Code = StandardUserDB.GetCurrentCompanyCode(Request.QueryString("t"), objMessage) 'GeneralManager.GetCurrentCompanyCode
                objStandardUser.Object_ID = gvwFunctions.DataKeys(gvrFunctions.DataItemIndex).Values("Code")
                objStandardUser.Access_Value = "N"
                objStandardUser.Active_From = txtActiveFrom.Text
                objStandardUser.Active_Until = txtActiveUntil.Text
                objStandardUser.System_Code = Request.QueryString("t")
                'Insertion
                objStandardUser.Action = "INSERT"
                If StandardUserManager.IsAccessControlExist(objStandardUser) Then
                  objStandardUser.Action = "UPDATE"
                End If
                StandardUserManager.InsertUpdateAccessControl(objStandardUser)

              End If 'end if checked
            End If ' end if datarow
          Next 'end gvwFunctions loop
        End If 'end if checked
      End If ' end if datarow
    Next 'end gvwUserOrGroup loop
    Return ""
  End Function

#End Region

#Region "Sub / Function"

  Protected Sub dtsFunctions_Selecting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs) Handles dtsFunctions.Selecting
    'Prevent initial binding.
    'If Not Page.IsPostBack Then
    'e.Cancel = True
    'End If
  End Sub

  Protected Sub dtsUserOrGroup_Selecting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs) Handles dtsUserOrGroup.Selecting
    'Prevent initial binding.
    'If Not Page.IsPostBack Then
    'e.Cancel = True
    'End If
  End Sub

  Protected Sub lstSearchType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchType.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchType, GeneralManager.GetAccessControlEntryTypeDefault)
  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetAccessControlEntryStatusDefault)
  End Sub

  Protected Sub gvwFunctions_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwFunctions.DataBound
    If gvwFunctions.Rows.Count > 0 Then
      'Add tooltip to the selectall checkbox in the header row
      Dim chkSelectall As CheckBox = CType(gvwFunctions.HeaderRow.FindControl("chkSelectAll"), CheckBox)
    End If
  End Sub

  Protected Sub gvwFunctions_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvwFunctions.Sorting
    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    'Default sorting column
    gvwFunctions.Columns(0).HeaderText = gvwFunctions.Columns(0).HeaderText + strDirection

    For i As Integer = 0 To gvwFunctions.Columns.Count - 2
      gvwFunctions.Columns(i).HeaderText = gvwFunctions.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
      If gvwFunctions.Columns(i).SortExpression = e.SortExpression Then
        gvwFunctions.Columns(i).HeaderText = gvwFunctions.Columns(i).HeaderText + strDirection
      End If
    Next
  End Sub

  Protected Sub gvwUserOrGroup_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwUserOrGroup.DataBound
    If gvwUserOrGroup.Rows.Count > 0 Then
      'Add tooltip to the selectall checkbox in the header row
      Dim chkSelectall As CheckBox = CType(gvwUserOrGroup.HeaderRow.FindControl("chkSelectAll"), CheckBox)
    End If
  End Sub

  Protected Sub gvwUserOrGroup_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvwUserOrGroup.Sorting
    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    'Default sorting column
    gvwUserOrGroup.Columns(0).HeaderText = gvwUserOrGroup.Columns(0).HeaderText + strDirection

    For i As Integer = 0 To gvwUserOrGroup.Columns.Count - 2
      gvwUserOrGroup.Columns(i).HeaderText = gvwUserOrGroup.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
      If gvwUserOrGroup.Columns(i).SortExpression = e.SortExpression Then
        gvwUserOrGroup.Columns(i).HeaderText = gvwUserOrGroup.Columns(i).HeaderText + strDirection
      End If
    Next
  End Sub

  Private Function GridHasSelectedRows(ByRef rGridview As GridView) As Boolean
    'Check if there is at least 1 selected row
    For Each gvr As GridViewRow In rGridview.Rows
      If gvr.RowType = DataControlRowType.DataRow Then
        Dim chkSelect As CheckBox = CType(gvr.FindControl("chkSelect"), CheckBox)
        If chkSelect.Checked Then
          Return True
        End If
      End If
    Next
    Return False
  End Function

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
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

    Call UserManager.GetIsRestrictedAccess("SDUA002", False)

    'If UserManager.GetIsRestrictedAccess("USAC004", True) Then
    '  btnAccessible.Enabled = False
    '  btnAccessible.CssClass = "cssButtonDisabled"

    '  btnRestriction.Enabled = False
    '  btnRestriction.CssClass = "cssButtonDisabled"
    'End If

  End Sub

#End Region
End Class
