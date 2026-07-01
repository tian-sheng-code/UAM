Public Class E1DelegationDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        If Not Page.IsPostBack Then

            Dim objSystemAccess As SystemAccess
            Dim objMessage As MessageObject = New MessageObject()
            objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("id"), objMessage)
            ViewState("EMS_Project_Code") = objSystemAccess.EMS_Project_Code
            lblPageTitle.Text = "Other System Delegation Detail"
            lblSysDesc.Text = objSystemAccess.System_Description
            Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry

            getDelegation()

            gv.DataSource = ViewState("lsDelegationEmployees")
            gv.DataBind()

        End If

        Dim cexEffectiveDate As AjaxControlToolkit.CalendarExtender = CType(cexActiveFrom, AjaxControlToolkit.CalendarExtender)
        cexEffectiveDate.Format = GeneralManager.GetDateTimeEntryFormatConfig

        Dim cexEffectiveEndDate As AjaxControlToolkit.CalendarExtender = CType(cexActiveUntil, AjaxControlToolkit.CalendarExtender)
        cexEffectiveEndDate.Format = GeneralManager.GetDateTimeEntryFormatConfig

    End Sub

    'Protected Sub txtActiveFrom_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
    '    If IsDate(txtActiveFrom.Text) Then
    '        txtActiveFrom.Text = Format(Convert.ToDateTime(txtActiveFrom.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    '    Else
    '        cvActiveFrom.ErrorMessage = Resources.Message.DateFormat
    '    End If
    'End Sub

    'Protected Sub cvActiveFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    '    If IsDate(txtActiveFrom.Text) Then
    '        args.IsValid = True
    '    Else
    '        args.IsValid = False
    '    End If

    'End Sub

    'Protected Sub cvActiveUntil_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)

    '    If IsDate(txtActiveUntil.Text) Then
    '        args.IsValid = True
    '    Else
    '        args.IsValid = False
    '    End If

    'End Sub

    Protected Sub gv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then


            'Dim btnUserGroupSelectedDelete As Button = CType(e.Row.Cells(4).FindControl("btnUserGroupSelectedDelete"), Button)
            'Dim lblDescription_gvwUserGroupSelected As LinkButton = CType(e.Row.Cells(0).FindControl("lblDescription_gvwUserGroupSelected"), LinkButton)

        End If
    End Sub

    Protected Sub getDelegation()

        Dim objMessage As MessageObject = New MessageObject()
        Dim rtn As New APIResp(Of DelegationSettingInfoDTO)
        rtn = EMSManager.GetDelegationEmployees(Request.QueryString("id"), objMessage)

        If Not (rtn Is Nothing) Then
            If (GeneralManager.GetCurrentUserID.ToLower() = "admin") Then
                ViewState("lsDelegationEmployees") = rtn.dataSet.OrderBy(Function(x) x.DelegateeFullName).ToList()
            Else
                ViewState("lsDelegationEmployees") = rtn.dataSet.Where(Function(x) x.DelegatorStaffId.ToLower() = GeneralManager.GetCurrentUserID.ToLower()).OrderBy(Function(x) x.DelegateeFullName).ToList()
            End If

        Else
            ViewState("lsDelegationEmployees") = New List(Of DelegationSettingInfoDTO)
        End If

    End Sub

    Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Response.Redirect("E1DelegationBrowse.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim btn As Button = CType(sender, Button)

        Dim idx As Integer = CType(btn.Parent.Parent, GridViewRow).RowIndex
        Dim txt_gvDelegator_EmpID As HiddenField = CType(gv.Rows(idx).Cells(0).FindControl("txt_gvDelegator_EmpID"), HiddenField)
        Dim txt_gvDelegatee_EmpID As HiddenField = CType(gv.Rows(idx).Cells(1).FindControl("txt_gvDelegatee_EmpID"), HiddenField)

        If (ViewState("lsDelegationEmployees") Is Nothing) Then
            getDelegation()
        End If

        Dim ls_Full As New List(Of DelegationSettingInfoDTO)
        ls_Full = ViewState("lsDelegationEmployees")

        Dim lsRepresentative = ls_Full.Where(Function(x) x.DelegatorStaffId = txt_gvDelegator_EmpID.Value And x.DelegateeStaffId <> txt_gvDelegatee_EmpID.Value).ToList()

        Dim submission As New DelegationExternalReqDTO

        Dim lsDelegationSettingDTO As New List(Of DelegationSettingDTO)

        For Each x As DelegationSettingInfoDTO In lsRepresentative
            Dim o As New DelegationSettingDTO
            o.DelegateeStaffId = x.DelegateeStaffId
            o.StartDate_UTC = x.StartDate_UTC
            o.EndDate_UTC = x.EndDate_UTC

            lsDelegationSettingDTO.Add(o)

        Next

        submission.Delegations = lsDelegationSettingDTO
        submission.ProjectCode = ViewState("EMS_Project_Code")
        submission.DelegatorStaffId = txt_gvDelegator_EmpID.Value

        Dim objMessage As MessageObject = New MessageObject()
        EMSManager.UpdateDelegation(Request.QueryString("id"), submission, objMessage)

        getDelegation()

        gv.DataSource = ViewState("lsDelegationEmployees")
        gv.DataBind()

    End Sub

    Protected Sub btnAddToDelegate_Click(sender As Object, e As EventArgs) Handles btnAddToDelegate.Click
        If (Validation() <> "") Then
            ShowPopupMessage(Validation(), "W")
        Else
            Try
                If (ViewState("lsDelegationEmployees") Is Nothing) Then
                    getDelegation()
                End If

                Dim ls_Full As New List(Of DelegationSettingInfoDTO)
                ls_Full = ViewState("lsDelegationEmployees")

                Dim submission As New DelegationExternalReqDTO
                Dim lsDelegationSettingDTO As New List(Of DelegationSettingDTO)

                Dim lsDelegation = ls_Full.Where(Function(x) x.DelegatorStaffId = lsDelegator.SelectedValue And x.DelegateeStaffId <> lsDelegatee.SelectedValue).ToList()

                For Each x As DelegationSettingInfoDTO In lsDelegation
                    Dim o As New DelegationSettingDTO
                    o.DelegateeStaffId = x.DelegateeStaffId
                    o.StartDate_UTC = x.StartDate_UTC
                    o.EndDate_UTC = x.EndDate_UTC

                    lsDelegationSettingDTO.Add(o)
                Next

                'Inserting/Updating new record
                Dim oNew As New DelegationSettingDTO
                oNew.DelegateeStaffId = lsDelegatee.SelectedValue

                If Not String.IsNullOrEmpty(txtActiveFrom.Text) Then
                    oNew.StartDate_UTC = Convert.ToDateTime(txtActiveFrom.Text).ToUniversalTime().ToString("ddd, dd MMM yyyy HH:mm:ss 'GMT'")
                End If

                If Not String.IsNullOrEmpty(txtActiveUntil.Text) Then
                    oNew.EndDate_UTC = Convert.ToDateTime(txtActiveUntil.Text).ToUniversalTime().ToString("ddd, dd MMM yyyy HH:mm:ss 'GMT'")
                End If

                lsDelegationSettingDTO.Add(oNew)
                'End Inserting/Updating new record

                submission.Delegations = lsDelegationSettingDTO
                submission.ProjectCode = ViewState("EMS_Project_Code")
                submission.DelegatorStaffId = lsDelegator.SelectedValue

                Dim objMessage As MessageObject = New MessageObject()
                EMSManager.UpdateDelegation(Request.QueryString("id"), submission, objMessage)

                getDelegation()

                gv.DataSource = ViewState("lsDelegationEmployees")
                gv.DataBind()
                ShowPopupMessage("Record updated", "I")
            Catch ex As Exception
                ShowPopupMessage(ex.Message, "E")
            End Try
        End If

    End Sub

    Protected Function Validation() As String
        If (String.IsNullOrEmpty(lsDelegator.SelectedValue)) Then
            Return "Delegator cannot be empty"
        End If
        If (String.IsNullOrEmpty(lsDelegatee.SelectedValue)) Then
            Return "Delegatee cannot be empty"
        End If
        If (lsDelegatee.SelectedValue = lsDelegator.SelectedValue) Then
            Return "Same employee detected for Delegator and Delegatee"
        End If
        If (Not IsDate(txtActiveFrom.Text) And txtActiveFrom.Text <> "") Or (Not IsDate(txtActiveUntil.Text) And txtActiveUntil.Text <> "") Then
            Return "Invalid date format"
        Else
            If (String.IsNullOrEmpty(txtActiveFrom.Text)) Then
                Return "Effective start date cannot be empty"
            End If
            If Not String.IsNullOrEmpty(txtActiveUntil.Text) Then
                If (Convert.ToDateTime(txtActiveUntil.Text) <= Convert.ToDateTime(txtActiveFrom.Text)) Then
                    Return "Invalid date range"
                End If
            End If
        End If
        Return ""
    End Function

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub
End Class