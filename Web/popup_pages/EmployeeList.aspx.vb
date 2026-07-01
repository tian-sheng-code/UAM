
Partial Class EmployeeList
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
      lblPageTitle.Text = Resources.Caption.ScreenEmployeeBrowse

      lblEmpID.Text = Resources.Caption.EmployeeID
      lblEmpName.Text = Resources.Caption.EmployeeName
      'lblPseudoID.Text = Resources.Caption.PseudoID
      lblOrgStructShortName.Text = Resources.Caption.CompanyName
      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblStatus.Text = Resources.Caption.Status
      lblHOD.Text = Resources.Caption.HOD
      lblJoinedDateFrom.Text = Resources.Caption.JoinedDateFrom
      lblJoinedDateTo.Text = Resources.Caption.JoinedDateTo
      lblReportingTo.Text = Resources.Caption.ReportingTo
      btnSearchEmployee.Text = Resources.Caption.ButtonSearch

      gvwUsers.Columns(0).HeaderText = Resources.Caption.EmployeeID
      gvwUsers.Columns(1).HeaderText = Resources.Caption.EmployeeName
      gvwUsers.Columns(2).HeaderText = Resources.Caption.CompanyName
      gvwUsers.Columns(3).HeaderText = ""
      gvwUsers.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_NonHRLogin()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    If Not Page.IsPostBack Then
      If (Request.QueryString("t") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      ElseIf (Request.QueryString("c") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      ElseIf (Request.QueryString("d") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      ElseIf (Request.QueryString("sourceTable") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      ElseIf (Request.QueryString("pv1") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      End If

    End If


  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwUsers.DataBind()
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwUsers_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwUsers.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwUsers.Columns.Count - 1
      gvwUsers.Columns(i).HeaderText = gvwUsers.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Employee_ID"
        gvwUsers.Columns(0).HeaderText = gvwUsers.Columns(0).HeaderText + strDirection
      Case "Email"
        gvwUsers.Columns(3).HeaderText = gvwUsers.Columns(3).HeaderText + strDirection
      Case "OrgStruct_Short_Name"
        gvwUsers.Columns(2).HeaderText = gvwUsers.Columns(2).HeaderText + strDirection
      Case Else
        gvwUsers.Columns(1).HeaderText = gvwUsers.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub gvwUsers_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwUsers.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim objEmployee As Employee = e.Row.DataItem
      Dim btnSelect As Button = DirectCast(e.Row.FindControl("btnSelect"), Button)
      btnSelect.Text = Resources.Caption._Select
      btnSelect.Attributes.Add("onclick", "javascript:setParentWindowValue('" & objEmployee.Employee_ID.ToString & "','" & objEmployee.Employee_Name & "','" & objEmployee.Employee_Name & "','" & objEmployee.Employee_ID.ToString & "');")
    End If
  End Sub

  Protected Sub lstReportingTo_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstReportingTo.Items.Count > 1 Then
      If lstReportingTo.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lstReportingTo, "")
      ElseIf lstReportingTo.Items(0).Value = "" And lstReportingTo.Items(0).Text = "" Then
        lstReportingTo.Items.RemoveAt(0)
        Call GeneralManager.AddBlankDropDownAll(lstReportingTo, "")
      End If
      CheckRestriction_NonHRLogin()
    End If
  End Sub

  Protected Sub lstHOD_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstHOD.Items.Count > 1 Then
      If lstHOD.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lstHOD, "")
      ElseIf lstHOD.Items(0).Value = "" And lstHOD.Items(0).Text = "" Then
        lstHOD.Items.RemoveAt(0)
        Call GeneralManager.AddBlankDropDownAll(lstHOD, "")
      End If
      CheckRestriction_NonHRLogin()
    End If
  End Sub


  Protected Sub cvSearchJoinedDateFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtSearchJoinedDateFrom.Text) Then
      If GeneralManager.CheckDateValidation(txtSearchJoinedDateFrom.Text, txtSearchJoinedDateTo.Text) = True Then
        args.IsValid = True
      Else
        args.IsValid = False
      End If
    Else
      args.IsValid = False
    End If

  End Sub

  Protected Sub cvSearchJoinedDateTo_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtSearchJoinedDateTo.Text) Then
      If GeneralManager.CheckDateValidation(txtSearchJoinedDateFrom.Text, txtSearchJoinedDateTo.Text) = True Then
        args.IsValid = True
      Else
        args.IsValid = False
      End If
    Else
      args.IsValid = False
    End If
  End Sub


#End Region

#Region "Restricted Objects"


  Private Sub CheckRestriction_NonHRLogin()

    Dim objMessage As MessageObject = New MessageObject
    Dim blnAllowFilter As Boolean = Not UserManager.GetIsRestrictedAccess("EMHD024", True)
        If Request.QueryString("pv1").ToString = "System" Then
            blnAllowFilter = False
        End If

        Dim currUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, Nothing)
        If (currUser) IsNot Nothing Then
            blnAllowFilter = True
        End If

        If lstReportingTo.Items.FindByValue(GeneralManager.GetCurrentUserID) IsNot Nothing And Not blnAllowFilter Then
      lstReportingTo.Enabled = False
      lstReportingTo.CssClass = "cssDropdownReadOnly"
      lstHOD.Enabled = False
      lstHOD.CssClass = "cssDropdownReadOnly"

      Dim objEmployee As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
      If objEmployee IsNot Nothing Then
        If objEmployee.PositionType_Code = "HOD" Then
          lstHOD.SelectedValue = GeneralManager.GetCurrentUserID
        Else
          lstReportingTo.SelectedValue = GeneralManager.GetCurrentUserID
        End If
      Else
        If lstReportingTo.Items.FindByValue(GeneralManager.GetCurrentUserID) Is Nothing Then
          lstReportingTo.Items.Add(New ListItem(GeneralManager.GetCurrentUserID, GeneralManager.GetCurrentUserID))
        End If
        lstReportingTo.SelectedValue = GeneralManager.GetCurrentUserID
      End If
    Else
      If lstReportingTo.Items.FindByValue(GeneralManager.GetCurrentUserID) Is Nothing Then
        lstReportingTo.Items.Add(New ListItem(GeneralManager.GetCurrentUserID, GeneralManager.GetCurrentUserID))
      End If
    End If

  End Sub


  Private Sub CheckRestriction_BrowseMode_Screen()

    'Call UserManager.GetIsRestrictedAccess("COHD001", False)

  End Sub

#End Region

End Class

