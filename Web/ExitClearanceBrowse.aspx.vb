
Imports NPOI.SS.UserModel

Partial Class ExitClearanceBrowse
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

        End If

    End Sub

    Private Sub SetUserInterfaceLanguage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures all texts are properly set in proper language.            ---
        '-----------------------------------------------------------------------------------------

        If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
            If Not IsPostBack Then

                '--- Set Language

                lblSearchEmployeeID.Text = Resources.Caption.EmployeeID
                lblSearchEmployeeName.Text = Resources.Caption.EmployeeName
                'lblSearchCompanyName.Text = Resources.Caption.Company
                'lblSearchDepartmentName.Text = Resources.Caption.Department
                lblSearchReportingToName.Text = Resources.Caption.Supervisor
                lblSearchHODName.Text = Resources.Caption.HOD
                lblSearchDate.Text = Resources.Caption._Date
                lblSearchDateTo.Text = Resources.Caption._To
                lblSearchStatus.Text = Resources.Caption.ExitClearanceProcess

                lblSearchPanel.Text = Resources.Caption.SearchPanel
                cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
                cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
                btnSearchExitClearance.Text = Resources.Caption.ButtonSearch
                'btnAddNewRequest.Text = Resources.Caption.ButtonAddNew
                lblPageTitle.Text = Resources.Caption.ScreenExitClearanceBrowse
                Page.Title = Resources.Caption.ScreenExitClearanceBrowse

                gvwExitClearance.Columns(0).HeaderText = Resources.Caption.EmployeeID & " ▼"
                gvwExitClearance.Columns(1).HeaderText = Resources.Caption.EmployeeName
                gvwExitClearance.Columns(2).HeaderText = Resources.Caption.JoinedDate ' ← Add this line
                gvwExitClearance.Columns(3).HeaderText = Resources.Caption.PhysicalLastDate
                gvwExitClearance.Columns(4).HeaderText = Resources.Caption.OfficialLastDate
                gvwExitClearance.Columns(5).HeaderText = Resources.Caption.Supervisor
                gvwExitClearance.Columns(6).HeaderText = Resources.Caption.HOD
                gvwExitClearance.Columns(7).HeaderText = Resources.Caption.SupervisorStatus
                gvwExitClearance.Columns(8).HeaderText = Resources.Caption.ITStatus
                gvwExitClearance.Columns(9).HeaderText = Resources.Caption.CorpSecStatus
                gvwExitClearance.Columns(10).HeaderText = Resources.Caption.AdminStatus
                gvwExitClearance.Columns(11).HeaderText = Resources.Caption.HRStatus
                gvwExitClearance.Columns(12).HeaderText = Resources.Caption.ExitClearanceProcess
                gvwExitClearance.EmptyDataText = Resources.Message.GridNoRecord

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
        'Call CheckRestriction_BrowseMode_AddNewRequestsButton()

    End Sub

    Private Sub ExecutePageLoad()

        '-----------------------------------------------------------------------------------------
        '---  1. Codes to be executed after page load.                                         ---
        '-----------------------------------------------------------------------------------------
        If Not IsPostBack Then
            cexSearchDateFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
            cexSearchDateTo.Format = GeneralManager.GetDateTimeEntryFormatConfig

            If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, Nothing) IsNot Nothing OrElse
                UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGlobalEmployeeViewer, Nothing) IsNot Nothing Then

                btnPrintAll.Visible = True
            Else
                btnPrintAll.Visible = False
            End If


        End If




    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnSearchExitClearance_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If Page.IsValid Then
            If IsDate(txtSearchDateFrom.Text) Or (txtSearchDateFrom.Text = "") Then
                dtsExitClearances.SelectParameters("rStrDateFrom").DefaultValue = txtSearchDateFrom.Text
            End If

            If IsDate(txtSearchDateTo.Text) Or (txtSearchDateTo.Text = "") Then
                dtsExitClearances.SelectParameters("rStrDateTo").DefaultValue = txtSearchDateTo.Text
            End If
            gvwExitClearance.DataSourceID = dtsExitClearances.ID
            gvwExitClearance.DataBind()
        End If
    End Sub

    Protected Sub btnPrintAll_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances()
            If String.IsNullOrWhiteSpace(strUAMWebServicesInstances) Then Exit Sub

            Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(","c)
            Dim lstExitClearance_All As New List(Of ExitClearance)()

            Dim ls_selected_col As New List(Of String) From {
                "Employee_ID", "Employee_Name", "ReportingTo_Name", "Designation",
                "HOD_Name", "LastPhysicalDay_Date", "LastOfficialDay_Date", "Joined_Date",
                "Status_Desc", "Corsec_Status", "IT_Status", "Admin_Status",
                "HR_Status", "Supervisor_Status", "Company_Name"
            }

            Dim selectedColumns As New List(Of datatableColumn)()
            For Each col In ls_selected_col
                selectedColumns.Add(New datatableColumn(col, col))
            Next

            For Each strInstance In lstUAMWebServicesInstances
                If String.IsNullOrWhiteSpace(strInstance) Then Continue For

                Dim strConnStr As String = GeneralManager.GetServerConnectionString(
                    DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstance),
                    DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstance),
                    DeploymentManager.DeploymentConfiguration("DB_USERID", strInstance),
                    GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstance))
                )

                Dim rObjMessage As New MessageObject()

                Dim lstExitClearance = ExitClearanceDB.GetExitClearances(
                    GeneralManager.GetLoginCompanyCode(),
                    txtSearchEmployeeID.Text.Trim(),
                    txtSearchCompanyName.Text.Trim(),
                    txtSearchCompanyName.Text.Trim(), ' Double company name?
                    txtSearchDepartmentName.Text.Trim(),
                    txtSearchReportingToName.Text.Trim(),
                    txtSearchHODName.Text.Trim(),
                    lstSearchStatus.SelectedValue.Trim(),
                    txtSearchDateFrom.Text.Trim(),
                    txtSearchDateTo.Text.Trim(),
                    "",
                    rObjMessage,
                    strConnStr
                )

                If lstExitClearance IsNot Nothing Then
                    lstExitClearance_All.AddRange(lstExitClearance)
                End If
            Next

            Dim dt As DataTable = GeneralManager.CreateDataTable(lstExitClearance_All, selectedColumns)

            Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
            ExcelOutputManager.CreateWorksheetFromDataTable(wb, "Exit Clearance List", dt)

            Dim strFileName As String = "ExitClearanceList_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".xls"
            RegisterOpenDownloadExcelScript(wb, strFileName)

        Catch ex As Exception
            GeneralManager.sentEmail_direct(
                GeneralManager.GetTechnicalSupportEmail_Backup(),
                "[UAM] btnPrintAll_Click Error",
                ex.ToString()
            )
        End Try
    End Sub


    Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim rObjMessage As New MessageObject

            Dim ls_selected_col As New List(Of String) From {
                "Employee_ID", "Employee_Name", "ReportingTo_Name", "Designation",
                "HOD_Name", "LastPhysicalDay_Date", "LastOfficialDay_Date", "Joined_Date",
                "Status_Desc", "Corsec_Status", "IT_Status", "Admin_Status",
                "HR_Status", "Supervisor_Status", "Company_Name"
            }

            Dim selectedColumns As New List(Of datatableColumn)()

            For Each col In ls_selected_col
                selectedColumns.Add(New datatableColumn(col, col))
            Next

            Dim lstExitClearance = ExitClearanceDB.GetExitClearances(GeneralManager.GetLoginCompanyCode _
                , txtSearchEmployeeID.Text _
                , txtSearchCompanyName.Text _
                , txtSearchCompanyName.Text _
                , txtSearchDepartmentName.Text _
                , txtSearchReportingToName.Text _
                , txtSearchHODName.Text _
                , lstSearchStatus.SelectedValue _
                , txtSearchDateFrom.Text _
                , txtSearchDateTo.Text _
                , "", rObjMessage)


            Dim dt = GeneralManager.CreateDataTable(lstExitClearance, selectedColumns)

            Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
            ExcelOutputManager.CreateWorksheetFromDataTable(wb, "Exit Clearance List", dt)

            Dim strFileName As String = "ExitClearanceList_" + Date.Now.ToString("ddMMyyyy_HHmmss") & ".xls"

            RegisterOpenDownloadExcelScript(wb, strFileName)

        Catch ex As Exception
            GeneralManager.sentEmail_direct(
                GeneralManager.GetTechnicalSupportEmail_Backup(),
                "[UAM] btnPrint_Click Error",
                ex.ToString()
            )
        End Try



    End Sub


    'Protected Sub btnAddNewRequest_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    '  If Request.QueryString("eid") IsNot Nothing Then
    '    Response.Redirect("ExitClearanceEntry.aspx?id=&eid=" & Request.QueryString("eid") & "&type=eid")
    '  Else
    '    Response.Redirect("ExitClearanceEntry.aspx?id=&eid=" & Request.QueryString("eid"))
    '  End If

    'End Sub

#End Region

#Region "Sub / Function"


    Protected Sub gvwExitClearance_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwExitClearance.Sorting

        Dim strDirection As String

        Select Case e.SortDirection
            Case "1" 'desc
                strDirection = " ▼"
            Case Else 'asc
                strDirection = " ▲"
        End Select


        For i = 0 To gvwExitClearance.Columns.Count - 1
            gvwExitClearance.Columns(i).HeaderText =
            gvwExitClearance.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
        Next
        Select Case e.SortExpression
            Case "Employee_ID"
                gvwExitClearance.Columns(0).HeaderText = gvwExitClearance.Columns(0).HeaderText + strDirection
            Case "Employee_Name"
                gvwExitClearance.Columns(1).HeaderText = gvwExitClearance.Columns(1).HeaderText + strDirection
            Case "LastPhysicalday_Date"
                gvwExitClearance.Columns(2).HeaderText = gvwExitClearance.Columns(2).HeaderText + strDirection
            Case "ReportingTo_Name"
                gvwExitClearance.Columns(3).HeaderText = gvwExitClearance.Columns(3).HeaderText + strDirection
            Case "HOD_Name"
                gvwExitClearance.Columns(4).HeaderText = gvwExitClearance.Columns(4).HeaderText + strDirection
            Case "Supervisor_Status"
                gvwExitClearance.Columns(5).HeaderText = gvwExitClearance.Columns(5).HeaderText + strDirection
            Case "IT_Status"
                gvwExitClearance.Columns(6).HeaderText = gvwExitClearance.Columns(6).HeaderText + strDirection
            Case "Corsec_Status"
                gvwExitClearance.Columns(7).HeaderText = gvwExitClearance.Columns(7).HeaderText + strDirection
            Case "Admin_Status"
                gvwExitClearance.Columns(8).HeaderText = gvwExitClearance.Columns(8).HeaderText + strDirection
            Case "HR_Status"
                gvwExitClearance.Columns(8).HeaderText = gvwExitClearance.Columns(9).HeaderText + strDirection
            Case Else
                gvwExitClearance.Columns(0).HeaderText = gvwExitClearance.Columns(0).HeaderText + strDirection
        End Select

    End Sub

    Protected Sub gvwExitClearance_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwExitClearance.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim lnkIMMSupStatus As HyperLink = CType(e.Row.FindControl("lnkIMMSupStatus"), HyperLink)
            Dim lnkITStatus As HyperLink = CType(e.Row.FindControl("lnkITStatus"), HyperLink)
            Dim lnkCorsecStatus As HyperLink = CType(e.Row.FindControl("lnkCorsecStatus"), HyperLink)
            Dim lnkHRStatus As HyperLink = CType(e.Row.FindControl("lnkHRStatus"), HyperLink)
            Dim lnkAdminStatus As HyperLink = CType(e.Row.FindControl("lnkAdminStatus"), HyperLink)

            If gvwExitClearance.DataKeys(e.Row.RowIndex).Item("Status") = GeneralManager.GetStatusInactive Then
                e.Row.BackColor = Drawing.Color.Gray

                Dim lnkEmployeeID As HyperLink = CType(e.Row.FindControl("lnkEmployeeID"), HyperLink)
                Dim lnkEmployeeName As HyperLink = CType(e.Row.FindControl("lnkEmployeeName"), HyperLink)
                Dim lnkLastPhysicaldayDate As HyperLink = CType(e.Row.FindControl("lnkLastPhysicaldayDate"), HyperLink)
                Dim lnkReportingTo As HyperLink = CType(e.Row.FindControl("lnkReportingTo"), HyperLink)
                Dim lnkHOD As HyperLink = CType(e.Row.FindControl("lnkHOD"), HyperLink)

                lnkEmployeeID.NavigateUrl = ""
                lnkEmployeeName.NavigateUrl = ""
                lnkLastPhysicaldayDate.NavigateUrl = ""
                lnkReportingTo.NavigateUrl = ""
                lnkHOD.NavigateUrl = ""
                lnkIMMSupStatus.NavigateUrl = ""
                lnkITStatus.NavigateUrl = ""
                lnkCorsecStatus.NavigateUrl = ""
                lnkHRStatus.NavigateUrl = ""
            Else
                If String.Compare(lnkIMMSupStatus.Text, Resources.Caption.Pending, True) = 0 Then
                    lnkIMMSupStatus.ForeColor = Drawing.Color.Red
                Else
                    lnkIMMSupStatus.ForeColor = Drawing.Color.Green
                End If

                If String.Compare(lnkITStatus.Text, Resources.Caption.Pending, True) = 0 Then
                    lnkITStatus.ForeColor = Drawing.Color.Red
                Else
                    lnkITStatus.ForeColor = Drawing.Color.Green
                End If

                If String.Compare(lnkAdminStatus.Text, Resources.Caption.Pending, True) = 0 Then
                    lnkAdminStatus.ForeColor = Drawing.Color.Red
                Else
                    lnkAdminStatus.ForeColor = Drawing.Color.Green
                End If

                If String.Compare(lnkCorsecStatus.Text, Resources.Caption.Pending, True) = 0 Then
                    lnkCorsecStatus.ForeColor = Drawing.Color.Red
                Else
                    lnkCorsecStatus.ForeColor = Drawing.Color.Green
                End If

                If String.Compare(lnkHRStatus.Text, Resources.Caption.Pending, True) = 0 Then
                    lnkHRStatus.ForeColor = Drawing.Color.Red
                Else
                    lnkHRStatus.ForeColor = Drawing.Color.Green
                End If
            End If
        End If
    End Sub

    Protected Sub dtsExitClearances_Selecting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs) Handles dtsExitClearances.Selecting

        If IsDate(txtSearchDateFrom.Text) Or (txtSearchDateFrom.Text = "") Then
            dtsExitClearances.SelectParameters("rStrDateFrom").DefaultValue = txtSearchDateFrom.Text
        End If

        If IsDate(txtSearchDateTo.Text) Or (txtSearchDateTo.Text = "") Then
            dtsExitClearances.SelectParameters("rStrDateTo").DefaultValue = txtSearchDateTo.Text
        End If
    End Sub

    Protected Sub dtsExitClearances_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsExitClearances.Selected

        If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
            Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
        End If

    End Sub

    Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        If lstSearchStatus.Items.Count > 1 Then
            If lstSearchStatus.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, "")
                If lstSearchStatus.Items.FindByValue(GeneralManager.GetStatusActive) IsNot Nothing Then
                    lstSearchStatus.SelectedValue = GeneralManager.GetStatusActive
                End If

            End If

        End If
    End Sub

    Protected Sub cvSearchDateFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        If IsDate(txtSearchDateFrom.Text) Then
            args.IsValid = True
        Else
            args.IsValid = False
        End If
    End Sub

    Protected Sub cvSearchDateTo_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        If IsDate(txtSearchDateTo.Text) Then
            args.IsValid = True
        Else
            args.IsValid = False
        End If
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

#Region "Restricted Objects"

    Private Sub CheckRestriction_BrowseMode_Screen()

        Call UserManager.GetIsRestrictedAccess("ECHB001", False)

    End Sub

    'Private Sub CheckRestriction_BrowseMode_AddNewRequestsButton()

    '  If (UserManager.GetIsRestrictedAccess("ECHB002", True)) Then
    '    btnAddNewRequest.Enabled = False
    '    btnAddNewRequest.CssClass = "cssButtonDisabled"
    '  End If

    'End Sub



#End Region
End Class
