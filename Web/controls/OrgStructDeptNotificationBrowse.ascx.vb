
Imports System.Collections.Generic

Public Class OrgStructDeptNotificationBrowse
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
      Dim lstOrgStructDeptNotification As List(Of OrgStruct) = Session("OrgStructDeptNotification")
      BindDeptNotificationGridview(lstOrgStructDeptNotification)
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
      gvwOrgStructDeptNotificationBrowse.Columns(0).HeaderText = Resources.Caption.Name
      gvwOrgStructDeptNotificationBrowse.Columns(1).HeaderText = Resources.Caption.Email
      'gvwOrgStructDeptNotificationBrowse.Columns(2).HeaderText = Resources.Caption.Status
      gvwOrgStructDeptNotificationBrowse.EmptyDataText = Resources.Message.GridNoRecord

      lblDepartment.Text = Resources.Caption.DeptNotification
      lblDeptNotificationRemarks.Text = Resources.Caption.DeptNotificationRemarks

      lblDescriptionTitle.Text = Resources.Caption.DeptNotification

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
    Dim objOrgStructDeptNotification As OrgStruct = New OrgStruct
    Dim objMessage As MessageObject = Nothing
    Dim lstOrgStructDeptNotification As List(Of OrgStruct) = CType(Session("OrgStructDeptNotification"), List(Of OrgStruct))

    For i As Integer = 0 To gvwOrgStructDeptNotificationBrowse.Rows.Count - 1
      Dim lblEmail As Label = CType(gvwOrgStructDeptNotificationBrowse.Rows(i).Cells(0).FindControl("lblEmail"), Label)
      If txtDeptNotificationNewEmail.Text = lblEmail.Text Then

        Exit Sub
      End If
    Next

    objOrgStructDeptNotification = New OrgStruct
    objOrgStructDeptNotification.Action = "INSERT"
    objOrgStructDeptNotification.Company_Code = GeneralManager.GetCurrentCompanyCode
    objOrgStructDeptNotification.OrgStruct_Code = txtOrgStructCode.Value
    objOrgStructDeptNotification.Section_ID = OrgStructManager.GetOrgStructObjectProperty().Section_ID
    objOrgStructDeptNotification.Emp_ID = txtDeptNotificationNewEmpID.Value
    objOrgStructDeptNotification.Emp_Name = txtDeptNotificationNewEmpName.Text
    objOrgStructDeptNotification.Emp_Email = txtDeptNotificationNewEmail.Text


    EnabledAddNewDepartment(False)
    isEditMode = True
    btnAddNewDepartment.Visible = isEditMode
    btnAddNewDepartment.CssClass = IIf(isEditMode, "cssButton", "cssButtonDisabled")
    SetEditable(isEditMode)
    lstOrgStructDeptNotification.Add(objOrgStructDeptNotification)
    BindDeptNotificationGridview(lstOrgStructDeptNotification)

  End Sub

  Public Sub SetEditable(ByVal rBlnEditMode As Boolean)
    isEditMode = rBlnEditMode
    If isEditMode = True Then

      For i As Integer = 0 To gvwOrgStructDeptNotificationBrowse.Columns.Count - 1
        gvwOrgStructDeptNotificationBrowse.Columns(i).SortExpression = ""
      Next
    Else

    End If
  End Sub

  Protected Sub btnMultiEdit_Click()
    isEditMode = True
    gvwOrgStructDeptNotificationBrowse.DataBind()
    For i As Integer = 0 To gvwOrgStructDeptNotificationBrowse.Columns.Count - 1
      gvwOrgStructDeptNotificationBrowse.Columns(i).SortExpression = ""
    Next
  End Sub

  Protected Sub btnMultiCancel_Click()
    isEditMode = False
    gvwOrgStructDeptNotificationBrowse.DataBind()
  End Sub

  Protected Sub btnMultiUpdate_Click()

    SaveDeptNotifications()
  End Sub

  Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim objOrgStructDeptNotification As New OrgStruct
    Dim objMessage As MessageObject = Nothing
    Dim intIndex As Integer = -1
    Dim lblEmail As Label = CType(CType(sender, ImageButton).Parent.Parent.FindControl("lblEmail"), Label)
    Dim lstOrgStructDeptNotification As List(Of OrgStruct) = CType(Session("OrgStructDeptNotification"), List(Of OrgStruct))
    objOrgStructDeptNotification.Action = "UPDATE"
    objOrgStructDeptNotification.Company_Code = GeneralManager.GetCurrentCompanyCode
    objOrgStructDeptNotification.OrgStruct_Code = txtOrgStructCode.Value
    objOrgStructDeptNotification.Emp_Email = lblEmail.Text

    gvwOrgStructDeptNotificationBrowse.EditIndex = -1
    isEditMode = True
    SetEditable(isEditMode)

    For i As Integer = 0 To lstOrgStructDeptNotification.Count - 1
      If lstOrgStructDeptNotification(i).Emp_Email = objOrgStructDeptNotification.Emp_Email Then
        intIndex = i
        Exit For
      End If
    Next

    If intIndex <> -1 Then
      txtDeptNotificationDeleted.Value = txtDeptNotificationDeleted.Value & lblEmail.Text & ";"
      lstOrgStructDeptNotification.RemoveAt(intIndex)
      BindDeptNotificationGridview(lstOrgStructDeptNotification)
    End If

  End Sub

  Public Sub lstDeptNotificationNew_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstEmail As DropDownList = CType(sender, DropDownList)
    GeneralManager.AddBlankDropDown(lstEmail, "")
  End Sub

  Public Sub lstDeptNotificationNew_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    txtDeptNotificationNewEmpID.Value = lstDeptNotificationNew.SelectedValue
    txtDeptNotificationNewEmpName.Text = lstDeptNotificationNew.Text
    Dim objMessage As MessageObject = New MessageObject
    txtDeptNotificationNewEmail.Text = EmployeeManager.GetEmployeeEmailRecipients(txtDeptNotificationNewEmpID.Value, objMessage)
  End Sub

#End Region

#Region "Sub / Function"

  Public Sub BindDeptNotificationGridview(ByVal lstOrgStructDeptNotification As List(Of OrgStruct))
    Session("OrgStructDeptNotification") = lstOrgStructDeptNotification
    gvwOrgStructDeptNotificationBrowse.DataSourceID = ""
    gvwOrgStructDeptNotificationBrowse.DataSource = lstOrgStructDeptNotification
    gvwOrgStructDeptNotificationBrowse.DataBind()
    SetEditable(isEditMode)
  End Sub

  Public Sub SaveDeptNotifications()

    Dim i As Integer = 0

    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0

    Dim objOrgStructDeptNotification As OrgStruct = New OrgStruct
    Dim objMessage As MessageObject = Nothing


    If txtDeptNotificationDeleted.Value <> "" Then
      Dim lstCodeDeleted As String() = txtDeptNotificationDeleted.Value.Split(";")
      For i = 0 To lstCodeDeleted.Length - 1
        If lstCodeDeleted(i).Trim <> "" Then
          objOrgStructDeptNotification = New OrgStruct()
          objOrgStructDeptNotification.Emp_Email = lstCodeDeleted(i)
          objOrgStructDeptNotification.Company_Code = GeneralManager.GetCurrentCompanyCode
          objOrgStructDeptNotification.OrgStruct_Code = txtOrgStructCode.Value
          objMessage = OrgStructManager.DeleteOrgStructDeptNotification(objOrgStructDeptNotification)
          If objMessage.MsgCode <> "" Then
            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
          End If
        End If
      Next
    End If
    'OrgStructManager.DeleteOrgStructDeptNotifications(txtOrgStructCode.Value)
    For i = 0 To gvwOrgStructDeptNotificationBrowse.Rows.Count - 1
      Dim lblEmail As Label = CType(gvwOrgStructDeptNotificationBrowse.Rows(i).Cells(0).FindControl("lblEmail"), Label)
      Dim lblEmpName As Label = CType(gvwOrgStructDeptNotificationBrowse.Rows(i).Cells(0).FindControl("lblEmpName"), Label)
      Dim lblEmpID As HiddenField = CType(gvwOrgStructDeptNotificationBrowse.Rows(i).Cells(0).FindControl("lblEmpID"), HiddenField)
      Dim strAction As String = "UPDATE"
      objOrgStructDeptNotification = OrgStructManager.GetOrgStructDeptNotification(txtOrgStructCode.Value, lblEmail.Text, objMessage)
      If objOrgStructDeptNotification Is Nothing Then
        strAction = "INSERT"
      End If
      objOrgStructDeptNotification = New OrgStruct
      objOrgStructDeptNotification.Action = strAction
      objOrgStructDeptNotification.Company_Code = GeneralManager.GetCurrentCompanyCode
      objOrgStructDeptNotification.OrgStruct_Code = txtOrgStructCode.Value
      objOrgStructDeptNotification.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
      objOrgStructDeptNotification.Emp_ID = lblEmpID.Value
      objOrgStructDeptNotification.Emp_Name = lblEmpName.Text
      objOrgStructDeptNotification.Emp_Email = lblEmail.Text
      objOrgStructDeptNotification.Status = GeneralManager.GetStatusActive
      objMessage = OrgStructManager.InsertUpdateOrgStructDeptNotification(objOrgStructDeptNotification)

      If (objMessage.MsgCode = "") Then '--- Check For Error      
        intSuccess = intSuccess + 1
      Else
        intFail = intFail + 1
      End If

    Next

    If (intFail = 0) Then '--- Check For Error      
      isEditMode = False
      gvwOrgStructDeptNotificationBrowse.DataBind()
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
    rfvDeptNotificationNew.Enabled = rBlnValue
    rfvDeptNotificationNew.Enabled = rBlnValue
    pnlAddNewDeptNotification.Visible = rBlnValue
    txtDeptNotificationNewEmail.Text = ""
    txtDeptNotificationNewEmpID.Value = ""
    txtDeptNotificationNewEmpName.Text = ""
    If rBlnValue = False Then

      lstDeptNotificationNew.SelectedIndex = 0
      pnlAddNewDeptNotificationTitle.Visible = False
    Else
      If gvwOrgStructDeptNotificationBrowse.Rows.Count = 0 Then
        pnlAddNewDeptNotificationTitle.Visible = True
      End If
    End If

  End Sub

  Protected Sub gvwOrgStructDeptNotificationBrowse_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwOrgStructDeptNotificationBrowse.RowDataBound

    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim objMessage As MessageObject = New MessageObject
      Dim lblEmail As Label = CType(e.Row.Cells(0).FindControl("lblEmail"), Label)
      Dim lblEmpName As Label = CType(e.Row.Cells(0).FindControl("lblEmpName"), Label)
      Dim lblEmpID As HiddenField = CType(e.Row.Cells(0).FindControl("lblEmpID"), HiddenField)

      Dim lstOrgStructDeptNotification As List(Of OrgStruct) = CType(Session("OrgStructDeptNotification"), List(Of OrgStruct))
      Dim btnDelete As ImageButton = CType(e.Row.Cells(2).FindControl("btnDelete"), ImageButton)

    ElseIf e.Row.RowType = DataControlRowType.Header Then
      'localization
      e.Row.Cells(0).Text = Resources.Caption.Name
      e.Row.Cells(1).Text = Resources.Caption.Email
    End If
  End Sub


  Protected Sub gvwOrgStructDeptNotificationBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwOrgStructDeptNotificationBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwOrgStructDeptNotificationBrowse.Rows.Count - 1
      gvwOrgStructDeptNotificationBrowse.Columns(i).HeaderText = gvwOrgStructDeptNotificationBrowse.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Name"
        gvwOrgStructDeptNotificationBrowse.Columns(0).HeaderText = gvwOrgStructDeptNotificationBrowse.Columns(0).HeaderText + strDirection
      Case "Email"
        gvwOrgStructDeptNotificationBrowse.Columns(1).HeaderText = gvwOrgStructDeptNotificationBrowse.Columns(1).HeaderText + strDirection
      Case "Status"
        gvwOrgStructDeptNotificationBrowse.Columns(2).HeaderText = gvwOrgStructDeptNotificationBrowse.Columns(2).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUserGroupBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsOrgStructDeptNotifications.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Public Sub SetOrgStructCode()
    txtOrgStructCode.Value = OrgStruct_Code
    Dim objMessage As MessageObject = Nothing
    Dim lstOrgStructDeptNotification As List(Of OrgStruct) = OrgStructManager.GetOrgStructDeptNotifications(OrgStruct_Code, objMessage, "")
    BindDeptNotificationGridview(lstOrgStructDeptNotification)
    txtDeptNotificationDeleted.Value = ""
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("OSDN001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewEmployeeEmailButton()

    If (UserManager.GetIsRestrictedAccess("OSDN004", True)) Then
      btnAddNewDepartment.Visible = False
      btnAddNewDepartment.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("OSDN003", True)) Then
      gvwOrgStructDeptNotificationBrowse.Visible = False
    End If

  End Sub

#End Region

End Class