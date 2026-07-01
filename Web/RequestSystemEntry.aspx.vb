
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
            Dim objAllModule As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
            Dim objRequester As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, objMessage)
            Dim blnAllowFilter As Boolean = Not UserManager.GetIsRestrictedAccess("EMHD024", True)
            Dim strReportingTo As String = ""
            Dim strHOD As String = ""
            If objAllModule IsNot Nothing Then
            Else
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

            End If
            Dim lstEmployeeList As List(Of Employee) = New List(Of Employee)
            lstEmployeeList = EmployeeManager.GetEmployeesExceptPendingExitClearance("", "", "", "", "A", strReportingTo, strHOD, "", "", objMessage, True, "")
            lstEmployee.DataSource = lstEmployeeList
            lstEmployee.DataValueField = "Employee_ID"
            lstEmployee.DataTextField = "Employee_Name"
            lstEmployee.DataBind()

            If Request.QueryString("eid") <> "" Then
                lstEmployee.SelectedValue = Request.QueryString("eid")
                lstEmployee_OnSelectedIndexChanged(Nothing, Nothing)
            End If

            If txtEmployeeID.Text = "" Then pnlApplication.Visible = False

            gppUser.TargetControlID = txtSelectedUserID.ClientID
        End If
    End Sub



#End Region

#Region "Button Action"

    Protected Sub btnNavigate_Click(ByVal sender As Object, ByVal e As System.EventArgs)


        Dim btn As LinkButton = CType(sender, LinkButton)
        Dim row As GridViewRow = CType(btn.Parent.Parent, GridViewRow)
        Dim objMessage As MessageObject = New MessageObject
        Dim PostBackUrl = ""
        Dim objHDPUser As HDP = Nothing
        Dim blnTechnician As Boolean = False
        Dim blnNewRequest As Boolean = True
        Dim strTemp As String = ""

        Dim txtSystemCode As HiddenField = CType(row.Cells(0).FindControl("txtSystemCode"), HiddenField)
        Dim lnkSystemDesc As HyperLink = CType(row.Cells(0).FindControl("lnkSystemDesc"), HyperLink)
        Dim txtNavigateUrl As HiddenField = CType(row.Cells(1).FindControl("txtNavigateUrl"), HiddenField)
        Dim txtRequestStatus As HiddenField = CType(row.Cells(0).FindControl("txtRequestStatus"), HiddenField)

        If txtSystemCode.Value <> "" Then


            Dim objServer As SystemAccess = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)

            If SystemAccessManager.TestDatabaseConnection(objServer) = Resources.Caption.Failed Then
                ShowPopupMessage("Connection to system [" & lnkSystemDesc.Text & "] is down.", "I")
                Return
            ElseIf IsAppOwnerExist(objServer) = False Then

                ShowPopupMessage($"System Access Request for {objServer.System_Description} cannot be processed as the application owner has not been assigned yet.", "I")
                Return

            Else

                If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then

                    objServer.Access_TableName = objServer.Access_TableName

                    If (btn.Text.ToUpper().Contains("ADMIN")) Then
                        'technician
                        objHDPUser = HDPManager.GetTechnician(txtSystemCode.Value, GeneralManager.GetTemporaryTable, txtEmployeeID.Text, objMessage)

                        If (objHDPUser Is Nothing) Then
                            ShowPopupMessage("Connection to system [" & lnkSystemDesc.Text & "] is down.", "I")
                            Return
                        End If

                        If objHDPUser.User_ID Is Nothing Or objHDPUser.User_ID = "0" Then
                            objHDPUser = HDPManager.GetTechnician(txtSystemCode.Value, "", txtEmployeeID.Text, objMessage)
                            If Not (objHDPUser.User_ID Is Nothing) Or objHDPUser.User_ID <> "0" Then
                                objServer.Access_TableName = objServer.Access_TableName.Replace(GeneralManager.GetTemporaryTable, "")
                            End If
                        Else
                            objServer.Access_TableName = objServer.Access_TableName + GeneralManager.GetTemporaryTable
                        End If



                    Else
                        'normal user
                        objHDPUser = HDPManager.GetUser(txtSystemCode.Value, GeneralManager.GetTemporaryTable, txtEmployeeID.Text, objMessage)

                        If (objHDPUser Is Nothing) Then
                            ShowPopupMessage("Connection to system [" & lnkSystemDesc.Text & "] is down.", "I")
                            Return
                        End If

                        If objHDPUser.User_ID Is Nothing Or objHDPUser.User_ID = "0" Then
                            objHDPUser = HDPManager.GetUser(txtSystemCode.Value, "", txtEmployeeID.Text, objMessage)
                            If Not (objHDPUser.User_ID Is Nothing) Or objHDPUser.User_ID <> "0" Then
                                objServer.Access_TableName = objServer.Access_TableName.Replace(GeneralManager.GetTemporaryTable, "")
                            End If
                        Else
                            objServer.Access_TableName = objServer.Access_TableName + GeneralManager.GetTemporaryTable
                        End If

                    End If

                    If objHDPUser.User_ID Is Nothing Or objHDPUser.User_ID = "0" Then
                        blnNewRequest = True
                    Else
                        objServer.User_ID_Value = objHDPUser.User_ID
                        blnNewRequest = False
                    End If

                Else

                    Dim tempTable As String = GeneralManager.GetTemporaryTable
                    Dim empId As String = txtEmployeeID.Text

                    ' Try temp table first
                    objServer = SystemAccessDB.AssignUserID_ByEmpId(objServer, tempTable, empId, "")

                    Dim foundInTemp As Boolean = String.IsNullOrEmpty(objServer.Conn_Status) AndAlso objServer.User_ID_Value <> "0"
                    If foundInTemp Then
                        ' Found in temp table
                        objServer.Access_TableName &= tempTable
                        blnNewRequest = False
                    Else
                        ' Reset and try main table
                        objServer.Conn_Status = ""
                        objServer.User_ID_Value = ""

                        objServer = SystemAccessDB.AssignUserID_ByEmpId(objServer, "", empId, "")

                        Dim foundInMain As Boolean = String.IsNullOrEmpty(objServer.Conn_Status) AndAlso objServer.User_ID_Value <> "0"
                        If foundInMain Then
                            ' Found in main table
                            objServer.Access_TableName =
                            objServer.Access_TableName.Replace(tempTable, "")
                            blnNewRequest = False
                        Else
                            ' New request
                            blnNewRequest = True
                        End If
                    End If

                End If

                Dim userID = txtEmployeeID.Text
                If (blnNewRequest) Then
                    PostBackUrl = txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&eid=" & userID
                Else

                    If txtNavigateUrl.Value.Contains("SharePointUser") Or txtNavigateUrl.Value.Contains("RCSUser") Then
                        userID = objServer.User_ID_Value.Trim
                    ElseIf txtNavigateUrl.Value.Contains("ExternalUser") Then
                        Select Case objServer.UserID_Format
                            Case 1
                                userID = txtEmployeeID.Text

                            Case Else
                                userID = objServer.User_ID_Value.Trim
                        End Select
                    ElseIf txtNavigateUrl.Value.Contains("HDPUser") AndAlso btn.Text.ToUpper().Contains("ADMIN") Then
                        userID = objServer.User_ID_Value.Trim
                    End If

                    PostBackUrl = txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&id=" & userID & "&sourceTable=" & IIf(objServer.Access_TableName.Contains(GeneralManager.GetTemporaryTable) = True, GeneralManager.GetTemporaryTable, "")

                    If (txtRequestStatus.Value = "I") Then
                        If Not (String.IsNullOrEmpty(objServer.EMS_Api_URL)) AndAlso Not txtNavigateUrl.Value.Contains("RCSUser") Then
                            'for e1user and eir only
                            PostBackUrl = txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&eid=" & txtEmployeeID.Text & "&req=R"
                        End If
                    End If

                End If

            End If

            If (btn.Text.ToUpper().Contains("ADMIN")) Then
                PostBackUrl = PostBackUrl.Replace("User", "Technician")
            End If

            Dim strPageType As String = "R"
            PostBackUrl = PostBackUrl & "&type=" & strPageType

            Response.Redirect(PostBackUrl)
        Else
            ShowPopupMessage("Current system is not available for request", "I")
            Return
        End If



    End Sub


    Protected Sub btnCreateRequestSystem_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim objMessage As MessageObject = New MessageObject
        Dim objServer As SystemAccess = SystemAccessManager.GetServer(lstApplication.SelectedValue, objMessage)
        If objServer.Navigate_Url = "ICTSUserBrowse.aspx" Or objServer.Navigate_Url = "HDPUserBrowse.aspx" Then
            lstUserType.Visible = True
            litRoleConfirmation.Visible = True
        Else
            lstUserType.Visible = False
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

    Private Function IsAppOwnerExist(objServer As SystemAccess) As Boolean

        If objServer.Approver1_By Is Nothing Or objServer.Approver1_By = String.Empty Then
            Return False
        End If

        Dim blnExists As Boolean = False

        Dim dsApproverList As DataSet = ApprovalManager.GetUserList("APPROVER")

        If dsApproverList IsNot Nothing AndAlso dsApproverList.Tables.Count > 0 Then
            Dim dtApproverList As DataTable = dsApproverList.Tables(0)

            If dtApproverList.Rows.Cast(Of DataRow)().Any(Function(row) String.Equals(row("User_ID").ToString(), objServer.Approver1_By, StringComparison.OrdinalIgnoreCase)) Then
                blnExists = True
            End If

            If Not blnExists AndAlso objServer.Approver2_By IsNot Nothing AndAlso objServer.Approver2_By <> String.Empty Then
                If dtApproverList.Rows.Cast(Of DataRow)().Any(Function(row) String.Equals(row("User_ID").ToString(), objServer.Approver2_By, StringComparison.OrdinalIgnoreCase)) Then
                    blnExists = True
                End If
            End If
        End If

        Return blnExists
    End Function


#End Region


#Region "Other Events"

    Protected Sub txtSelectedUserID_OnValueChanged()

        Dim objMessage As MessageObject = New MessageObject

        If Not (String.IsNullOrEmpty(txtSelectedUserID.Value)) Then
            txtEmployeeID.Text = txtSelectedUserID.Value
            Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
            Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")

            txtOrgStruct.Value = objEmployee.OrgStruct_Code + objEmployee.Department_Code

            txtEmployeeName.Text = objEmployee.Employee_Name

            If objEmployee.TransferHistory IsNot Nothing Then
                pnlApplication.Visible = False
                ShowPopupMessage("The selected employee is currently in the process of transferring departments. System requests are not allowed due to this ongoing transfer process.", "I")
            ElseIf objEmployee.Status = GeneralManager.GetStatusInactive Or objEmployee.Status = GeneralManager.GetStatusPending Then
                pnlApplication.Visible = False
                ShowPopupMessage("System requests are not allowed due to the selected employee is not in Active status.", "I")
            Else
                'lstApplication.DataBind()
                gvwServer.DataBind()
                pnlApplication.Visible = True
            End If



            If txtSelectedUserID.Value <> lstEmployee.SelectedValue Then
                lstEmployee.SelectedValue = txtSelectedUserID.Value
            End If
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

      Dim txtSystemCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtSystemCode"), HiddenField)
      Dim txtNavigateUrl As HiddenField = CType(e.Row.Cells(1).FindControl("txtNavigateUrl"), HiddenField)
      Dim txtRequestStatus As HiddenField = CType(e.Row.Cells(0).FindControl("txtRequestStatus"), HiddenField)
      Dim objMessage As MessageObject = New MessageObject

      Dim objHDPUser As HDP = Nothing
      Dim blnTechnician As Boolean = False

      btnAddNew.Text = Resources.Caption.ButtonNewAccess
      btnAddNewTechnician.Text = Resources.Caption.ButtonNewAdmin + " Access"
      btnModify.Text = Resources.Caption.ButtonModifyAccess
      btnModifyTechnician.Text = Resources.Caption.ButtonModifyAdmin + " Access"

      btnAddNewTechnician.Visible = False
      btnModifyTechnician.Visible = False
      btnAddNew.Visible = False
      btnModify.Visible = False

      If txtNavigateUrl.Value <> "" Then
        If txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
          btnAddNewTechnician.Visible = True
          btnModifyTechnician.Visible = False
          btnAddNew.Visible = True
          btnModify.Visible = False

          btnAddNewTechnician.Text = "Admin Access"
          btnAddNew.Text = "User Access"
          ''normal user
          objHDPUser = Nothing
          objHDPUser = HDPManager.GetUser(txtSystemCode.Value, GeneralManager.GetTemporaryTable, txtEmployeeID.Text, objMessage)

          If objHDPUser IsNot Nothing AndAlso objHDPUser.User_ID = "0" Then
            objHDPUser = HDPManager.GetUser(txtSystemCode.Value, "", txtEmployeeID.Text, objMessage)
          End If

          If objHDPUser IsNot Nothing AndAlso (objHDPUser.User_ID Is Nothing Or objHDPUser.User_ID = "0") Then
            btnAddNew.Visible = True
            btnModify.Visible = False
          Else
            btnAddNew.Visible = False
            btnModify.Visible = True
            btnModify.Text = "Modify User Access"
          End If

          'technician
          objHDPUser = Nothing
          objHDPUser = HDPManager.GetTechnician(txtSystemCode.Value, GeneralManager.GetTemporaryTable, txtEmployeeID.Text, objMessage)

          If objHDPUser IsNot Nothing AndAlso objHDPUser.User_ID = "0" Then
            objHDPUser = HDPManager.GetTechnician(txtSystemCode.Value, "", txtEmployeeID.Text, objMessage)
            If objHDPUser.User_ID <> "0" Then blnTechnician = True
          End If

          If objHDPUser IsNot Nothing AndAlso (objHDPUser.User_ID Is Nothing Or objHDPUser.User_ID = "0") Then
            btnAddNewTechnician.Visible = True
            btnModifyTechnician.Visible = False
          Else
            btnAddNewTechnician.Visible = False
            btnModifyTechnician.Visible = True
          End If

          Select Case txtRequestStatus.Value

            Case "P", "V"
              'only show 1 button when approval in progress
              btnAddNew.Text = btnAddNew.Text.Replace("New", "Pending Approval")
              btnAddNew.Enabled = False
              btnAddNew.Visible = True

              btnAddNewTechnician.Visible = False
              btnModifyTechnician.Visible = False
              btnModify.Visible = False

            Case "E"
              'only show 1 button when approval in progress
              btnAddNew.Text = btnAddNew.Text.Replace("New", "Pending Activation")
              btnAddNew.Enabled = False
              btnAddNew.Visible = True

              btnAddNewTechnician.Visible = False
              btnModifyTechnician.Visible = False
              btnModify.Visible = False

            Case "I"

              btnAddNewTechnician.Text = btnAddNewTechnician.Text.Replace("New", Resources.Caption.ButtonReactivate)
              btnModifyTechnician.Text = btnModifyTechnician.Text.Replace("Modify", Resources.Caption.ButtonReactivate)
              btnAddNew.Text = btnAddNew.Text.Replace("New", Resources.Caption.ButtonReactivate)
              btnModify.Text = btnModify.Text.Replace("Modify", Resources.Caption.ButtonReactivate)

            Case Else

          End Select

        Else

          Select Case txtRequestStatus.Value
            Case "A", "N", "R"
              btnModify.Visible = True
            Case "P", "V"
              btnModify.Visible = True
              btnModify.Enabled = False
              btnModify.Text = "Pending Approval"
            Case "E"
              btnModify.Visible = True
              btnModify.Enabled = False
              btnModify.Text = "Pending Activation"
            Case "I"
              btnModify.Visible = True
              btnModify.Text = Resources.Caption.ButtonReactivate
            Case Else
              btnAddNew.Visible = True
          End Select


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
