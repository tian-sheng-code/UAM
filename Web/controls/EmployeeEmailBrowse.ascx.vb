
Imports System.Collections.Generic
Imports System.Data.SqlClient

Partial Class EmployeeEmailBrowse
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
      Return ViewState("LockMode") And Not IsReadOnly
    End Get
    Set(ByVal value As Boolean)
      _lock_mode = value
      ViewState("LockMode") = value
      GetUserRoleFromControl(0)
      CheckRestriction_BrowseMode_AddNewEmployeeEmailButton()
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

  Public Property IsReadOnly As Boolean
    Get
      Return IIf(ViewState("Grid_ReadOnly") Is Nothing, False, ViewState("Grid_ReadOnly"))
    End Get
    Set(value As Boolean)
      ViewState("Grid_ReadOnly") = value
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
      lblEmail.Text = Resources.Caption.Email
      btnAddNewEmail.Text = Resources.Caption.ButtonAddNew
      gvwEmployeeEmailBrowse.Columns(0).HeaderText = Resources.Caption.Primary
      gvwEmployeeEmailBrowse.Columns(1).HeaderText = Resources.Caption.Email
      gvwEmployeeEmailBrowse.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_AddNewEmployeeEmailButton()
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

  Protected Sub btnAddNewEmail_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    EnabledChecking(True)
    GetUserRoleFromControl(-1)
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
    Dim objEmployee As New Employee
    Dim objMessage As MessageObject = Nothing
    Dim intIndex As Integer = -1
    Dim txtEmail As TextBox = CType(CType(sender, ImageButton).Parent.Parent.FindControl("txtEmail"), TextBox)
    Dim chkPrimary As CheckBox = CType(CType(sender, ImageButton).Parent.Parent.FindControl("chkPrimary"), CheckBox)
    Dim lstEmail As List(Of Employee) = CType(ViewState("EmployeeEmail"), List(Of Employee))
    objEmployee.Action = "UPDATE"
    objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
    objEmployee.Employee_ID = txtEmployeeID.Value
    objEmployee.Email = txtEmail.Text
    gvwEmployeeEmailBrowse.EditIndex = -1
    isEditMode = True

    For i As Integer = 0 To lstEmail.Count - 1
      If lstEmail(i).Email = objEmployee.Email Then
        intIndex = i
        Exit For
      End If
    Next
    If intIndex <> -1 Then
      lstEmail.RemoveAt(intIndex)
      BindEmailGridview(lstEmail)
    End If

  End Sub

  Protected Sub _Changed(ByVal sender As Object, ByVal e As System.EventArgs)
    'Dim chkPrimaryChecked As CheckBox = CType(sender, CheckBox)
    'Dim chkPrimary As CheckBox
    'Dim i As Integer
    'Dim lstEmail As List(Of Employee)
    'lstEmail = ViewState("EmployeeEmail")
    'If chkPrimaryChecked.Checked = True Then
    '  For i = 0 To gvwEmployeeEmailBrowse.Rows.Count - 1
    '    chkPrimary = CType(gvwEmployeeEmailBrowse.Rows(i).FindControl("chkPrimary"), CheckBox)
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
    ViewState("EmployeeEmail") = lstEmail
    gvwEmployeeEmailBrowse.DataSourceID = ""
    gvwEmployeeEmailBrowse.DataSource = lstEmail
    gvwEmployeeEmailBrowse.DataBind()
    CheckRestriction_BrowseMode_EditMode_Screen()
  End Sub

  Public Function EmailCount() As Integer
    Dim lstEmail As List(Of Employee) = CType(ViewState("EmployeeEmail"), List(Of Employee))
    If lstEmail Is Nothing Then lstEmail = New List(Of Employee)
    Return lstEmail.Count
  End Function

  Private Sub AddNewRow(ByVal intListCount As Integer, ByVal lstEmployeeEmail As List(Of Employee))

    If intListCount = -1 Then
      lstEmployeeEmail.Add(New Employee())
    End If
    BindEmailGridview(lstEmployeeEmail)
  End Sub

  Private Sub GetUserRoleFromControl(ByVal i As Integer)
    btnAddNewEmail.Visible = Lock_Mode
    Dim lstEmployeeEmail As List(Of Employee) = ViewState("EmployeeEmail")
    If lstEmployeeEmail Is Nothing Then lstEmployeeEmail = New List(Of Employee)
    If i < 0 Then
      AddNewRow(i, lstEmployeeEmail)
    Else : AddNewRow(lstEmployeeEmail.Count, lstEmployeeEmail)
    End If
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
  Public Function IsValidEmailInServer() As Boolean

    Dim objMessage As MessageObject = New MessageObject
    Dim isValid As Boolean
    isValid = True

    For i = 0 To gvwEmployeeEmailBrowse.Rows.Count - 1 Step 1
      Dim chkPrimary As CheckBox = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(0).FindControl("chkPrimary"), CheckBox)
      Dim txtEmail As TextBox = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(0).FindControl("txtEmail"), TextBox)
      If txtEmail.Text = "" Then Continue For

      isValid = AuthenticationManager.EmailValidation(txtEmail.Text, objMessage)
      If isValid = False Then Exit For
    Next

    Return isValid
  End Function

    Public Sub SaveEmails2(Optional ByVal saveDB As Boolean = True)
        Dim i As Integer = 0

        Dim intSuccess As Integer = 0
        Dim intFail As Integer = 0

        Dim objEmployee As Employee = New Employee
        Dim lstEmployees As List(Of Employee) = New List(Of Employee)
        Dim objMessage As MessageObject = New MessageObject

        Dim blnIsHavePrimary As Boolean = False



        If saveDB Then objMessage = EmployeeManager.DeleteEmployeeEmails(txtEmployeeID.Value)

        If objMessage.MsgCode = "" Then

            'auto tick 1st row
            If saveDB Then
                For i = gvwEmployeeEmailBrowse.Rows.Count - 1 To 0 Step -1
                    Dim chkPrimary As CheckBox = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(0).FindControl("chkPrimary"), CheckBox)
                    If chkPrimary.Checked = True Then blnIsHavePrimary = True
                    If i = 0 And blnIsHavePrimary = False Then chkPrimary.Checked = True
                Next
            End If

            For i = 0 To gvwEmployeeEmailBrowse.Rows.Count - 1 Step 1
                Dim chkPrimary As CheckBox = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(0).FindControl("chkPrimary"), CheckBox)
                Dim txtEmail As TextBox = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(0).FindControl("txtEmail"), TextBox)
                If txtEmail.Text = "" Then Continue For
                'If chkPrimary.Checked = True Then blnIsHavePrimary = True
                'If i = 0 And blnIsHavePrimary = False And saveDB Then chkPrimary.Checked = True
                objEmployee = New Employee
                objEmployee.Action = "INSERT"
                objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
                objEmployee.Employee_ID = txtEmployeeID.Value
                objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
                objEmployee.Email = txtEmail.Text
                objEmployee.Primary = IIf(chkPrimary.Checked = True, GeneralManager.GetYesCode(), GeneralManager.GetNoCode())

                If Not isDuplicate(objEmployee.Email, lstEmployees) Then Continue For


                If saveDB Then
                    objMessage = EmployeeManager.InsertEmployeeEmail(objEmployee)

                    If (objMessage.MsgCode = "") Then '--- Check For Error      
                        intSuccess = intSuccess + 1
                    Else
                        intFail = intFail + 1
                    End If
                End If

                lstEmployees.Add(objEmployee)
            Next

            BindEmailGridview(lstEmployees)
        End If
        If saveDB Then
            If (intFail = 0) Then '--- Check For Error      
                isEditMode = False
                gvwEmployeeEmailBrowse.DataBind()
            Else
                Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
            End If
        End If
    End Sub

    Public Function SaveEmails(Optional ByVal saveDB As Boolean = True) As List(Of Employee)

        Dim lstEmployees As New List(Of Employee)
        Try
            Dim objMessage = New MessageObject()


            For i = 0 To gvwEmployeeEmailBrowse.Rows.Count - 1 Step 1
                Dim chkPrimary As CheckBox = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(0).FindControl("chkPrimary"), CheckBox)
                Dim txtEmail As TextBox = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(0).FindControl("txtEmail"), TextBox)
                If txtEmail.Text = "" Then Continue For
                'If chkPrimary.Checked = True Then blnIsHavePrimary = True
                'If i = 0 And blnIsHavePrimary = False And saveDB Then chkPrimary.Checked = True
                Dim objEmployee = New Employee
                objEmployee.Action = "INSERT"
                objEmployee.Company_Code = GeneralManager.GetCurrentCompanyCode
                objEmployee.Employee_ID = txtEmployeeID.Value
                objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
                objEmployee.Email = txtEmail.Text
                objEmployee.Primary = IIf(chkPrimary.Checked = True, GeneralManager.GetYesCode(), GeneralManager.GetNoCode())

                If Not isDuplicate(objEmployee.Email, lstEmployees) Then Continue For

                lstEmployees.Add(objEmployee)
            Next

            If (lstEmployees.Count > 0 And lstEmployees.Where(Function(p) p.Primary = GeneralManager.GetYesCode()).Count = 0) Then
                lstEmployees(0).Primary = GeneralManager.GetYesCode()
            End If


            If saveDB Then

                objMessage = EmployeeDB.InsertUpdateEmployeeEmail(lstEmployees, txtEmployeeID.Value, objMessage)

                If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                    Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
                End If

                'Dim sqlCmd As SqlCommand

                'Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
                '    conSQL.Open()

                '    Using trnSQL = conSQL.BeginTransaction()

                '        Try
                '            sqlCmd = New SqlCommand()
                '            sqlCmd.Connection = conSQL
                '            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                '            sqlCmd.Transaction = trnSQL



                '            EmployeeDB.DeleteEmployeeEmails(GeneralManager.GetCurrentCompanyCode, txtEmployeeID.Value, GeneralManager.GetConnectionString, objMessage, sqlCmd)

                '            If (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                '                For Each e In lstEmployees
                '                    EmployeeDB.InsertEmployeeEmail(e, GeneralManager.GetConnectionString, objMessage, sqlCmd)

                '                    If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                '                        trnSQL.Rollback()
                '                        Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
                '                        Exit For
                '                    End If
                '                Next
                '            Else
                '                trnSQL.Rollback()
                '                Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
                '            End If

                '            trnSQL.Commit()

                '        Catch ex As Exception

                '            trnSQL.Rollback()
                '            Response.Redirect("MessagePage.aspx?msgcode=" & ex.Message)

                '        End Try
                '    End Using

                'End Using



            End If

            BindEmailGridview(lstEmployees)
        Catch ex As Exception
            Response.Redirect("MessagePage.aspx?msgcode=" & ex.Message)
        End Try

        Return lstEmployees


    End Function


    Private Sub EnabledChecking(ByVal rBlnValue As Boolean)
    'rfvEmailNew.Enabled = rBlnValue
    'revEmailNew.Enabled = rBlnValue
    'pnlAddNewEmail.Visible = rBlnValue
    'If rBlnValue = False Then
    '  txtEmailNew.Text = ""
    'End If

  End Sub

  Protected Sub gvwEmployeeEmailBrowse_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwEmployeeEmailBrowse.DataBound
    For i = 0 To gvwEmployeeEmailBrowse.Rows.Count - 1
      Dim revEmail As RegularExpressionValidator = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(0).FindControl("revEmail"), RegularExpressionValidator)
      revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
      Dim lblPrimary As HiddenField = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(0).FindControl("lblPrimary"), HiddenField)
      Dim chkPrimary As CheckBox = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(0).FindControl("chkPrimary"), CheckBox)
      Dim txtEmail As TextBox = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(1).FindControl("txtEmail"), TextBox)
      Dim btnDelete As ImageButton = CType(gvwEmployeeEmailBrowse.Rows(i).Cells(2).FindControl("btnDelete"), ImageButton)
      txtEmail.ReadOnly = Not Lock_Mode
      txtEmail.CssClass = IIf(txtEmail.ReadOnly, "cssTextBoxReadOnly", "cssTextBox")
      btnDelete.Visible = Lock_Mode
      chkPrimary.Enabled = Lock_Mode

      If lblPrimary.Value = GeneralManager.GetYesCode Then
        chkPrimary.Checked = True
      Else
        chkPrimary.Checked = False
      End If

    Next
  End Sub

  Protected Sub gvwUserGroupBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwEmployeeEmailBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwEmployeeEmailBrowse.Columns(0).HeaderText = gvwEmployeeEmailBrowse.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwEmployeeEmailBrowse.Columns(1).HeaderText = gvwEmployeeEmailBrowse.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Primary"
        gvwEmployeeEmailBrowse.Columns(0).HeaderText = gvwEmployeeEmailBrowse.Columns(0).HeaderText + strDirection
      Case "Email"
        gvwEmployeeEmailBrowse.Columns(1).HeaderText = gvwEmployeeEmailBrowse.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUserGroupBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsEmployeeEmailBrowse.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Public Sub SetEmployeeID()
    txtEmployeeID.Value = Employee_ID
    'revEmailNew.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
    Dim objMessage As MessageObject = Nothing
    Dim lstEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(Employee_ID, objMessage, "")
    BindEmailGridview(lstEmail)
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

    Call UserManager.GetIsRestrictedAccess("EEMA001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewEmployeeEmailButton()

    If (UserManager.GetIsRestrictedAccess("EEMA004", True)) Then
      btnAddNewEmail.Visible = False
      btnAddNewEmail.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("EEMA003", True)) Then
      gvwEmployeeEmailBrowse.Enabled = False
      'isEditMode = False
    End If

  End Sub

#End Region

End Class
