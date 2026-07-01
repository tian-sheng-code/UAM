Imports NPOI.SS.UserModel

Public Class EmployeeBankBrowse
    Inherits System.Web.UI.Page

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
            'If Request.QueryString("review") IsNot Nothing Then
            '    If (HttpUtility.UrlEncode(Request.QueryString("review")) = Request.QueryString("review")) Then
            '        If Request.QueryString("review") = "1" Then
            '            CheckRestriction_BrowseMode_EmployeeReview()
            '        End If
            '    End If
            'End If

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
            lblSearchPanel.Text = Resources.Caption.SearchPanel
            lblStatus.Text = Resources.Caption.Status
            lblJoinedDateFrom.Text = Resources.Caption.JoinedDateFrom
            lblJoinedDateTo.Text = Resources.Caption.JoinedDateTo
            lblSearchPanel.Text = Resources.Caption.SearchPanel
            cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
            cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"

            btnMassUpdate.Text = Resources.Caption.ButtonMassUpdate
            btnMassUpdateOK.Text = Resources.Caption.ButtonUpdateData
            btnMassUpdateCancel.Text = Resources.Caption.ButtonCancel
            'lblMassUpdateJoinedDate.Text = Resources.Caption.JoinedDate
            'lblMassUpdatePositionType.Text = Resources.Caption.PositionType
            lblMassUpdateReportingTo.Text = Resources.Caption.ReportingTo
            lblMassUpdateHOD.Text = Resources.Caption.HOD
            'lblMassUpdateLocation.Text = Resources.Caption.Location
            lblMassUpdateRemarks.Text = Resources.Caption.Remark

            btnSearchEmployee.Text = Resources.Caption.ButtonSearch
            btnAddNewEmployee.Text = Resources.Caption.ButtonAddNew
            lblPageTitle.Text = Resources.Caption.ScreenEmployeeBankBrowse
            Page.Title = Resources.Caption.ScreenEmployeeBankBrowse

            If Request.QueryString("review") = "1" Then
                lblPageTitle.Text = Resources.Caption.ScreenReviewEmployeeBrowse
                Page.Title = Resources.Caption.ScreenReviewEmployeeBrowse
            End If

            gvwEmployee.Columns(0).HeaderText = Resources.Caption.EmployeeID
            gvwEmployee.Columns(1).HeaderText = Resources.Caption.EmployeeName & " ▲"
            'gvwEmployee.Columns(2).HeaderText = Resources.Caption.PseudoID
            'gvwEmployee.Columns(3).HeaderText = Resources.Caption.OrgStructName
            'gvwEmployee.Columns(4).HeaderText = Resources.Caption.JoinedDate
            'gvwEmployee.Columns(5).HeaderText = Resources.Caption.OfficialLastDate
            'gvwEmployee.Columns(6).HeaderText = Resources.Caption.EmployeeStatus
            'gvwEmployee.Columns(7).HeaderText = Resources.Caption.AdminStatus
            'gvwEmployee.Columns(8).HeaderText = Resources.Caption.ITStatus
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
        Call CheckRestriction_BrowseMode_ExportButton()
        Call CheckRestriction_BrowseMode_MassUpdateButton()
        Call CheckRestriction_BrowseMode_CompanyList()

    End Sub

    Private Sub ExecutePageLoad()

        '-----------------------------------------------------------------------------------------
        '---  1. Codes to be executed after page load.                                         ---
        '-----------------------------------------------------------------------------------------
        cexSearchJoinedDateFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
        cexSearchJoinedDateTo.Format = GeneralManager.GetDateTimeEntryFormatConfig
        'cexMassUpdateJoinedDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
        'Dim dtName As New DataTable()


        'dtName.Columns.Add(New DataColumn("Description"))
        'dtName.Columns.Add(New DataColumn("Value"))


        'dtName.Rows.Add("", "")
        'dtName.Rows.Add("Pending Confirmation", "P")
        'dtName.Rows.Add("Confirmed", "C")


        'lstSearchBankAcctStatus.DataSource = dtName
        'lstSearchBankAcctStatus.DataTextField = dtName.Columns("Description").ToString()
        'lstSearchBankAcctStatus.DataValueField = dtName.Columns("Value").ToString()
        'lstSearchBankAcctStatus.DataBind()

    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnSearchEmployee_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        gvwEmployee.DataBind()
        udpSelectEmployee.Update()
    End Sub

    Protected Sub btnAddNewEmployee_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Response.Redirect("EmployeeEntry.aspx")
    End Sub

    Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        'Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=EMPLOYEELIST_REPORT" & "&Para_EmployeeID=" & txtEmpID.Text
        'strScript &= "&Para_EmployeeName=" & txtEmpName.Text & "&Para_PseudoID=" & txtPseudoID.Text & "&Para_OrgStructShortName=" & lstSearchCompany.Text
        'strScript &= "&Para_Status=" & lstSearchStatus.SelectedValue & "&Para_ReportingToID=" & lstReportingTo.SelectedValue & "&Para_HODID=" & lstHOD.SelectedValue
        'strScript &= "&Para_JoinedDateFrom= " & txtSearchJoinedDateFrom.Text & "&Para_JoinedDateTo=" & txtSearchJoinedDateTo.Text
        'strScript &= "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
        'ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

    End Sub

    Protected Sub btnExportToExcel_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim strSessionID As String = "ExcelFile"
        Dim objMessage As MessageObject = New MessageObject
        Dim dsResult As DataSet = ExportDataDB.GetEmployeeBankData(GeneralManager.GetCurrentCompanyCode, txtEmpID.Text, txtEmpName.Text,
                                                                    lstSearchStatus.SelectedValue,
                                                                    txtSearchJoinedDateFrom.Text,
                                                                    txtSearchJoinedDateTo.Text,
                                                                    lstSearchBankAcctStatus.SelectedValue,
                                                                    txtSearchBankName.Text, txtSearchBranchName.Text,
                                                                   objMessage)
        ' create workbook
        Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
        ExcelOutputManager.CreateWorksheetFromDataTable(wb, "EmployeeList", dsResult.Tables(0))
        Dim strFileName As String

        ' output to http
        strFileName = "EmployeeList_" + Date.Now.ToString("ddMMyyyy_HHmmss") & ".xls"

        Using ms As New System.IO.MemoryStream()
            wb.Write(ms)
            Session(strSessionID) = ms.GetBuffer()
        End Using

        Dim strUrl As String = ResolveClientUrl(String.Format("~/DownloadExcel.aspx?sessionID={0}&f={1}", strSessionID, strFileName))
        Dim strScript As String = String.Format("window.open('{0}','{1}', 'menubar=0, toolbar=0, location=0, status=0, resizable=1, width=500, height=500');", strUrl, "ExcelFile")
        ClientScript.RegisterStartupScript(Me.GetType, "DownloadExcel", strScript, True)

    End Sub

    Protected Sub btnMassUpdateOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstEmployeeResult As List(Of Employee) = New List(Of Employee)
        Dim objMessage As MessageObject = New MessageObject
        Dim blnValidEmployee As Boolean = True
        'lstEmployeeResult = EmployeeManager.GetEmployees(txtEmpID.Text, txtEmpName.Text, txtPseudoID.Text, txtOrgStructShortName.Text, lstSearchStatus.SelectedValue, lstReportingTo.SelectedValue, lstHOD.SelectedValue, txtSearchJoinedDateFrom.Text, txtSearchJoinedDateTo.Text, objMessage, "")
        For Each chkitem As ListItem In chklstEmployee.Items
            If chkitem.Selected Then lstEmployeeResult.Add(EmployeeManager.GetEmployee(chkitem.Value, objMessage))
        Next
        For Each objEmployee As Employee In lstEmployeeResult
            'check if employee is inactive
            If objEmployee.Status = GeneralManager.GetStatusInactive Then
                blnValidEmployee = False
                Exit For
            End If
            'check if employee is pending exit clearance
            If objEmployee.PhysicalLast_Date <> "" Then
                blnValidEmployee = False
                Exit For
            End If
            'check if employee is pending transfer department
            objEmployee.TransferHistory = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryPendingStatus(objEmployee.Employee_ID, objMessage)
            If objEmployee.TransferHistory IsNot Nothing Then
                blnValidEmployee = False
                Exit For
            End If
        Next

        If blnValidEmployee = False Then
            'There's some employee not allowed to be updated, show message
            ShowPopupMessage(Resources.ErrorMsg.MassUpdateEmployeeInvalid, "E")
        ElseIf chkMassUpdateHOD.Checked = False And chkMassUpdateReportingTo.Checked = False And chkMassUpdateRemarks.Checked = False Then
            ' one of the checkbox must be ticked
            'ShowPopupMessage(Resources.ErrorMsg.MassUpdateNoCheckboxSelected, "E")
            lblErrorMassUpdate.Text = Resources.ErrorMsg.MassUpdateNoCheckboxSelected
            mpeMassUpdateData.Show()
        ElseIf (chkMassUpdateHOD.Checked = True And lstMassUpdateHOD.SelectedValue = "") Or (chkMassUpdateReportingTo.Checked = True And lstMassUpdateReportingTo.SelectedValue = "") Then
            ' Ticked checkbox must be followed buy some information (except for remarks)
            'ShowPopupMessage(Resources.ErrorMsg.MassUpdateNoInformationSelected, "E")
            lblErrorMassUpdate.Text = Resources.ErrorMsg.MassUpdateNoInformationSelected
            mpeMassUpdateData.Show()
        Else
            'Update the employee list
            For Each objEmployee As Employee In lstEmployeeResult
                Dim rObjExistingEmployee = objEmployee
                Dim objEmployeDetails As Employee = EmployeeManager.GetEmployee(objEmployee.Employee_ID, objMessage)
                'If txtMassUpdateJoinedDate.Text <> "" Then objEmployeDetails.Joined_Date = txtMassUpdateJoinedDate.Text
                'If lstMassUpdatePositionType.SelectedValue <> "" Then objEmployeDetails.PositionType_Code = lstMassUpdatePositionType.SelectedValue
                'If txtMassUpdateDesignation.Text <> "" Then objEmployeDetails.Designation = txtMassUpdateDesignation.Text
                If lstMassUpdateReportingTo.SelectedValue <> "" And chkMassUpdateReportingTo.Checked Then objEmployeDetails.ReportingTo_ID = lstMassUpdateReportingTo.SelectedValue
                If lstMassUpdateHOD.SelectedValue <> "" And chkMassUpdateHOD.Checked Then objEmployeDetails.HOD_ID = lstMassUpdateHOD.SelectedValue
                'If txtMassUpdateLocation.Text <> "" Then objEmployeDetails.Location = txtMassUpdateLocation.Text
                If txtMassUpdateRemarks.Text <> "" And chkMassUpdateRemarks.Checked Then objEmployeDetails.Remarks = txtMassUpdateRemarks.Text
                objEmployeDetails.Action = "UPDATE"
                objMessage = EmployeeManager.InsertUpdateEmployee(objEmployeDetails)


            Next
            mpeMassUpdateDone.Show()
            ResetMassUpdateInfo()
        End If

    End Sub

    Protected Sub btnMassUpdateDoneOK_Click(sender As Object, e As EventArgs)
        btnSearchEmployee_Click(sender, e)
    End Sub

#End Region

#Region "Sub / Function"

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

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
            Case "OfficialLast_Date"
                gvwEmployee.Columns(5).HeaderText = gvwEmployee.Columns(5).HeaderText + strDirection
            Case "Status_Desc"
                gvwEmployee.Columns(6).HeaderText = gvwEmployee.Columns(6).HeaderText + strDirection
            Case Else
                gvwEmployee.Columns(1).HeaderText = gvwEmployee.Columns(1).HeaderText + strDirection
        End Select

    End Sub


    'Protected Sub gvwEmployee_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvwEmployee.RowEditing
    '    gvwEmployee.EditIndex = e.NewEditIndex




    '    gvwEmployee.DataBind()


    '    Dim dd_BankAccount_Status As DropDownList = CType(gvwEmployee.Rows(e.NewEditIndex).FindControl("dd_BankAccount_Status"), DropDownList)
    '    Dim hd_Edit_BankAccount_Status As HiddenField = CType(gvwEmployee.Rows(e.NewEditIndex).FindControl("hd_Edit_BankAccount_Status"), HiddenField)

    '    Dim dtName As New DataTable()


    '    dtName.Columns.Add(New DataColumn("Description"))
    '    dtName.Columns.Add(New DataColumn("Value"))

    '    dtName.Rows.Add("", "")
    '    dtName.Rows.Add("Pending Confirmation", "P")
    '    dtName.Rows.Add("Confirmed", "C")

    '    dd_BankAccount_Status.DataSource = dtName
    '    dd_BankAccount_Status.DataTextField = dtName.Columns("Description").ToString()
    '    dd_BankAccount_Status.DataValueField = dtName.Columns("Value").ToString()
    '    dd_BankAccount_Status.DataBind()

    '    If Not (dd_BankAccount_Status.Items.FindByValue(hd_Edit_BankAccount_Status.Value) Is Nothing) Then
    '        dd_BankAccount_Status.SelectedValue = hd_Edit_BankAccount_Status.Value
    '    End If
    'End Sub

    'Protected Sub gvwEmployee_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles gvwEmployee.RowUpdating
    '    'gvwEmployee.EditIndex = e.NewEditIndex
    '    'gvwEmployee.DataBind()
    'End Sub

    'Protected Sub gvwEmployee_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwEmployee.RowDataBound
    '    If e.Row.RowType = DataControlRowType.DataRow Then

    '        Dim lbl_BankAccount_Status As Label = CType(e.Row.Cells(4).FindControl("lbl_BankAccount_Status"), Label)
    '        Dim hd_BankAccount_Status As HiddenField = CType(e.Row.Cells(4).FindControl("hd_BankAccount_Status"), HiddenField)


    '        If (e.Row.RowIndex = gvwEmployee.EditIndex) Then

    '            Dim dd_BankAccount_Status As DropDownList = CType(e.Row.Cells(4).FindControl("dd_BankAccount_Status"), DropDownList)
    '            Dim hd_Edit_BankAccount_Status As HiddenField = CType(e.Row.Cells(4).FindControl("hd_Edit_BankAccount_Status"), HiddenField)

    '            Dim dtName As New DataTable()


    '            dtName.Columns.Add(New DataColumn("Description"))
    '            dtName.Columns.Add(New DataColumn("Value"))

    '            dtName.Rows.Add("", "")
    '            dtName.Rows.Add("Pending Confirmation", "P")
    '            dtName.Rows.Add("Confirmed", "C")

    '            dd_BankAccount_Status.DataSource = dtName
    '            dd_BankAccount_Status.DataTextField = dtName.Columns("Description").ToString()
    '            dd_BankAccount_Status.DataValueField = dtName.Columns("Value").ToString()
    '            dd_BankAccount_Status.DataBind()

    '        End If

    '    End If
    'End Sub



    'Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    '  Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetMasterBrowseStatusDefault)
    'End Sub

    Protected Sub dtsEmployees_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsEmployees.Selected

        If Not (e.OutputParameters("rObjMessage") Is Nothing) Then '--- Check For Error

            If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
                Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
            End If

        End If

    End Sub

    Protected Sub Dropdown_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lst As DropDownList = DirectCast(sender, DropDownList)
        If lst.Items.Count > 1 Then

            If lst.ID = "lstSearchStatus" And Request.QueryString("review") = "1" Then
                lst.Items.FindByValue(GeneralManager.GetEmployeeStatusPendingReview).Selected = True
                lst.CssClass = "cssDropdownReadOnly"
                lst.Enabled = False
            ElseIf lst.ID = "lstSearchStatus" Then
                Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetMasterBrowseStatusDefault)
            ElseIf lst.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDownAll(lst, "")
            ElseIf lst.Items(0).Value = "" And lst.Items(0).Text = "" Then
                lst.Items.RemoveAt(0)
                Call GeneralManager.AddBlankDropDownAll(lst, "")
            End If
            CheckRestriction_NonHRLogin()

        ElseIf lst.Items.Count = 1 Then
            If lst.ID = "lstSearchCompany" Then
                lst.SelectedIndex = 0
                'lstSearchCompany_SelectedIndexChanged(sender, e)
            Else
                Call GeneralManager.AddBlankDropDownAll(lst, "")
            End If
        End If
    End Sub

    'Protected Sub lstHOD_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    '  If lstHOD.Items.Count > 1 Then
    '    If lstHOD.Items(0).Value <> "" Then
    '      Call GeneralManager.AddBlankDropDownAll(lstHOD, "")
    '    ElseIf lstHOD.Items(0).Value = "" And lstHOD.Items(0).Text = "" Then
    '      lstHOD.Items.RemoveAt(0)
    '      Call GeneralManager.AddBlankDropDownAll(lstHOD, "")
    '    End If
    '    CheckRestriction_NonHRLogin()
    '  End If
    'End Sub

    Protected Sub cvMassUpdateJoinedDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        'If IsDate(txtMassUpdateJoinedDate.Text) Then
        '  args.IsValid = True
        'Else
        '  args.IsValid = False
        'End If

    End Sub

    Protected Sub lstMassUpdatePositionType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstMassUpdatePositionType As DropDownList = CType(sender, DropDownList)
        If lstMassUpdatePositionType.Items.Count > 1 Then
            If lstMassUpdatePositionType.Items(0).Value <> "" Then
                Call GeneralManager.AddBlankDropDown(lstMassUpdatePositionType, "")
            End If
        End If
    End Sub

    'Protected Sub lstMassUpdateReportingTo_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    '  If lstMassUpdateReportingTo.Items.Count > 1 Then
    '    If lstMassUpdateReportingTo.Items(0).Value <> "" Then
    '      Call GeneralManager.AddBlankDropDownAll(lstMassUpdateReportingTo, "")
    '    ElseIf lstMassUpdateReportingTo.Items(0).Value = "" And lstMassUpdateReportingTo.Items(0).Text = "" Then
    '      lstMassUpdateReportingTo.Items.RemoveAt(0)
    '      Call GeneralManager.AddBlankDropDownAll(lstMassUpdateReportingTo, "")
    '    End If
    '  End If
    'End Sub

    'Protected Sub lstMassUpdateHOD_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    '  If lstMassUpdateHOD.Items.Count > 1 Then
    '    If lstMassUpdateHOD.Items(0).Value <> "" Then
    '      Call GeneralManager.AddBlankDropDownAll(lstMassUpdateHOD, "")
    '    ElseIf lstMassUpdateHOD.Items(0).Value = "" And lstMassUpdateHOD.Items(0).Text = "" Then
    '      lstMassUpdateHOD.Items.RemoveAt(0)
    '      Call GeneralManager.AddBlankDropDownAll(lstMassUpdateHOD, "")
    '    End If
    '  End If
    'End Sub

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

    Protected Sub ResetMassUpdateInfo()
        chkMassUpdateReportingTo.Checked = False
        lstMassUpdateReportingTo.SelectedIndex = -1
        chkMassUpdateHOD.Checked = False
        lstMassUpdateHOD.SelectedIndex = -1
        chkMassUpdateRemarks.Checked = False
        txtMassUpdateRemarks.Text = String.Empty
        lblErrorMassUpdate.Text = ""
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
        'If lstReportingTo.Items.FindByValue(GeneralManager.GetCurrentUserID) IsNot Nothing And Not blnAllowFilter Then
        '    lstReportingTo.Enabled = False
        '    lstReportingTo.CssClass = "cssDropdownReadOnly"
        '    lstHOD.Enabled = False
        '    lstHOD.CssClass = "cssDropdownReadOnly"
        '    lstSearchStatus.Enabled = False
        '    lstSearchStatus.CssClass = "cssDropdownReadOnly"

        '    btnAddNewEmployee.Visible = False
        '    btnAddNewEmployee.CssClass = "cssButton"
        '    Dim objEmployee As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
        '    If objEmployee IsNot Nothing Then
        '        If objEmployee.PositionType_Code = "HOD" Then
        '            lstHOD.SelectedValue = GeneralManager.GetCurrentUserID
        '        Else
        '            lstReportingTo.SelectedValue = GeneralManager.GetCurrentUserID
        '        End If
        '    Else
        '        lstReportingTo.SelectedValue = GeneralManager.GetCurrentUserID
        '    End If


        'End If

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
            gvwEmployee.Columns(8).Visible = False
        End If

    End Sub


    Private Sub CheckRestriction_BrowseMode_AdminStatus()

        If (UserManager.GetIsRestrictedAccess("EMHD027", True)) Then
            gvwEmployee.Columns(7).Visible = False
        End If

    End Sub

    Private Sub CheckRestriction_BrowseMode_ExportButton()

        'If UserManager.GetIsRestrictedAccess("EMHD028", True) Then
        '    btnPrint.Visible = False
        '    btnExportToExcel.Visible = False
        'End If
        Dim objMessage As MessageObject = New MessageObject
        Dim objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
        Dim objUserHRManager = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHRManager, objMessage)
        btnExportToExcel.Visible = False
        If objUser IsNot Nothing Or objUserHRManager IsNot Nothing Then 'open to all modules
            btnExportToExcel.Visible = True
        End If


    End Sub

    Private Sub CheckRestriction_BrowseMode_MassUpdateButton()

        If UserManager.GetIsRestrictedAccess("EMHD029", True) Then
            btnMassUpdate.Visible = False
        End If

    End Sub

    Private Sub CheckRestriction_BrowseMode_CompanyList()

        If Page.IsPostBack Then Exit Sub

        'If UserManager.GetIsRestrictedAccess("EMHD033", True) Then
        '    'Supervisor,HOD
        '    Dim objMessage As New MessageObject
        '    Dim objEmployee As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
        '    Dim lstEmployee As New List(Of Employee)
        '    If objEmployee IsNot Nothing Then
        '        If UCase(objEmployee.PositionType_Code) = UCase(GeneralManager.GetPositionHOD) Then
        '            lstEmployee = EmployeeManager.GetEmployees("", "", "", lstSearchCompany.SelectedValue, lstSearchDepartment.SelectedValue, lstSearchStatus.SelectedValue, "", GeneralManager.GetCurrentUserID, "", "", objMessage, "")
        '        Else
        '            lstEmployee = EmployeeManager.GetEmployees("", "", "", lstSearchCompany.SelectedValue, lstSearchDepartment.SelectedValue, lstSearchStatus.SelectedValue, GeneralManager.GetCurrentUserID, "", "", "", objMessage, "")
        '        End If
        '    End If
        '    lstSearchCompany.DataSource = (From obj In lstEmployee Where obj.OrgStruct_Code <> "" Select obj.OrgStruct_Code, obj.OrgStruct_Description).Distinct()
        '    lstSearchCompany.DataTextField = "OrgStruct_Description"
        '    lstSearchCompany.DataValueField = "OrgStruct_Code"
        '    lstSearchCompany.DataBind()
        'Else
        '    '--Admin,Allmodules,HR
        '    Dim dsCompany As DataSet = OrgStructManager.GetOrgStructListWithFilter(True, False, False, "")
        '    lstSearchCompany.DataSource = dsCompany.Tables(0)
        '    lstSearchCompany.DataTextField = "OrgStruct_Description"
        '    lstSearchCompany.DataValueField = "OrgStruct_Code"
        '    lstSearchCompany.DataBind()
        'End If

    End Sub


    Private Sub CheckRestriction_BrowseMode_EmployeeReview()
        btnAddNewEmployee.Visible = False
        btnMassUpdate.Visible = False

    End Sub

#End Region

End Class