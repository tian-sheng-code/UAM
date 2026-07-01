Partial Class LocationList
    Inherits BasePage

#Region "Page Standard"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        '-----------------------------------------------------------------------------------------
        '---  1. Called when the page is being loaded.                                         ---
        '-----------------------------------------------------------------------------------------

        Call CheckSecurity()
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

    Private Sub SetUserInterfaceLanguage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures all texts are properly set in proper language.            ---
        '-----------------------------------------------------------------------------------------

        If (GeneralManager.GetIsMultiLanguageStatusConfig) Then


            'If Not Page.IsPostBack Then

            '    lblSearchPanel.Text = Resources.Caption.SearchPanel
            '    lblDescription.Text = Resources.Caption.Description
            '    gvwMasterEmployeeLocation.EmptyDataText = Resources.Message.GridNoRecord

            'End If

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
        Call CheckRestriction_BrowseMode_AddNewMasterButton()
        Call CheckRestriction_BrowseMode_EditMode_Screen()

    End Sub

    Private Sub ExecutePageLoad()

        '-----------------------------------------------------------------------------------------
        '---  1. Codes to be executed after page load.                                         ---
        '-----------------------------------------------------------------------------------------
        If Not Page.IsPostBack Then
            If (Request.QueryString("t") Is Nothing) Then
                GeneralManager.RedirectToErrorPage()
            ElseIf (Request.QueryString("c") Is Nothing) Then
                GeneralManager.RedirectToErrorPage()
            ElseIf (Request.QueryString("d") Is Nothing) Then
                GeneralManager.RedirectToErrorPage()
            ElseIf (Request.QueryString("sourceTable") Is Nothing) Then
                GeneralManager.RedirectToErrorPage()
            ElseIf (Request.QueryString("pv1") Is Nothing) Then
                GeneralManager.RedirectToErrorPage()
            End If

        End If


    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnSearchMasterEmployeeLocation_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        gvwMasterEmployeeLocation.DataBind()
    End Sub

#End Region

#Region "Sub / Function"

    Protected Sub gvwMasterEmployeeLocation_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwMasterEmployeeLocation.Sorting

        Dim strDirection As String

        Select Case e.SortDirection
            Case "1" 'desc
                strDirection = " ▼"
            Case Else 'asc
                strDirection = " ▲"
        End Select

        gvwMasterEmployeeLocation.Columns(0).HeaderText = gvwMasterEmployeeLocation.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
        gvwMasterEmployeeLocation.Columns(1).HeaderText = gvwMasterEmployeeLocation.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
        gvwMasterEmployeeLocation.Columns(2).HeaderText = gvwMasterEmployeeLocation.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")


        Select Case e.SortExpression
            Case "Location_Type"
                gvwMasterEmployeeLocation.Columns(1).HeaderText = gvwMasterEmployeeLocation.Columns(1).HeaderText + strDirection
            Case "Parent_Description"
                gvwMasterEmployeeLocation.Columns(2).HeaderText = gvwMasterEmployeeLocation.Columns(2).HeaderText + strDirection
            Case Else
                gvwMasterEmployeeLocation.Columns(0).HeaderText = gvwMasterEmployeeLocation.Columns(0).HeaderText + strDirection
        End Select

    End Sub

    Protected Sub dtsMasterEmployeeLocation_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterEmployeeLocation.Selected

        If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
            Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
        End If

    End Sub

    Protected Sub gvwMasterEmployeeLocation_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwMasterEmployeeLocation.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim objEmployeeLocation As EmployeeLocation = e.Row.DataItem
            Dim lbtn_Select As LinkButton = DirectCast(e.Row.FindControl("lbtn_Select"), LinkButton)

            lbtn_Select.Attributes.Add("onclick", "javascript:setParentWindowValue('" & objEmployeeLocation.Location_ID.ToString & "','" & "','" & "','" & "'); return false;")
        End If
    End Sub


#End Region


#Region "Restricted Objects"

    Private Sub CheckRestriction_BrowseMode_Screen()

        'Call UserManager.GetIsRestrictedAccess("MELO001", False)

    End Sub

    Private Sub CheckRestriction_BrowseMode_AddNewMasterButton()

        'If (UserManager.GetIsRestrictedAccess("ICHD004", True)) Then
        '  btnAddNewMasterItemCategory.Visible = False
        'End If

    End Sub

    Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

        'If (UserManager.GetIsRestrictedAccess("ICHD003", True)) Then
        '  gvwMasterEmployeeLocation.Visible = False
        'End If

    End Sub

#End Region



End Class