Imports System.IO
Imports System.Data
Imports System.Collections.Generic
Imports NPOI.SS.UserModel
Imports NPOI.HSSF.UserModel
Imports NPOI.XSSF.UserModel

Partial Class OutstandingRequestReport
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

      Page.Title = Resources.Caption.ScreenOutstandingRequestReport

      If Not IsPostBack Then

        '--- Set Language
        lblOutstandingDay.Text = Resources.Caption.OutstandingDay
        lblReportType.Text = Resources.Caption.ReportType
        'btnPrint.Text = Resources.Caption.ButtonPrint
        btnExportToExcel.Text = Resources.Caption.ButtonExportToExcel

        lblPageTitle.Text = Resources.Caption.ScreenOutstandingRequestReport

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

    revOutstandingDay.ValidationExpression = GeneralManager.GetRegularExpressionValidatorNumbersConfig
    If Not Page.IsPostBack Then txtOutstandingDay.Text = GeneralManager.SendReminderOutstandingDays

    If Not Page.IsPostBack Then trDay.Visible = False
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnExportToExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If String.IsNullOrEmpty(lstReportType.SelectedValue) Then Exit Sub

    ' create workbook
    Dim requestManager As New OutstandingRequestManager(lstReportType.SelectedValue)
    requestManager.OutstandingDays = CInt(txtOutstandingDay.Text)
    Dim wb As IWorkbook = requestManager.CreateWorkbook()
    Dim strFileName As String
    ' output to http
    strFileName = requestManager.GetFileName()

    RegisterOpenDownloadExcelScript(wb, strFileName)

  End Sub

  Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    'Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=BANKTOKEN_REPORT" & "&Para_bank=" & lstBank.SelectedValue & "&Para_CompanyGroup=" & lstCompanyGroup.SelectedValue & "&Para_empid=" & lstEmployee.SelectedValue & "&Para_status=" & lstStatus.SelectedValue & "&Para_Company=" & lstCompany.SelectedValue & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf


    'ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

  End Sub

  Protected Sub btnSend_Click(sender As Object, e As EventArgs)
    If String.IsNullOrEmpty(lstReportType.SelectedValue) Then Exit Sub

    Dim objMessage As New MessageObject
    Dim requestManager As OutstandingRequestManager = New OutstandingRequestManager(lstReportType.SelectedValue)
    requestManager.OutstandingDays = CInt(txtOutstandingDay.Text)
    requestManager.SendPendingRequestList()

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
  Protected Sub lstListType_SelectedIndexChanged(sender As Object, e As EventArgs)
    If String.IsNullOrEmpty(lstReportType.SelectedValue) Then Exit Sub

    If lstReportType.SelectedValue = OutstandingListType.REQUEST Then
            txtOutstandingDay.CssClass = "cssTextBoxMandatory form-control input"
            trDay.Visible = True
    Else
            txtOutstandingDay.CssClass = "cssTextBox form-control input"
            trDay.Visible = False
    End If
  End Sub
#End Region

#Region "Restricted Objects"
  Private Sub CheckRestriction_BrowseMode_Screen()

    'Call UserManager.GetIsRestrictedAccess("ORRP001", False)

  End Sub
#End Region

End Class