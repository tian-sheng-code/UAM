Imports System.Collections.Generic

Partial Class EmployeeLockerBrowse
  Inherits System.Web.UI.UserControl

  Dim isEditMode As Boolean = False
#Region "Control Parameters"

  Dim _employee_id As String = ""
  Dim _lock_mode As Boolean = False

  Public Property Employee_ID() As String
    Get
      Return _employee_id
    End Get
    Set(ByVal value As String)
      _employee_id = value
      txtEmployeeID.Value = Employee_ID
    End Set
  End Property

  Public Property Lock_Mode() As Boolean
    Get
      Return ViewState("LockMode")
    End Get
    Set(ByVal value As Boolean)
      _lock_mode = value
      ViewState("LockMode") = value
      GetUserRoleFromControl(0)
      CheckRestriction_BrowseMode_AssignLockerButton()
    End Set
  End Property


  Public Property IsInEditMode() As Boolean
    Get
      Return Me.isEditMode
    End Get
    Set(ByVal rStrValue As Boolean)
      isEditMode = rStrValue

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
      lblLocker.Text = Resources.Caption.Locker
      btnAssignLocker.Text = Resources.Caption.ButtonAssign
      gvwEmployeeLockerBrowse.Columns(0).HeaderText = Resources.Caption.Locker
      gvwEmployeeLockerBrowse.Columns(1).HeaderText = Resources.Caption.HandoverDate
      gvwEmployeeLockerBrowse.EmptyDataText = Resources.Message.GridNoRecord

      'cvEmailNewDuplicate.ErrorMessage = Resources.Message.DuplicationRecordEmployeeEmail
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
    Call CheckRestriction_BrowseMode_AssignLockerButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then

      txtEmployeeID.Value = Employee_ID
      'revEmailNew.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
      GetUserRoleFromControl(0)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnAssignLocker_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    'EnabledChecking(True)
    'GetUserRoleFromControl(-1)
    Response.Redirect("LockerAssignmentEntry.aspx?eid=" & txtEmployeeID.Value)
  End Sub

  'Protected Sub btnCancelEmail_Click(ByVal sender As Object, ByVal e As System.EventArgs)
  '  EnabledAddNewEmail(False)
  'End Sub

  'Protected Sub btnAddEmail_Click(ByVal sender As Object, ByVal e As System.EventArgs)
  '  'Dim objEmployee As Employee = New Employee
  '  'Dim objMessage As MessageObject = Nothing
  '  'Dim lstEmail As List(Of Employee) = CType(ViewState("EmployeeEmail"), List(Of Employee))
  '  'If lstEmail Is Nothing Then lstEmail = New List(Of Employee)
  '  'If cvEmailNewDuplicate.IsValid = False Then Exit Sub
  '  'objEmployee = New Employee
  '  'objEmployee.Action = "INSERT"
  '  'objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
  '  'objEmployee.Employee_ID = txtEmployeeID.Value
  '  'objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
  '  'objEmployee.Email = txtEmailNew.Text
  '  'objEmployee.Primary = GeneralManager.GetNoCode
  '  'EnabledAddNewEmail(False)
  '  'isEditMode = True
  '  'btnAddNewEmail.Visible = isEditMode
  '  'lstEmail.Add(objEmployee)
  '  'BindEmailGridview(lstEmail)


  'End Sub


  Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("LockerMasterBrowse.aspx?eid=" & txtEmployeeID.Value)
    'Dim objEmployee As New Employee
    'Dim objMessage As MessageObject = Nothing
    'Dim intIndex As Integer = -1
    'Dim txtEmail As TextBox = CType(CType(sender, ImageButton).Parent.Parent.FindControl("txtEmail"), TextBox)
    'Dim chkPrimary As CheckBox = CType(CType(sender, ImageButton).Parent.Parent.FindControl("chkPrimary"), CheckBox)
    'Dim lstEmail As List(Of Employee) = CType(ViewState("EmployeeEmail"), List(Of Employee))
    'objEmployee.Action = "UPDATE"
    'objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
    'objEmployee.Employee_ID = txtEmployeeID.Value
    'objEmployee.Email = txtEmail.Text
    'gvwEmployeeLockerBrowse.EditIndex = -1
    'isEditMode = True

    'For i As Integer = 0 To lstEmail.Count - 1
    '  If lstEmail(i).Email = objEmployee.Email Then
    '    intIndex = i
    '    Exit For
    '  End If
    'Next
    'If intIndex <> -1 Then
    '  lstEmail.RemoveAt(intIndex)
    '  BindEmailGridview(lstEmail)
    'End If

  End Sub

  Protected Sub _Changed(ByVal sender As Object, ByVal e As System.EventArgs)
    'Dim chkPrimaryChecked As CheckBox = CType(sender, CheckBox)
    'Dim chkPrimary As CheckBox
    'Dim i As Integer
    'Dim lstEmail As List(Of Employee)
    'lstEmail = ViewState("EmployeeEmail")
    'If chkPrimaryChecked.Checked = True Then
    '  For i = 0 To gvwEmployeeLockerBrowse.Rows.Count - 1
    '    chkPrimary = CType(gvwEmployeeLockerBrowse.Rows(i).FindControl("chkPrimary"), CheckBox)
    '    If chkPrimary.ClientID <> chkPrimaryChecked.ClientID And chkPrimary.Checked = True Then
    '      chkPrimary.Checked = False
    '      lstEmail(i).Primary = GeneralManager.GetNoCode
    '    ElseIf chkPrimary.ClientID = chkPrimaryChecked.ClientID Then
    '      chkPrimary.Checked = True
    '      lstEmail(i).Primary = GeneralManager.GetYesCode
    '    End If
    '  Next
    'End If
    SaveEmails(False)
  End Sub
#End Region

#Region "Sub / Function"

  Public Sub BindEmailGridview(ByVal lstEmail As List(Of Employee))
    'ViewState("EmployeeEmail") = lstEmail
    'gvwEmployeeLockerBrowse.DataSourceID = ""
    'gvwEmployeeLockerBrowse.DataSource = lstEmail
    'gvwEmployeeLockerBrowse.DataBind()
    CheckRestriction_BrowseMode_EditMode_Screen()
  End Sub


  Private Sub AddNewRow(ByVal intListCount As Integer, ByVal lstEmployeeEmail As List(Of Employee))

    If intListCount = -1 Then
      lstEmployeeEmail.Add(New Employee())
    End If
    BindEmailGridview(lstEmployeeEmail)
  End Sub

  Private Sub GetUserRoleFromControl(ByVal i As Integer)
    'btnAssignLocker.Visible = Lock_Mode
    'Dim lstEmployeeEmail As List(Of Employee) = ViewState("EmployeeEmail")
    'If lstEmployeeEmail Is Nothing Then lstEmployeeEmail = New List(Of Employee)
    'If i < 0 Then
    '  AddNewRow(i, lstEmployeeEmail)
    'Else : AddNewRow(lstEmployeeEmail.Count, lstEmployeeEmail)
    'End If
  End Sub


  Private Function isDuplicate(ByVal str As String, ByVal lst As List(Of Employee)) As Boolean
    Dim isValid As Boolean
    isValid = True
    If lst IsNot Nothing Then
      For Each obj In lst
        If obj.Email = str Then
          isValid = False
          Exit For
        End If
      Next
    End If
    Return isValid
  End Function


  Public Sub SaveEmails(Optional ByVal saveDB As Boolean = True)
    'Dim i As Integer = 0

    'Dim intSuccess As Integer = 0
    'Dim intFail As Integer = 0

    'Dim objEmployee As Employee = New Employee
    'Dim lstEmployees As List(Of Employee) = New List(Of Employee)
    'Dim objMessage As MessageObject = New MessageObject

    'Dim blnIsHavePrimary As Boolean = False

    'If saveDB Then objMessage = EmployeeManager.DeleteEmployeeEmails(txtEmployeeID.Value)

    'If objMessage.MsgCode = "" Then

    '  'auto tick 1st row
    '  If saveDB Then
    '    For i = gvwEmployeeLockerBrowse.Rows.Count - 1 To 0 Step -1
    '      Dim chkPrimary As CheckBox = CType(gvwEmployeeLockerBrowse.Rows(i).Cells(0).FindControl("chkPrimary"), CheckBox)
    '      If chkPrimary.Checked = True Then blnIsHavePrimary = True
    '      If i = 0 And blnIsHavePrimary = False Then chkPrimary.Checked = True
    '    Next
    '  End If

    '  For i = 0 To gvwEmployeeLockerBrowse.Rows.Count - 1 Step 1
    '    Dim chkPrimary As CheckBox = CType(gvwEmployeeLockerBrowse.Rows(i).Cells(0).FindControl("chkPrimary"), CheckBox)
    '    Dim txtEmail As TextBox = CType(gvwEmployeeLockerBrowse.Rows(i).Cells(0).FindControl("txtEmail"), TextBox)
    '    If txtEmail.Text = "" Then Continue For
    '    'If chkPrimary.Checked = True Then blnIsHavePrimary = True
    '    'If i = 0 And blnIsHavePrimary = False And saveDB Then chkPrimary.Checked = True
    '    objEmployee = New Employee
    '    objEmployee.Action = "INSERT"
    '    objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
    '    objEmployee.Employee_ID = txtEmployeeID.Value
    '    objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
    '    objEmployee.Email = txtEmail.Text
    '    objEmployee.Primary = IIf(chkPrimary.Checked = True, GeneralManager.GetYesCode(), GeneralManager.GetNoCode())

    '    If Not isDuplicate(objEmployee.Email, lstEmployees) Then Continue For


    '    If saveDB Then
    '      objMessage = EmployeeManager.InsertEmployeeEmail(objEmployee)

    '      If (objMessage.MsgCode = "") Then '--- Check For Error      
    '        intSuccess = intSuccess + 1
    '      Else
    '        intFail = intFail + 1
    '      End If
    '    End If

    '    lstEmployees.Add(objEmployee)
    '  Next

    '  BindEmailGridview(lstEmployees)
    'End If
    'If saveDB Then
    '  If (intFail = 0) Then '--- Check For Error      
    '    isEditMode = False
    '    gvwEmployeeLockerBrowse.DataBind()
    '  Else
    '    Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    '  End If
    'End If
  End Sub


  Private Sub EnabledChecking(ByVal rBlnValue As Boolean)
    'rfvEmailNew.Enabled = rBlnValue
    'revEmailNew.Enabled = rBlnValue
    'pnlAddNewEmail.Visible = rBlnValue
    'If rBlnValue = False Then
    '  txtEmailNew.Text = ""
    'End If

  End Sub

  Protected Sub gvwEmployeeLockerBrowse_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwEmployeeLockerBrowse.DataBound
    For i = 0 To gvwEmployeeLockerBrowse.Rows.Count - 1
      'Dim revEmail As RegularExpressionValidator = CType(gvwEmployeeLockerBrowse.Rows(i).Cells(0).FindControl("revEmail"), RegularExpressionValidator)
      'revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
      'Dim lblPrimary As HiddenField = CType(gvwEmployeeLockerBrowse.Rows(i).Cells(0).FindControl("lblPrimary"), HiddenField)
      'Dim chkPrimary As CheckBox = CType(gvwEmployeeLockerBrowse.Rows(i).Cells(0).FindControl("chkPrimary"), CheckBox)
      'Dim txtEmail As TextBox = CType(gvwEmployeeLockerBrowse.Rows(i).Cells(1).FindControl("txtEmail"), TextBox)
      'Dim btnDelete As ImageButton = CType(gvwEmployeeLockerBrowse.Rows(i).Cells(2).FindControl("btnDelete"), ImageButton)
      'txtEmail.ReadOnly = Not Lock_Mode
      'txtEmail.CssClass = IIf(txtEmail.ReadOnly, "cssTextBoxReadOnly", "cssTextBox")
      'btnDelete.Visible = Lock_Mode
      'chkPrimary.Enabled = Lock_Mode

      'If lblPrimary.Value = GeneralManager.GetYesCode Then
      '  chkPrimary.Checked = True
      'Else
      '  chkPrimary.Checked = False
      'End If

    Next
  End Sub

  Protected Sub gvwUserGroupBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwEmployeeLockerBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwEmployeeLockerBrowse.Columns(0).HeaderText = gvwEmployeeLockerBrowse.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwEmployeeLockerBrowse.Columns(1).HeaderText = gvwEmployeeLockerBrowse.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Locker_Code"
        gvwEmployeeLockerBrowse.Columns(0).HeaderText = gvwEmployeeLockerBrowse.Columns(0).HeaderText + strDirection
      Case "LastUpdated_Date"
        gvwEmployeeLockerBrowse.Columns(1).HeaderText = gvwEmployeeLockerBrowse.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUserGroupBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsEmployeeLockerBrowse.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Public Sub SetEmployeeID()
    txtEmployeeID.Value = Employee_ID
    'revEmailNew.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
    Dim objMessage As MessageObject = Nothing
    dtsEmployeeLockerBrowse.SelectParameters("rStrEmpID").DefaultValue = txtEmployeeID.Value
    dtsEmployeeLockerBrowse.DataBind()

    gvwEmployeeLockerBrowse.DataSource = dtsEmployeeLockerBrowse
    gvwEmployeeLockerBrowse.DataBind()

    btnDelete.Visible = False
    Dim lstLocker As List(Of Locker) = dtsEmployeeLockerBrowse.Select()
    If Not lstLocker Is Nothing Then
      If lstLocker.Count > 0 Then
        btnDelete.Visible = True
        CheckRestriction_BrowseMode_AssignLockerButton()
      End If
    End If
  End Sub

  'Protected Sub cvEmailNewDuplicate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
  '  args.IsValid = True
  '  Dim lstEmail As List(Of Employee) = CType(ViewState("EmployeeEmail"), List(Of Employee))
  '  If lstEmail Is Nothing Then lstEmail = New List(Of Employee)
  '  Dim i As Integer
  '  For i = 0 To lstEmail.Count - 1
  '    If lstEmail(i).Email = txtEmailNew.Text Then
  '      args.IsValid = False
  '      Exit For
  '    End If
  '  Next
  'End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    'Call UserManager.GetIsRestrictedAccess("EEMA001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AssignLockerButton()

    If (UserManager.GetIsRestrictedAccess("LKAS004", True)) Then
      btnAssignLocker.Visible = False
      btnAssignLocker.CssClass = "cssButtonDisabled"
      btnDelete.Visible = False
      btnDelete.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    'If (UserManager.GetIsRestrictedAccess("EEMA003", True)) Then
    '  gvwEmployeeLockerBrowse.Enabled = False
    '  'isEditMode = False
    'End If

  End Sub

#End Region

End Class
