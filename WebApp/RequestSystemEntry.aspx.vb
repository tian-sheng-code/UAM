Imports System.Collections.Generic
Partial Class RequestSystemEntry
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
      If Not IsPostBack Then

        '--- Set Language
        lblEmployeeName.Text = Resources.Caption.EmployeeName
        lblEmployeeID.Text = Resources.Caption.EmployeeID
        lblApplication.Text = Resources.Caption.Application
        lblShowSystemRequestTitle.Text = Resources.Caption.Confirmation
        litShowSystemRequest.Text = Resources.Message.ShowSystemRequest
        litRoleConfirmation.Text = Resources.Message.RoleConfirmation

        btnSaveRequestSystem.Text = Resources.Caption.ButtonSetupAccessRights
        btnCloseRequestSystem.Text = Resources.Caption.ButtonCancel
        btnSearch.Text = Resources.Caption.ButtonSearch
        btnShowSystemRequestOK.Text = Resources.Caption.ButtonOK
        btnShowSystemRequestNo.Text = Resources.Caption.ButtonCancel

        lblPageTitle.Text = Resources.Caption.ScreenRequestSystemEntry
        Page.Title = Resources.Caption.ScreenRequestSystemEntry

        gvwServer.Columns(0).HeaderText = Resources.Caption.AppName
        gvwServer.Columns(1).HeaderText = Resources.Caption.Action

      End If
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
    LockingManager.SetEnableDisableMenu(Me.Master, False)
  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    If Not IsPostBack Then


      Dim objMessage As MessageObject = New MessageObject
      Dim objRequester As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, objMessage)
      Dim blnAllowFilter As Boolean = Not UserManager.GetIsRestrictedAccess("EMHD024", True)
      Dim strReportingTo As String = ""
      Dim strHOD As String = ""
      If objRequester IsNot Nothing Then 'And Not blnAllowFilter Then

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
        If objEmployee IsNot Nothing Then
          If objEmployee.PositionType_Code = "HOD" Then
            strHOD = GeneralManager.GetCurrentUserID
          Else
            strReportingTo = GeneralManager.GetCurrentUserID
          End If
        Else
          strReportingTo = GeneralManager.GetCurrentUserID
        End If


      End If
      Dim lstEmployeeList As List(Of Employee) = New List(Of Employee)
      lstEmployeeList = EmployeeManager.GetEmployees("", "", "", "", "A", strReportingTo, strHOD, "", "", objMessage, "")
      lstEmployee.DataSource = lstEmployeeList
      lstEmployee.DataValueField = "Employee_ID"
      lstEmployee.DataTextField = "Employee_Name"
      lstEmployee.DataBind()

      If Request.QueryString("eid") <> "" Then
        lstEmployee.SelectedValue = Request.QueryString("eid")
        lstEmployee_OnSelectedIndexChanged(Nothing, Nothing)
      End If

      If txtEmployeeID.Text = "" Then pnlApplication.Visible = False
    End If
  End Sub



#End Region

#Region "Button Action"


  Protected Sub btnCreateRequestSystem_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim objMessage As MessageObject = New MessageObject
    Dim objServer As SystemAccess = SystemAccessManager.GetServer(lstApplication.SelectedValue, objMessage)
    If objServer.Navigate_Url = "ICTSUserBrowse.aspx" Or objServer.Navigate_Url = "HDPUserBrowse.aspx" Then
      lstuserType.Visible = True
      litRoleConfirmation.Visible = True
    Else
      lstuserType.Visible = False
      litRoleConfirmation.Visible = False
    End If
    mpeShowSystemRequest.Show()
  End Sub

  Protected Sub btnShowSystemRequestOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim objMessage As MessageObject = New MessageObject
    Dim objServer As SystemAccess = SystemAccessManager.GetServer(lstApplication.SelectedValue, objMessage)
    Dim strUserID As String = txtSelectedUserID.Value
    Dim strResult As String = SystemAccessManager.GetUserLoginExists(txtSelectedUserID.Value, "", objServer)
    If strResult = Resources.Caption.Failed Then
      objServer.Access_TableName = objServer.Access_TableName & GeneralManager.GetTemporaryTable
      strResult = SystemAccessManager.GetUserLoginExists(txtSelectedUserID.Value, "", objServer)
    End If
    If strResult = Resources.Caption.OK Then
      Dim lstAccess As List(Of SystemAccess) = SystemAccessManager.GetSystemAccessS(txtSelectedUserID.Value, objMessage, "")
      For Each objAccess In lstAccess
        If objAccess.System_Code = lstApplication.SelectedValue Then
          strUserID = objAccess.User_ID_Value
        End If
      Next

      If (objServer.Navigate_Url = "ICTSUserBrowse.aspx" Or objServer.Navigate_Url = "HDPUserBrowse.aspx") And lstUserType.SelectedValue = "Technician" Then
        Response.Redirect(objServer.Navigate_Url.Replace("Browse", "Entry").Replace("User", "Technician") & "?t=" & lstApplication.SelectedValue & "&id=" & strUserID & "&sourceTable=" & IIf(objServer.Access_TableName.Contains(GeneralManager.GetTemporaryTable), GeneralManager.GetTemporaryTable, "") & "&type=O")
      Else
        Response.Redirect(objServer.Navigate_Url.Replace("Browse", "Entry") & "?t=" & lstApplication.SelectedValue & "&id=" & strUserID & "&sourceTable=" & IIf(objServer.Access_TableName.Contains(GeneralManager.GetTemporaryTable), GeneralManager.GetTemporaryTable, "") & "&type=O")
      End If
    Else
      If (objServer.Navigate_Url = "ICTSUserBrowse.aspx" Or objServer.Navigate_Url = "HDPUserBrowse.aspx") And lstUserType.SelectedValue = "Technician" Then
        Response.Redirect(objServer.Navigate_Url.Replace("Browse", "Entry").Replace("User", "Technician") & "?t=" & lstApplication.SelectedValue & "&eid=" & txtSelectedUserID.Value & "&type=N")
      Else
        Response.Redirect(objServer.Navigate_Url.Replace("Browse", "Entry") & "?t=" & lstApplication.SelectedValue & "&eid=" & txtSelectedUserID.Value & "&type=N")
      End If
    End If

    
  End Sub
  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    txtSelectedUserID_OnValueChanged()
  End Sub

  Protected Sub btnCloseRequestItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("ApprovalList.aspx?StatusType=P")
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub CheckDuplicateAccount(ByVal rStrSystemCode As String, ByRef rLnkAddNew As LinkButton)
    Dim blnExists As Boolean = False
    Dim objMessage As MessageObject = New MessageObject
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rStrSystemCode, objMessage)
    Dim strResult As String = ""
    strResult = SystemAccessManager.GetUserLoginExists(Request.QueryString("eid"), "0", objSystemAccess)
    If strResult = Resources.Caption.OK Then
      blnExists = True
    ElseIf strResult = Resources.Caption.Failed Then
      objSystemAccess.Access_TableName = objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
      strResult = SystemAccessManager.GetUserLoginExists(Request.QueryString("eid"), "0", objSystemAccess)
      If strResult = Resources.Caption.OK Then blnExists = True
    End If

    If blnExists = True Then rLnkAddNew.Visible = False
  End Sub

#End Region


#Region "Other Events"

  Protected Sub txtSelectedUserID_OnValueChanged()

    Dim objMessage As MessageObject = New MessageObject

    txtEmployeeID.Text = txtSelectedUserID.Value
    Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
    Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")

    txtOrgStruct.Value = objEmployee.OrgStruct_Code + objEmployee.Department_Code

    txtEmployeeName.Text = objEmployee.Employee_Name

    lstApplication.DataBind()
    gvwServer.DataBind()
    pnlApplication.Visible = True

    If txtSelectedUserID.Value <> lstEmployee.SelectedValue Then
      lstEmployee.SelectedValue = txtSelectedUserID.Value
    End If
  End Sub

  Protected Sub lstEmployee_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    If txtSelectedUserID.Value <> lstEmployee.SelectedValue Then
      txtSelectedUserID.Value = lstEmployee.SelectedValue
      txtSelectedUserID_OnValueChanged()
    End If

  End Sub

  Protected Sub lstEmployee_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstEmployee.Items.Count > 0 Then
      If (lstEmployee.Items(0).Value <> "") Then
        Call GeneralManager.AddBlankDropDown(lstEmployee, "")
      End If
    Else
      Call GeneralManager.AddBlankDropDown(lstEmployee, "")
    End If
 

  End Sub

  Protected Sub gvwServer_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwServer.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then

      Dim btnAddNew As LinkButton = CType(e.Row.Cells(0).FindControl("btnAddNew"), LinkButton)
      Dim btnAddNewTechnician As LinkButton = CType(e.Row.Cells(0).FindControl("btnAddNewTechnician"), LinkButton)
      Dim btnModify As LinkButton = CType(e.Row.Cells(0).FindControl("btnModify"), LinkButton)
      Dim btnModifyTechnician As LinkButton = CType(e.Row.Cells(0).FindControl("btnModifyTechnician"), LinkButton)

      Dim strPageType As String = ""
      Dim lnkSystemDesc As HyperLink = CType(e.Row.Cells(0).FindControl("lnkSystemDesc"), HyperLink)
      Dim txtSystemCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtSystemCode"), HiddenField)
      Dim txtNavigateUrl As HiddenField = CType(e.Row.Cells(1).FindControl("txtNavigateUrl"), HiddenField)
      Dim txtUserIDValue As HiddenField = CType(e.Row.Cells(0).FindControl("txtUserIDValue"), HiddenField)
      Dim txtUserType As HiddenField = CType(e.Row.Cells(0).FindControl("txtUserType"), HiddenField)
      Dim txtApprover1By As HiddenField = CType(e.Row.Cells(0).FindControl("txtApprover1By"), HiddenField)
      Dim txtApprover2By As HiddenField = CType(e.Row.Cells(0).FindControl("txtApprover2By"), HiddenField)
      Dim txtAccessTableName As HiddenField = CType(e.Row.Cells(0).FindControl("txtAccessTableName"), HiddenField)
      Dim objMessage As MessageObject = New MessageObject
      Dim objServer As SystemAccess = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)
      strPageType = "R"
      Dim intUserID As Integer = 0
      Dim strResult As String = ""
      Dim strTemp As String = ""
      Dim objHDPUser As HDP = Nothing

      btnAddNew.Text = Resources.Caption.ButtonNewAccess
      btnAddNewTechnician.Text = Resources.Caption.ButtonNewAdmin
      btnModify.Text = Resources.Caption.ButtonModifyAccess
      btnModifyTechnician.Text = Resources.Caption.ButtonModifyAdmin

      If strResult = "" Then
        objServer.Access_TableName = objServer.Access_TableName + GeneralManager.GetTemporaryTable
        strResult = SystemAccessManager.GetUserLoginExists(txtEmployeeID.Text, "T", objServer)
      End If

      'If txtUserIDValue.Value <> "" Then
      If strResult = "" Or strResult = "FAILED" Then
        objServer.Access_TableName = objServer.Access_TableName.Replace(GeneralManager.GetTemporaryTable, "")
        strResult = SystemAccessManager.GetUserLoginExists(txtEmployeeID.Text, "T", objServer)
        'strResult = Resources.Caption.OK
      End If
      'lnkSystemDesc.Text = lnkSystemDesc.Text & " " & strResult
      If txtNavigateUrl.Value <> "" Then
        'lnkSystemDesc.PostBackUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value 
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then

          'normal user
          objHDPUser = Nothing
          objHDPUser = HDPManager.GetUser(txtSystemCode.Value, GeneralManager.GetTemporaryTable, txtEmployeeID.Text, objMessage)
          strTemp = GeneralManager.GetTemporaryTable
          If objHDPUser.User_ID = "0" Then
            objHDPUser = HDPManager.GetUser(txtSystemCode.Value, "", txtEmployeeID.Text, objMessage)
            strTemp = ""
          End If
          If objHDPUser Is Nothing Then objHDPUser = New HDP()
          btnAddNew.PostBackUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&eid=" & txtEmployeeID.Text
          btnModify.PostBackUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&id=" & objHDPUser.User_ID & "&sourceTable=" & strTemp

          'technician
          objHDPUser = Nothing
          objHDPUser = HDPManager.GetTechnician(txtSystemCode.Value, GeneralManager.GetTemporaryTable, txtEmployeeID.Text, objMessage)
          strTemp = GeneralManager.GetTemporaryTable
          If objHDPUser.User_ID = "0" Then
            objHDPUser = HDPManager.GetTechnician(txtSystemCode.Value, "", txtEmployeeID.Text, objMessage)
            strTemp = ""
          End If
          btnAddNewTechnician.PostBackUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry").Replace("User", "Technician") & "?t=" & txtSystemCode.Value & "&eid=" & txtEmployeeID.Text
          btnModifyTechnician.PostBackUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry").Replace("User", "Technician") & "?t=" & txtSystemCode.Value & "&id=" & objHDPUser.User_ID & "&sourceTable=" & strTemp

        Else
          btnAddNew.PostBackUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&eid=" & txtEmployeeID.Text
          btnModify.PostBackUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&id=" & txtUserIDValue.Value.Trim & "&sourceTable=" & IIf(txtAccessTableName.Value.Contains(GeneralManager.GetTemporaryTable) = True, GeneralManager.GetTemporaryTable, "")
        End If
      Else
        'lnkSystemDesc.PostBackUrl = ""

      End If


      lnkSystemDesc.NavigateUrl = ""
      btnAddNew.PostBackUrl = btnAddNew.PostBackUrl & "&type=" & strPageType
      btnModify.PostBackUrl = btnModify.PostBackUrl & "&type=" & strPageType
      If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
        btnAddNewTechnician.PostBackUrl = btnAddNewTechnician.PostBackUrl & "&type=" & strPageType
        btnModifyTechnician.PostBackUrl = btnModifyTechnician.PostBackUrl & "&type=" & strPageType
      End If
      If strResult <> GeneralManager.GetGlobalResourceObject("Caption", "OK", GeneralManager.GetENLanguage) And strResult <> GeneralManager.GetGlobalResourceObject("Caption", "Inactive", GeneralManager.GetENLanguage) Then
        btnAddNew.Visible = True
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then btnAddNewTechnician.Visible = True
        btnModify.Visible = False
        btnModifyTechnician.Visible = False

        'If user is already exist, hide the link
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") = True And lnkSystemDesc.Text.Contains("Travel") = True Then
          intUserID = HDPManager.GetTechnicianIDByEmployeeID(txtSystemCode.Value, txtEmployeeID.Text, objMessage)
          If intUserID = 0 Then
            btnAddNewTechnician.Visible = True
          Else
            btnAddNewTechnician.Visible = False
          End If
          intUserID = HDPManager.GetUserIDByEmployeeID(txtSystemCode.Value, txtEmployeeID.Text, objMessage)
          If intUserID = 0 Then
            btnAddNew.Visible = True
          Else
            btnAddNew.Visible = False
          End If
        Else
          CheckDuplicateAccount(txtSystemCode.Value, btnAddNew)
          If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
            CheckDuplicateAccount(txtSystemCode.Value, btnAddNewTechnician)
          End If

        End If
      Else

        btnAddNew.Visible = False
        btnAddNewTechnician.Visible = False
        btnModify.Visible = True
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
          intUserID = HDPManager.GetUserIDByEmployeeID(txtSystemCode.Value, txtEmployeeID.Text, objMessage)
          If intUserID = 0 Then
            btnModify.Visible = False
            btnAddNew.Visible = True
          Else
            btnModify.Visible = True
            btnModify.PostBackUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&id=" & intUserID & "&sourceTable=" & IIf(txtAccessTableName.Value.Contains(GeneralManager.GetTemporaryTable) = True, GeneralManager.GetTemporaryTable, "") & "&type=" & strPageType
          End If
          intUserID = HDPManager.GetTechnicianIDByEmployeeID(txtSystemCode.Value, txtEmployeeID.Text, objMessage)
          If intUserID = 0 Then
            btnModifyTechnician.Visible = False
            btnAddNewTechnician.Visible = True
          Else
            btnModifyTechnician.Visible = True
            If btnModify.Visible = True Then
              btnModifyTechnician.Text = "Modify Admin"
            End If
          End If
        ElseIf txtNavigateUrl.Value.Contains("RCSUserBrowse.aspx") Then
          intUserID = RCSManager.GetUserIDByEmployeeID(txtSystemCode.Value, txtEmployeeID.Text, objMessage)
          If intUserID = 0 Then
            btnModify.Visible = False
          Else
            btnModify.Visible = True
            btnModify.PostBackUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&id=" & intUserID & "&sourceTable=" & IIf(txtAccessTableName.Value.Contains(GeneralManager.GetTemporaryTable) = True, GeneralManager.GetTemporaryTable, "") & "&type=" & strPageType
          End If


        End If

        If strResult = Resources.Caption.Inactive Then

          btnModify.Text = Resources.Caption.ButtonReactivate
          btnModify.PostBackUrl = btnModify.PostBackUrl & "&req=R"

        End If
      End If






    End If
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("RESE001", False)

  End Sub

#End Region
End Class
