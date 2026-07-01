
Partial Class SystemUserBrowse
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
      pnlSearch.Visible = False
      If Request.QueryString("type") IsNot Nothing Then
        If Request.QueryString("type") = "N" Then
          SetEmployeeDepartment()

        Else
          pnlSearch.Visible = True
          SetEmployeeID()
        End If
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
        lblViewUserList.Text = Resources.Caption.ViewUserList
        lblSearchSystemDesc.Text = Resources.Caption.SystemDesc
        lblSearchSystemCompanyName.Text = Resources.Caption.AppDesc
        lblSearchEmployeeID.Text = Resources.Caption.EmployeeID
        lblSearchEmployeeName.Text = Resources.Caption.EmployeeName
        lblSearchDepartment.Text = Resources.Caption.Department

        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        btnSearchServer.Text = Resources.Caption.ButtonSearch
        btnUpdateConnStatus.Text = Resources.Caption.ButtonUpdateConnStatus
        lblPageTitle.Text = Resources.Caption.ScreenSystemUserBrowse
        Page.Title = Resources.Caption.ScreenSystemUserBrowse

        gvwServer.Columns(0).HeaderText = Resources.Caption.SystemDesc & " ▲"
        gvwServer.Columns(1).HeaderText = Resources.Caption.AppDesc
        gvwServer.Columns(2).HeaderText = Resources.Caption.Remarks
        gvwServer.Columns(3).HeaderText = Resources.Caption.ConnStatus
        gvwServer.Columns(4).HeaderText = Resources.Caption.ButtonAddNew
        gvwServer.Columns(5).HeaderText = Resources.Caption.Details
        gvwServer.EmptyDataText = Resources.Message.GridNoRecord


        'lblWarning.Text = SystemAccessManager.GetServersStatus()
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
    Call CheckRestriction_BrowseMode_AddUpdateConnStatusButton()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    If Not IsPostBack Then

    End If
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchServer_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    gvwServer.DataBind()
  End Sub

  Protected Sub btnUpdateConnStatus_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim i As Integer = 0
    Dim objSystemAccess As New SystemAccess
    Dim objMessage As MessageObject = New MessageObject
    For i = 0 To gvwServer.Rows.Count - 1
      objSystemAccess = New SystemAccess

      Dim txtSystemCode As HiddenField = CType(gvwServer.Rows(i).Cells(0).FindControl("txtSystemCode"), HiddenField)
      Dim lblConnStatus As Label = CType(gvwServer.Rows(i).Cells(3).FindControl("lblConnStatus"), Label)
      Dim lnkAddNew As HyperLink = CType(gvwServer.Rows(i).Cells(0).FindControl("lnkAddNew"), HyperLink)
      Dim lnkAddNewTechnician As HyperLink = CType(gvwServer.Rows(i).Cells(0).FindControl("lnkAddNewTechnician"), HyperLink)

      objSystemAccess = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)

      lblConnStatus.Text = SystemAccessManager.TestDatabaseConnection(objSystemAccess)
      If lblConnStatus.Text = Resources.Caption.OK Then
        lblConnStatus.CssClass = "cssLabelOK"
      Else
        lblConnStatus.CssClass = "cssLabelError"
      End If

      Dim lnkSystemDesc As HyperLink = CType(gvwServer.Rows(i).Cells(0).FindControl("lnkSystemDesc"), HyperLink)
      Dim lnkSystemCompany As HyperLink = CType(gvwServer.Rows(i).Cells(0).FindControl("lnkSystemCompany"), HyperLink)
      Dim lnkRemark As HyperLink = CType(gvwServer.Rows(i).Cells(0).FindControl("lnkRemark"), HyperLink)
      If lblConnStatus.Text <> Resources.Caption.OK Then
        lnkSystemDesc.NavigateUrl = ""
        lnkSystemCompany.NavigateUrl = ""
        lnkRemark.NavigateUrl = ""
        lnkAddNew.Visible = False
        If objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then lnkAddNewTechnician.Visible = False
      End If
    Next
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwServer_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwServer.DataBound
    btnUpdateConnStatus_Click(Me, Nothing)
    Dim i As Integer
    For i = 0 To gvwServer.Rows.Count - 1
      Dim lblConnStatus As Label = CType(gvwServer.Rows(i).Cells(3).FindControl("lblConnStatus"), Label)
      If lblConnStatus.Text = Resources.Caption.OK Then

      Else
        lblWarning.Text = Resources.Message.FailedServer
      End If

    Next
  

  End Sub

  Protected Sub gvwServer_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwServer.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then

      Dim lblConnStatus As Label = CType(e.Row.Cells(3).FindControl("lblConnStatus"), Label)
      If lblConnStatus.Text = Resources.Caption.OK Then
        lblConnStatus.CssClass = "cssLabelOK"
      Else
        lblConnStatus.CssClass = "cssLabelError"
      End If

      Dim lnkSystemDesc As HyperLink = CType(e.Row.Cells(0).FindControl("lnkSystemDesc"), HyperLink)
      Dim lnkSystemCompany As HyperLink = CType(e.Row.Cells(0).FindControl("lnkSystemCompany"), HyperLink)
      Dim lnkRemark As HyperLink = CType(e.Row.Cells(0).FindControl("lnkRemark"), HyperLink)
      Dim lnkAddNew As HyperLink = CType(e.Row.Cells(0).FindControl("lnkAddNew"), HyperLink)
      Dim lnkAddNewTechnician As HyperLink = CType(e.Row.Cells(0).FindControl("lnkAddNewTechnician"), HyperLink)
      Dim lnkModify As HyperLink = CType(e.Row.Cells(0).FindControl("lnkModify"), HyperLink)
      Dim lnkModifyTechnician As HyperLink = CType(e.Row.Cells(0).FindControl("lnkModifyTechnician"), HyperLink)
      Dim txtSystemCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtSystemCode"), HiddenField)
      Dim txtNavigateUrl As HiddenField = CType(e.Row.Cells(1).FindControl("txtNavigateUrl"), HiddenField)
      Dim txtUserIDValue As HiddenField = CType(e.Row.Cells(0).FindControl("txtUserIDValue"), HiddenField)
      Dim txtApprover1By As HiddenField = CType(e.Row.Cells(0).FindControl("txtApprover1By"), HiddenField)
      Dim txtApprover2By As HiddenField = CType(e.Row.Cells(0).FindControl("txtApprover2By"), HiddenField)
      Dim objMessage As MessageObject = New MessageObject
      If txtNavigateUrl.Value <> "" Then
        lnkSystemDesc.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value
        lnkSystemCompany.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value
        lnkRemark.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value
        lnkAddNew.NavigateUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&eid=" & Request.QueryString("eid")
        lnkModify.NavigateUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&id=" & txtUserIDValue.Value.Trim & "&sourceTable=" & lstSourceTableType.SelectedValue
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
          lnkAddNewTechnician.NavigateUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry").Replace("User", "Technician") & "?t=" & txtSystemCode.Value & "&eid=" & Request.QueryString("eid")
          lnkModifyTechnician.NavigateUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry").Replace("User", "Technician") & "?t=" & txtSystemCode.Value & "&id=" & txtUserIDValue.Value.Trim & "&sourceTable=" & lstSourceTableType.SelectedValue
        End If
      Else
        lnkSystemDesc.NavigateUrl = ""
        lnkSystemCompany.NavigateUrl = ""
        lnkRemark.NavigateUrl = ""

      End If
      If Request.QueryString("type") IsNot Nothing Then
        lnkSystemDesc.NavigateUrl = ""
        lnkSystemCompany.NavigateUrl = ""
        lnkRemark.NavigateUrl = ""
        lnkAddNew.NavigateUrl = lnkAddNew.NavigateUrl & "&type=" & Request.QueryString("type")
        lnkModify.NavigateUrl = lnkModify.NavigateUrl & "&type=" & Request.QueryString("type")
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
          lnkAddNewTechnician.NavigateUrl = lnkAddNewTechnician.NavigateUrl & "&type=" & Request.QueryString("type")
          lnkModifyTechnician.NavigateUrl = lnkModifyTechnician.NavigateUrl & "&type=" & Request.QueryString("type")
        End If
        If Request.QueryString("type") = "N" Then
          lnkAddNew.Visible = True
          If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then lnkAddNewTechnician.Visible = True
          lnkModify.Visible = False
          lnkModifyTechnician.Visible = False

          'If user is already exist, hide the link
          If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") = True And lnkSystemDesc.Text.Contains("Travel") = True Then
            Dim intUserID As Integer = HDPManager.GetTechnicianIDByEmployeeID(txtSystemCode.Value, Request.QueryString("eid"), objMessage)
            If intUserID = 0 Then
              lnkAddNewTechnician.Visible = True
            Else
              lnkAddNewTechnician.Visible = False
            End If
            intUserID = HDPManager.GetUserIDByEmployeeID(txtSystemCode.Value, Request.QueryString("eid"), objMessage)
            If intUserID = 0 Then
              lnkAddNew.Visible = True
            Else
              lnkAddNew.Visible = False
            End If
          Else
            CheckDuplicateAccount(txtSystemCode.Value, lnkAddNew)
            If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
              CheckDuplicateAccount(txtSystemCode.Value, lnkAddNewTechnician)
            End If

          End If
        Else
          gvwServer.Columns(4).HeaderText = Resources.Caption.Modify
          lnkAddNew.Visible = False
          lnkAddNewTechnician.Visible = False
          lnkModify.Visible = True
          If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
            Dim intUserID As Integer = HDPManager.GetUserIDByEmployeeID(txtSystemCode.Value, txtSearchEmployeeID.Text, objMessage)
            If intUserID = 0 Then
              lnkModify.Visible = False
            Else
              lnkModify.Visible = True
              lnkModify.NavigateUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&id=" & intUserID & "&sourceTable=" & lstSourceTableType.SelectedValue & "&type=" & Request.QueryString("type")
            End If
            intUserID = HDPManager.GetTechnicianIDByEmployeeID(txtSystemCode.Value, txtSearchEmployeeID.Text, objMessage)
            If intUserID = 0 Then
              lnkModifyTechnician.Visible = False
            Else
              lnkModifyTechnician.Visible = True
              If lnkModify.Visible = True Then
                lnkModifyTechnician.Text = "Modify Handler"
              End If
            End If
          End If
        End If

      Else
        lnkAddNew.Visible = True
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then lnkAddNewTechnician.Visible = True
        lnkModify.Visible = False
        lnkModifyTechnician.Visible = False
        gvwServer.Columns(4).Visible = False

        'Dim blnLimitedAdmin As Boolean = False
        'Dim blnAllModules As Boolean = False
        'If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Then
        '  blnLimitedAdmin = True
        'End If
        'If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Then
        '  blnAllModules = True
        'End If
        'If blnLimitedAdmin = False And blnAllModules = False Then

        '  If txtApprover1By.Value <> GeneralManager.GetCurrentUserID And txtApprover2By.Value <> GeneralManager.GetCurrentUserID Then
        '    e.Row.Visible = False

        '  End If

        'End If

      End If

    End If
  End Sub

  Protected Sub gvwServer_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvwServer.RowEditing
    gvwServer.EditIndex = e.NewEditIndex
    gvwServer.DataBind()
  End Sub

  Protected Sub gvwServer_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwServer.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select


    For i = 0 To gvwServer.Columns.Count - 1
      gvwServer.Columns(i).HeaderText = _
        gvwServer.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next


    Select Case e.SortExpression
      Case "System_Description"
        gvwServer.Columns(0).HeaderText = gvwServer.Columns(0).HeaderText + strDirection
      Case "System_Owner"
        gvwServer.Columns(1).HeaderText = gvwServer.Columns(1).HeaderText + strDirection
      Case "Remark"
        gvwServer.Columns(2).HeaderText = gvwServer.Columns(2).HeaderText + strDirection
      Case Else
        gvwServer.Columns(0).HeaderText = gvwServer.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsServers_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsServers.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Protected Sub lstSourceTableType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwServer.DataBind()
  End Sub

  Protected Sub RefreshGridServer()
    gvwServer.DataBind()
  End Sub

  Protected Sub lstSearchDepartment_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstSearchDepartment.Items.Count > 1 Then
      If lstSearchDepartment.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lstSearchDepartment, "")
      End If
      SetEmployeeDepartment()
    End If
  End Sub

  Protected Sub SetEmployeeDepartment()
    If Request.QueryString("type") IsNot Nothing Then
      If lstSearchDepartment.Items.Count > 0 And Request.QueryString("d") IsNot Nothing Then
        If lstSearchDepartment.Items.FindByValue(Request.QueryString("d")) IsNot Nothing Then
          lstSearchDepartment.SelectedValue = Request.QueryString("d")
          lstSearchDepartment.Enabled = False
          lstSearchDepartment.CssClass = "cssDropdownReadOnly"
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      End If
    End If
  End Sub

  Protected Sub SetEmployeeID()
    txtSearchEmployeeID.Text = Request.QueryString("eid")
    txtSearchEmployeeID.ReadOnly = True
    txtSearchEmployeeID.CssClass = "cssTextBoxReadOnly"
  
  End Sub

  Protected Sub CheckDuplicateAccount(ByVal rStrSystemCode As String, ByRef rLnkAddNew As HyperLink)
    Dim blnExists As Boolean = False
    Dim objMessage As MessageObject = New MessageObject
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rStrSystemCode, objMessage)
    Dim strResult As String = ""
    strResult = SystemAccessManager.GetUserLoginExists(Request.QueryString("eid"), "0", objSystemAccess)
    If strResult = Resources.Caption.OK Then
      blnExists = True
    ElseIf strResult = Resources.Caption.Failed Then
      objSystemAccess.Access_TableName = objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
      strResult = SystemAccessManager.GetUserLoginExists(Request.QueryString("eid"), "0", objSystemAccess)
      If strResult = Resources.Caption.OK Then blnExists = True
    End If

    If blnExists = True Then rLnkAddNew.Visible = False
  End Sub
#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("SUBR001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddUpdateConnStatusButton()

    If (UserManager.GetIsRestrictedAccess("SUBR002", True)) Then
      btnUpdateConnStatus.Enabled = False
      btnUpdateConnStatus.CssClass = "cssButtonLongDisabled"
    End If

  End Sub



#End Region
End Class
