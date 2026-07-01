Imports NPOI.SS.UserModel
Imports NPOI.HSSF.UserModel
Imports NPOI.XSSF.UserModel
Imports System.Data
Imports System.Collections.Generic

Partial Class UserSystemAccessReport
  Inherits BasePage

  Public Enum ExcelDocumentFormat
    Xls
    Xlsx
  End Enum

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


    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
      If Not IsPostBack Then

        '--- Set Language

        lblApplication.Text = Resources.Caption.BusinessApplications
        LblDepartment.Text = Resources.Caption.Department
        lblCompany.Text = Resources.Caption.Company
        lblUser.Text = Resources.Caption.EmployeeName
        lblGroupBy.Text = Resources.Caption.GroupBy

        btnPrint.Text = Resources.Caption.ButtonPrint
        btnExportToExcel.Text = Resources.Caption.ButtonExportToExcel

        Page.Title = Resources.Caption.ScreenUserSystemAccessReport
        lblPageTitle.Text = Resources.Caption.ScreenUserSystemAccessReport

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
    Call CheckRestriction_BrowseMode_SearchStatus()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    If Not Page.IsPostBack Then
      lstGroupBy.Items.Clear()
      lstGroupBy.Items.Add(New ListItem(Resources.Caption.Application, "1"))
      lstGroupBy.Items.Add(New ListItem(Resources.Caption.Employee, "2"))
    End If

  End Sub

#End Region

#Region "Button Action"
  Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=USERSYSTEMACCESS_REPORT" & "&Para_application=" & lstApplication.SelectedValue & "&Para_department=" & lstDepartment.SelectedValue & "&Para_emp_id=" & lstUser.SelectedValue & "&Para_OrgStruct=" & lstCompany.SelectedValue & "&Para_Group=" & lstGroupBy.SelectedValue & "&Para_Status=" & lstStatus.SelectedValue & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf


    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub

  Protected Sub btnExportToExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim objMessage As MessageObject = New MessageObject
    'Dim dsResult As DataSet = ExportDataManager.GetUserSystemAccessReport(lstCompany.SelectedValue, lstDepartment.SelectedValue, lstApplication.SelectedValue, lstUser.SelectedValue, objMessage)
    Dim blnAdminGroup As Boolean = (From obj In UserManager.GetUserGroups(GeneralManager.GetCurrentUserID, objMessage, "") Where obj.Group_Code = GeneralManager.GetGroupAllModules Or obj.Group_Code = GeneralManager.GetGroupLimitedAdmin).Any()

    Dim dsResult As DataSet = ExportDataManager.GetUserSystemAccessReportData(lstCompany.SelectedValue, lstDepartment.SelectedValue, lstApplication.SelectedValue, lstUser.SelectedValue, IIf(blnAdminGroup, lstStatus.SelectedValue, GeneralManager.GetStatusActive), objMessage)

    ' create workbook
    Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
    ExcelOutputManager.CreateWorksheetFromDataTable(wb, "UserList", dsResult.Tables(0))
    Dim strFileName As String

    ' output to http
    strFileName = "UserList_" + Date.Now.ToString("ddMMyyyy_HHmmss") & ".xls"

    RegisterOpenDownloadExcelScript(wb, strFileName)

  End Sub

  Protected Sub RegisterOpenDownloadExcelScript(ByVal rWb As IWorkbook, ByVal rStrAttachmentFilename As String)
    Dim sessionID As String = "ExcelFile"
    Using ms As New System.IO.MemoryStream()
      rWb.Write(ms)
      Session(sessionID) = ms.GetBuffer()
    End Using


    Dim strScript As String = GetOpenDownloadExcelScript(sessionID, rStrAttachmentFilename)
    ClientScript.RegisterStartupScript(Me.GetType, "DownloadExcel", strScript, True)
  End Sub

  Protected Function GetOpenDownloadExcelScript(ByVal rStrSessionID As String, ByVal rStrAttachmentFilename As String) As String
    Dim strUrl As String = ResolveClientUrl(String.Format("~/DownloadExcel.aspx?sessionID={0}&f={1}", rStrSessionID, rStrAttachmentFilename))
    Dim strScript As String = String.Format("window.open('{0}','{1}', 'menubar=0, toolbar=0, location=0, status=0, resizable=1, width=500, height=500');", strUrl, "ExcelFile")


    Return strScript
  End Function

#End Region

  Public Sub CreateExcel()
    'Dim sw As New System.IO.StringWriter
    'Dim hw As HtmlTextWriter = New HtmlTextWriter(sw)
    'Dim dgGrid As New DataGrid

    'dgGrid.DataSource = dsResult.Tables(0)
    'dgGrid.DataBind()

    'dgGrid.RenderControl(hw)

    'Response.ContentType = "application/vnd.ms-excel"
    'Response.AppendHeader("Content-Disposition", "attachment; filename=" + "UserList" + Date.Now.ToString("yyyyMMddHHmmss") & ".xls")

    'Response.Write(sw.ToString())
    'Response.End()

  End Sub

#Region "Others"
  Protected Sub Dropdown_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstDropDown As DropDownList = CType(sender, DropDownList)
    If lstDropDown.Items.Count > 0 Then
      If (lstDropDown.Items(0).Value <> "") Then
        lstDropDown.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
      Else
        lstDropDown.Items(0).Text = Resources.Caption.DropdownAllRecords
      End If
    Else
      lstDropDown.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
    End If


  End Sub



  Protected Sub lstCompany_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    lstDepartment.DataBind()
    lstUser.DataBind()
    lstDepartment.SelectedIndex = 0
    lstUser.SelectedIndex = 0
  End Sub


  Protected Sub lstDepartment_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    lstUser.DataBind()
    lstUser.SelectedIndex = 0
  End Sub


#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("UARP001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_SearchStatus()

    Dim objMessage As New MessageObject
    Dim blnAdminGroup As Boolean = (From obj In UserManager.GetUserGroups(GeneralManager.GetCurrentUserID, objMessage, "") Where obj.Group_Code = GeneralManager.GetGroupAllModules Or obj.Group_Code = GeneralManager.GetGroupLimitedAdmin Or obj.Group_Code = GeneralManager.GetGroupADMIN).Any()
    lstStatus.Visible = blnAdminGroup
    lblStatus.Visible = blnAdminGroup

  End Sub

#End Region

End Class
