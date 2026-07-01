Imports System.Data
Partial Class popup_pages_OrgStructDeptMultipleEntry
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

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenDepartmentSelectionBrowse

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblOrgStructName.Text = Resources.Caption.Company
      lblDepartmentName.Text = Resources.Caption.Department

      gvwDepartments.Columns(0).HeaderText = Resources.Caption.Company
      gvwDepartments.Columns(1).HeaderText = Resources.Caption.Department
      gvwDepartments.EmptyDataText = Resources.Message.GridNoRecord

      gvwTemp.Columns(0).HeaderText = Resources.Caption.Company
      gvwTemp.Columns(1).HeaderText = Resources.Caption.Department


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

    If Not Page.IsPostBack Then
      If (Request.QueryString("t") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchDepartment_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwDepartments.DataBind()
  End Sub

  Protected Sub btnAddNewDepartment_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    If gvwTemp.Rows.Count = 0 Then
      Exit Sub
    End If

    Dim i As Integer = 0
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0

    Dim robjDepartment As SystemAccess = New SystemAccess
    Dim objMessage As MessageObject = Nothing

    For i = 0 To gvwTemp.Rows.Count - 1
      Dim lblOrgStructCodeGrid As HiddenField = CType(gvwTemp.Rows(i).Cells(0).FindControl("lblOrgStructCodeGrid"), HiddenField)
      Dim lblOrgStructNameGrid As Label = CType(gvwTemp.Rows(i).Cells(0).FindControl("lblOrgStructNameGrid"), Label)
      Dim lblDepartmentNameGrid As Label = CType(gvwTemp.Rows(i).Cells(1).FindControl("lblDepartmentNameGrid"), Label)
      Dim lblDepartmentCodeGrid As HiddenField = CType(gvwTemp.Rows(i).Cells(1).FindControl("lblDepartmentCodeGrid"), HiddenField)

      robjDepartment.Action = "INSERT"
      robjDepartment.Company_Code = GeneralManager.GetCurrentCompanyCode
      robjDepartment.System_Code = Request.QueryString("t")
      robjDepartment.OrgStruct_Code = lblOrgStructCodeGrid.Value
      robjDepartment.Department_Code = lblDepartmentCodeGrid.Value
      objMessage = SystemAccessManager.InsertSystemDept(robjDepartment)

      If (objMessage.MsgCode = "") Then '--- Check For Error      
        intSuccess = intSuccess + 1
      Else
        intFail = intFail + 1
      End If

    Next

    If (intSuccess > 0) Then '--- Check For Error      
      Page.ClientScript.RegisterStartupScript(Me.[GetType](), "close", "<script language=javascript>refreshParent();</script>")
    Else
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwDepartments_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwDepartments.SelectedIndexChanged

    Dim rowIndex As Integer = gvwDepartments.SelectedIndex
    Dim lblOrgStructCodeGrid As HiddenField = CType(gvwDepartments.Rows(rowIndex).Cells(0).FindControl("lblOrgStructCodeGrid"), HiddenField)
    Dim lblOrgStructNameGrid As Label = CType(gvwDepartments.Rows(rowIndex).Cells(0).FindControl("lblOrgStructNameGrid"), Label)
    Dim lblDepartmentCodeGrid As HiddenField = CType(gvwDepartments.Rows(rowIndex).Cells(1).FindControl("lblDepartmentCodeGrid"), HiddenField)
    Dim lblDepartmentNameGrid As Label = CType(gvwDepartments.Rows(rowIndex).Cells(1).FindControl("lblDepartmentNameGrid"), Label)
    
    ' Check if the ViewState has a data assoiciated within it. If
    If ViewState("CurrentData") IsNot Nothing Then
      Dim dt As DataTable = DirectCast(ViewState("CurrentData"), DataTable)
      Dim count As Integer = dt.Rows.Count
      Dim i As Integer
      For i = 0 To count - 1
        If dt.Rows(i).Item(0) = lblOrgStructCodeGrid.Value And dt.Rows(i).Item(2) = lblDepartmentCodeGrid.Value Then
          Exit Sub
        End If
      Next
      BindGrid(count, lblOrgStructCodeGrid.Value, lblOrgStructNameGrid.Text, lblDepartmentCodeGrid.Value, lblDepartmentNameGrid.Text)
    Else
      BindGrid(1, lblOrgStructCodeGrid.Value, lblOrgStructNameGrid.Text, lblDepartmentCodeGrid.Value, lblDepartmentNameGrid.Text)
    End If


  End Sub

  Protected Sub gvwTemp_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvwTemp.RowDeleting
    Dim rowIndex As Integer = e.RowIndex
    Dim dt As DataTable = DirectCast(ViewState("CurrentData"), DataTable)

    dt.Rows(rowIndex).Delete()
    gvwTemp.DataSource = dt
    gvwTemp.DataBind()

    ' Store the DataTable in ViewState to retain the values
    ViewState("CurrentData") = dt

  End Sub

  Protected Sub gvwTemp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwTemp.SelectedIndexChanged

    Dim rowIndex As Integer = gvwTemp.SelectedIndex
    Dim dt As DataTable = DirectCast(ViewState("CurrentData"), DataTable)

    dt.Rows(rowIndex).Delete()

  End Sub


  Protected Sub gvwDepartments_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwDepartments.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwDepartments.Columns.Count - 1
      gvwDepartments.Columns(i).HeaderText = gvwDepartments.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Short_Name"
        gvwDepartments.Columns(0).HeaderText = gvwDepartments.Columns(0).HeaderText + strDirection
      Case "Department_Desc"
        gvwDepartments.Columns(1).HeaderText = gvwDepartments.Columns(1).HeaderText + strDirection
      Case Else
        gvwDepartments.Columns(0).HeaderText = gvwDepartments.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Private Sub BindGrid(ByVal rIntRowCount As Integer, ByVal rStrOrgStructCode As String, ByVal rStrOrgStructName As String, ByVal rStrDepartmentCode As String, ByVal rStrDepartmentName As String)

    Dim dt As New DataTable()
    Dim dr As DataRow

    dt.Columns.Add(New System.Data.DataColumn("OrgStruct_Code", GetType([String])))
    dt.Columns.Add(New System.Data.DataColumn("Short_Name", GetType([String])))
    dt.Columns.Add(New System.Data.DataColumn("Department_Code", GetType([String])))
    dt.Columns.Add(New System.Data.DataColumn("Department_Desc", GetType([String])))

    If ViewState("CurrentData") IsNot Nothing Then
      For i As Integer = 0 To rIntRowCount
        dt = DirectCast(ViewState("CurrentData"), DataTable)
        If dt.Rows.Count > 0 Then
          dr = dt.NewRow()

          dr(0) = dt.Rows(0)(0).ToString()
        End If
      Next
      dr = dt.NewRow()
      dr(0) = rStrOrgStructCode
      dr(1) = rStrOrgStructName
      dr(2) = rStrDepartmentCode
      dr(3) = rStrDepartmentName

      dt.Rows.Add(dr)
    Else
      dr = dt.NewRow()
      dr(0) = rStrOrgStructCode
      dr(1) = rStrOrgStructName
      dr(2) = rStrDepartmentCode
      dr(3) = rStrDepartmentName

      dt.Rows.Add(dr)
    End If

    ' If ViewState has a data then use the value as the DataSource
    If ViewState("CurrentData") IsNot Nothing Then
      gvwTemp.DataSource = DirectCast(ViewState("CurrentData"), DataTable)
      gvwTemp.DataBind()
    Else
      ' Bind GridView with the initial data assocaited in the DataTable
      gvwTemp.DataSource = dt

      gvwTemp.DataBind()
    End If
    ' Store the DataTable in ViewState to retain the values
    ViewState("CurrentData") = dt

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    'Call UserManager.GetIsRestrictedAccess("COHD001", False)

  End Sub

#End Region
End Class
