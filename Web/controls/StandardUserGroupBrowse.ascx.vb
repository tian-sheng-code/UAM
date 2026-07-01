Imports System.Collections.Generic

Partial Class StandardUserGroupBrowse
  Inherits System.Web.UI.UserControl

#Region "Control Parameters"

  Dim _system_code As String = ""
  Dim _user_id As String = ""
  Dim _source_table As String = ""
  Dim _lock_mode As Boolean = False
  Dim _objSystemAccess As SystemAccess

  Public Property System_Code() As String
    Get
      Return _system_code
    End Get
    Set(ByVal value As String)
      _system_code = value
      txtSystemCode.Value = System_Code
    End Set
  End Property

  Public Property User_ID() As String
    Get
      Return _user_id
    End Get
    Set(ByVal value As String)
      _user_id = value
      txtUserID.Value = User_ID
    End Set
  End Property

  Public Property Source_Table() As String
    Get
      Return _source_table
    End Get
    Set(ByVal value As String)
      _source_table = value
      txtSourceTable.Value = Source_Table
    End Set
  End Property

  Public Property Lock_Mode() As Boolean
    Get
      Return ViewState("LockMode")
    End Get
    Set(ByVal value As Boolean)
      _lock_mode = value
      ViewState("LockMode") = value
      GetUserGroupFromControl(0)
    End Set
  End Property

  Public ReadOnly Property objSystemAccess() As SystemAccess
    Get
      If _objSystemAccess Is Nothing Then
        Dim objMessage As MessageObject = New MessageObject()
        _objSystemAccess = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)
      End If
      Return _objSystemAccess
    End Get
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
      lblUserRole.Text = Resources.Caption.UserRole
      btnAddNewUserGroup.Text = Resources.Caption.ButtonAddNew
      gvwUserGroupBrowse.Columns(0).HeaderText = Resources.Caption.GroupCode
      gvwUserGroupBrowse.Columns(1).HeaderText = Resources.Caption.GroupDescription & " ▲"
      gvwUserGroupBrowse.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_AddNewUserGroupButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      txtUserID.Value = User_ID

      If User_ID = "" Then
        Session("SelectedUserGroup") = Nothing
      End If

      If Request.QueryString("sb") IsNot Nothing Then
        If Request.QueryString("sb") = "false" Then

          Dim lstStandardGroupLive As List(Of StandardUser) = New List(Of StandardUser)
          Dim lstStandardGroupTemp As List(Of StandardUser) = New List(Of StandardUser)
          Dim objMessage As MessageObject = Nothing
          Dim i As Integer = 0
          lstStandardGroupLive = StandardUserManager.GetUserGroups(Request.QueryString("t"), "", txtUserID.Value, objMessage, "")
          lstStandardGroupTemp = StandardUserManager.GetUserGroups(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Value, objMessage, "")

          Dim objApproval As Approval
          objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Value, objMessage)
          If Not objApproval Is Nothing Then
            If objApproval.Request_Type = GeneralManager.GetRequestNew Then
              lblUserGroupValueChanged.CssClass = "cssLabelOK"
            Else
              lblUserGroupValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
              For i = 0 To lstStandardGroupLive.Count - 1
                lblUserGroupValueChanged.ToolTip = lblUserGroupValueChanged.ToolTip & vbCrLf & lstStandardGroupLive.Item(i).Group_Desc
              Next
            End If
          End If


          If lstStandardGroupTemp.Count <> lstStandardGroupLive.Count Then
            lblUserGroupValueChanged.Visible = True
          Else
            For i = 0 To lstStandardGroupLive.Count - 1
              If lstStandardGroupLive.Item(i).Group_Code <> lstStandardGroupTemp.Item(i).Group_Code Then
                lblUserGroupValueChanged.Visible = True
              End If
            Next
          End If
        End If
      End If

      If System_Code() <> "" Then GetUserGroupFromControl(0)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnAddNewUserGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        GetUserGroupFromControl(-1)
  End Sub

  Protected Sub btnDeleteUserGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstStandardUserGroup As List(Of StandardUser) = CType(Session("SelectedUserGroup"), List(Of StandardUser))
    Dim lblUserGroupCode As Label = CType(sender.Parent.FindControl("lblUserGroupCode"), Label)

    For intIndex As Integer = 0 To lstStandardUserGroup.Count - 1
      If lstStandardUserGroup(intIndex).Group_Code = lblUserGroupCode.Text Then
        lstStandardUserGroup.RemoveAt(intIndex)
        Exit For
      End If
    Next

    BindGridview(lstStandardUserGroup)

  End Sub

    Protected Sub btnUserGroupOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim objList As New List(Of StandardUser)
        Dim gvw As GridView = FindControl("trUserGrp").FindControl("gvwUserGroup")


        For i = 0 To gvw.Rows.Count - 1

            Dim chkSelect As CheckBox = CType(gvw.Rows(i).Cells(0).FindControl("chkSelect"), CheckBox)
            Dim txtCode_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtCode_gvwUserGroup"), HiddenField)
            Dim txtDescription_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(1).FindControl("txtDescription_gvwUserGroup"), HiddenField)
            Dim txtRemark_gvwUserGroup As HiddenField = CType(gvw.Rows(i).Cells(2).FindControl("txtRemark_gvwUserGroup"), HiddenField)

            If chkSelect.Checked = True Then
                chkSelect.Enabled = False
                Dim objGrp As New StandardUser

                objGrp.Action = "INSERT"
                objGrp.Source_Table_Type = txtSourceTable.Value
                objGrp.Company_Code = GeneralManager.GetCurrentCompanyCode
                objGrp.System_Code = txtSystemCode.Value
                objGrp.User_ID = txtUserID.Value
                objGrp.Group_Code = txtCode_gvwUserGroup.Value
                objGrp.Group_Desc = txtDescription_gvwUserGroup.Value
                objGrp.Group_Remark = txtRemark_gvwUserGroup.Value
                objList.Add(objGrp)

            End If
        Next

        BindGridview(objList)
    End Sub

    Protected Sub btnUserGroupSelectedDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim intRowIndex = CType(CType(sender, Control).NamingContainer, GridViewRow).RowIndex
        Dim objList As List(Of StandardUser) = Session("SelectedUserGroup")
        objList.RemoveAt(intRowIndex)

        Session("SelectedUserGroup") = objList

        Dim gvw As GridView = FindControl("trUserGrp").FindControl("gvwUserGroup")
        gvw.DataBind()

        BindGridview(objList)
    End Sub

#End Region

#Region "Sub / Function"

    Public Function GetUserGroups() As List(Of StandardUser)
    Dim lstStandardUserGroup As List(Of StandardUser) = CType(Session("SelectedUserGroup"), List(Of StandardUser))
    Return lstStandardUserGroup
  End Function

    Public Function Count() As Integer
        Dim lstStandardUserGroup As List(Of StandardUser) = CType(Session("SelectedUserGroup"), List(Of StandardUser))
        Return lstStandardUserGroup.Count
    End Function

    Private Sub GetUserGroupFromControl(ByRef i As Integer)
        btnAddNewUserGroup.Visible = Lock_Mode
        btnAddUserGrp.Visible = Lock_Mode
        Dim lstStandardUserGroup As List(Of StandardUser) = CType(Session("SelectedUserGroup"), List(Of StandardUser))
        If lstStandardUserGroup Is Nothing Then lstStandardUserGroup = New List(Of StandardUser)
        If i < 0 Then
            AddNewRow(i, lstStandardUserGroup)
        Else : AddNewRow(lstStandardUserGroup.Count, lstStandardUserGroup)
        End If
    End Sub

    Public Sub BindGridview(ByVal lstStandardUserGroup As List(Of StandardUser))

        Session("SelectedUserGroup") = lstStandardUserGroup
        gvwUserGroupBrowse.DataSource = lstStandardUserGroup
        gvwUserGroupBrowse.DataBind()

        gvwUserGroupSelected.DataSource = lstStandardUserGroup
        gvwUserGroupSelected.DataBind()

        gvwUserGroup_CheckSelected()
    End Sub

    Public Sub gvwUserGroup_CheckSelected()

        Dim objList As List(Of StandardUser) = Session("SelectedUserGroup")

        For intRow As Integer = 0 To gvwUserGroup.Rows.Count - 1
            Dim txtCode_gvwUserGroup As HiddenField = CType(gvwUserGroup.Rows(intRow).Cells(1).FindControl("txtCode_gvwUserGroup"), HiddenField)
            Dim chkSelect As CheckBox = CType(gvwUserGroup.Rows(intRow).Cells(0).FindControl("chkSelect"), CheckBox)

            chkSelect.Enabled = True
            chkSelect.Checked = False

            If (objList IsNot Nothing) Then
                For Each g As StandardUser In objList
                    If (txtCode_gvwUserGroup.Value = g.Group_Code) Then
                        chkSelect.Enabled = False
                        chkSelect.Checked = True
                    End If
                Next
            End If
        Next

    End Sub

    Private Sub AddNewRow(ByVal intListCount As Integer, ByVal lstStandardUserGroup As List(Of StandardUser))
        'If objSystemAccess.MultipleRole = GeneralManager.GetNoCode Then
        '  If intListCount < 1 Then
        '    lstStandardUserGroup.Add(New StandardUser())
        '  End If
        '  btnAddNewUserGroup.Visible = False
        'Else
        If intListCount = -1 Then
            lstStandardUserGroup.Add(New StandardUser())
        End If
        'End If
        BindGridview(lstStandardUserGroup)
    End Sub

    Public Sub BindGridViewDB()

    Dim objMessage As MessageObject = Nothing
    Dim lstUserRoleDataSource As List(Of StandardUser) = StandardUserManager.GetUserGroups(System_Code, Source_Table, User_ID, objMessage, "")
    BindGridview(lstUserRoleDataSource)

  End Sub

    Public Sub SaveUserGroups(Optional ByVal saveDB As Boolean = True)
    Dim lstStandardUserGroup As List(Of StandardUser) = New List(Of StandardUser)
    Dim lstStandardUserGroupAdded As List(Of StandardUser) = New List(Of StandardUser)
    Dim intSuccess As Integer = 0
        Dim intFail As Integer = 0

        Dim objUserGroup As StandardUser
    Dim objMessage As MessageObject = Nothing

    lstStandardUserGroup = StandardUserManager.GetUserGroups(txtSystemCode.Value, txtSourceTable.Value, txtUserID.Value, objMessage, "")
    For Each objUserGroup In lstStandardUserGroup
      objMessage = StandardUserManager.DeleteUserGroup(objUserGroup)

    Next

    If objMessage.MsgCode = "" Then
      For intRow As Integer = 0 To gvwUserGroupSelected.Rows.Count - 1
        Dim txtCode_gvwUserGroupSelected As HiddenField = CType(gvwUserGroupSelected.Rows(intRow).Cells(0).FindControl("txtCode_gvwUserGroupSelected"), HiddenField)
        Dim txtDescription_gvwUserGroupSelected As HiddenField = CType(gvwUserGroupSelected.Rows(intRow).Cells(0).FindControl("txtDescription_gvwUserGroupSelected"), HiddenField)
        Dim txtRemark_gvwUserGroupSelected As HiddenField = CType(gvwUserGroupSelected.Rows(intRow).Cells(1).FindControl("txtRemark_gvwUserGroupSelected"), HiddenField)

        objUserGroup = New StandardUser
        objUserGroup.Action = "INSERT"
        objUserGroup.Source_Table_Type = txtSourceTable.Value
        objUserGroup.Company_Code = GeneralManager.GetCurrentCompanyCode
        objUserGroup.System_Code = txtSystemCode.Value
        objUserGroup.User_ID = txtUserID.Value
        objUserGroup.Group_Code = txtCode_gvwUserGroupSelected.Value
        objUserGroup.Group_Desc = txtDescription_gvwUserGroupSelected.Value
        objUserGroup.Group_Remark = txtRemark_gvwUserGroupSelected.Value
                If saveDB Then
          objMessage = StandardUserManager.InsertUpdateUserGroup(objUserGroup)

          If (objMessage.MsgCode = "") Then '--- Check For Error      
            intSuccess = intSuccess + 1
          Else
            intFail = intFail + 1
          End If
        End If

        lstStandardUserGroupAdded.Add(objUserGroup)

      Next

      BindGridview(lstStandardUserGroupAdded)
    End If
    If saveDB Then
      If (intFail = 0) Then '--- Check For Error      
        Lock_Mode = False
        'BindGridViewDB()
      Else
        Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
      End If
    End If
  End Sub

  Public Sub DeleteUserRoles()
    Dim lstStandardUserGroup As List(Of StandardUser) = New List(Of StandardUser)

    Dim objMessage As MessageObject = Nothing

    lstStandardUserGroup = StandardUserManager.GetUserGroups(txtSystemCode.Value, txtSourceTable.Value, txtUserID.Value, objMessage, "")
    For Each objUserGroup In lstStandardUserGroup
      objMessage = StandardUserManager.DeleteUserGroup(objUserGroup)

    Next
    If objMessage.MsgCode <> "" Then
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

  End Sub

  Protected Sub gvwUserGroupBrowse_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwUserGroupBrowse.RowDataBound
    For intRow = 0 To gvwUserGroupBrowse.Rows.Count - 1
      Dim btnDeleteUserGroup As ImageButton = CType(gvwUserGroupBrowse.Rows(intRow).Cells(2).FindControl("btnDeleteUserGroup"), ImageButton)
      'If objSystemAccess.MultipleRole = GeneralManager.GetNoCode Then
      '  gvwUserGroupBrowse.Columns(2).Visible = False
      'Else
      btnDeleteUserGroup.Visible = Lock_Mode
      'End If
      Dim lblUserGroupCode As Label = CType(gvwUserGroupBrowse.Rows(intRow).Cells(2).FindControl("lblUserGroupCode"), Label)
      Dim lblUserGroupDesc As Label = CType(gvwUserGroupBrowse.Rows(intRow).Cells(2).FindControl("lblUserGroupDesc"), Label)
      Dim lstUserGroup As DropDownList = CType(gvwUserGroupBrowse.Rows(intRow).Cells(2).FindControl("lstUserGroup"), DropDownList)

      lblUserGroupDesc.Visible = Not Lock_Mode
      lstUserGroup.Visible = Lock_Mode

      If lstUserGroup.Visible Then lstUserGroup.SelectedValue = lblUserGroupCode.Text
    Next
  End Sub

  Protected Sub lstUserGroup_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstUserGroup As DropDownList = CType(sender, DropDownList)
    GeneralManager.AddBlankDropDown(lstUserGroup, lstUserGroup.SelectedValue)
  End Sub

    Protected Sub lstUserGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstUserGroup As DropDownList = CType(sender, DropDownList)
    Dim gvrRow As GridViewRow = CType(lstUserGroup.NamingContainer, GridViewRow)
    Dim lblUserGroupCode As Label = CType(gvrRow.FindControl("lblUserGroupCode"), Label)
    Dim lblUserGroupDesc As Label = CType(gvrRow.FindControl("lblUserGroupDesc"), Label)

    lblUserGroupCode.Text = lstUserGroup.SelectedValue.ToString
    lblUserGroupDesc.Text = lstUserGroup.Text

    SaveUserGroups(False)
  End Sub

    Protected Sub gvwUserGroupBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwUserGroupBrowse.Sorting

        Dim strDirection As String

        Select Case e.SortDirection
            Case "1" 'desc
                strDirection = " ▼"
            Case Else 'asc
                strDirection = " ▲"
        End Select

        gvwUserGroupBrowse.Columns(0).HeaderText = gvwUserGroupBrowse.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
        gvwUserGroupBrowse.Columns(1).HeaderText = gvwUserGroupBrowse.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

        Select Case e.SortExpression
            Case "Group_Code"
                gvwUserGroupBrowse.Columns(0).HeaderText = gvwUserGroupBrowse.Columns(0).HeaderText + strDirection
            Case "Group_Desc"
                gvwUserGroupBrowse.Columns(1).HeaderText = gvwUserGroupBrowse.Columns(1).HeaderText + strDirection
        End Select

    End Sub

    Protected Sub dtsUserGroupBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroupBrowse.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

    Public Function GetSelectedUserGroupCount() As Integer
        Dim lstStandardUserGroup As List(Of StandardUser) = New List(Of StandardUser)
        lstStandardUserGroup = Session("SelectedUserGroup")
        Return lstStandardUserGroup.Count

    End Function

    Protected Sub gvwUserGroupSelected_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)

        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim btnUserGroupSelectedDelete As Button = CType(e.Row.Cells(2).FindControl("btnUserGroupSelectedDelete"), Button)
        If Lock_Mode Then
            btnUserGroupSelectedDelete.Enabled = Lock_Mode
            btnUserGroupSelectedDelete.CssClass = "cssButton"
        Else
            btnUserGroupSelectedDelete.Enabled = Not Lock_Mode
            btnUserGroupSelectedDelete.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Protected Sub gvwUserGroup_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim gvw As GridView = CType(sender, GridView)
        Dim txtCode_gvwUserGroup As HiddenField = CType(e.Row.FindControl("txtCode_gvwUserGroup"), HiddenField)

        Dim objList As List(Of StandardUser) = Session("SelectedUserGroup")

        If (objList IsNot Nothing) Then
            For Each g As StandardUser In objList

                If (txtCode_gvwUserGroup.Value = g.Group_Code) Then
                    e.Row.Enabled = False
                    CType(e.Row.Cells(0).FindControl("chkSelect"), CheckBox).Checked = True

                End If

            Next
        End If

    End Sub

#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("SDUG001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewUserGroupButton()

    'If (UserManager.GetIsRestrictedAccess("UGRP004", True)) Then
    '  btnAddNewUserGroup.Enabled = False
    '  btnAddNewUserGroup.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    'If (UserManager.GetIsRestrictedAccess("UGRP003", True)) Then
    '  gvwUserGroupBrowse.Enabled = False
    'End If

  End Sub

#End Region

End Class
