Imports System.Collections.Generic


Partial Class IfundCompanyBrowse
  Inherits System.Web.UI.UserControl

 
#Region "Control Parameters"
   
  Dim _system_code As String = ""
  Dim _user_id As String = ""
  Dim _source_table As String = ""
  Dim _lock_mode As Boolean = False
 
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
        GetUserRoleFromControl(0)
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
      lblTitle.Text = Resources.Caption.RelatedCompanySetting
      btnAddNew.Text = Resources.Caption.ButtonAddNew 
      gvwData.Columns(0).HeaderText = Resources.Caption.CompanyGroup
      gvwData.Columns(1).HeaderText = Resources.Caption.CompanyName
      gvwData.EmptyDataText = Resources.Message.GridNoRecord 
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
    Call CheckRestriction_BrowseMode_AddNewButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen() 
  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then

      If User_ID = "" Then
        ViewState("UserCompany") = Nothing
      End If

      If Request.QueryString("sb") IsNot Nothing Then
        If Request.QueryString("sb") = "false" Then
          Dim objCLS As CLS = Nothing
          Dim lstIfundLive As List(Of IFUND) = New List(Of IFUND)
          Dim lstIfundTemp As List(Of IFUND) = New List(Of IFUND)
          Dim objMessage As MessageObject = Nothing
          Dim i As Integer = 0
          lstIfundLive = IFUNDManager.GetGroupLinkCompUsers(Request.QueryString("t"), "", txtUserID.Value, objMessage)
          lstIfundTemp = IFUNDManager.GetGroupLinkCompUsers(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Value, objMessage)

          Dim objApproval As Approval
          objApproval = ApprovalManager.GetApprovalStatus(Request.QueryString("t"), txtUserID.Value, objMessage)
          If Not objApproval Is Nothing Then
            If objApproval.Request_Type = GeneralManager.GetRequestNew Then
              lblUserValueChanged.CssClass = "cssLabelOK"
            Else
              lblUserValueChanged.ToolTip = GeneralManager.GetCaptionCurrentValue
              For i = 0 To lstIfundLive.Count - 1
                lblUserValueChanged.ToolTip = lblUserValueChanged.ToolTip & vbCrLf & lstIfundLive.Item(i).Group_Name
              Next
            End If
          End If

          If lstIfundTemp.Count <> lstIfundLive.Count Then
            lblUserValueChanged.Visible = True
          Else
            For i = 0 To lstIfundLive.Count - 1
              If lstIfundLive.Item(i).Group_ID <> lstIfundTemp.Item(i).Group_ID Then
                lblUserValueChanged.Visible = True
              End If
            Next
          End If
        End If
      End If

      GetUserRoleFromControl(0)
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    GetUserRoleFromControl(-1)
  End Sub
 
  Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstUserCompany As List(Of IFUND) = CType(ViewState("UserCompany"), List(Of IFUND)) 
    Dim txtCompanyGroupID As HiddenField = CType(sender.Parent.FindControl("txtCompanyGroupID"), HiddenField)

    For intIndex As Integer = 0 To lstUserCompany.Count - 1
      If lstUserCompany(intIndex).Group_ID = txtCompanyGroupID.Value Then
        lstUserCompany.RemoveAt(intIndex)
        Exit For
      End If
    Next

    BindGridview(lstUserCompany)

  End Sub

#End Region

#Region "Sub / Function"

  Public Function Count() As Integer
    Dim lstUserCompany As List(Of Ifund) = ViewState("UserCompany")
    Return lstUserCompany.Count
  End Function

  Private Sub GetUserRoleFromControl(ByRef i As Integer)
    btnAddNew.Visible = Lock_Mode
    Dim lstUserCompany As List(Of Ifund) = ViewState("UserCompany")
    If lstUserCompany Is Nothing Then lstUserCompany = New List(Of Ifund)
    If i < 0 Then
      AddNewRow(i, lstUserCompany)
    Else : AddNewRow(lstUserCompany.Count, lstUserCompany)
    End If
  End Sub


  Public Sub BindGridview(ByVal lstUserCompany As List(Of IFUND))
    ViewState("UserCompany") = lstUserCompany
    gvwData.DataSource = lstUserCompany
    gvwData.DataBind()
  End Sub

  Private Sub AddNewRow(ByVal intListCount As Integer, ByVal lstUserCompany As List(Of IFUND))
    If intListCount = -1 Then
      lstUserCompany.Add(New IFUND())
    End If
    BindGridview(lstUserCompany)
  End Sub

  Public Sub BindGridViewDB()
    Dim objMessage As MessageObject = Nothing
    Dim lstUserCompany As List(Of IFUND) = IFUNDManager.GetGroupLinkCompUsers(System_Code, Source_Table, User_ID, objMessage)
    BindGridview(lstUserCompany)
  End Sub

  Public Sub SaveUserCompany(Optional ByVal saveDB As Boolean = True)
    Dim lstAdded As List(Of IFUND) = New List(Of IFUND)
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0
    Dim isValid As Boolean

    Dim objIFUND As IFUND
    Dim objMessage As MessageObject = Nothing

    DeleteUserRoles()

    For intRow As Integer = 0 To gvwData.Rows.Count - 1
      Dim lstCompanyGroup As DropDownList = CType(gvwData.Rows(intRow).Cells(0).FindControl("lstCompanyGroup"), DropDownList)
      Dim lblCompanyName As Label = CType(gvwData.Rows(intRow).Cells(0).FindControl("lblCompanyName"), Label)

      isValid = True
      If lstCompanyGroup.SelectedValue = "" Then isValid = False
      If isValid And lstAdded IsNot Nothing Then
        For Each objComp In lstAdded
          If objComp.Group_ID = lstCompanyGroup.SelectedValue Then
            isValid = False
            Exit For
          End If
        Next
      End If
      If Not isValid Then Continue For

      objIFUND = New IFUND
      objIFUND.Action = "INSERT"
      objIFUND.Source_Table_Type = txtSourceTable.Value
      objIFUND.Company_Code = GeneralManager.GetCurrentCompanyCode
      objIFUND.System_Code = txtSystemCode.Value
      objIFUND.User_ID = txtUserID.Value
      objIFUND.Group_ID = lstCompanyGroup.SelectedValue
      objIFUND.Company_Name = Replace(Replace(lblCompanyName.Text, "<br/>", ", "), "- ", "")

      If saveDB Then
        objMessage = IFUNDManager.InsertUserGroupLinkComp(objIFUND)

        If (objMessage.MsgCode = "") Then '--- Check For Error      
          intSuccess = intSuccess + 1
        Else
          intFail = intFail + 1
        End If
      End If
      lstAdded.Add(objIFUND)

    Next

    BindGridview(lstAdded)

    If saveDB Then
      If (intFail = 0) Then '--- Check For Error      
        Lock_Mode = False
      Else
        Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
      End If
    End If
  End Sub

  Public Sub DeleteUserRoles()

    Dim objMessage As MessageObject = New MessageObject()
    Dim lstUserCompany As List(Of IFUND) = IFUNDManager.GetGroupLinkCompUsers(txtSystemCode.Value, Source_Table, User_ID, objMessage)
    Dim objUserCompany As IFUND

    For Each objUserCompany In lstUserCompany
      objMessage = IFUNDManager.DeleteUserGroupLinkComp(objUserCompany)
      If objMessage.MsgCode <> "" Then Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    Next
  End Sub

#End Region

#Region "Other Events"
  Protected Sub gvwData_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwData.DataBound
    For intRow = 0 To gvwData.Rows.Count - 1
      Dim btnDelete As ImageButton = CType(gvwData.Rows(intRow).Cells(2).FindControl("btnDelete"), ImageButton)
      btnDelete.Visible = Lock_Mode
      Dim lblCompanyGroupName As Label = CType(gvwData.Rows(intRow).Cells(1).FindControl("lblCompanyGroupName"), Label)
      Dim txtCompanyGroupID As HiddenField = CType(gvwData.Rows(intRow).Cells(0).FindControl("txtCompanyGroupID"), HiddenField)
      Dim lstCompanyGroup As DropDownList = CType(gvwData.Rows(intRow).Cells(0).FindControl("lstCompanyGroup"), DropDownList)
      Dim lblCompanyName As Label = CType(gvwData.Rows(intRow).Cells(0).FindControl("lblCompanyName"), Label)

      lblCompanyGroupName.Visible = Not Lock_Mode
      lstCompanyGroup.Visible = Lock_Mode

      lblCompanyName.ToolTip = lblCompanyName.Text
      lblCompanyName.Text = "- " & Replace(lblCompanyName.Text, ", ", "<br/>- ")

      If lstCompanyGroup.Visible Then
        lstCompanyGroup.SelectedValue = txtCompanyGroupID.Value
        If lstCompanyGroup.SelectedItem.Value <> "" Then
          lblCompanyName.Text = IFUNDManager.GetGroupCompanyName(txtSystemCode.Value, lstCompanyGroup.SelectedItem.Value)
          lblCompanyName.Text = "- " & Replace(lblCompanyName.Text, ", ", "<br/>- ")
        End If
      End If

    Next
  End Sub

  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lst As DropDownList = CType(sender, DropDownList)
    GeneralManager.AddBlankDropDown(lst, lst.SelectedValue)
  End Sub

  Protected Sub lstCompanyGroup_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstGroupName As DropDownList = CType(sender, DropDownList)
    GeneralManager.AddBlankDropDown(lstGroupName, "")
    'Dim gvrRow As GridViewRow = CType(lstGroupName.NamingContainer, GridViewRow)
    'Dim lblCompanyGroupName As Label = CType(gvrRow.FindControl("lblCompanyGroupName"), Label)
    'Dim lblCompanyName As Label = CType(gvrRow.FindControl("lblCompanyName"), Label)

    'lblCompanyGroupName.Text = lstGroupName.SelectedItem.Text
    'lblCompanyName.Text = IFUNDManager.GetGroupCompanyName(txtSystemCode.Value, lstGroupName.SelectedItem.Value)
  End Sub

  Protected Sub lstCompanyGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstGroupName As DropDownList = CType(sender, DropDownList)
    Dim gvrRow As GridViewRow = CType(lstGroupName.NamingContainer, GridViewRow)
    Dim lblCompanyGroupName As Label = CType(gvrRow.FindControl("lblCompanyGroupName"), Label)
    Dim lblCompanyName As Label = CType(gvrRow.FindControl("lblCompanyName"), Label)
     
    lblCompanyGroupName.Text = lstGroupName.SelectedItem.Text
    lblCompanyName.Text = IFUNDManager.GetGroupCompanyName(txtSystemCode.Value, lstGroupName.SelectedItem.Value) 
    SaveUserCompany(False)
  End Sub


#End Region

#Region "Restricted Objects"

 

  Private Sub CheckRestriction_BrowseMode_AddNewButton()

    If (UserManager.GetIsRestrictedAccess("IFUH005", True)) Then
      btnAddNew.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("IFUH003", True)) Then
      gvwData.Visible = False
    End If

  End Sub

#End Region

  End Class
