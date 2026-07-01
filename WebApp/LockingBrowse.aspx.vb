
Partial Class LockingBrowse
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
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

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblSection.Text = Resources.Caption.Section
      lblRecordID.Text = Resources.Caption.RecordID
      lblUserID.Text = Resources.Caption.UserID
      lblUserName.Text = Resources.Caption.UserName

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblPageTitle.Text = Resources.Caption.ScreenLockingBrowse
      Page.Title = Resources.Caption.ScreenLockingBrowse
      btnSearchLocking.Text = Resources.Caption.ButtonSearch
      btnUnlock.Text = Resources.Caption.ButtonUnlock
      btnUnlockOK.Text = Resources.Caption.ButtonUnlock
      btnUnlockCancel.Text = Resources.Caption.ButtonCancel

      litUnlockConfirmation.Text = Resources.Message.UnlockConfirmation

      gvwLocking.Columns(0).HeaderText = Resources.Caption.SectionDescription
      gvwLocking.Columns(1).HeaderText = Resources.Caption.RecordID
      gvwLocking.Columns(2).HeaderText = Resources.Caption.UserID
      gvwLocking.Columns(3).HeaderText = Resources.Caption.UserName
      gvwLocking.Columns(4).HeaderText = Resources.Caption.LockedDate & " ▲"
      gvwLocking.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_UnlockButton()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchLocking_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwLocking.DataBind()
  End Sub

  Protected Sub btnUnlock_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()

    'Looping through all the rows in the GridView
    For Each row As GridViewRow In gvwLocking.Rows
      Dim checkbox As CheckBox = CType(row.FindControl("chkUnlock"), CheckBox)

      'Check if the checkbox is checked. 
      If checkbox.Checked Then
        'Retrieve the Section ID, Record ID and User ID
        Dim strSectionID As String = gvwLocking.DataKeys(row.RowIndex).Item(0).ToString
        Dim strRecordID As String = gvwLocking.DataKeys(row.RowIndex).Item(1).ToString
        Dim strUserID As String = gvwLocking.DataKeys(row.RowIndex).Item(2).ToString

        ' Pass the value of the selected IDs to the Delete command.
        dtsLocking.DeleteParameters("rStrSectionID").DefaultValue = strSectionID
        dtsLocking.DeleteParameters("rStrRecordID").DefaultValue = strRecordID
        dtsLocking.DeleteParameters("rStrUserID").DefaultValue = strUserID
        dtsLocking.Delete()
      End If
    Next row

    'Remove all expired lockings
    Call LockingManager.DeleteExpiredLockings(objMessage)
    gvwLocking.DataBind()

    If (objMessage.MsgCode <> "") Then
      Call ShowPopupMessage(objMessage.MsgCode, objMessage.MsgType)
    End If

  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwLocking_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwLocking.DataBound
    If gvwLocking.Rows.Count = 0 Then
      btnUnlock.Enabled = False
      btnUnlock.CssClass = "cssButtonDisabled"
    Else
      btnUnlock.Enabled = True
      btnUnlock.CssClass = "cssButton"
    End If
    
  End Sub

  Protected Sub gvwLocking_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwLocking.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      'Change date format for Lock_Date. 
      'Format take from GeneralManager.GetDateTimeReadOnlyFormat
      'e.Row.Cells(4).Text = Format(Convert.ToDateTime(e.Row.Cells(4).Text), GeneralManager.GetDateTimeReadOnlyFormatConfig)
    End If

  End Sub

  Protected Sub gvwLocking_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwLocking.Sorting
    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwLocking.Columns(0).HeaderText = gvwLocking.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwLocking.Columns(1).HeaderText = gvwLocking.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwLocking.Columns(2).HeaderText = gvwLocking.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwLocking.Columns(3).HeaderText = gvwLocking.Columns(3).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwLocking.Columns(4).HeaderText = gvwLocking.Columns(4).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Section_ID"
        gvwLocking.Columns(0).HeaderText = gvwLocking.Columns(0).HeaderText + strDirection
      Case "Record_ID"
        gvwLocking.Columns(1).HeaderText = gvwLocking.Columns(1).HeaderText + strDirection
      Case "User_ID"
        gvwLocking.Columns(2).HeaderText = gvwLocking.Columns(2).HeaderText + strDirection
      Case "User_Name"
        gvwLocking.Columns(3).HeaderText = gvwLocking.Columns(3).HeaderText + strDirection
      Case Else
        gvwLocking.Columns(4).HeaderText = gvwLocking.Columns(4).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub gvwLocking_CheckAll(ByVal sender As Object, ByVal e As System.EventArgs)
    'HeaderRow CheckAll-Checkbox
    Dim chkSelectAll As CheckBox = CType(sender, CheckBox)

    'Check the checkbox in every row
    For Each gvr As GridViewRow In gvwLocking.Rows
      If gvr.RowType = DataControlRowType.DataRow Then
        Dim chkUnlock As CheckBox = CType(gvr.FindControl("chkUnlock"), CheckBox)
        chkUnlock.Checked = chkSelectAll.Checked
      End If
    Next
  End Sub

  Protected Sub ddlSearchSectionID_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlSearchSectionID.DataBound
    Call GeneralManager.AddBlankDropDownAll(ddlSearchSectionID, "")
  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub dtsLocking_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsLocking.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("LOCK001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_UnlockButton()

    If (UserManager.GetIsRestrictedAccess("LOCK002", True)) Then
      btnUnlock.Enabled = False
      btnUnlock.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region

End Class
