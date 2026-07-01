Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.IO

Partial Class RptEmployeeInfo
  Inherits BasePage

#Region "Private Variables"

  Private Property VS_SelectAll As Boolean
    Get
      Return IIf(ViewState("_select_all") IsNot Nothing, CBool(ViewState("_select_all")), False)
    End Get
    Set(lstValue As Boolean)
      ViewState("_select_all") = lstValue
    End Set
  End Property

  Private Property VS_SelEmployeeList As Dictionary(Of String, String)
    Get
      Return IIf(ViewState("_sel_emp_list") IsNot Nothing, CType(ViewState("_sel_emp_list"), Dictionary(Of String, String)), New Dictionary(Of String, String))
    End Get
    Set(lstValue As Dictionary(Of String, String))
      ViewState("_sel_emp_list") = lstValue
    End Set
  End Property

  Private Property VS_EmployeeList As List(Of Employee)
    Get
      Return IIf(ViewState("_emp_list") IsNot Nothing, CType(ViewState("_emp_list"), List(Of Employee)), New List(Of Employee))
    End Get
    Set(lstValue As List(Of Employee))
      ViewState("_emp_list") = lstValue
    End Set
  End Property

    Private strFilePath As String = Server.MapPath("reports\EmployeeInfo\") ' GeneralManager.GetUAMPDFResult '"\\192.168.42.42\everyone\IT SW\Indri\UAM\" 'Server.MapPath("reports\EmployeeInfo\")
    Private strFileFormat As String = "{0} - {1}.pdf"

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
      btnGenerateEmpInfo.Text = Resources.Caption.ButtonGenerateEmployeeInfo
      lblPageTitle.Text = Resources.Caption.ScreenEmployeeInfoReport
      Page.Title = Resources.Caption.ScreenEmployeeInfoReport

      gvwEmployee.Columns(1).HeaderText = Resources.Caption.EmployeeID
      gvwEmployee.Columns(2).HeaderText = Resources.Caption.EmployeeName & " ▲"
      gvwEmployee.Columns(3).HeaderText = Resources.Caption.OrgStructName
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
    Dim objMessage As New MessageObject
    'If lstReportingTo.SelectedIndex = 0 And lstHOD.SelectedIndex = 0 Then
    '  ShowPopupMessage(Resources.Message.SupervisorOrHODRequired, "I")
    'Else
    VS_EmployeeList = EmployeeManager.GetEmployees(txtEmpID.Text, txtEmpName.Text, txtPseudoID.Text, lstSearchCompany.SelectedValue, "", lstSearchStatus.SelectedValue, lstReportingTo.SelectedValue, lstHOD.SelectedValue, txtSearchJoinedDateFrom.Text, txtSearchJoinedDateTo.Text, objMessage, "")
      gvwEmployee.PageIndex = 0
      BindData()
    'End If
  End Sub

  Protected Sub btnAddNewEmployee_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("EmployeeEntry.aspx")
  End Sub

  Protected Sub btnGenerateEmpInfo_Click(sender As Object, e As EventArgs)
    If VS_SelEmployeeList.Count = 0 Then Exit Sub

    If Not Directory.Exists(strFilePath) Then
      Directory.CreateDirectory(strFilePath)
      If Not Directory.Exists(strFilePath) Then
        Call ShowPopupMessage(Resources.ErrorMsg.CreatingFolder, "E")
        Exit Sub
      End If
    End If

    Dim cryRpt As ReportDocument = New ReportDocument()

    For Each strEmpID In VS_SelEmployeeList.Keys

      Dim strEmpName As String = VS_SelEmployeeList(strEmpID)

      cryRpt.Load(Server.MapPath("reports\EmployeeInfoItemSystemReport.rpt"))
      cryRpt.SetParameterValue("Para_CompanyCode", GeneralManager.GetCurrentCompanyCode)
      cryRpt.SetParameterValue("Para_UserName", strEmpName)
      cryRpt.SetParameterValue("Para_EmployeeID", strEmpID)
      cryRpt.SetParameterValue("Para_CultureCode", GeneralManager.GetCultureCode)
      cryRpt.SetParameterValue("Para_AccessCardLabel", GeneralManager.GetBuildingAccessCardLabel & GeneralManager.GetGlobalResourceObject("Report", "AccessCard"))

      'cryRpt.ReportDefinition.Sections(5).SectionFormat.EnableSuppress = True 'Hide Outstanding Access 

      Dim objConnInfoSub As New ConnectionInfo
      Dim objConnInfo As New ConnectionInfo
      Dim cryTableLogoninfo As New TableLogOnInfo
      Dim cryTables As Tables
      Dim cryTable As Table
      With objConnInfo
        .ServerName = GeneralManager.GetDBServer
        .DatabaseName = GeneralManager.GetDBDatabase
        .UserID = GeneralManager.GetDBUserID
        .Password = GeneralManager.GetDBPassword
        .IntegratedSecurity = False
      End With

      For Each subReport As ReportDocument In cryRpt.Subreports
        For Each crTable As Table In subReport.Database.Tables
          Dim crTableLoginInfo As TableLogOnInfo = crTable.LogOnInfo
          crTableLoginInfo = crTable.LogOnInfo
          crTableLoginInfo.ConnectionInfo = objConnInfo
    
          crTable.ApplyLogOnInfo(crTableLoginInfo)
        Next
      Next


      cryTables = cryRpt.Database.Tables
      For Each cryTable In cryTables
        cryTableLogoninfo = cryTable.LogOnInfo
        cryTableLogoninfo.ConnectionInfo = objConnInfo
        cryTable.ApplyLogOnInfo(cryTableLogoninfo)
      Next
      'cryRpt.SetDatabaseLogon(GeneralManager.GetDBCRUserID, GeneralManager.PasswordDecryption(GeneralManager.GetDBCRPassword), GeneralManager.GetDBServer, GeneralManager.GetDBDatabase)
      Dim strFileName As String = strFilePath & String.Format(strFileFormat, strEmpID, strEmpName)
      If File.Exists(strFileName) Then File.Delete(strFileName)
      cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, strFileName)
      cryRpt.Close()

    Next

    VS_SelectAll = False
    VS_SelEmployeeList.Clear()
    BindData()
  End Sub

  Protected Sub btnViewPDF_Click(sender As Object, e As EventArgs)
    Dim btnViewPDF As LinkButton = DirectCast(sender, LinkButton)
    Dim row As GridViewRow = CType(btnViewPDF.NamingContainer, GridViewRow)
    Dim strEmpID As String = row.Cells(1).Text
    Dim strEmpName As String = row.Cells(2).Text
    Dim strFileName As String = strFilePath & String.Format(strFileFormat, strEmpID, strEmpName)
    If File.Exists(strFileName) Then
            'Dim bytes As Byte() = File.ReadAllBytes(strFileName)
            'Response.ContentType = "application/pdf"
            'Response.AddHeader("Content-Disposition", "attachment;filename=""" & String.Format(strFileFormat, strEmpID, strEmpName) & "")
            'Response.OutputStream.Write(bytes, 0, bytes.Length)
            'Response.Flush()
            '      Response.End()

            Dim strPop As String = "<script type='text/javascript'>console.log('" & Resources.Message.RecordNotFound & "')</script>"
            ClientScript.RegisterStartupScript(Me.GetType, "NotFound", strPop)

            Response.Redirect(String.Format("handler/DownloadHandler.ashx?type={0}&strEmpID={1}&strEmpName={2}&strFileName={3}", "EmployeeInfoRpt", strEmpID, strEmpName, strFileName))

        End If
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub gvwEmployee_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwEmployee.Sorting

    Dim strDirection As String
    Dim intSortDirection As Integer = 0
    Dim strSortExpression As String

    If gvwEmployee.Attributes("SortExpression") Is Nothing Then
      strSortExpression = e.SortExpression
      intSortDirection = System.Web.UI.WebControls.SortDirection.Ascending
      gvwEmployee.Attributes("SortExpression") = e.SortExpression
    Else
      If String.Equals(gvwEmployee.Attributes("SortExpression"), e.SortExpression, StringComparison.OrdinalIgnoreCase) Then
        intSortDirection = System.Web.UI.WebControls.SortDirection.Descending
        gvwEmployee.Attributes("SortExpression") = e.SortExpression & " DESC"
      Else
        intSortDirection = System.Web.UI.WebControls.SortDirection.Ascending
        gvwEmployee.Attributes("SortExpression") = e.SortExpression
      End If
    End If

    Select Case intSortDirection
      Case "1" 'desc
        strDirection = " ▼"
        gvwEmployee.DataSource = VS_EmployeeList.AsQueryable().OrderByDescending(Function(a) a.GetType().GetProperty(e.SortExpression).GetValue(a, Nothing)).ToList()
      Case Else 'asc
        strDirection = " ▲"
        gvwEmployee.DataSource = VS_EmployeeList.AsQueryable().OrderBy(Function(a) a.GetType().GetProperty(e.SortExpression).GetValue(a, Nothing)).ToList()
    End Select

    For i As Integer = 0 To gvwEmployee.Columns.Count - 1
      gvwEmployee.Columns(i).HeaderText = gvwEmployee.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Employee_ID"
        gvwEmployee.Columns(1).HeaderText = gvwEmployee.Columns(1).HeaderText + strDirection
      Case "OrgStruct_Short_Name"
        gvwEmployee.Columns(3).HeaderText = gvwEmployee.Columns(3).HeaderText + strDirection
      Case Else
        gvwEmployee.Columns(2).HeaderText = gvwEmployee.Columns(2).HeaderText + strDirection
    End Select

    gvwEmployee.DataBind()

  End Sub

  Protected Sub Dropdown_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lst As DropDownList = DirectCast(sender, DropDownList)
    If lst.Items.Count > 1 Then
      If lst.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lst, "")
      ElseIf lst.Items(0).Value = "" And lst.Items(0).Text = "" Then
        lst.Items.RemoveAt(0)
        Call GeneralManager.AddBlankDropDownAll(lst, "")
      End If
    End If
  End Sub

  Protected Sub dtsEmployees_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsEmployees.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Protected Sub lstReportingTo_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstReportingTo.Items.Count > 1 Then
      If lstReportingTo.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDown(lstReportingTo, "")
      ElseIf lstReportingTo.Items(0).Value = "" And lstReportingTo.Items(0).Text = "" Then
        lstReportingTo.Items.RemoveAt(0)
        Call GeneralManager.AddBlankDropDown(lstReportingTo, "")
      End If
      'CheckRestriction_NonHRLogin()
    End If
  End Sub

  Protected Sub lstHOD_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstHOD.Items.Count > 1 Then
      If lstHOD.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDown(lstHOD, "")
      ElseIf lstHOD.Items(0).Value = "" And lstHOD.Items(0).Text = "" Then
        lstHOD.Items.RemoveAt(0)
        Call GeneralManager.AddBlankDropDown(lstHOD, "")
      End If
      'CheckRestriction_NonHRLogin()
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

  Protected Sub chkSelect_CheckedChanged(sender As Object, e As EventArgs)
    Dim chkSelect As CheckBox = DirectCast(sender, CheckBox)
    Dim row As GridViewRow = CType(chkSelect.NamingContainer, GridViewRow)
    Dim strEmpID As String = gvwEmployee.DataKeys(row.RowIndex).Value.ToString().ToUpper().Trim()
    Dim strEmpName As String = gvwEmployee.Rows(row.RowIndex).Cells(2).Text
    Dim dictEmp As Dictionary(Of String, String) = VS_SelEmployeeList
    If chkSelect.Checked Then
      If Not VS_SelEmployeeList.Keys.Contains(strEmpID) Then
        dictEmp.Add(strEmpID, strEmpName)
        VS_SelEmployeeList = dictEmp
      End If
    Else
      VS_SelEmployeeList.Remove(strEmpID)
      VS_SelEmployeeList = dictEmp
    End If
  End Sub

  Protected Sub gvwEmployee_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs) Handles gvwEmployee.RowDataBound
    If e.Row.RowType = DataControlRowType.Header Then
      Dim chkSelectAll As CheckBox = CType(e.Row.FindControl("chkSelectAll"), CheckBox)
      chkSelectAll.Checked = VS_SelectAll
    ElseIf e.Row.RowType = DataControlRowType.DataRow Then
      Dim btnViewPDF As LinkButton = CType(e.Row.FindControl("btnViewPDF"), LinkButton)
      Dim chkSelect As CheckBox = CType(e.Row.FindControl("chkSelect"), CheckBox)
      Dim strEmpID As String = e.Row.Cells(1).Text
      Dim strEmpName As String = e.Row.Cells(2).Text
      Dim strFileName As String = String.Format(strFileFormat, strEmpID, strEmpName)
      If File.Exists(strFilePath & strFileName) Then
        btnViewPDF.Text = strFileName
        btnViewPDF.Visible = True
      Else
        btnViewPDF.Visible = False
      End If

      If VS_SelEmployeeList.Keys.Contains(strEmpID) Then chkSelect.Checked = True

    End If
  End Sub

  Protected Sub gvwEmployee_PageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs) Handles gvwEmployee.PageIndexChanging
    gvwEmployee.PageIndex = e.NewPageIndex
    BindData()
  End Sub

  Protected Sub chkSelectAll_CheckedChanged(sender As Object, e As EventArgs)
    Dim chkSelectAll As CheckBox = DirectCast(sender, CheckBox)
    VS_SelectAll = chkSelectAll.Checked
    If chkSelectAll.Checked Then
      VS_SelEmployeeList = (From emp As Employee In VS_EmployeeList Select emp.Employee_ID, emp.Employee_Name).ToDictionary(Function(k) k.Employee_ID, Function(k) k.Employee_Name)
    Else
      VS_SelEmployeeList.Clear()
    End If
    BindData()
  End Sub

  Private Sub SelectRows(ByVal rBlnValue As Boolean)
    For Each row As GridViewRow In gvwEmployee.Rows
      Dim chkSelect As CheckBox = CType(row.FindControl("chkSelect"), CheckBox)
      chkSelect.Checked = rBlnValue
    Next
  End Sub

  Private Sub BindData()
    gvwEmployee.DataSource = VS_EmployeeList
    gvwEmployee.DataBind()
  End Sub

#End Region

#Region "Restricted Objects"

  'Private Sub CheckRestriction_NonHRLogin()

  '  'Dim objUserHR As User
  '  'Dim objUserITGroup As User
  '  'Dim objUserAdminGroup As User
  '  'Dim objLimitedAdmin As User
  '  'Dim objUserAdmin As User
  '  Dim objMessage As MessageObject = New MessageObject
  '  'objUserHR = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, objMessage)
  '  'objUserITGroup = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupADMIN, objMessage)
  '  'objUserAdminGroup = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupIT, objMessage)
  '  'objLimitedAdmin = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
  '  'objUserAdmin = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
  '  'If objUserHR Is Nothing And objUserAdmin Is Nothing And objUserITGroup Is Nothing And objUserAdminGroup Is Nothing And objLimitedAdmin Is Nothing And lstReportingTo.Items.FindByValue(GeneralManager.GetCurrentUserID) IsNot Nothing Then
  '  Dim blnAllowFilter As Boolean = Not UserManager.GetIsRestrictedAccess("EMHD024", True)
  '  If lstReportingTo.Items.FindByValue(GeneralManager.GetCurrentUserID) IsNot Nothing And Not blnAllowFilter Then
  '    lstReportingTo.Enabled = False
  '    lstReportingTo.CssClass = "cssDropdownReadOnly"
  '    lstHOD.Enabled = False
  '    lstHOD.CssClass = "cssDropdownReadOnly"
  '    lstSearchStatus.Enabled = False
  '    lstSearchStatus.CssClass = "cssDropdownReadOnly"

  '    btnGenerateEmpInfo.Visible = False
  '    btnGenerateEmpInfo.CssClass = "cssButtonLong"
  '    Dim objEmployee As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
  '    If objEmployee IsNot Nothing Then
  '      If objEmployee.PositionType_Code = "HOD" Then
  '        lstHOD.SelectedValue = GeneralManager.GetCurrentUserID
  '      Else
  '        lstReportingTo.SelectedValue = GeneralManager.GetCurrentUserID
  '      End If
  '    Else
  '      lstReportingTo.SelectedValue = GeneralManager.GetCurrentUserID
  '    End If


  '  End If

  'End Sub

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ENRP001", False)

  End Sub

#End Region

End Class
