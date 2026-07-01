Imports System.Collections.Generic

Partial Class SystemDeptBrowse
  Inherits System.Web.UI.UserControl

  Dim isEditMode As Boolean = False
#Region "Control Parameters"

  Dim _system_code As String = ""
  Dim _lock_mode As Boolean = False

  Public Property System_Code() As String
    Get
      Return _system_code
    End Get
    Set(ByVal rStrValue As String)
      _system_code = rStrValue
    End Set
  End Property

  Public Property Lock_Mode() As Boolean
    Get
      Return _lock_mode
    End Get
    Set(ByVal rBlnValue As Boolean)
      _lock_mode = rBlnValue
      isEditMode = rBlnValue
      gppDepartment.Button_Enable = rBlnValue
      gppDepartment.Button_CSS = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
      SetEditable(rBlnValue)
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
      gppDepartment.Button_Text = Resources.Caption.ButtonAddNew
      gvwSystemDeptBrowse.Columns(0).HeaderText = Resources.Caption.Company
      gvwSystemDeptBrowse.Columns(1).HeaderText = Resources.Caption.Department

      gvwSystemDeptBrowse.EmptyDataText = Resources.Message.GridNoRecord

      lblDepartment.Text = Resources.Caption.Department
     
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
    Call CheckRestriction_BrowseMode_AddNewSystemDeptButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      txtSystemCode.Value = System_Code

    End If

  End Sub

#End Region

#Region "Button Action"

  Public Sub SetEditable(ByVal rBlnEditMode As Boolean)
    isEditMode = rBlnEditMode
    If isEditMode = True Then
      For i As Integer = 0 To gvwSystemDeptBrowse.Columns.Count - 1
        gvwSystemDeptBrowse.Columns(i).SortExpression = ""
      Next
    Else

    End If
  End Sub

  Protected Sub btnMultiEdit_Click()
    isEditMode = True
    gvwSystemDeptBrowse.DataBind()
    For i As Integer = 0 To gvwSystemDeptBrowse.Columns.Count - 1
      gvwSystemDeptBrowse.Columns(i).SortExpression = ""
    Next
  End Sub

  Protected Sub btnMultiCancel_Click()
    isEditMode = False
    gvwSystemDeptBrowse.DataBind()
  End Sub

  Protected Sub btnMultiUpdate_Click()
    SaveDepartments()
  End Sub

  Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim objSystemDept As New SystemAccess
    Dim objMessage As MessageObject = Nothing
    Dim intIndex As Integer = -1
    Dim txtOrgStructCode As HiddenField = CType(CType(sender, ImageButton).Parent.Parent.FindControl("txtOrgStructCode"), HiddenField)
    Dim txtDepartmentCode As HiddenField = CType(CType(sender, ImageButton).Parent.Parent.FindControl("txtDepartmentCode"), HiddenField)
    objSystemDept.Action = "UPDATE"
    objSystemDept.Company_Code = GeneralManager.GetCurrentCompanyCode
    objSystemDept.System_Code = txtSystemCode.Value
    objSystemDept.OrgStruct_Code = txtOrgStructCode.Value
    objSystemDept.Department_Code = txtDepartmentCode.Value
    objMessage = SystemAccessManager.DeleteSystemDept(objSystemDept)

    If objMessage.MsgCode = "" Then
      gvwSystemDeptBrowse.EditIndex = -1
      isEditMode = True
      SetEditable(isEditMode)

      BindDepartmentGridview()
    Else
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If
   
 
  End Sub

#End Region

#Region "Sub / Function"

  Public Sub BindDepartmentGridview()
    gvwSystemDeptBrowse.DataBind()
    SetEditable(isEditMode)
  End Sub

  Public Sub SaveDepartments()

    Dim i As Integer = 0

    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0

    Dim objSystemDept As SystemAccess = New SystemAccess
    Dim objMessage As MessageObject = Nothing


    If txtDeptDeleted.Value <> "" Then
      Dim lstCodeDeleted As String() = txtDeptDeleted.Value.Split(";")
      For i = 0 To lstCodeDeleted.Length - 1
        If lstCodeDeleted(i).Trim <> "" Then
          objSystemDept = New SystemAccess()
          objSystemDept.Department_Code = lstCodeDeleted(i)
          objSystemDept.Company_Code = GeneralManager.GetCurrentCompanyCode
          objSystemDept.System_Code = txtSystemCode.Value
          objMessage = SystemAccessManager.DeleteSystemDept(objSystemDept)
          If objMessage.MsgCode <> "" Then
            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
          End If
        End If
      Next
    End If

    For i = 0 To gvwSystemDeptBrowse.Rows.Count - 1
      Dim lblCode As Label = CType(gvwSystemDeptBrowse.Rows(i).Cells(0).FindControl("lblCode"), Label)
      Dim txtDescription As TextBox = CType(gvwSystemDeptBrowse.Rows(i).Cells(0).FindControl("txtDescription"), TextBox)
      Dim lstStatus As DropDownList = CType(gvwSystemDeptBrowse.Rows(i).Cells(0).FindControl("lstStatus"), DropDownList)
      Dim strAction As String = "UPDATE"
      objSystemDept = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)
      If objSystemDept Is Nothing Then
        strAction = "INSERT"
      End If
      objSystemDept = New SystemAccess
      objSystemDept.Action = strAction
      objSystemDept.Company_Code = GeneralManager.GetCurrentCompanyCode
      objSystemDept.System_Code = txtSystemCode.Value
      objSystemDept.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
      objSystemDept.Department_Code = lblCode.Text
      objSystemDept.Department_Desc = txtDescription.Text
      objSystemDept.Status = lstStatus.SelectedValue
      objMessage = SystemAccessManager.InsertUpdateServer(objSystemDept)

      If (objMessage.MsgCode = "") Then '--- Check For Error      
        intSuccess = intSuccess + 1
      Else
        intFail = intFail + 1
      End If

    Next

    If (intFail = 0) Then '--- Check For Error      
      isEditMode = False
      gvwSystemDeptBrowse.DataBind()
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

  Protected Sub gvwSystemDeptBrowse_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs) Handles gvwSystemDeptBrowse.RowDataBound
    If e.Row.RowType = DataControlRowType.Header Then
      e.Row.Cells(0).Text = Resources.Caption.Company
      e.Row.Cells(1).Text = Resources.Caption.Department
    End If
  End Sub
  Protected Sub gvwSystemDeptBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwSystemDeptBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwSystemDeptBrowse.Rows.Count - 1
      gvwSystemDeptBrowse.Columns(i).HeaderText = gvwSystemDeptBrowse.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Dept_Code"
        gvwSystemDeptBrowse.Columns(0).HeaderText = gvwSystemDeptBrowse.Columns(0).HeaderText + strDirection
      Case "Dept_Description"
        gvwSystemDeptBrowse.Columns(1).HeaderText = gvwSystemDeptBrowse.Columns(1).HeaderText + strDirection
      Case "Status"
        gvwSystemDeptBrowse.Columns(2).HeaderText = gvwSystemDeptBrowse.Columns(2).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUserGroupBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsSystemDepts.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Public Sub SetSystemAccessCode()
    txtSystemCode.Value = System_Code
    Dim objMessage As MessageObject = Nothing
    BindDepartmentGridview()

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MSDE001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewSystemDeptButton()

    If (UserManager.GetIsRestrictedAccess("MSDE004", True)) Then

      gppDepartment.Button_Enable = False
      gppDepartment.Button_CSS = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("MSDE003", True)) Then
      gvwSystemDeptBrowse.Enabled = False
    End If

  End Sub

#End Region

End Class