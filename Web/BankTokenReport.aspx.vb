Imports System.IO
Imports System.Data
Imports System.Collections.Generic
Imports NPOI.SS.UserModel
Imports NPOI.HSSF.UserModel
Imports NPOI.XSSF.UserModel

Partial Class BankTokenReport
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

        lblBank.Text = Resources.Caption.Bank
        lblCompany.Text = Resources.Caption.Company
        lblCompanyGroup.Text = Resources.Caption.CompanyGroup
        lblEmployee.Text = Resources.Caption.EmployeeName
        btnPrint.Text = Resources.Caption.ButtonPrint
        btnExportToExcel.Text = Resources.Caption.ButtonExportToExcel

        Page.Title = Resources.Caption.ScreenBankTokenReport
        lblPageTitle.Text = Resources.Caption.ScreenBankTokenReport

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

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------


  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnExportToExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim objMessage As MessageObject = New MessageObject
    'Dim dsResult As DataSet = ExportDataManager.GetUserSystemAccessReport(lstCompany.SelectedValue, lstDepartment.SelectedValue, lstApplication.SelectedValue, lstUser.SelectedValue, objMessage)
    Dim dsResult As DataSet = ExportDataManager.GetBankTokenReportData(lstBank.SelectedValue, lstCompanyGroup.SelectedValue, lstCompany.SelectedValue, lstEmployee.SelectedValue, objMessage)

    ' create workbook
    Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
        ExcelOutputManager.CreateWorksheetFromDataTable(wb, "UserList", dsResult.Tables(0))
        Dim strFileName As String

    ' output to http
    strFileName = "BankToken_" + Date.Now.ToString("ddMMyyyy_HHmmss") & ".xls"

    RegisterOpenDownloadExcelScript(wb, strFileName)

  End Sub

  Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=BANKTOKEN_REPORT" & "&Para_bank=" & lstBank.SelectedValue & "&Para_CompanyGroup=" & lstCompanyGroup.SelectedValue & "&Para_empid=" & lstEmployee.SelectedValue & "&Para_status=" & lstStatus.SelectedValue & "&Para_Company=" & lstCompany.SelectedValue & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf


    ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub

#End Region

#Region "Others"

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

  Protected Sub lstStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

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


    lstDropDown.Items.Remove(lstDropDown.Items.FindByValue(GeneralManager.GetHandoverItemDetailStatusProcessing))


  End Sub

  Protected Sub lstBank_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    'Dim lstBank As DropDownList = CType(sender, DropDownList)
    'Dim lstCompanyGroup As DropDownList = CType(sender.parent.FindControl("lstCompanyGroup"), DropDownList)

    'Dim dtsItemCustomDropDown As DataSet = MasterManager.GetMasterListByParameter("MASTERBANKTOKENENTITYGROUP", "BANK_CODE", lstBank.SelectedValue)

    'lstCompanyGroup.DataSource = dtsItemCustomDropDown
    'lstCompanyGroup.DataTextField = "Description"
    'lstCompanyGroup.DataValueField = "Code"
    'lstCompanyGroup.DataBind()
    'lstCompanyGroup.SelectedIndex = 0

  End Sub


  Protected Sub lstCompanyGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    'Dim lstCompanyGroup As DropDownList = CType(sender, DropDownList)
    'Dim lstCompany As DropDownList = CType(sender.parent.FindControl("lstCompany"), DropDownList)
    'Dim lstBank As DropDownList = CType(sender.parent.FindControl("lstBank"), DropDownList)

    'Dim dtsItemCustomDropDown As DataSet = RequestItemManager.GetBankTokenCompanyList("", lstBank.SelectedValue, lstCompanyGroup.SelectedValue)
    'lstCompany.DataSource = dtsItemCustomDropDown
    'lstCompany.DataTextField = "Description"
    'lstCompany.DataValueField = "Entity_Code"
    'lstCompany.DataBind()
    'lstCompany.SelectedIndex = 0

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("BTRP001", False)

  End Sub
#End Region


End Class
