Public Class E1OnBehalfDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        If Not Page.IsPostBack Then

            Dim objSystemAccess As SystemAccess
            Dim objMessage As MessageObject = New MessageObject()
            objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("id"), objMessage)
            ViewState("EMS_Project_Code") = objSystemAccess.EMS_Project_Code

            lblPageTitle.Text = "Other System OnBehalf Detail"
            lblSysDesc.Text = objSystemAccess.System_Description

            Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserEntry

            getOnBehalf()

            gv.DataSource = ViewState("lsOnBehalfEmployees")
            gv.DataBind()

        Else

        End If


        Dim cexEffectiveDate As AjaxControlToolkit.CalendarExtender = CType(cexActiveFrom, AjaxControlToolkit.CalendarExtender)
        cexEffectiveDate.Format = GeneralManager.GetDateTimeEntryFormatConfig

        Dim cexEffectiveEndDate As AjaxControlToolkit.CalendarExtender = CType(cexActiveUntil, AjaxControlToolkit.CalendarExtender)
        cexEffectiveEndDate.Format = GeneralManager.GetDateTimeEntryFormatConfig

    End Sub


    'Protected Sub cvActiveFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    '    Dim txtActiveFrom As TextBox = CType(FindControl("txtActiveFrom"), TextBox)

    '    If IsDate(txtActiveFrom.Text) Then
    '        args.IsValid = True
    '    Else
    '        args.IsValid = False
    '    End If

    'End Sub

    'Protected Sub cvActiveUntil_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    '    Dim txtActiveUntil As TextBox = CType(FindControl("txtActiveUntil"), TextBox)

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

    Protected Sub getOnBehalf()

        Dim objMessage As MessageObject = New MessageObject()
        Dim rtn As New APIResp(Of OnBehalfSettingInfoDTO)
        rtn = EMSManager.GetOnBehalfEmployees(Request.QueryString("id"), objMessage)

        If Not (rtn Is Nothing) Then
            ViewState("lsOnBehalfEmployees") = rtn.dataSet.OrderBy(Function(x) x.RepresentativeFullName).ToList()
        Else
            ViewState("lsOnBehalfEmployees") = New List(Of OnBehalfSettingInfoDTO)
        End If

    End Sub

    Protected Function Validation() As String

        If (String.IsNullOrEmpty(lstPIC.SelectedValue)) Then
            Return "PIC (Person-In-Charge) cannot be empty"
        End If

        If (String.IsNullOrEmpty(lstOnBehalfOf.SelectedValue)) Then
            Return "On-Behalf Of cannot be empty"
        End If

        If (lstOnBehalfOf.SelectedValue = lstPIC.SelectedValue) Then
            Return "Same employee detected for PIC and Person On-Behalf"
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
    Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Response.Redirect("E1OnBehalfBrowse.aspx")
    End Sub

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        If (Validation() <> "") Then
            ShowPopupMessage(Validation(), "W")
        Else

            Try
                If (ViewState("lsOnBehalfEmployees") Is Nothing) Then
                    getOnBehalf()
                End If

                Dim ls_Full As New List(Of OnBehalfSettingInfoDTO)
                ls_Full = ViewState("lsOnBehalfEmployees")

                Dim lsRepresentative = ls_Full.Where(Function(x) x.RepresentativeStaffId = lstPIC.SelectedValue).ToList()

                Dim exist = lsRepresentative.FirstOrDefault(Function(x) x.OriginalStaffId = lstOnBehalfOf.SelectedValue)



                If Not (exist Is Nothing) Then
                    If Not String.IsNullOrEmpty(txtActiveUntil.Text) Then
                        exist.EndDate_UTC = Convert.ToDateTime(txtActiveUntil.Text).ToUniversalTime().ToString("ddd, dd MMM yyyy HH:mm:ss 'GMT'")
                    Else
                        exist.EndDate_UTC = Nothing
                    End If

                    If Not String.IsNullOrEmpty(txtActiveFrom.Text) Then
                        exist.StartDate_UTC = Convert.ToDateTime(txtActiveFrom.Text).ToUniversalTime().ToString("ddd, dd MMM yyyy HH:mm:ss 'GMT'")
                    Else
                        exist.StartDate_UTC = Nothing
                    End If


                Else
                    Dim o As New OnBehalfSettingInfoDTO
                    o.OriginalStaffId = lstOnBehalfOf.SelectedValue
                    o.RepresentativeStaffId = lstPIC.SelectedValue
                    If Not String.IsNullOrEmpty(txtActiveUntil.Text) Then
                        o.EndDate_UTC = Convert.ToDateTime(txtActiveUntil.Text).ToUniversalTime().ToString("ddd, dd MMM yyyy HH:mm:ss 'GMT'")
                    Else
                        o.EndDate_UTC = Nothing
                    End If

                    If Not String.IsNullOrEmpty(txtActiveFrom.Text) Then
                        o.StartDate_UTC = Convert.ToDateTime(txtActiveFrom.Text).ToUniversalTime().ToString("ddd, dd MMM yyyy HH:mm:ss 'GMT'")
                    Else
                        o.StartDate_UTC = Nothing
                    End If
                    lsRepresentative.Add(o)
                End If




                Dim submission As New OnBehalfExternalReqDTO
                Dim lsOnBehalfSettingDTO As New List(Of OnBehalfSettingDTO)
                For Each x As OnBehalfSettingInfoDTO In lsRepresentative
                    Dim o As New OnBehalfSettingDTO
                    o.OriginalStaffId = x.OriginalStaffId
                    o.StartDate_UTC = x.StartDate_UTC
                    o.EndDate_UTC = x.EndDate_UTC

                    lsOnBehalfSettingDTO.Add(o)

                Next

                submission.OnBehalfs = lsOnBehalfSettingDTO
                submission.ProjectCode = ViewState("EMS_Project_Code")
                submission.RepresentativeStaffId = lstPIC.SelectedValue

                Dim objMessage As MessageObject = New MessageObject()
                EMSManager.UpdateOnbehalf(Request.QueryString("id"), submission, objMessage)

                getOnBehalf()

                gv.DataSource = ViewState("lsOnBehalfEmployees")
                gv.DataBind()

                ShowPopupMessage("Record updated", "I")
            Catch ex As Exception
                ShowPopupMessage(ex.Message, "E")
            End Try


        End If


    End Sub


    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim btn As Button = CType(sender, Button)

            Dim idx As Integer = CType(btn.Parent.Parent, GridViewRow).RowIndex
            Dim txt_gvRepresentative_EmpID As HiddenField = CType(gv.Rows(idx).Cells(0).FindControl("txt_gvRepresentative_EmpID"), HiddenField)
            Dim txt_gvOriginal_EmpID As HiddenField = CType(gv.Rows(idx).Cells(1).FindControl("txt_gvOriginal_EmpID"), HiddenField)

            If (ViewState("lsOnBehalfEmployees") Is Nothing) Then
                getOnBehalf()
            End If

            Dim ls_Full As New List(Of OnBehalfSettingInfoDTO)
            ls_Full = ViewState("lsOnBehalfEmployees")

            Dim lsRepresentative = ls_Full.Where(Function(x) x.RepresentativeStaffId = txt_gvRepresentative_EmpID.Value And x.OriginalStaffId <> txt_gvOriginal_EmpID.Value).ToList()

            Dim submission As New OnBehalfExternalReqDTO

            Dim lsOnBehalfSettingDTO As New List(Of OnBehalfSettingDTO)

            For Each x As OnBehalfSettingInfoDTO In lsRepresentative
                Dim o As New OnBehalfSettingDTO
                o.OriginalStaffId = x.OriginalStaffId
                o.StartDate_UTC = x.StartDate_UTC
                o.EndDate_UTC = x.EndDate_UTC

                lsOnBehalfSettingDTO.Add(o)

            Next

            submission.OnBehalfs = lsOnBehalfSettingDTO
            submission.ProjectCode = ViewState("EMS_Project_Code")
            submission.RepresentativeStaffId = txt_gvRepresentative_EmpID.Value

            Dim objMessage As MessageObject = New MessageObject()
            EMSManager.UpdateOnbehalf(Request.QueryString("id"), submission, objMessage)

            getOnBehalf()

            gv.DataSource = ViewState("lsOnBehalfEmployees")
            gv.DataBind()

            ShowPopupMessage("Record deleted", "I")
        Catch ex As Exception
            ShowPopupMessage(ex.Message, "E")
        End Try


    End Sub

End Class