

Imports System.IO
Imports System.Data
Imports System.Collections.Generic
Imports NPOI.SS.UserModel
Imports NPOI.HSSF.UserModel
Imports NPOI.XSSF.UserModel

Partial Class RptMobileItem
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


        End If

    End Sub

    Private Sub SetUserInterfaceLanguage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures all texts are properly set in proper language.            ---
        '-----------------------------------------------------------------------------------------

        If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
            If Not IsPostBack Then

                '--- Set Language


                Page.Title = "Mobile Item Report"
                lblPageTitle.Text = "Mobile Item Report"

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
        Dim dsResult As DataSet = ItemMobilePhoneDB.GetItemMobilePhoneList_Report(GeneralManager.GetLoginCompanyCode, txtItemCode.Text, txtModel.Text, "", "", txtIMEINo.Text, lstStatus.SelectedValue, lstCompany.SelectedValue, Nothing, Nothing)

        ' create workbook
        Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
        ExcelOutputManager.CreateWorksheetFromDataTable(wb, "MobileItemList", dsResult.Tables(0))
        Dim strFileName As String

        ' output to http
        strFileName = "MobileItemList_" + Date.Now.ToString("ddMMyyyy_HHmmss") & ".xls"

        RegisterOpenDownloadExcelScript(wb, strFileName)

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


    Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lst As DropDownList = New DropDownList
        lst = CType(sender, DropDownList)
        If lst.Items.Count > 0 Then
            If (lst.Items(0).Value <> "") Then
                Call GeneralManager.AddBlankDropDownAll(lst, "")
            End If
        Else
            Call GeneralManager.AddBlankDropDownAll(lst, "")
        End If

    End Sub

#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_BrowseMode_Screen()



    End Sub
#End Region


End Class
