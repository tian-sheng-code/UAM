Imports System.Data
Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports System.Threading

Partial Class DisableUserAccess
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
        Call ExecutePageLoad(sender, e)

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
            If Request.QueryString("id") IsNot Nothing Then
                If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) And Request.QueryString("id") <> "" Then
                    'frmExitClearance.DefaultMode = FormViewMode.Edit
                    'frmExitClearance.DataBind()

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
                lblSearchUserID.Text = Resources.Caption.EmployeeID
                lblEmployeeName.Text = Resources.Caption.EmployeeName
                lblSearchPanel.Text = Resources.Caption.SearchPanel
                cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
                cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
                btnSearch.Text = Resources.Caption.ButtonSearch
                btnDisable.Text = Resources.Caption.DisableAccount
                lblPageTitle.Text = Resources.Caption.ScreenDisableUserAccess
                btnUpdateConnStatus.Text = Resources.Caption.ButtonUserAccountStatus
                Page.Title = Resources.Caption.ScreenDisableUserAccess
                lblEffectiveDate.Text = Resources.Caption.EffectiveDateDisableUser

                gvwSystemAccess.Columns(0).HeaderText = Resources.Caption.UserID
                gvwSystemAccess.Columns(1).HeaderText = Resources.Caption.SystemDesc & " ▲"
                gvwSystemAccess.Columns(2).HeaderText = Resources.Caption.CompanyName
                gvwSystemAccess.Columns(3).HeaderText = Resources.Caption.AccountStatus

                gvwSystemAccess.EmptyDataText = Resources.Message.GridNoRecord

                lblDisableTitle.Text = Resources.Caption.Confirmation
                lblDeleteTitle.Text = Resources.Caption.Confirmation
                lblPrintReportTitle.Text = Resources.Caption.Confirmation
                lblPrintClearanceTitle.Text = Resources.Caption.Confirmation
                lblHODReplacementTitle.Text = Resources.Caption.Confirmation
                lblEmployeeReplacementTitle.Text = Resources.Caption.Confirmation

                litDisableConfirmation.Text = Resources.Message.DisableAccountConfirmation
                litDeleteConfirmation.Text = Resources.Message.DeleteAccountConfirmation
                litHODInfo.Text = Resources.Caption.DeactivateUser
                litHODReplacementConfirmation.Text = Resources.Caption.HeadofDepartmentReplacement
                litEmployeeHODInfo.Text = Resources.Caption.HeadofDepartmentReplacement
                litPrintReportConfirmation.Text = Resources.Message.PrintConfimation
                litPrintClearanceConfirmation.Text = Resources.Message.PrintConfimation

                btnDisableOK.Text = Resources.Caption.ButtonDisable
                btnDisableCancel.Text = Resources.Caption.ButtonCancel
                btnDeleteOK.Text = Resources.Caption.ButtonDelete
                btnDeleteCancel.Text = Resources.Caption.ButtonCancel
                btnPrintReportOK.Text = Resources.Caption.ButtonOK
                btnPrintReportCancel.Text = Resources.Caption.ButtonCancel
                btnPrintClearance.Text = Resources.Caption.ButtonPrintClearanceReport
                btnPrintClearanceOK.Text = Resources.Caption.ButtonOK
                btnPrintClearanceCancel.Text = Resources.Caption.ButtonCancel
                btnHODReplacementOK.Text = Resources.Caption.ButtonOK
                btnHODReplacementCancel.Text = Resources.Caption.ButtonCancel
                btnEmployeeReplacementOK.Text = Resources.Caption.ButtonOK
                btnEmployeeReplacementCancel.Text = Resources.Caption.ButtonCancel

                SetEnableDisableButton()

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
        Call CheckRestriction_BrowseMode_DisableAccountButton()
        Call CheckRestriction_BrowseMode_DeleteAccountButton()
        Call CheckRestriction_BrowseMode_AddUpdateConnStatusButton()
        Call CheckRestriction_BrowseMode_PrintClearanceButton()

    End Sub

    Private Sub ExecutePageLoad(ByVal sender As Object, ByVal e As System.EventArgs)

        '-----------------------------------------------------------------------------------------
        '---  1. Codes to be executed after page load.                                         ---
        '-----------------------------------------------------------------------------------------

        cexEffectiveDate.Format = GeneralManager.GetDateTimeEntryFormatConfig


        If (Not Page.IsPostBack) Then
            If Request.QueryString("id") IsNot Nothing Then
                txtSearchUserID.Text = Request.QueryString("id")
                btnSearch_Click(sender, e)

            End If

            LoadEmployeeList()
        End If

        '--- Parameter UserID from ExitClearanceEntry

    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        txtSearchUserID.Text = txtSearchUserID.Text.ToUpper
        gvwSystemAccess.DataBind()
        btnDisable.Visible = False
        btnDisable.CssClass = "cssButtonLongDisabled"
        txtEffectiveDate.Text = ""
        txtEffectiveTime.Text = ""


        Dim objMessage As MessageObject = New MessageObject
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtSearchUserID.Text, objMessage)
        'If objEmployee IsNot Nothing Then
        '  lblEmployeeName.Visible = True
        '  txtEmployeeName.Visible = True
        '  txtEmployeeName.Text = objEmployee.Employee_Name
        'Else
        '  lblEmployeeName.Visible = False
        '  txtEmployeeName.Visible = False
        '  txtEmployeeName.Text = ""
        'End If
        If objEmployee IsNot Nothing Then
            lstSearchEmployee.SelectedIndex = lstSearchEmployee.Items.IndexOf(lstSearchEmployee.Items.FindByValue(objEmployee.Employee_ID))
        Else
            lstSearchEmployee.SelectedIndex = 0
        End If

        SetEnableDisableButton()

    End Sub

    Protected Sub chkSelectAll_CheckedChanged()
        If Not gvwSystemAccess.HeaderRow Is Nothing Then
            Dim i As Integer = 0
            Dim chkSelectAll As CheckBox = CType(gvwSystemAccess.HeaderRow.FindControl("chkSelectAll"), CheckBox)
            If chkSelectAll.Checked = True Then
                For i = 0 To gvwSystemAccess.Rows.Count - 1
                    Dim chkDefaultValue As CheckBox = CType(gvwSystemAccess.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
                    chkDefaultValue.Checked = True
                Next
            Else
                For i = 0 To gvwSystemAccess.Rows.Count - 1
                    Dim chkDefaultValue As CheckBox = CType(gvwSystemAccess.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
                    chkDefaultValue.Checked = False
                Next
            End If
            chkDefaultValue_CheckedChanged()
        End If
    End Sub


    Protected Sub btnDelete_Click()

        Dim i As Integer = 0
        Dim intSuccess As Integer = 0
        Dim intFail As Integer = 0

        Dim objSystemAccess As New SystemAccess
        Dim objMessage As MessageObject = Nothing


        For i = 0 To gvwSystemAccess.Rows.Count - 1
            Dim chkDefaultValue As CheckBox = CType(gvwSystemAccess.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
            If chkDefaultValue.Checked = True Then

                Dim lblSystemDesc As Label = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("lblSystemDesc"), Label)
                Dim txtSystemCode As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtSystemCode"), HiddenField)
                Dim txtCompanyCode As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtCompanyCode"), HiddenField)
                Dim lblSystemCompany As Label = CType(gvwSystemAccess.Rows(i).Cells(1).FindControl("lblSystemCompany"), Label)
                'Dim lblUserID As Label = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("lblUserID"), Label)
                Dim txtUserID As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtUserID"), HiddenField)

                objSystemAccess = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)

                objSystemAccess.Action = "UPDATE"
                objSystemAccess.User_ID_Value = txtUserID.Value
                If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
                    Dim intUserID As Integer = RCSManager.GetUserIDByLoginID(txtSystemCode.Value, txtUserID.Value, objMessage)
                    If intUserID <> 0 Then objSystemAccess.User_ID_Value = intUserID
                End If

                objMessage = SystemAccessManager.DeleteSystemAccess(objSystemAccess)

                If (objMessage.MsgCode = "") Then '--- Check For Error      
                    intSuccess = intSuccess + 1
                Else
                    intFail = intFail + 1
                End If

            End If
        Next

        If (intFail = 0) Then '--- Check For Error      
            RefreshGridServer()
        Else
            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
        End If



    End Sub

    Protected Sub btnDisable_Click()
        DisableUserAccount()
        'Dim blnReportingTo As Boolean = False
        'Dim blnEmployeeHOD As Boolean = False
        'Dim objMessage As MessageObject = Nothing
        'Dim lstEmployeeReportingTo As List(Of Employee)
        'lstEmployeeReportingTo = EmployeeManager.GetEmployees("", "", "", "", "", txtSearchUserID.Text, "", "", "", objMessage, "")
        'If lstEmployeeReportingTo.Count > 1 Then
        '  blnReportingTo = True
        'End If
        'blnEmployeeHOD = EmployeeManager.IsHODInUsed(txtSearchUserID.Text, objMessage)
        'If blnReportingTo = True Or blnEmployeeHOD = True Then
        '  pnlEmployeeHODReplacement.Visible = True
        '  pnlEmployeeReportingToReplacement.Visible = True
        '  If blnEmployeeHOD = False Then
        '    pnlEmployeeHODReplacement.Visible = False
        '  End If
        '  If blnReportingTo = False Then
        '    pnlEmployeeReportingToReplacement.Visible = False
        '  End If
        '  ShowEmployeeReplacementPopup()
        'Else
        '  CheckHODRCS()
        'End If
    End Sub

    Protected Sub CheckHODRCS()
        Dim i As Integer = 0
        Dim objSystemAccess As New SystemAccess
        Dim blnRCSExists As Boolean = False
        Dim objMessage As MessageObject = Nothing
        txtRCSSystemList.Value = ""
        txtRCSHODReplacementList.Value = ""
        For i = 0 To gvwSystemAccess.Rows.Count - 1
            Dim txtSystemCode As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtSystemCode"), HiddenField)
            'Dim lblUserID As Label = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("lblUserID"), Label)
            Dim txtUserID As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtUserID"), HiddenField)

            objSystemAccess = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)

            If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
                Dim intUserID As Integer = RCSManager.GetUserIDByLoginID(txtSystemCode.Value, txtUserID.Value, objMessage)
                If intUserID <> 0 Then
                    If RCSManager.CheckActiveHODUser(txtSystemCode.Value, "", intUserID, objMessage) = True Then
                        blnRCSExists = True

                        'dtsHODList.SelectParameters.Item(0).DefaultValue = txtSystemCode.Value
                        'lstHODReplacement.DataBind()
                        'If Not lstHODReplacement.Items.FindByValue(intUserID) Is Nothing Then
                        '  lstHODReplacement.Items.Remove(lstHODReplacement.Items.FindByValue(intUserID))
                        'End If
                        'udpHODReplacement.Update()
                        'mpeHODReplacement.Show()
                        txtRCSSystemList.Value = txtRCSSystemList.Value & "," & txtSystemCode.Value & ";" & intUserID
                    End If
                End If

            End If
        Next
        If blnRCSExists = False Then
            DisableUserAccount()
        Else
            ShowHODReplacementPopup()
        End If
    End Sub

    Protected Sub ShowEmployeeReplacementPopup()
        Dim objMessage As MessageObject = Nothing

        If Not lstEmployeeHODReplacement.Items.FindByValue(txtSearchUserID.Text.ToUpper) Is Nothing Then
            lstEmployeeHODReplacement.Items.Remove(lstEmployeeHODReplacement.Items.FindByValue(txtSearchUserID.Text.ToUpper))
        End If

        If Not lstEmployeeReportingToReplacement.Items.FindByValue(txtSearchUserID.Text.ToUpper) Is Nothing Then
            lstEmployeeReportingToReplacement.Items.Remove(lstEmployeeReportingToReplacement.Items.FindByValue(txtSearchUserID.Text.ToUpper))
        End If

        udpEmployeeReplacement.Update()

        mpeEmployeeReplacement.Show()
    End Sub

    Protected Sub ShowHODReplacementPopup()
        Dim objMessage As MessageObject = Nothing
        Dim strRCS As String = String.Empty
        Dim strRCSUserID As String = String.Empty
        Dim objRCS As RCS = New RCS
        Dim strRCSSystemCode As String = String.Empty
        Dim objSystemAccess As SystemAccess = New SystemAccess
        Dim intIdx As Integer = 0
        If txtRCSHODReplacement.Value <> "" Then txtRCSHODReplacementList.Value = txtRCSHODReplacementList.Value.Replace(txtRCSHODReplacement.Value, "").Trim
        If txtRCSSystemList.Value.StartsWith(",") Then
            txtRCSSystemList.Value = txtRCSSystemList.Value.Remove(0, 1)
        End If
        intIdx = txtRCSSystemList.Value.IndexOf(",")
        If intIdx <= 0 Then intIdx = txtRCSSystemList.Value.Length
        strRCS = txtRCSSystemList.Value.Substring(0, intIdx)
        intIdx = txtRCSSystemList.Value.IndexOf(";")
        If intIdx <= 0 Then intIdx = txtRCSSystemList.Value.Length
        strRCSSystemCode = txtRCSSystemList.Value.Substring(0, intIdx)
        strRCSUserID = txtRCSSystemList.Value.Substring(intIdx + 1)
        dtsHODList.SelectParameters.Item(0).DefaultValue = strRCSSystemCode
        lstHODReplacement.DataBind()
        If Not lstHODReplacement.Items.FindByValue(strRCSUserID) Is Nothing Then

            lstHODReplacement.Items.Remove(lstHODReplacement.Items.FindByValue(strRCSUserID))
        End If
        objSystemAccess = SystemAccessManager.GetServer(strRCSSystemCode, objMessage)
        objRCS = RCSManager.GetUser(strRCSSystemCode, "", strRCSUserID, objMessage)
        If Not objSystemAccess Is Nothing And Not objRCS Is Nothing Then
            litHODInfo.Text = "Deactivate " & objRCS.Account_Name & " on " & objSystemAccess.System_Description
        End If

        udpHODReplacement.Update()

        txtRCSHODReplacement.Value = strRCS
        mpeHODReplacement.Show()
    End Sub

    Protected Sub btnUpdateConnStatus_Click()
        Dim i As Integer = 0
        Dim objSystemAccess As New SystemAccess
        Dim objMessage As MessageObject = Nothing

        Dim dt As New DataTable()
        dt.Columns.Add("SystemCode", GetType(String))
        dt.Columns.Add("UAMAccess", GetType(String))
        dt.Columns.Add("SourceAccess", GetType(String))

        For i = 0 To gvwSystemAccess.Rows.Count - 1
            Dim lblSystemDesc As Label = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("lblSystemDesc"), Label)
            Dim txtSystemCode As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtSystemCode"), HiddenField)
            Dim txtCompanyCode As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtCompanyCode"), HiddenField)
            Dim lblSystemCompany As Label = CType(gvwSystemAccess.Rows(i).Cells(1).FindControl("lblSystemCompany"), Label)
            Dim lblConnStatus As Label = CType(gvwSystemAccess.Rows(i).Cells(2).FindControl("lblConnStatus"), Label)
            'Dim lblUserID As Label = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("lblUserID"), Label)
            Dim txtUserID As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtUserID"), HiddenField)

            Dim HdExternalUserStatus As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("HdExternalUserStatus"), HiddenField)
            Dim HdSourceUserStatus As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("HdSourceUserStatus"), HiddenField)

            objSystemAccess = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)
            objSystemAccess.User_ID_Value = txtUserID.Value
            If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
                Dim intUserID As Integer = RCSManager.GetUserIDByLoginID(txtSystemCode.Value, txtUserID.Value, objMessage)
                If intUserID <> 0 Then
                    objSystemAccess.User_ID_Value = intUserID
                End If
            End If

            If (HdExternalUserStatus.Value = GeneralManager.GetStatusInactive) Then
                lblConnStatus.Text = Resources.Caption.Inactive
                lblConnStatus.CssClass = "cssLabelError"
            Else
                lblConnStatus.Text = Resources.Caption.Active
                lblConnStatus.CssClass = "cssLabelOK"
            End If

            If (HdExternalUserStatus.Value <> HdSourceUserStatus.Value) Then

                Dim r As DataRow = dt.NewRow()
                r("SystemCode") = txtSystemCode.Value.Trim
                r("UAMAccess") = HdExternalUserStatus.Value
                r("SourceAccess") = HdSourceUserStatus.Value
                dt.Rows.Add(r)

            End If

            'lblConnStatus.Text = SystemAccessManager.TestUserConnection(objSystemAccess.User_ID_Value, objSystemAccess)
            'If lblConnStatus.Text = Resources.Caption.Active Then
            '    lblConnStatus.CssClass = "cssLabelOK"
            'Else
            '    lblConnStatus.CssClass = "cssLabelError"
            'End If
        Next

        If (dt.Rows.Count > 0) Then
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, $"Err: Disable UserAccess ({txtSearchUserID.Text}) Access not in Sync: ", GeneralManager.GenerateHtmlTableFromDataTable(dt))
        End If

        udpSystemAccessGrid.Update()
    End Sub

    Protected Sub btnPrintClearance_Click()
        mpePrintClearance.Show()
    End Sub

    Protected Sub btnPrintClearanceOK_Click()
        Print(False, "", "")
    End Sub

    Protected Sub Print(ByVal rBlnUseGrid As Boolean, ByVal rStrSystemCode As String, ByVal rStrUserID As String)

        Dim objEmployee As Employee
        Dim objMessage As MessageObject = New MessageObject()
        Dim strUpdatedSystemCode As String = ""

        Try
            objEmployee = EmployeeManager.GetEmployeeInformation(txtSearchUserID.Text, objMessage)

            If rStrSystemCode <> "" Then
                strUpdatedSystemCode = rStrSystemCode & rStrUserID

            ElseIf rBlnUseGrid Then

                For i = 0 To gvwSystemAccess.Rows.Count - 1
                    Dim chkDefaultValue As CheckBox = CType(gvwSystemAccess.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
                    If chkDefaultValue.Checked = True Then
                        Dim txtSystemCode As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtSystemCode"), HiddenField)
                        'Dim lblUserID As Label = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("lblUserID"), Label)
                        Dim txtUserID As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtUserID"), HiddenField)

                        strUpdatedSystemCode = strUpdatedSystemCode & "," & txtSystemCode.Value.Trim & txtUserID.Value.Trim
                    End If
                Next

            Else
                Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
                Dim objSystemAccess As SystemAccess = New SystemAccess
                lstSystemAccess = SystemAccessManager.GetSystemAccessS(txtSearchUserID.Text, objMessage, "")

                Dim dt As New DataTable()
                dt.Columns.Add("SystemCode", GetType(String))
                dt.Columns.Add("UAMAccess", GetType(String))
                dt.Columns.Add("SourceAccess", GetType(String))

                For i = 0 To lstSystemAccess.Count - 1
                    objSystemAccess = lstSystemAccess.Item(i)

                    'If SystemAccessManager.TestUserConnection(objSystemAccess.User_ID_Value, objSystemAccess) = Resources.Caption.Inactive Then
                    '    strUpdatedSystemCode = strUpdatedSystemCode & "," & objSystemAccess.System_Code & objSystemAccess.User_ID_Value.Trim
                    'End If

                    If (objSystemAccess.ExternalUserStatus = GeneralManager.GetStatusInactive) Then
                        strUpdatedSystemCode = strUpdatedSystemCode & "," & objSystemAccess.System_Code & objSystemAccess.User_ID_Value.Trim
                    End If

                    If (objSystemAccess.ExternalUserStatus <> objSystemAccess.SourceUserStatus) Then
                        Dim r As DataRow = dt.NewRow()
                        r("SystemCode") = objSystemAccess.System_Code
                        r("UAMAccess") = objSystemAccess.ExternalUserStatus
                        r("SourceAccess") = objSystemAccess.SourceUserStatus
                        dt.Rows.Add(r)
                    End If

                Next

                If (dt.Rows.Count > 0) Then
                    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, $"Err: Disable UserAccess ({txtSearchUserID.Text}) Access not in Sync: ", GeneralManager.GenerateHtmlTableFromDataTable(dt))
                End If

            End If

            If strUpdatedSystemCode.StartsWith(",") Then strUpdatedSystemCode = strUpdatedSystemCode.Substring(1)

            Dim strEffectiveDate As String = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
            If txtEffectiveDate.Text <> "" Then strEffectiveDate = txtEffectiveDate.Text & " " & txtEffectiveTime.Text

            Dim strEmpID As String = txtSearchUserID.Text
            Dim strEmpName As String = ""

            If Not objEmployee Is Nothing Then
                strEmpID = objEmployee.Employee_ID
                strEmpName = objEmployee.Employee_Name
            End If

            If rStrSystemCode <> "" Then
                Dim objRequest As SystemAccess = SystemAccessManager.GetLastRequest(rStrSystemCode, strEmpID, GeneralManager.GetRequestDisable, "", objMessage)
                If Not objRequest Is Nothing Then
                    ReportManager.SaveSystemClearanceForm(objRequest.Request_ID, strUpdatedSystemCode, strEffectiveDate, strEmpID, strEmpName)
                End If
            Else
                Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=CLEARANCE_REPORT" & "&para2=" & strUpdatedSystemCode & "&para3=" & strEffectiveDate & "&para4=" & strEmpID & "&para5=" & strEmpName.Replace("'", "%27") & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
                ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)
            End If

        Catch ex As Exception

        End Try


    End Sub

    Protected Sub btnPrintReportOK_Click()
        Print(True, "", "")
        RefreshGridServer()
    End Sub

    Protected Sub btnPrintReportCancel_Click()
        RefreshGridServer()
    End Sub

    Protected Sub btnHODReplacementOK_Click()
        If lstHODReplacement.SelectedValue <> "" Then
            txtRCSHODReplacementList.Value = txtRCSHODReplacementList.Value & "," & txtRCSHODReplacement.Value & ";" & lstHODReplacement.SelectedValue
            If txtRCSSystemList.Value.Replace(txtRCSHODReplacement.Value, "").Length > 2 Then
                ShowHODReplacementPopup()
            Else
                DisableUserAccount()
            End If
        End If
    End Sub

    Protected Sub btnHODReplacementCancel_Click()
        mpeHODReplacement.Hide()
        txtRCSHODReplacement.Value = ""
        txtRCSHODReplacementList.Value = ""
        txtRCSSystemList.Value = ""
        DisableUserAccount()
    End Sub

    Protected Sub btnEmployeeReplacementOK_Click()
        Dim blnCheckHOD As Boolean = True
        Dim blnCheckReportingTo As Boolean = True
        If pnlEmployeeHODReplacement.Visible = True Then
            blnCheckHOD = False
            If lstEmployeeHODReplacement.SelectedValue <> "" Then
                blnCheckHOD = True
            End If
        End If
        If pnlEmployeeReportingToReplacement.Visible = True Then
            blnCheckReportingTo = False
            If lstEmployeeReportingToReplacement.SelectedValue <> "" Then
                blnCheckReportingTo = True
            End If
        End If

        'If blnCheckHOD = True And blnCheckReportingTo = True Then
        CheckHODRCS()
        'End If
    End Sub

    Protected Sub btnEmployeeReplacementCancel_Click()
        mpeEmployeeReplacement.Hide()
        DisableUserAccount()
    End Sub

#End Region

#Region "Sub / Function"

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Protected Sub gvwSystemAccess_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwSystemAccess.RowDataBound
        'If e.Row.RowType = DataControlRowType.DataRow Then
        '    Dim lblConnStatus As Label = CType(e.Row.Cells(2).FindControl("lblConnStatus"), Label)
        '    If lblConnStatus.Text = Resources.Caption.Active Then
        '        lblConnStatus.CssClass = "cssLabelOK"
        '    Else
        '        lblConnStatus.CssClass = "cssLabelError"
        '    End If
        'End If
    End Sub

  Protected Sub gvwSystemAccess_DataBound(sender As Object, e As System.EventArgs) Handles gvwSystemAccess.DataBound
    btnUpdateConnStatus_Click()
  End Sub

  Protected Sub gvwSystemAccess_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwSystemAccess.Sorting

        Dim strDirection As String

        Select Case e.SortDirection
            Case "1" 'desc
                strDirection = " ▼"
            Case Else 'asc
                strDirection = " ▲"
        End Select

        For i = 0 To gvwSystemAccess.Columns.Count - 1
            gvwSystemAccess.Columns(i).HeaderText =
              gvwSystemAccess.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
        Next

        Select Case e.SortExpression
            Case "System_Description"
                gvwSystemAccess.Columns(1).HeaderText = gvwSystemAccess.Columns(1).HeaderText + strDirection
            Case "System_CompanyName"
                gvwSystemAccess.Columns(2).HeaderText = gvwSystemAccess.Columns(2).HeaderText + strDirection
            Case Else
                gvwSystemAccess.Columns(0).HeaderText = gvwSystemAccess.Columns(0).HeaderText + strDirection
        End Select
    End Sub

    Protected Sub dtsSystemAccess_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsSystemAccess.Selected
        chkDefaultValue_CheckedChanged()
        If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
            Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
        End If
    End Sub

    Protected Sub RefreshGridServer()
        gvwSystemAccess.DataBind()
    End Sub

    Protected Sub chkDefaultValue_CheckedChanged()
        Dim blnFound As Boolean = False
        Dim i As Integer = 0
        Dim intCnt As Integer = 0
        For i = 0 To gvwSystemAccess.Rows.Count - 1
            Dim chkDefaultValue As CheckBox = CType(gvwSystemAccess.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
            If chkDefaultValue.Checked = True Then
                blnFound = True
                intCnt = intCnt + 1
            End If
        Next
        If gvwSystemAccess.Rows.Count = 0 And txtSearchUserID.Text <> "" Then blnFound = True
        btnDisable.Visible = blnFound
        btnDisable.CssClass = IIf(blnFound, "cssButtonLong", "cssButtonLongDisabled")
        CheckRestriction_BrowseMode_DisableAccountButton()
        btnDelete.Visible = blnFound
        btnDelete.CssClass = IIf(blnFound, "cssButtonLong", "cssButtonLongDisabled")
        CheckRestriction_BrowseMode_DeleteAccountButton()

    End Sub

    Private Sub SetEnableDisableButton()
        If gvwSystemAccess.Rows.Count > 0 Then
            btnUpdateConnStatus.Visible = True
            btnUpdateConnStatus.CssClass = "cssButtonLong"
            'btnPrintClearance.Enabled = True
            'btnPrintClearance.CssClass = "cssButtonLong"
        Else
            btnUpdateConnStatus.Visible = False
            btnUpdateConnStatus.CssClass = "cssButtonLongDisabled"
            'btnPrintClearance.Enabled = False
            'btnPrintClearance.CssClass = "cssButtonLongDisabled"
        End If
        If gvwSystemAccess.Rows.Count > 0 Or txtSearchUserID.Text <> "" Then
            btnPrintClearance.Visible = True
            btnPrintClearance.CssClass = "cssButtonLong"
        Else
            btnPrintClearance.Visible = False
            btnPrintClearance.CssClass = "cssButtonLongDisabled"
        End If


        CheckRestriction_BrowseMode_AddUpdateConnStatusButton()
        CheckRestriction_BrowseMode_PrintClearanceButton()
        chkDefaultValue_CheckedChanged()
    End Sub

    'Protected Sub chkConfirmDelete_CheckedChanged()
    '  btnDeleteOK.Enabled = chkConfirmDelete.Checked
    '  btnDeleteOK.CssClass = IIf(chkConfirmDelete.Checked, "cssButton", "cssButtonDisabled")
    'End Sub

    Protected Sub lstHODReplacement_DropDownCode_DataBound()
        If lstHODReplacement.Items.Count > 0 Then
            If (lstHODReplacement.Items(0).Value <> "") Then
                lstHODReplacement.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstHODReplacement.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        End If
    End Sub

    Protected Sub lstEmployeeHODReplacement_DropDownCode_DataBound()
        If lstEmployeeHODReplacement.Items.Count > 0 Then
            If (lstEmployeeHODReplacement.Items(0).Value <> "") Then
                lstEmployeeHODReplacement.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstEmployeeHODReplacement.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        End If
    End Sub

    Protected Sub lstEmployeeReportingToReplacement_DropDownCode_DataBound()
        If lstEmployeeHODReplacement.Items.Count > 0 Then
            If (lstEmployeeReportingToReplacement.Items(0).Value <> "") Then
                lstEmployeeReportingToReplacement.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstEmployeeReportingToReplacement.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        End If

    End Sub

    Protected Sub DisableUserAccount()

        Dim i As Integer = 0
        Dim intSuccess As Integer = 0
        Dim intFail As Integer = 0
        Dim Err_SystemCode As New List(Of String)
        Dim strUpdatedSystemCode As String = ""
        Dim rStrMessageCode As String = ""
        Dim objSystemAccess As New SystemAccess
        Dim objMessage As MessageObject = Nothing
        Dim dteEffective As Date = Date.Now
        Dim lstUserSystem As New List(Of String)


        For i = 0 To gvwSystemAccess.Rows.Count - 1
            Dim lblConnStatus As Label = CType(gvwSystemAccess.Rows(i).Cells(2).FindControl("lblConnStatus"), Label)
            Dim chkDefaultValue As CheckBox = CType(gvwSystemAccess.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
            Dim txtSystemCode As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtSystemCode"), HiddenField)

            lstUserSystem.Add(txtSystemCode.Value)

            If chkDefaultValue.Checked = True And lblConnStatus.Text = GeneralManager.GetUserStatusActive Then

                Dim lblSystemDesc As Label = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("lblSystemDesc"), Label)
                Dim txtCompanyCode As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtCompanyCode"), HiddenField)
                Dim txtUserType As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtUserType"), HiddenField)
                Dim lblSystemCompany As Label = CType(gvwSystemAccess.Rows(i).Cells(1).FindControl("lblSystemCompany"), Label)
                'Dim lblUserID As Label = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("lblUserID"), Label)
                Dim txtUserID As HiddenField = CType(gvwSystemAccess.Rows(i).Cells(0).FindControl("txtUserID"), HiddenField)

                objSystemAccess = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)

                objSystemAccess.Action = "UPDATE"
                objSystemAccess.User_ID_Value = txtUserID.Value
                objSystemAccess.User_Type = txtUserType.Value

                If txtEffectiveDate.Text = "" Then txtEffectiveDate.Text = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                If txtEffectiveTime.Text = "" Then txtEffectiveTime.Text = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
                If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
                    Dim intUserID As Integer = RCSManager.GetUserIDByLoginID(txtSystemCode.Value, txtUserID.Value, objMessage)
                    If intUserID = 0 Then
                        intUserID = RCSManager.GetUserIDByEmployeeID(txtSystemCode.Value, txtUserID.Value, objMessage)
                        If intUserID = 0 Then
                            Continue For
                        End If
                    End If
                    objSystemAccess.User_ID_Value = intUserID
                    strUpdatedSystemCode = strUpdatedSystemCode & txtSystemCode.Value.Trim & intUserID & ","
                    'Get HOD replacement from the list
                    Dim intIndexStart As Integer = -1
                    Dim intIndexEnd As Integer = -1
                    Dim strHODSelected As String = ""
                    intIndexStart = txtRCSHODReplacementList.Value.IndexOf(txtSystemCode.Value & ";" & intUserID)
                    If intIndexStart <> -1 Then
                        intIndexEnd = txtRCSHODReplacementList.Value.IndexOf(",", intIndexStart)
                        If intIndexEnd = -1 Then intIndexEnd = txtRCSHODReplacementList.Value.Length - 1
                        strHODSelected = txtRCSHODReplacementList.Value.Substring(intIndexStart, intIndexEnd - intIndexStart + 1)
                        strHODSelected = strHODSelected.Substring(strHODSelected.LastIndexOf(";") + 1)

                        objSystemAccess.User_ID_Value = intUserID
                        If lstHODReplacement.SelectedValue <> "" Then objMessage = RCSManager.UpdateUserHOD(txtSystemCode.Value, intUserID, strHODSelected)
                    End If
                Else
                    strUpdatedSystemCode = strUpdatedSystemCode & txtSystemCode.Value.Trim & txtUserID.Value.Trim & ","
                End If

                objMessage = SystemAccessManager.UpdateSystemAccess(objSystemAccess, txtEffectiveDate.Text, txtEffectiveTime.Text)

                If (objMessage.MsgCode = "") Then '--- Check For Error    

                    If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)

                    If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 Then
                        ApprovalManager.TransferEffectiveUser(True, objMessage, "", txtSystemCode.Value.Trim)
                        If Not (objMessage.MsgCode = "") Then
                            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" + GeneralManager.GetUAMSiteName + "] Err: Disable User Access TransferEffectiveUser: " + "[" + txtSystemCode.Value.Trim + "]", "")
                        End If
                    End If

                    intSuccess = intSuccess + 1
                    'archive request form
                    Print(False, txtSystemCode.Value.Trim, txtUserID.Value.Trim)
                Else
                    Err_SystemCode.Add($"{txtSystemCode.Value.Trim} [{objMessage.MsgCode}]")
                    intFail = intFail + 1
                    rStrMessageCode = objMessage.MsgCode
                End If

            End If
        Next

    If intFail = 0 Then
      'If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 Then
      '  ApprovalManager.TransferEffectiveUser(True, objMessage)
      'End If

      'Before Refactor Code
      'Dim longRunningTask As Task = Task.Factory.StartNew(
      '    Task.Run(
      'Sub()

      '  Try
      '    'DELETE SYSTEM REQUEST IN temp without Live table
      '    Dim lstUserTemp As List(Of SystemAccess) = SystemAccessManager.GetSystemUsers("E", "", "", txtSearchUserID.Text, "", "", GeneralManager.GetTemporaryTable, objMessage, "")

      '    For i = 0 To lstUserTemp.Count - 1
      '      If lstUserTemp(i).Access_TableName.Contains(GeneralManager.GetTemporaryTable) = True _
      '                And lstUserSystem.Contains(lstUserTemp(i).System_Code) = False Then

      '        lstUserTemp(i) = SystemAccessDB.AssignUserID_ByEmpId(lstUserTemp(i), GeneralManager.GetTemporaryTable, userId, "")
      '        If (String.IsNullOrEmpty(lstUserTemp(i).Conn_Status)) And Not (String.IsNullOrEmpty(lstUserTemp(i).User_ID_Value)) Then
      '          objMessage = SystemAccessManager.UpdateSystemAccess(lstUserTemp(i), txtEffectiveDate.Text, txtEffectiveTime.Text)
      '          If objMessage.MsgCode <> "" Then
      '            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" + GeneralManager.GetUAMSiteName + "] Err: Disable User Access DELETE SYSTEM REQUEST IN temp without Live table: " + "[" + txtSearchUserID.Text + "] [" + lstUserTemp(i).System_Code + "]", objMessage.MsgCode)
      '          End If

      '        End If

      '      End If
      '    Next

      '  Catch ex As Exception
      '    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" + GeneralManager.GetUAMSiteName + "] Err: Disable User Access DELETE SYSTEM REQUEST IN temp without Live table: " + "[" + txtSearchUserID.Text + "]", ex.ToString)
      '  End Try

      '  Try
      '    'DELETE REQUEST ITEM (Status: A (Active), P (Pending), R(Rejected), D(Draft)
      '    'Set Request Item as Inactive and Delete Approval


      '    Dim lstRequestItem As List(Of RequestItem) = RequestItemManager.GetRequestItems(txtSearchUserID.Text, "", "", "", "", "", "", "", "", "", "", "", False, "", objMessage)
      '    For i = 0 To lstRequestItem.Count - 1
      '      If lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusNew Or lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Or lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Or lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusPendingHandover Or lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusRejected Then
      '        Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(lstRequestItem(i).Request_SysNo, objMessage)
      '        objRequestItem.Previous_Status = objRequestItem.Request_Status
      '        objRequestItem.Request_Status = GeneralManager.GetRequestItemStatusInactive
      '        objMessage = RequestItemManager.UpdateRequestStatus(objRequestItem, True)
      '        If objMessage.MsgCode <> "" Then
      '          GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" + GeneralManager.GetUAMSiteName + "] Err: Disable User Access DELETE REQUEST ITEM: " + "[" + txtSearchUserID.Text + "] [" + lstRequestItem(i).Request_SysNo + "]", objMessage.MsgCode)
      '        End If

      '        'objMessage = ApprovalManager.DeleteApprovalItems(lstRequestItem(i).Request_SysNo)
      '        'If objMessage.MsgCode <> "" Then intFail = intFail + 1
      '        'rStrMessageCode = objMessage.MsgCode
      '      End If
      '    Next
      '  Catch ex As Exception
      '    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" + GeneralManager.GetUAMSiteName + "] Err: Disable User Access DELETE REQUEST ITEM: " + "[" + txtSearchUserID.Text + "]", ex.ToString())
      '  End Try
      'End Sub)
      ',CancellationToken.None,
      'TaskCreationOptions.LongRunning,
      'TaskScheduler.Default)
      '---end --

      'After Refactor Code
      ' ✅ Capture UI values FIRST (thread-safe)
      Dim userId As String = txtSearchUserID.Text
      Dim effectiveDate As String = txtEffectiveDate.Text
      Dim effectiveTime As String = txtEffectiveTime.Text

      ' ✅ Run in background WITHOUT blocking UI / request thread
      Task.Run(Sub()

                 ' Use local message objects (avoid shared variable issues)
                 Dim localMessage As Object = Nothing

                 ' =========================
                 ' 1. DELETE SYSTEM REQUEST
                 ' =========================
                 Try
                   Dim lstUserTemp As List(Of SystemAccess) = SystemAccessManager.GetSystemUsers("E", "", "", userId, "", "", GeneralManager.GetTemporaryTable, localMessage, "")

                   If lstUserTemp IsNot Nothing Then
                     For Each item In lstUserTemp

                       If item.Access_TableName.Contains(GeneralManager.GetTemporaryTable) AndAlso Not lstUserSystem.Contains(item.System_Code) Then

                         item = SystemAccessDB.AssignUserID_ByEmpId(item, GeneralManager.GetTemporaryTable, userId, "")

                         If String.IsNullOrEmpty(item.Conn_Status) AndAlso Not String.IsNullOrEmpty(item.User_ID_Value) Then

                           localMessage = SystemAccessManager.UpdateSystemAccess(item, effectiveDate, effectiveTime)

                           If localMessage IsNot Nothing AndAlso localMessage.MsgCode <> "" Then
                             GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" & GeneralManager.GetUAMSiteName & "] Err: DELETE SYSTEM REQUEST: [" & userId & "] [" & item.System_Code & "]", localMessage.MsgCode)
                           End If

                         End If
                       End If

                     Next
                   End If

                 Catch ex As Exception
                   GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" & GeneralManager.GetUAMSiteName & "] Err: DELETE SYSTEM REQUEST: [" & userId & "]", ex.ToString())
                 End Try


                 ' =========================
                 ' 2. DELETE REQUEST ITEMS
                 ' =========================
                 Try
                   Dim lstRequestItem As List(Of RequestItem) = RequestItemManager.GetRequestItems(userId, "", "", "", "", "", "", "", "", "", "", "", False, "", localMessage)

                   If lstRequestItem IsNot Nothing Then
                     For Each req In lstRequestItem

                       If req.Request_Status = GeneralManager.GetRequestStatusNew OrElse
                          req.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview OrElse
                          req.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval OrElse
                          req.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval OrElse
                          req.Request_Status = GeneralManager.GetRequestStatusPendingHandover OrElse
                          req.Request_Status = GeneralManager.GetRequestStatusRejected Then

                         Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(req.Request_SysNo, localMessage)

                         objRequestItem.Previous_Status = objRequestItem.Request_Status
                         objRequestItem.Request_Status = GeneralManager.GetRequestItemStatusInactive

                         localMessage = RequestItemManager.UpdateRequestStatus(objRequestItem, True)

                         If localMessage IsNot Nothing AndAlso localMessage.MsgCode <> "" Then
                           GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" & GeneralManager.GetUAMSiteName & "] Err: DELETE REQUEST ITEM: [" & userId & "] [" & req.Request_SysNo & "]", localMessage.MsgCode)
                         End If

                       End If

                     Next
                   End If

                 Catch ex As Exception
                   GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary, "[" & GeneralManager.GetUAMSiteName & "] Err: DELETE REQUEST ITEM: [" & userId & "]", ex.ToString())
                 End Try

               End Sub)

      If lstEmployeeHODReplacement.SelectedValue <> "" Then
        EmployeeManager.UpdateEmployeeReporting(txtSearchUserID.Text, lstEmployeeHODReplacement.SelectedValue, GeneralManager.GetPositionHOD)
      End If
      If lstEmployeeReportingToReplacement.SelectedValue <> "" Then
        EmployeeManager.UpdateEmployeeReporting(txtSearchUserID.Text, lstEmployeeHODReplacement.SelectedValue, GeneralManager.GetPositionSupervisor)
      End If

      '--- this section is moved to exitclearance 
      'If intSuccess = 0 Then
      '  Dim objEmployee As Employee
      '  objEmployee = EmployeeManager.GetEmployeeInformation(txtSearchUserID.Text, objMessage)

      '  If Not objEmployee Is Nothing Then
      '    objEmployee.Action = "UPDATE"
      '    objEmployee.Status = GeneralManager.GetStatusInactive
      '    EmployeeManager.InsertUpdateEmployee(objEmployee)
      '  End If
      'End If

      'If strUpdatedSystemCode.EndsWith(",") Then strUpdatedSystemCode = strUpdatedSystemCode.Remove(strUpdatedSystemCode.Length - 1, 1)
      'If strUpdatedSystemCode = "" Then strUpdatedSystemCode = ""
      'Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=CLEARANCE_REPORT" & "&para2=" & strUpdatedSystemCode & "&para3=" & GeneralManager.GetCurrentCompanyCode & "&para4=" & objEmployee.Employee_ID & "&para5=" & objEmployee.Employee_Name & "','Report');" & vbCrLf & "</script>" & vbCrLf
      'ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)
      '--- end --

      mpePrintReport.Show()
      RefreshGridServer()
    Else
      RefreshGridServer()
      ShowPopupMessage("System(s) failed to deactivate: " + String.Join(", ", Err_SystemCode), "W")
      'Response.Redirect("MessagePage.aspx?msgcode=" & rStrMessageCode)
    End If


  End Sub

    Protected Sub lstSearchEmployee_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        If lstSearchEmployee.Items.Count > 0 Then
            If (lstSearchEmployee.Items(0).Value <> "") Then
                Call GeneralManager.AddBlankDropDown(lstSearchEmployee, "")
            End If
        End If
    End Sub

    Protected Sub lstSearchEmployee_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'If lstSearchEmployee.SelectedValue <> "" Then
        txtSearchUserID.Text = lstSearchEmployee.SelectedValue
        btnSearch_Click(sender, e)
        'End If
    End Sub

    Private Sub LoadEmployeeList()
        Dim strReportingTo As String = ""
        Dim strHOD As String = ""
        Dim objMessage As MessageObject = New MessageObject
        Dim blnAllowFilter As Boolean = Not UserManager.GetIsRestrictedAccess("EMHD024", True)

        If Not blnAllowFilter Then
            Dim objEmployee As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
            If objEmployee IsNot Nothing Then
                If objEmployee.PositionType_Code = "HOD" Then
                    strHOD = GeneralManager.GetCurrentUserID
                Else
                    strReportingTo = GeneralManager.GetCurrentUserID
                End If
            Else
                strReportingTo = GeneralManager.GetCurrentUserID
            End If
        End If

        Dim lstEmployeeList As List(Of Employee) = New List(Of Employee)
        lstEmployeeList = EmployeeManager.GetEmployees("", "", "", "", "", "A", strReportingTo, strHOD, "", "", objMessage, "")
        lstSearchEmployee.DataSource = lstEmployeeList
        lstSearchEmployee.DataValueField = "Employee_ID"
        lstSearchEmployee.DataTextField = "Employee_Name"
        lstSearchEmployee.DataBind()

    End Sub

#End Region

#Region "OnChanged Handler"

    Protected Sub cvEffectiveDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        If IsDate(txtEffectiveDate.Text) Then
            args.IsValid = True
        Else
            args.IsValid = False
        End If

    End Sub

    Protected Sub txtEffectiveDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
        If IsDate(txtEffectiveDate.Text) Then
            txtEffectiveDate.Text = Format(Convert.ToDateTime(txtEffectiveDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
            udpSystemAccessGrid.Update()
        Else
            cvEffectiveDate.ErrorMessage = Resources.Message.DateFormat
        End If
    End Sub
#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_BrowseMode_Screen()

        Call UserManager.GetIsRestrictedAccess("SAMH001", False)

    End Sub

    Private Sub CheckRestriction_BrowseMode_DisableAccountButton()

        If (UserManager.GetIsRestrictedAccess("SAMH006", True)) Then
            btnDisable.Visible = False
            btnDisable.CssClass = "cssButtonLongDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_BrowseMode_DeleteAccountButton()

        If (UserManager.GetIsRestrictedAccess("SAMH007", True)) Then
            btnDelete.Visible = False
            btnDelete.CssClass = "cssButtonLongDisabled"
        End If

    End Sub


    Private Sub CheckRestriction_BrowseMode_AddUpdateConnStatusButton()

        If (UserManager.GetIsRestrictedAccess("SAMH010", True)) Then
            btnUpdateConnStatus.Visible = False
            btnUpdateConnStatus.CssClass = "cssButtonLongDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_BrowseMode_PrintClearanceButton()

        If (UserManager.GetIsRestrictedAccess("SAMH006", True)) Then
            btnPrintClearance.Visible = False
            btnPrintClearance.CssClass = "cssButtonLongDisabled"
        End If

    End Sub

#End Region

End Class

