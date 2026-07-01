
Imports System.Collections.Generic
Partial Class OrgStructDeptBrowse
  Inherits System.Web.UI.UserControl

  Dim isEditMode As Boolean = False

#Region "ViewState Variables"

  Protected Property OldDepartmentData As List(Of OrgStruct)
    Get
      Return IIf(ViewState("OldDeptData") Is Nothing, New List(Of OrgStruct), ViewState("OldDeptData"))
    End Get
    Set(value As List(Of OrgStruct))
      ViewState("OldDeptData") = value
    End Set
  End Property

#End Region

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
      Dim lstOrgStructDept As List(Of OrgStruct) = Session("OrgStructDept")
      BindDepartmentGridview(lstOrgStructDept)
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
      gvwOrgStructDeptBrowse.Columns(0).HeaderText = Resources.Caption.Code
      gvwOrgStructDeptBrowse.Columns(1).HeaderText = Resources.Caption.Description
      gvwOrgStructDeptBrowse.Columns(2).HeaderText = Resources.Caption.Status
      gvwOrgStructDeptBrowse.EmptyDataText = Resources.Message.GridNoRecord

      lblDepartment.Text = Resources.Caption.Department
      lblCodeTitle.Text = Resources.Caption.Code
      lblDescriptionTitle.Text = Resources.Caption.Description
      lblStatusTitle.Text = Resources.Caption.Status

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
    Dim objOrgStructDept As OrgStruct = New OrgStruct
    Dim objMessage As MessageObject = Nothing
    Dim lstOrgStructDept As List(Of OrgStruct) = CType(Session("OrgStructDept"), List(Of OrgStruct))

    For i As Integer = 0 To gvwOrgStructDeptBrowse.Rows.Count - 1
      Dim lblCode As Label = CType(gvwOrgStructDeptBrowse.Rows(i).Cells(0).FindControl("lblCode"), Label)
      If txtCodeNew.Text = lblCode.Text Then

        Exit Sub
      End If
    Next

    objOrgStructDept = New OrgStruct
    objOrgStructDept.Action = "INSERT"
    objOrgStructDept.Company_Code = GeneralManager.GetCurrentCompanyCode
    objOrgStructDept.OrgStruct_Code = txtOrgStructCode.Value
    objOrgStructDept.Section_ID = OrgStructManager.GetOrgStructObjectProperty().Section_ID
    objOrgStructDept.Department_Code = txtCodeNew.Text
    objOrgStructDept.Department_Desc = txtDescriptionNew.Text
    objOrgStructDept.Status = lstStatusNew.SelectedValue

    EnabledAddNewDepartment(False)
    isEditMode = True
    btnAddNewDepartment.Visible = isEditMode
    btnAddNewDepartment.CssClass = IIf(isEditMode, "cssButton", "cssButtonDisabled")
    SetEditable(isEditMode)
    lstOrgStructDept.Add(objOrgStructDept)
    BindDepartmentGridview(lstOrgStructDept)

  End Sub

  Public Sub SetEditable(ByVal rBlnEditMode As Boolean)
    isEditMode = rBlnEditMode
    If isEditMode = True Then

      For i As Integer = 0 To gvwOrgStructDeptBrowse.Columns.Count - 1
        gvwOrgStructDeptBrowse.Columns(i).SortExpression = ""
      Next
    Else

    End If
  End Sub

  Protected Sub btnMultiEdit_Click()
    isEditMode = True
    gvwOrgStructDeptBrowse.DataBind()
    For i As Integer = 0 To gvwOrgStructDeptBrowse.Columns.Count - 1
      gvwOrgStructDeptBrowse.Columns(i).SortExpression = ""
    Next
  End Sub

  Protected Sub btnMultiCancel_Click()
    isEditMode = False
    gvwOrgStructDeptBrowse.DataBind()
  End Sub

  Protected Sub btnMultiUpdate_Click()

    SaveDepartments()
  End Sub

  Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim objOrgStructDept As New OrgStruct
    Dim objMessage As MessageObject = Nothing
    Dim intIndex As Integer = -1
    Dim lblCode As Label = CType(CType(sender, ImageButton).Parent.Parent.FindControl("lblCode"), Label)
    Dim lstOrgStructDept As List(Of OrgStruct) = CType(Session("OrgStructDept"), List(Of OrgStruct))
    objOrgStructDept.Action = "UPDATE"
    objOrgStructDept.Company_Code = GeneralManager.GetCurrentCompanyCode
    objOrgStructDept.OrgStruct_Code = txtOrgStructCode.Value
    objOrgStructDept.Department_Code = lblCode.Text

    gvwOrgStructDeptBrowse.EditIndex = -1
    isEditMode = True
    SetEditable(isEditMode)

    For i As Integer = 0 To lstOrgStructDept.Count - 1
      If lstOrgStructDept(i).Department_Code = objOrgStructDept.Department_Code Then
        intIndex = i
        Exit For
      End If
    Next

    If intIndex <> -1 Then
      txtDeptDeleted.Value = txtDeptDeleted.Value & lblCode.Text & ";"
      lstOrgStructDept.RemoveAt(intIndex)
      BindDepartmentGridview(lstOrgStructDept)
    End If

  End Sub

#End Region

#Region "Sub / Function"

  Public Sub BindDepartmentGridview(ByVal lstOrgStructDept As List(Of OrgStruct))
    Session("OrgStructDept") = lstOrgStructDept
    gvwOrgStructDeptBrowse.DataSourceID = ""
    gvwOrgStructDeptBrowse.DataSource = lstOrgStructDept
    gvwOrgStructDeptBrowse.DataBind()
    SetEditable(isEditMode)
  End Sub

  Public Sub SaveDepartments()

    Dim i As Integer = 0

    Dim dsDepartmentUpdate As DataSet = New DataSet
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0

    Dim objOrgStructDept As OrgStruct = New OrgStruct
    Dim objMessage As MessageObject = Nothing

    Dim dtUpdateList As DataTable = New DataTable("List")
    dtUpdateList.Columns.Add("Action")
    dtUpdateList.Columns.Add("Detail")



    If txtDeptDeleted.Value <> "" Then
      Dim lstCodeDeleted As String() = txtDeptDeleted.Value.Split(";")
      Dim strDeletedDepartment As String = ""
      For i = 0 To lstCodeDeleted.Length - 1
        If lstCodeDeleted(i).Trim <> "" Then
          objOrgStructDept = OrgStructManager.GetOrgStructDept(txtOrgStructCode.Value, lstCodeDeleted(i), objMessage)
          If objOrgStructDept IsNot Nothing Then strDeletedDepartment = objOrgStructDept.Department_Desc
          objOrgStructDept = New OrgStruct()
          objOrgStructDept.Department_Code = lstCodeDeleted(i)
          objOrgStructDept.Company_Code = GeneralManager.GetCurrentCompanyCode
          objOrgStructDept.OrgStruct_Code = txtOrgStructCode.Value
          objMessage = OrgStructManager.DeleteOrgStructDept(objOrgStructDept)
          If objMessage.MsgCode <> "" Then
            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
          Else
            dtUpdateList.Rows.Add(New String() {"Deleted", "[" & strDeletedDepartment & "]"})
          End If
        End If
      Next
    End If

    Dim lstChanged As New List(Of OrgStruct)
    For i = 0 To gvwOrgStructDeptBrowse.Rows.Count - 1
      Dim lblCode As Label = CType(gvwOrgStructDeptBrowse.Rows(i).Cells(0).FindControl("lblCode"), Label)
      Dim txtDescription As TextBox = CType(gvwOrgStructDeptBrowse.Rows(i).Cells(0).FindControl("txtDescription"), TextBox)
      Dim lstStatus As DropDownList = CType(gvwOrgStructDeptBrowse.Rows(i).Cells(0).FindControl("lstStatus"), DropDownList)
      Dim strAction As String = "UPDATE"
      objOrgStructDept = OrgStructManager.GetOrgStructDept(txtOrgStructCode.Value, lblCode.Text, objMessage)
      If objOrgStructDept Is Nothing Then
        strAction = "INSERT"
      End If

      Dim blnChange As Boolean = False
      If objOrgStructDept IsNot Nothing Then
        Dim oldObj As OrgStruct = OldDepartmentData.Where(Function(k) k.Department_Code = objOrgStructDept.Department_Code).FirstOrDefault
        If String.Compare(oldObj.Department_Desc.Trim, txtDescription.Text.Trim, True) <> 0 Or
         String.Compare(oldObj.Status, lstStatus.SelectedValue, True) <> 0 Then
          blnChange = True
          dtUpdateList.Rows.Add(New String() {"Updated", "From [" & oldObj.Department_Desc.Trim & "] To [" & txtDescription.Text & "]"})
        End If
      Else
        'new 
        blnChange = True
        dtUpdateList.Rows.Add(New String() {"New Added", "[" & txtDescription.Text & "]"})
      End If

      If blnChange Then
        objOrgStructDept = New OrgStruct
        objOrgStructDept.Action = strAction
        objOrgStructDept.Company_Code = GeneralManager.GetCurrentCompanyCode
        objOrgStructDept.OrgStruct_Code = txtOrgStructCode.Value
        objOrgStructDept.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
        objOrgStructDept.Department_Code = lblCode.Text
        objOrgStructDept.Department_Desc = txtDescription.Text
        objOrgStructDept.Status = lstStatus.SelectedValue
        lstChanged.Add(objOrgStructDept)
      End If
    Next

    'update dept in UAM
    For Each objDept In lstChanged
      objMessage = OrgStructManager.InsertUpdateOrgStructDept(objDept)
      If (objMessage.MsgCode = "") Then '--- Check For Error      
        intSuccess = intSuccess + 1

      Else
        intFail = intFail + 1
      End If
    Next

    If (intFail = 0) Then '--- Check For Error      
      isEditMode = False
      If dtUpdateList.Rows.Count() > 0 Then
        dsDepartmentUpdate.Tables.Add(dtUpdateList)
        OrgStructManager.SendEmailDepartmentUpdateNotification(txtOrgStructCode.Value, dsDepartmentUpdate)
      End If
      gvwOrgStructDeptBrowse.DataBind()
    Else
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

    'sync with RCS departments
    UpdateRCSDepartment(lstChanged)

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
    rfvCodeNew.Enabled = rBlnValue
    rfvDescriptionNew.Enabled = rBlnValue
    rfvStatusNew.Enabled = rBlnValue
    pnlAddNewDepartment.Visible = rBlnValue

    If rBlnValue = False Then
      txtCodeNew.Text = ""
      txtDescriptionNew.Text = ""
      lstStatusNew.SelectedValue = GeneralManager.GetStatusActive
      pnlAddNewDepartmentTitle.Visible = False
    Else
      If gvwOrgStructDeptBrowse.Rows.Count = 0 Then
        pnlAddNewDepartmentTitle.Visible = True
      End If
    End If

  End Sub

  Protected Sub gvwOrgStructDeptBrowse_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwOrgStructDeptBrowse.RowDataBound

    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim objMessage As MessageObject = New MessageObject
      Dim lblCode As Label = CType(e.Row.Cells(0).FindControl("lblCode"), Label)
      Dim lstStatus As DropDownList = CType(e.Row.Cells(0).FindControl("lstStatus"), DropDownList)
      Dim lstOrgStructDept As List(Of OrgStruct) = CType(Session("OrgStructDept"), List(Of OrgStruct))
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
      e.Row.Cells(1).Text = Resources.Caption.Description
      e.Row.Cells(2).Text = Resources.Caption.Status
    End If
  End Sub


  Protected Sub gvwOrgStructDeptBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwOrgStructDeptBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwOrgStructDeptBrowse.Rows.Count - 1
      gvwOrgStructDeptBrowse.Columns(i).HeaderText = gvwOrgStructDeptBrowse.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Dept_Code"
        gvwOrgStructDeptBrowse.Columns(0).HeaderText = gvwOrgStructDeptBrowse.Columns(0).HeaderText + strDirection
      Case "Dept_Description"
        gvwOrgStructDeptBrowse.Columns(1).HeaderText = gvwOrgStructDeptBrowse.Columns(1).HeaderText + strDirection
      Case "Status"
        gvwOrgStructDeptBrowse.Columns(2).HeaderText = gvwOrgStructDeptBrowse.Columns(2).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUserGroupBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsOrgStructDepts.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Public Sub SetOrgStructCode()
    txtOrgStructCode.Value = OrgStruct_Code
    Dim objMessage As MessageObject = Nothing
    Dim lstOrgStructDept As List(Of OrgStruct) = OrgStructManager.GetOrgStructDepts(OrgStruct_Code, "", "", "", GeneralManager.GetStatusActive, objMessage, "")
    BindDepartmentGridview(lstOrgStructDept)
    txtDeptDeleted.Value = ""

    'save  old data
    OldDepartmentData = lstOrgStructDept

  End Sub

  Private Sub UpdateRCSDepartment(ByVal rLstChanged As List(Of OrgStruct))
    If rLstChanged.Count = 0 Then Exit Sub

    Dim strOrgStructCode As String = Request.QueryString("id")
    Dim lstRCSSystemCode As List(Of String) = SystemAccessManager.GetDefaultSystemByType(strOrgStructCode, "RCSUserBrowse.aspx", Nothing)
    Dim intSuccess As Integer = 0
    Dim intDepartment As Integer = 0
    For Each strRCSSystemCode In lstRCSSystemCode
      For Each objChanged As OrgStruct In rLstChanged
        Dim oldObj As OrgStruct = OldDepartmentData.Where(Function(k) k.Department_Code = objChanged.Department_Code).FirstOrDefault
        If oldObj IsNot Nothing Then
          Dim lstDepartmentMaster As List(Of RCS) = RCSManager.GetDepartments(strRCSSystemCode, oldObj.Department_Desc, Nothing, "")
          If lstDepartmentMaster.Count > 0 Then intDepartment = lstDepartmentMaster(0).Department_ID
        End If

        'update by id or desc
        Dim intDeptID As Integer = RCSManager.UpdateRCSDepartment(strRCSSystemCode, objChanged.Department_Desc, intDepartment)
        If intDeptID > 0 Then intSuccess = intSuccess + 1
      Next
    Next
    Dim strScript As String = "alert('Total Changes:" & rLstChanged.Count & ", Total Updates in RCS:" & intSuccess & "');"
    ScriptManager.RegisterClientScriptBlock(Me, Page.GetType(), "UpdateAlert", strScript, False)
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
      gvwOrgStructDeptBrowse.Visible = False
    End If

  End Sub

#End Region

End Class


