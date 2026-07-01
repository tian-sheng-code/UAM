
Imports System.Collections.Generic
Partial Class OrgStructDefaultSysBrowse
  Inherits System.Web.UI.UserControl

  Dim isEditMode As Boolean = False
#Region "Control Parameters"

  Dim _orgstruct_code As String = ""
  Dim _lock_mode As Boolean = False

  Public Property OrgStruct_Code() As String
    Get
      Return _orgstruct_code
    End Get
    Set(ByVal value As String)
      _orgstruct_code = value
    End Set
  End Property

  Public Property Lock_Mode() As Boolean
    Get
      Return _lock_mode
    End Get
    Set(ByVal value As Boolean)
      _lock_mode = value
      btnAddNewDepartment.Visible = Lock_Mode
      btnAddNewDepartment.CssClass = IIf(Lock_Mode, "cssButton", "cssButtonDisabled")
      isEditMode = value
      Dim objMessage As MessageObject = Nothing
      Dim lstOrgStructDefaultSystem As List(Of OrgStruct) = Session("OrgStructDefaultSystem")
      BindDepartmentGridview(lstOrgStructDefaultSystem)
    End Set
  End Property


#End Region

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetAuthorization()
    Call ExecutePageLoad()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      btnAddNewDepartment.Text = Resources.Caption.ButtonAddNew
      gvwOrgStructDefaultSystemBrowse.Columns(0).HeaderText = Resources.Caption.Code
      gvwOrgStructDefaultSystemBrowse.Columns(1).HeaderText = Resources.Caption.DefaultSystem
      'gvwOrgStructDefaultSystemBrowse.Columns(2).HeaderText = Resources.Caption.Status
      gvwOrgStructDefaultSystemBrowse.EmptyDataText = Resources.Message.GridNoRecord

      lblDepartment.Text = Resources.Caption.DefaultSystem

      lblDescriptionTitle.Text = Resources.Caption.DefaultSystem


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
    Call CheckRestriction_BrowseMode_AddNewEmployeeEmailButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      txtOrgStructCode.Value = OrgStruct_Code

    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnAddNewDepartment_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    EnabledAddNewDepartment(True)
  End Sub

  Protected Sub btnCancelDepartment_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    EnabledAddNewDepartment(False)
  End Sub

  Protected Sub btnAddDepartment_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim objOrgStructDefaultSystem As OrgStruct = New OrgStruct
    Dim objMessage As MessageObject = Nothing
    Dim lstOrgStructDefaultSystem As List(Of OrgStruct) = CType(Session("OrgStructDefaultSystem"), List(Of OrgStruct))

    For i As Integer = 0 To gvwOrgStructDefaultSystemBrowse.Rows.Count - 1
      Dim lblCode As Label = CType(gvwOrgStructDefaultSystemBrowse.Rows(i).Cells(0).FindControl("lblCode"), Label)
      If lstDefaultSystemNew.SelectedValue = lblCode.Text Then

        Exit Sub
      End If
    Next

    objOrgStructDefaultSystem = New OrgStruct
    objOrgStructDefaultSystem.Action = "INSERT"
    objOrgStructDefaultSystem.Company_Code = GeneralManager.GetCurrentCompanyCode
    objOrgStructDefaultSystem.OrgStruct_Code = txtOrgStructCode.Value
    objOrgStructDefaultSystem.Section_ID = OrgStructManager.GetOrgStructObjectProperty().Section_ID
    objOrgStructDefaultSystem.Default_System_Code = lstDefaultSystemNew.SelectedValue
    objOrgStructDefaultSystem.Default_System_Desc = lstDefaultSystemNew.SelectedItem.Text


    EnabledAddNewDepartment(False)
    isEditMode = True
    btnAddNewDepartment.Visible = isEditMode
    btnAddNewDepartment.CssClass = IIf(isEditMode, "cssButton", "cssButtonDisabled")
    SetEditable(isEditMode)
    lstOrgStructDefaultSystem.Add(objOrgStructDefaultSystem)
    BindDepartmentGridview(lstOrgStructDefaultSystem)

  End Sub

  Public Sub SetEditable(ByVal rBlnEditMode As Boolean)
    isEditMode = rBlnEditMode
    If isEditMode = True Then

      For i As Integer = 0 To gvwOrgStructDefaultSystemBrowse.Columns.Count - 1
        gvwOrgStructDefaultSystemBrowse.Columns(i).SortExpression = ""
      Next
    Else

    End If
  End Sub

  Protected Sub btnMultiEdit_Click()
    isEditMode = True
    gvwOrgStructDefaultSystemBrowse.DataBind()
    For i As Integer = 0 To gvwOrgStructDefaultSystemBrowse.Columns.Count - 1
      gvwOrgStructDefaultSystemBrowse.Columns(i).SortExpression = ""
    Next
  End Sub

  Protected Sub btnMultiCancel_Click()
    isEditMode = False
    gvwOrgStructDefaultSystemBrowse.DataBind()
  End Sub

  Protected Sub btnMultiUpdate_Click()

    SaveDepartments()
  End Sub

  Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim objOrgStructDefaultSystem As New OrgStruct
    Dim objMessage As MessageObject = Nothing
    Dim intIndex As Integer = -1
    Dim lblCode As Label = CType(CType(sender, ImageButton).Parent.Parent.FindControl("lblCode"), Label)
    Dim lstOrgStructDefaultSystem As List(Of OrgStruct) = CType(Session("OrgStructDefaultSystem"), List(Of OrgStruct))
    objOrgStructDefaultSystem.Action = "UPDATE"
    objOrgStructDefaultSystem.Company_Code = GeneralManager.GetCurrentCompanyCode
    objOrgStructDefaultSystem.OrgStruct_Code = txtOrgStructCode.Value
    objOrgStructDefaultSystem.Default_System_Code = lblCode.Text

    gvwOrgStructDefaultSystemBrowse.EditIndex = -1
    isEditMode = True
    SetEditable(isEditMode)

    For i As Integer = 0 To lstOrgStructDefaultSystem.Count - 1
      If lstOrgStructDefaultSystem(i).Default_System_Code = objOrgStructDefaultSystem.Default_System_Code Then
        intIndex = i
        Exit For
      End If
    Next

    If intIndex <> -1 Then
      txtDeptDeleted.Value = txtDeptDeleted.Value & lblCode.Text & ";"
      lstOrgStructDefaultSystem.RemoveAt(intIndex)
      BindDepartmentGridview(lstOrgStructDefaultSystem)
    End If

  End Sub

#End Region

#Region "Sub / Function"

  Public Sub BindDepartmentGridview(ByVal lstOrgStructDefaultSystem As List(Of OrgStruct))
    Session("OrgStructDefaultSystem") = lstOrgStructDefaultSystem
    gvwOrgStructDefaultSystemBrowse.DataSourceID = ""
    gvwOrgStructDefaultSystemBrowse.DataSource = lstOrgStructDefaultSystem
    gvwOrgStructDefaultSystemBrowse.DataBind()
    SetEditable(isEditMode)
  End Sub

  Public Sub SaveDepartments()

    Dim i As Integer = 0

    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0

    Dim objOrgStructDefaultSystem As OrgStruct = New OrgStruct
    Dim objMessage As MessageObject = Nothing


    'If txtDeptDeleted.Value <> "" Then
    '  Dim lstCodeDeleted As String() = txtDeptDeleted.Value.Split(";")
    '  For i = 0 To lstCodeDeleted.Length - 1
    '    If lstCodeDeleted(i).Trim <> "" Then
    '      objOrgStructDefaultSystem = New OrgStruct()
    '      objOrgStructDefaultSystem.Department_Code = lstCodeDeleted(i)
    '      objOrgStructDefaultSystem.Company_Code = GeneralManager.GetCurrentCompanyCode
    '      objOrgStructDefaultSystem.OrgStruct_Code = txtOrgStructCode.Value
    '      objMessage = OrgStructManager.DeleteOrgStructDefaultSystem(objOrgStructDefaultSystem)
    '      If objMessage.MsgCode <> "" Then
    '        Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    '      End If
    '    End If
    '  Next
    'End If
    OrgStructManager.DeleteOrgStructDefaultSystems(txtOrgStructCode.Value)
    For i = 0 To gvwOrgStructDefaultSystemBrowse.Rows.Count - 1
      Dim lblCode As Label = CType(gvwOrgStructDefaultSystemBrowse.Rows(i).Cells(0).FindControl("lblCode"), Label)
      Dim txtDescription As TextBox = CType(gvwOrgStructDefaultSystemBrowse.Rows(i).Cells(0).FindControl("txtDescription"), TextBox)
      Dim lstStatus As DropDownList = CType(gvwOrgStructDefaultSystemBrowse.Rows(i).Cells(0).FindControl("lstStatus"), DropDownList)
      Dim strAction As String = "UPDATE"
      'objOrgStructDefaultSystem = OrgStructManager.GetOrgStructDefaultSystem(txtOrgStructCode.Value, lblCode.Text, objMessage)
      'If objOrgStructDefaultSystem Is Nothing Then
      strAction = "INSERT"
      'End If
      objOrgStructDefaultSystem = New OrgStruct
      objOrgStructDefaultSystem.Action = strAction
      objOrgStructDefaultSystem.Company_Code = GeneralManager.GetCurrentCompanyCode
      objOrgStructDefaultSystem.OrgStruct_Code = txtOrgStructCode.Value
      objOrgStructDefaultSystem.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
      objOrgStructDefaultSystem.Default_System_Code = lblCode.Text
      objOrgStructDefaultSystem.Default_System_Desc = txtDescription.Text
      objOrgStructDefaultSystem.Status = GeneralManager.GetStatusActive
      objMessage = OrgStructManager.InsertUpdateOrgStructDefaultSystem(objOrgStructDefaultSystem)

      If (objMessage.MsgCode = "") Then '--- Check For Error      
        intSuccess = intSuccess + 1
      Else
        intFail = intFail + 1
      End If

    Next

    If (intFail = 0) Then '--- Check For Error      
      isEditMode = False
      gvwOrgStructDefaultSystemBrowse.DataBind()
    Else
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If
  End Sub

  Public Property IsInEditMode() As Boolean
    Get
      Return Me.isEditMode
    End Get
    Set(ByVal rStrValue As Boolean)
      isEditMode = rStrValue

    End Set
  End Property

  Private Sub EnabledAddNewDepartment(ByVal rBlnValue As Boolean)
    rfvDefaultSystemNew.Enabled = rBlnValue
    rfvDefaultSystemNew.Enabled = rBlnValue
    pnlAddNewDefaultSystem.Visible = rBlnValue
    If rBlnValue = False Then

      lstDefaultSystemNew.SelectedIndex = 0
      pnlAddNewDefaultSystemTitle.Visible = False
    Else
      If gvwOrgStructDefaultSystemBrowse.Rows.Count = 0 Then
        pnlAddNewDefaultSystemTitle.Visible = True
      End If
    End If

  End Sub

  Protected Sub gvwOrgStructDefaultSystemBrowse_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwOrgStructDefaultSystemBrowse.RowDataBound

    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim objMessage As MessageObject = New MessageObject
      Dim lblCode As Label = CType(e.Row.Cells(0).FindControl("lblCode"), Label)
      Dim lstStatus As DropDownList = CType(e.Row.Cells(0).FindControl("lstStatus"), DropDownList)
      Dim lstOrgStructDefaultSystem As List(Of OrgStruct) = CType(Session("OrgStructDefaultSystem"), List(Of OrgStruct))
      Dim btnDelete As ImageButton = CType(e.Row.Cells(2).FindControl("btnDelete"), ImageButton)
      If OrgStructManager.IsDepartmentInUsed(txtOrgStructCode.Value, lblCode.Text, objMessage) = True Then
        If objMessage.MsgCode <> "" Then
          Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
        End If
        btnDelete.Visible = False
        lstStatus.Enabled = False
        lstStatus.CssClass = "cssDropdownReadOnly"
      End If
    ElseIf e.Row.RowType = DataControlRowType.Header Then
      'localization
      e.Row.Cells(0).Text = Resources.Caption.Code
      e.Row.Cells(1).Text = Resources.Caption.DefaultSystem
    End If
  End Sub


  Protected Sub gvwOrgStructDefaultSystemBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwOrgStructDefaultSystemBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwOrgStructDefaultSystemBrowse.Rows.Count - 1
      gvwOrgStructDefaultSystemBrowse.Columns(i).HeaderText = gvwOrgStructDefaultSystemBrowse.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Dept_Code"
        gvwOrgStructDefaultSystemBrowse.Columns(0).HeaderText = gvwOrgStructDefaultSystemBrowse.Columns(0).HeaderText + strDirection
      Case "Dept_Description"
        gvwOrgStructDefaultSystemBrowse.Columns(1).HeaderText = gvwOrgStructDefaultSystemBrowse.Columns(1).HeaderText + strDirection
      Case "Status"
        gvwOrgStructDefaultSystemBrowse.Columns(2).HeaderText = gvwOrgStructDefaultSystemBrowse.Columns(2).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUserGroupBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsOrgStructDefaultSystems.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Public Sub SetOrgStructCode()
    txtOrgStructCode.Value = OrgStruct_Code
    Dim objMessage As MessageObject = Nothing
    Dim lstOrgStructDefaultSystem As List(Of OrgStruct) = OrgStructManager.GetOrgStructDefaultSystems(OrgStruct_Code, "", "", "", GeneralManager.GetStatusActive, objMessage, "")
    BindDepartmentGridview(lstOrgStructDefaultSystem)
    txtDeptDeleted.Value = ""
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("OSDE001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewEmployeeEmailButton()

    If (UserManager.GetIsRestrictedAccess("OSDE004", True)) Then
      btnAddNewDepartment.Visible = False
      btnAddNewDepartment.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("OSDE003", True)) Then
      gvwOrgStructDefaultSystemBrowse.Visible = False
    End If

  End Sub

#End Region

End Class



