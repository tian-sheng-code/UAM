
Partial Class EmployeeBrowse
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
      lblEmpID.Text = Resources.Caption.EmployeeID
      lblEmpName.Text = Resources.Caption.EmployeeName
      'lblPseudoID.Text = Resources.Caption.PseudoID
      lblOrgStructShortName.Text = Resources.Caption.CompanyName
      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblStatus.Text = Resources.Caption.Status
      lblJoinedDateFrom.Text = Resources.Caption.JoinedDateFrom
      lblJoinedDateTo.Text = Resources.Caption.JoinedDateTo
      lblReportingTo.Text = Resources.Caption.ReportingTo
      lblHOD.Text = Resources.Caption.HOD
      lblSearchPanel.Text = Resources.Caption.SearchPanel
      cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
      cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"

      btnSearchEmployee.Text = Resources.Caption.ButtonSearch
      btnAddNewEmployee.Text = Resources.Caption.ButtonAddNew
      lblPageTitle.Text = Resources.Caption.ScreenEmployeeBrowse
      Page.Title = Resources.Caption.ScreenEmployeeBrowse

      gvwEmployee.Columns(0).HeaderText = Resources.Caption.EmployeeID
      gvwEmployee.Columns(1).HeaderText = Resources.Caption.EmployeeName & " ▲"
      gvwEmployee.Columns(2).HeaderText = Resources.Caption.PseudoID
      gvwEmployee.Columns(3).HeaderText = Resources.Caption.OrgStructName
      gvwEmployee.Columns(4).HeaderText = Resources.Caption.JoinedDate
      gvwEmployee.Columns(5).HeaderText = Resources.Caption.EmployeeStatus
      gvwEmployee.Columns(6).HeaderText = Resources.Caption.AdminStatus
      gvwEmployee.Columns(7).HeaderText = Resources.Caption.ITStatus
      gvwEmployee.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_AddNewEmployeeButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()
    Call CheckRestriction_NonHRLogin()
    Call CheckRestriction_BrowseMode_ITStatus()
    Call CheckRestriction_BrowseMode_AdminStatus()
  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    cexSearchJoinedDateFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexSearchJoinedDateTo.Format = GeneralManager.GetDateTimeEntryFormatConfig

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchEmployee_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwEmployee.DataBind()
  End Sub

  Protected Sub btnAddNewEmployee_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("EmployeeEntry.aspx")
  End Sub

#End Region

#Region "Sub / Function"
   

  Protected Sub gvwEmployee_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwEmployee.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwEmployee.Columns.Count - 1
      gvwEmployee.Columns(i).HeaderText = gvwEmployee.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Employee_ID"
        gvwEmployee.Columns(0).HeaderText = gvwEmployee.Columns(0).HeaderText + strDirection
      Case "Pseudo_ID"
        gvwEmployee.Columns(2).HeaderText = gvwEmployee.Columns(2).HeaderText + strDirection
      Case "OrgStruct_ShortName"
        gvwEmployee.Columns(3).HeaderText = gvwEmployee.Columns(3).HeaderText + strDirection
      Case "Joined_Date"
        gvwEmployee.Columns(4).HeaderText = gvwEmployee.Columns(4).HeaderText + strDirection
      Case "Status_Desc"
        gvwEmployee.Columns(5).HeaderText = gvwEmployee.Columns(5).HeaderText + strDirection
      Case Else
        gvwEmployee.Columns(1).HeaderText = gvwEmployee.Columns(1).HeaderText + strDirection
    End Select

  End Sub



 

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetMasterBrowseStatusDefault)
  End Sub

  Protected Sub dtsEmployees_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsEmployees.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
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

    'Dim objUserHR As User
    'Dim objUserITGroup As User
    'Dim objUserAdminGroup As User
    'Dim objLimitedAdmin As User
    'Dim objUserAdmin As User
    Dim objMessage As MessageObject = New MessageObject
    'objUserHR = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, objMessage)
    'objUserITGroup = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupADMIN, objMessage)
    'objUserAdminGroup = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupIT, objMessage)
    'objLimitedAdmin = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
    'objUserAdmin = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
    'If objUserHR Is Nothing And objUserAdmin Is Nothing And objUserITGroup Is Nothing And objUserAdminGroup Is Nothing And objLimitedAdmin Is Nothing And lstReportingTo.Items.FindByValue(GeneralManager.GetCurrentUserID) IsNot Nothing Then
    Dim blnAllowFilter As Boolean = Not UserManager.GetIsRestrictedAccess("EMHD024", True)
    If lstReportingTo.Items.FindByValue(GeneralManager.GetCurrentUserID) IsNot Nothing And Not blnAllowFilter Then
      lstReportingTo.Enabled = False
      lstReportingTo.CssClass = "cssDropdownReadOnly"
      lstHOD.Enabled = False
      lstHOD.CssClass = "cssDropdownReadOnly"
      lstSearchStatus.Enabled = False
      lstSearchStatus.CssClass = "cssDropdownReadOnly"

      btnAddNewEmployee.Visible = False
      btnAddNewEmployee.CssClass = "cssButton"
      Dim objEmployee As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
      If objEmployee IsNot Nothing Then
        If objEmployee.PositionType_Code = "HOD" Then
          lstHOD.SelectedValue = GeneralManager.GetCurrentUserID
        Else
          lstReportingTo.SelectedValue = GeneralManager.GetCurrentUserID
        End If
      Else
        lstReportingTo.SelectedValue = GeneralManager.GetCurrentUserID
      End If


    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("EMHD001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewEmployeeButton()

    If (UserManager.GetIsRestrictedAccess("EMHD004", True)) Then
      btnAddNewEmployee.Visible = False
      btnAddNewEmployee.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("EMHD003", True)) Then
      gvwEmployee.Enabled = False
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_ITStatus()

    If (UserManager.GetIsRestrictedAccess("EMHD026", True)) Then
      gvwEmployee.Columns(7).Visible = False
    End If

  End Sub


  Private Sub CheckRestriction_BrowseMode_AdminStatus()

    If (UserManager.GetIsRestrictedAccess("EMHD027", True)) Then
      gvwEmployee.Columns(6).Visible = False
    End If

  End Sub
#End Region

End Class
