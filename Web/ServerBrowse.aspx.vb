
Partial Class ServerBrowse

    Inherits BasePage

    Dim isEditMode As Boolean = False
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
                lblSearchSystemDesc.Text = Resources.Caption.SystemDesc
                lblSearchDatabase.Text = Resources.Caption.Database
                lblSearchServer.Text = Resources.Caption.Server
                lblSearchStatus.Text = Resources.Caption.Status

                lblSearchPanel.Text = Resources.Caption.SearchPanel
                btnSearchServer.Text = Resources.Caption.ButtonSearch
                btnAddNewServer.Text = Resources.Caption.ButtonAddNew
                btnUpdateConnStatus.Text = Resources.Caption.ButtonUpdateConnStatus
                lblPageTitle.Text = Resources.Caption.ScreenServerSetup
                Page.Title = Resources.Caption.ScreenServerSetup

                gvwServer.Columns(2).HeaderText = Resources.Caption.SystemDesc
                gvwServer.Columns(3).HeaderText = Resources.Caption.CompanyName
                gvwServer.Columns(4).HeaderText = Resources.Caption.Server
                gvwServer.Columns(5).HeaderText = Resources.Caption.Database
                gvwServer.Columns(6).HeaderText = Resources.Caption.ConnUserID
                gvwServer.Columns(7).HeaderText = Resources.Caption.ConnPassword
                gvwServer.Columns(8).HeaderText = Resources.Caption.TableName
                gvwServer.Columns(9).HeaderText = Resources.Caption.UserIDField
                gvwServer.Columns(10).HeaderText = Resources.Caption.StatusField
                gvwServer.Columns(11).HeaderText = Resources.Caption.StatusInactiveValue
                gvwServer.Columns(12).HeaderText = Resources.Caption.Remarks
                gvwServer.Columns(13).HeaderText = Resources.Caption.NavigateUrl
                gvwServer.Columns(14).HeaderText = Resources.Caption.UserIDFormat
                gvwServer.Columns(15).HeaderText = Resources.Caption.PasswordType
                gvwServer.Columns(16).HeaderText = Resources.Caption.Status
                gvwServer.Columns(17).HeaderText = Resources.Caption.ApprovalCondition
                gvwServer.Columns(18).HeaderText = Resources.Caption.Approver1
                gvwServer.Columns(19).HeaderText = Resources.Caption.Approver2
                gvwServer.Columns(1).HeaderText = Resources.Caption.ConnStatus
                gvwServer.EmptyDataText = Resources.Message.GridNoRecord

                'lblSystemDescTitle.Text = Resources.Caption.SystemDesc
                'lblSystemCompanyTitle.Text = Resources.Caption.CompanyName
                'lblConnServerTitle.Text = Resources.Caption.Server
                'lblConnDatabaseTitle.Text = Resources.Caption.Database
                'lblConnUserIDTitle.Text = Resources.Caption.ConnUserID
                'lblConnPasswordTitle.Text = Resources.Caption.ConnPassword
                'lblAccessTableNameTitle.Text = Resources.Caption.TableName
                'lblAccessUserIDFieldTitle.Text = Resources.Caption.UserIDField
                'lblAccessStatusFieldTitle.Text = Resources.Caption.StatusField
                'lblAccessStatusInactiveValueTitle.Text = Resources.Caption.StatusInactiveValue
                'lblRemarkTitle.Text = Resources.Caption.Remarks
                'lblStatusTitle.Text = Resources.Caption.Status
                'lblConditionTitle.Text = Resources.Caption.ApprovalCondition
                'lblApprover1Title.Text = Resources.Caption.Approver1
                'lblApprover2Title.Text = Resources.Caption.Approver2
                'lblUserIDFormatTitle.Text = Resources.Caption.UserIDFormat

            End If
        End If

    End Sub

    Private Sub SetBrowserCompatibility()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures all objects are properly set nicely on browsers.          ---
        '-----------------------------------------------------------------------------------------

        'If (GeneralManager.CheckBrowser(Request.Browser) = "IE") Then
        '    '--- Put special treatment for IE here
        '    txtSystemDescNew.Width = 100
        '    txtSystemCompanyNew.Width = 72
        '    txtConnServerNew.Width = 90
        '    txtConnDatabaseNew.Width = 82
        '    txtConnUserIDNew.Width = 80
        '    txtConnPasswordNew.Width = 77
        '    txtAccessTableNameNew.Width = 70
        '    txtAccessUserIDFieldNew.Width = 72
        '    txtAccessStatusFieldNew.Width = 70
        '    txtAccessStatusInactiveValueNew.Width = 62
        '    txtRemarkNew.Width = 100
        '    txtNavigateUrlNew.Width = 122
        '    lstStatusNew.Width = 70
        '    lstConditionNew.Width = 94
        '    lstApprover1New.Width = 105
        '    lstApprover2New.Width = 105
        'Else
        '    '--- Put special treatment for Non-IE here
        '    txtSystemDescNew.Width = 103
        '    txtSystemCompanyNew.Width = 72
        '    txtConnServerNew.Width = 93
        '    txtConnDatabaseNew.Width = 82
        '    txtConnUserIDNew.Width = 83
        '    txtConnPasswordNew.Width = 77
        '    txtAccessTableNameNew.Width = 73
        '    txtAccessUserIDFieldNew.Width = 72
        '    txtAccessStatusFieldNew.Width = 73
        '    txtAccessStatusInactiveValueNew.Width = 62
        '    txtRemarkNew.Width = 103
        '    txtNavigateUrlNew.Width = 122
        '    lstStatusNew.Width = 73
        '    lstConditionNew.Width = 94
        '    lstApprover1New.Width = 105
        '    lstApprover2New.Width = 105
        'End If

    End Sub

    Private Sub SetAuthorization()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures enablement of objects are set properly.                   ---
        '-----------------------------------------------------------------------------------------

        Call CheckRestriction_BrowseMode_Screen()
        Call CheckRestriction_BrowseMode_AddNewSystemButton()
        Call CheckRestriction_BrowseMode_EditServerButton()
        Call CheckRestriction_BrowseMode_AddUpdateConnStatusButton()

    End Sub

    Private Sub ExecutePageLoad()

        '-----------------------------------------------------------------------------------------
        '---  1. Codes to be executed after page load.                                         ---
        '-----------------------------------------------------------------------------------------

    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnSearchServer_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        gvwServer.DataBind()
    End Sub

    Protected Sub btnMultiEdit_Click()
        isEditMode = True
        gvwServer.DataBind()
        For i As Integer = 0 To gvwServer.Columns.Count - 1
            gvwServer.Columns(i).SortExpression = ""
        Next
    End Sub

    Protected Sub btnMultiCancel_Click()
        isEditMode = False
        gvwServer.DataBind()
    End Sub

    Protected Sub btnMultiUpdate_Click()

        Dim i As Integer = 0

        For i = 0 To gvwServer.Rows.Count - 1
            Dim cvApproverMulti As CustomValidator = CType(gvwServer.Rows(i).Cells(17).FindControl("cvApproverMulti"), CustomValidator)
            Dim cvConditionApproverMulti As CustomValidator = CType(gvwServer.Rows(i).Cells(17).FindControl("cvConditionApproverMulti"), CustomValidator)
            If cvApproverMulti.IsValid = False Or cvConditionApproverMulti.IsValid = False Then
                Exit Sub
            End If
        Next
        Dim intSuccess As Integer = 0
        Dim intFail As Integer = 0

        Dim objSystemAccess As New SystemAccess
        Dim objMessage As MessageObject = Nothing

        For i = 0 To gvwServer.Rows.Count - 1


            Dim txtSystemDesc As TextBox = CType(gvwServer.Rows(i).Cells(2).FindControl("txtSystemDesc"), TextBox)
            Dim txtSystemCode As HiddenField = CType(gvwServer.Rows(i).Cells(2).FindControl("txtSystemCode"), HiddenField)
            Dim txtCompanyCode As HiddenField = CType(gvwServer.Rows(i).Cells(2).FindControl("txtCompanyCode"), HiddenField)
            Dim txtSystemCompany As TextBox = CType(gvwServer.Rows(i).Cells(3).FindControl("txtSystemCompany"), TextBox)
            Dim txtConnServer As TextBox = CType(gvwServer.Rows(i).Cells(4).FindControl("txtConnServer"), TextBox)
            Dim txtConnDatabase As TextBox = CType(gvwServer.Rows(i).Cells(5).FindControl("txtConnDatabase"), TextBox)
            Dim txtConnUserID As TextBox = CType(gvwServer.Rows(i).Cells(6).FindControl("txtConnUserID"), TextBox)
            Dim txtConnPassword As TextBox = CType(gvwServer.Rows(i).Cells(7).FindControl("txtConnPassword"), TextBox)
            Dim txtAccessTableName As TextBox = CType(gvwServer.Rows(i).Cells(8).FindControl("txtAccessTableName"), TextBox)
            Dim txtAccessUserIDField As TextBox = CType(gvwServer.Rows(i).Cells(9).FindControl("txtAccessUserIDField"), TextBox)
            Dim txtAccessStatusField As TextBox = CType(gvwServer.Rows(i).Cells(10).FindControl("txtAccessStatusField"), TextBox)
            Dim txtAccessStatusInactiveValue As TextBox = CType(gvwServer.Rows(i).Cells(11).FindControl("txtAccessStatusInactiveValue"), TextBox)
            Dim txtRemark As TextBox = CType(gvwServer.Rows(i).Cells(12).FindControl("txtRemark"), TextBox)
            Dim txtNavigateUrl As TextBox = CType(gvwServer.Rows(i).Cells(13).FindControl("txtNavigateUrl"), TextBox)
            Dim lstUserIDFormat As DropDownList = CType(gvwServer.Rows(i).Cells(14).FindControl("lstUserIDFormat"), DropDownList)
            Dim lstPasswordType As DropDownList = CType(gvwServer.Rows(i).Cells(15).FindControl("lstPasswordType"), DropDownList)


            Dim lstStatus As DropDownList = CType(gvwServer.Rows(i).Cells(16).FindControl("lstStatus"), DropDownList)
            Dim lstCondition As DropDownList = CType(gvwServer.Rows(i).Cells(17).FindControl("lstCondition"), DropDownList)

            Dim lstApprover1 As DropDownList = CType(gvwServer.Rows(i).Cells(18).FindControl("lstApprover1"), DropDownList)
            Dim lstApprover2 As DropDownList = CType(gvwServer.Rows(i).Cells(19).FindControl("lstApprover2"), DropDownList)

            Dim txtEMSApiTokenURL As TextBox = CType(gvwServer.Rows(i).Cells(20).FindControl("txtEMSApiTokenURL"), TextBox)
            Dim txtEMSApiURL As TextBox = CType(gvwServer.Rows(i).Cells(21).FindControl("txtEMSApiURL"), TextBox)
            Dim txtEMSApiClientId As TextBox = CType(gvwServer.Rows(i).Cells(22).FindControl("txtEMSApiClientId"), TextBox)
            Dim txtEMSApiClientSecret As TextBox = CType(gvwServer.Rows(i).Cells(23).FindControl("txtEMSApiClientSecret"), TextBox)
            Dim txtEMSProjectId As TextBox = CType(gvwServer.Rows(i).Cells(24).FindControl("txtEMSProjectId"), TextBox)
            Dim txtEMSProjectCode As TextBox = CType(gvwServer.Rows(i).Cells(25).FindControl("txtEMSProjectCode"), TextBox)

            objSystemAccess.Action = "UPDATE"
            objSystemAccess.Company_Code = txtCompanyCode.Value
            objSystemAccess.System_Code = txtSystemCode.Value
            objSystemAccess.System_Description = txtSystemDesc.Text
            objSystemAccess.System_CompanyName = txtSystemCompany.Text
            objSystemAccess.Conn_ServerName = txtConnServer.Text
            objSystemAccess.Conn_DatabaseName = txtConnDatabase.Text
            objSystemAccess.Conn_UserId = txtConnUserID.Text
            objSystemAccess.Conn_Password = txtConnPassword.Text
            objSystemAccess.Access_TableName = txtAccessTableName.Text
            objSystemAccess.Access_UserIDField = txtAccessUserIDField.Text
            objSystemAccess.Access_StatusField = txtAccessStatusField.Text
            objSystemAccess.Access_StatusInactiveValue = txtAccessStatusInactiveValue.Text
            objSystemAccess.Navigate_Url = txtNavigateUrl.Text
            objSystemAccess.Remark = txtRemark.Text
            objSystemAccess.UserID_Format = lstUserIDFormat.SelectedValue
            objSystemAccess.Password_Type = lstPasswordType.SelectedValue
            objSystemAccess.Status = lstStatus.SelectedValue
            objSystemAccess.ApprovalCondition_Code = lstCondition.SelectedValue
            objSystemAccess.Approver1_By = lstApprover1.SelectedValue
            objSystemAccess.Approver2_By = lstApprover2.SelectedValue
            If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
                objSystemAccess.Approver1_By = ""
                objSystemAccess.Approver2_By = ""
            ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionOneLevel Then
                objSystemAccess.Approver2_By = ""
            End If

            objSystemAccess.EMS_Api_Token_URL = txtEMSApiTokenURL.Text
            objSystemAccess.EMS_Api_URL = txtEMSApiURL.Text
            objSystemAccess.EMS_Api_Client_Id = txtEMSApiClientId.Text
            objSystemAccess.EMS_Api_Client_Secret = txtEMSApiClientSecret.Text
            objSystemAccess.EMS_Project_Id = txtEMSProjectId.Text
            objSystemAccess.EMS_Project_Code = txtEMSProjectCode.Text


            objMessage = SystemAccessManager.InsertUpdateServer(objSystemAccess)

            If (objMessage.MsgCode = "") Then '--- Check For Error      
                intSuccess = intSuccess + 1
            Else
                intFail = intFail + 1
            End If

        Next

        If (intSuccess > 0) Then '--- Check For Error      
            isEditMode = False
            gvwServer.DataBind()
        Else
            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
        End If

    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim cvApprover As CustomValidator = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(17).FindControl("cvApprover"), CustomValidator)
        Dim cvConditionApprover As CustomValidator = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(17).FindControl("cvConditionApprover"), CustomValidator)
        If cvApprover.IsValid = False Or cvConditionApprover.IsValid = False Then
            Exit Sub
        End If
        Dim g As Integer = 2
        Dim objSystemAccess As New SystemAccess
        Dim objMessage As MessageObject = Nothing

        Dim txtSystemDesc As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(2).FindControl("txtSystemDesc"), TextBox)
        Dim txtSystemCode As HiddenField = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(2).FindControl("txtSystemCode"), HiddenField)
        Dim txtCompanyCode As HiddenField = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(2).FindControl("txtCompanyCode"), HiddenField)
        Dim txtSystemCompany As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(3).FindControl("txtSystemCompany"), TextBox)
        Dim txtConnServer As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(4).FindControl("txtConnServer"), TextBox)
        Dim txtConnDatabase As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(5).FindControl("txtConnDatabase"), TextBox)
        Dim txtConnUserID As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(6).FindControl("txtConnUserID"), TextBox)
        Dim txtConnPassword As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(7).FindControl("txtConnPassword"), TextBox)
        Dim txtAccessTableName As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(8).FindControl("txtAccessTableName"), TextBox)
        Dim txtAccessUserIDField As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(9).FindControl("txtAccessUserIDField"), TextBox)
        Dim txtAccessStatusField As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(10).FindControl("txtAccessStatusField"), TextBox)
        Dim txtAccessStatusInactiveValue As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(11).FindControl("txtAccessStatusInactiveValue"), TextBox)
        Dim txtRemark As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(12).FindControl("txtRemark"), TextBox)
        Dim txtNavigateUrl As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(13).FindControl("txtNavigateUrl"), TextBox)
        Dim lstUserIDFormat As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(14).FindControl("lstUserIDFormat"), DropDownList)
        Dim lstPasswordType As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(15).FindControl("lstPasswordType"), DropDownList)


        Dim lstStatus As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(16).FindControl("lstStatus"), DropDownList)
        Dim lstCondition As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(17).FindControl("lstCondition"), DropDownList)

        Dim lstApprover1 As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(18).FindControl("lstApprover1"), DropDownList)
        Dim lstApprover2 As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(19).FindControl("lstApprover2"), DropDownList)

        Dim txtEMSApiTokenURL As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(20).FindControl("txtEMSApiTokenURL"), TextBox)
        Dim txtEMSApiURL As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(21).FindControl("txtEMSApiURL"), TextBox)
        Dim txtEMSApiClientId As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(22).FindControl("txtEMSApiClientId"), TextBox)
        Dim txtEMSApiClientSecret As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(23).FindControl("txtEMSApiClientSecret"), TextBox)
        Dim txtEMSProjectId As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(24).FindControl("txtEMSProjectId"), TextBox)
        Dim txtEMSProjectCode As TextBox = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(25).FindControl("txtEMSProjectCode"), TextBox)


        objSystemAccess.Action = "UPDATE"
        objSystemAccess.Company_Code = txtCompanyCode.Value
        objSystemAccess.System_Code = txtSystemCode.Value
        objSystemAccess.System_Description = txtSystemDesc.Text
        objSystemAccess.System_CompanyName = txtSystemCompany.Text
        objSystemAccess.Conn_ServerName = txtConnServer.Text
        objSystemAccess.Conn_DatabaseName = txtConnDatabase.Text
        objSystemAccess.Conn_UserId = txtConnUserID.Text
        objSystemAccess.Conn_Password = txtConnPassword.Text
        objSystemAccess.Access_TableName = txtAccessTableName.Text
        objSystemAccess.Access_UserIDField = txtAccessUserIDField.Text
        objSystemAccess.Access_StatusField = txtAccessStatusField.Text
        objSystemAccess.Access_StatusInactiveValue = txtAccessStatusInactiveValue.Text
        objSystemAccess.Remark = txtRemark.Text
        objSystemAccess.Navigate_Url = txtNavigateUrl.Text
        objSystemAccess.UserID_Format = lstUserIDFormat.SelectedValue
        objSystemAccess.Password_Type = lstPasswordType.SelectedValue
        objSystemAccess.Status = lstStatus.SelectedValue
        objSystemAccess.ApprovalCondition_Code = lstCondition.SelectedValue
        objSystemAccess.Approver1_By = lstApprover1.SelectedValue
        objSystemAccess.Approver2_By = lstApprover2.SelectedValue

        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
            objSystemAccess.Approver1_By = ""
            objSystemAccess.Approver2_By = ""
        ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionOneLevel Then
            objSystemAccess.Approver2_By = ""
        End If
        objSystemAccess.EMS_Api_Token_URL = txtEMSApiTokenURL.Text
        objSystemAccess.EMS_Api_URL = txtEMSApiURL.Text
        objSystemAccess.EMS_Api_Client_Id = txtEMSApiClientId.Text
        objSystemAccess.EMS_Api_Client_Secret = txtEMSApiClientSecret.Text
        objSystemAccess.EMS_Project_Id = txtEMSProjectId.Text
        objSystemAccess.EMS_Project_Code = txtEMSProjectCode.Text

        objMessage = SystemAccessManager.InsertUpdateServer(objSystemAccess)

        If (objMessage.MsgCode = "") Then '--- Check For Error      
            gvwServer.EditIndex = -1
            gvwServer.DataBind()
        Else
            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
        End If

    End Sub

    Protected Sub btnAddNewServer_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        EnabledAddNewServer(True)
    End Sub

    Protected Sub btnCancelServer_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        EnabledAddNewServer(False)
    End Sub

    Protected Sub btnAddServer_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        If cvApproverNew.IsValid = False Or cvConditionApproverNew.IsValid = False Then
            Exit Sub
        End If
        Dim objSystemAccess As New SystemAccess
        Dim objMessage As MessageObject = Nothing

        objSystemAccess.Action = "INSERT"
        objSystemAccess.Company_Code = GeneralManager.GetCurrentCompanyCode
        objSystemAccess.System_Description = txtSystemDescNew.Text
        objSystemAccess.System_CompanyName = txtSystemCompanyNew.Text
        objSystemAccess.Conn_ServerName = txtConnServerNew.Text
        objSystemAccess.Conn_DatabaseName = txtConnDatabaseNew.Text
        objSystemAccess.Conn_UserId = txtConnUserIDNew.Text
        objSystemAccess.Conn_Password = txtConnPasswordNew.Text
        objSystemAccess.Access_TableName = txtAccessTableNameNew.Text
        objSystemAccess.Access_UserIDField = txtAccessUserIDFieldNew.Text
        objSystemAccess.Access_StatusField = txtAccessStatusFieldNew.Text
        objSystemAccess.Access_StatusInactiveValue = txtAccessStatusInactiveValueNew.Text
        objSystemAccess.Remark = txtRemarkNew.Text
        objSystemAccess.Navigate_Url = txtNavigateUrlNew.Text
        objSystemAccess.Status = lstStatusNew.SelectedValue
        objSystemAccess.ApprovalCondition_Code = lstConditionNew.SelectedValue
        objSystemAccess.Approver1_By = lstApprover1New.SelectedValue
        objSystemAccess.Approver2_By = lstApprover2New.SelectedValue
        objSystemAccess.UserID_Format = lstUserIDFormatNew.SelectedValue
        objSystemAccess.Password_Type = lstPasswordTypeNew.SelectedValue
        objSystemAccess.EMS_Api_Token_URL = txtEMSApiTokenURL.Text
        objSystemAccess.EMS_Api_URL = txtEMSApiURL.Text
        objSystemAccess.EMS_Api_Client_Id = txtEMSApiClientId.Text
        objSystemAccess.EMS_Api_Client_Secret = txtEMSApiClientSecret.Text
        objSystemAccess.EMS_Project_Id = txtEMSProjectId.Text
        objSystemAccess.EMS_Project_Code = txtEMSProjectCode.Text

        objMessage = SystemAccessManager.InsertUpdateServer(objSystemAccess)

        If (objMessage.MsgCode = "") Then '--- Check For Error      
            EnabledAddNewServer(False)
            RefreshGridServer()
        Else

            If objMessage.MsgType = "W" Then
                litErrorAddServer.Text = Resources.Message.ResourceManager.GetString(objMessage.MsgCode)
                mpeErrorAddServer.Show()
            Else
                litErrorAddServer.Text = Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode)
                mpeErrorAddServer.Show()
            End If

        End If
    End Sub

    Protected Sub btnUpdateConnStatus_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim i As Integer = 0
        Dim g As Integer = 2
        Dim objSystemAccess As New SystemAccess
        For i = 0 To gvwServer.Rows.Count - 1
            objSystemAccess = New SystemAccess

            Dim lblConnStatus As Label = CType(gvwServer.Rows(i).Cells(1).FindControl("lblConnStatus"), Label)



            Dim txtConnServer As TextBox = CType(gvwServer.Rows(i).Cells(4).FindControl("txtConnServer"), TextBox)
            Dim txtConnDatabase As TextBox = CType(gvwServer.Rows(i).Cells(5).FindControl("txtConnDatabase"), TextBox)
            Dim txtConnUserID As TextBox = CType(gvwServer.Rows(i).Cells(6).FindControl("txtConnUserID"), TextBox)
            Dim txtConnPassword As TextBox = CType(gvwServer.Rows(i).Cells(7).FindControl("txtConnPassword"), TextBox)
            Dim hidPassword As HiddenField = CType(gvwServer.Rows(i).Cells(7).FindControl("hidPassword"), HiddenField)
            Dim txtAccessTableName As TextBox = CType(gvwServer.Rows(i).Cells(8).FindControl("txtAccessTableName"), TextBox)
            Dim txtAccessUserIDField As TextBox = CType(gvwServer.Rows(i).Cells(9).FindControl("txtAccessUserIDField"), TextBox)
            Dim txtAccessStatusField As TextBox = CType(gvwServer.Rows(i).Cells(10).FindControl("txtAccessStatusField"), TextBox)
            Dim txtAccessStatusInactiveValue As TextBox = CType(gvwServer.Rows(i).Cells(11).FindControl("txtAccessStatusInactiveValue"), TextBox)

            Dim txtSystemCode As HiddenField = CType(gvwServer.Rows(i).Cells(2).FindControl("txtSystemCode"), HiddenField)

            objSystemAccess.Conn_ServerName = txtConnServer.Text
            objSystemAccess.Conn_DatabaseName = txtConnDatabase.Text
            objSystemAccess.Conn_UserId = txtConnUserID.Text
            objSystemAccess.Conn_Password = hidPassword.Value
            objSystemAccess.Access_TableName = txtAccessTableName.Text
            objSystemAccess.Access_UserIDField = txtAccessUserIDField.Text
            objSystemAccess.Access_StatusField = txtAccessStatusField.Text
            objSystemAccess.Access_StatusInactiveValue = txtAccessStatusInactiveValue.Text
            objSystemAccess.System_Code = txtSystemCode.Value

            If (objSystemAccess.Access_TableName = "Request_Head_E1") Then
                objSystemAccess = SystemAccessManager.GetServer(objSystemAccess.System_Code, Nothing)
            End If


            lblConnStatus.Text = SystemAccessManager.TestDatabaseConnection(objSystemAccess)
            If lblConnStatus.Text = Resources.Caption.OK Then
                lblConnStatus.CssClass = "cssLabelOK"
            Else
                lblConnStatus.CssClass = "cssLabelError"
            End If
        Next
    End Sub

#End Region

#Region "OnChanged Handlers"
    Protected Sub cvApproverNew_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        If lstApprover1New.SelectedValue = lstApprover2New.SelectedValue And lstApprover1New.SelectedValue <> "" And lstApprover2New.SelectedValue <> "" Then
            args.IsValid = False
        Else
            args.IsValid = True
        End If
    End Sub

    Protected Sub cvApprover_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        Dim lstApprover1 As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(18).FindControl("lstApprover1"), DropDownList)
        Dim lstApprover2 As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(19).FindControl("lstApprover2"), DropDownList)
        If lstApprover1.SelectedValue = lstApprover2.SelectedValue And lstApprover1.SelectedValue <> "" And lstApprover2.SelectedValue <> "" Then
            args.IsValid = False
        Else
            args.IsValid = True
        End If
    End Sub

    Protected Sub cvApproverMulti_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        Dim cvDelegateeMulti As CustomValidator = CType(source, CustomValidator)
        Dim lstApprover1 As DropDownList = CType(FindControl(cvDelegateeMulti.UniqueID.Remove(cvDelegateeMulti.UniqueID.LastIndexOf("$") + 1, cvDelegateeMulti.UniqueID.Length - cvDelegateeMulti.UniqueID.LastIndexOf("$") - 1) & "lstApprover1"), DropDownList)
        Dim lstApprover2 As DropDownList = CType(FindControl(cvDelegateeMulti.UniqueID.Remove(cvDelegateeMulti.UniqueID.LastIndexOf("$") + 1, cvDelegateeMulti.UniqueID.Length - cvDelegateeMulti.UniqueID.LastIndexOf("$") - 1) & "lstApprover2"), DropDownList)

        If lstApprover1.SelectedValue = lstApprover2.SelectedValue And lstApprover1.SelectedValue <> "" And lstApprover2.SelectedValue <> "" Then
            args.IsValid = False
        Else
            args.IsValid = True
        End If
    End Sub

    Protected Sub cvApproverConditionNew_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        If lstConditionNew.SelectedValue = GeneralManager.GetConditionOneLevel Then
            If lstApprover1New.SelectedValue <> "" Then
                args.IsValid = True
            Else
                args.IsValid = False
            End If
        ElseIf lstConditionNew.SelectedValue = GeneralManager.GetConditionTwoLevelAnd Or lstConditionNew.SelectedValue = GeneralManager.GetConditionTwoLevelOr Then
            If lstApprover1New.SelectedValue = "" Or lstApprover2New.SelectedValue = "" Then
                args.IsValid = False
            Else
                args.IsValid = True
            End If
        Else
            args.IsValid = True
        End If
    End Sub


    Protected Sub cvApproverCondition_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        Dim lstCondition As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(17).FindControl("lstCondition"), DropDownList)
        Dim lstApprover1 As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(18).FindControl("lstApprover1"), DropDownList)
        Dim lstApprover2 As DropDownList = CType(gvwServer.Rows(gvwServer.EditIndex).Cells(19).FindControl("lstApprover2"), DropDownList)
        If lstCondition.SelectedValue = GeneralManager.GetConditionOneLevel Then
            If lstApprover1.SelectedValue <> "" Then
                args.IsValid = True
            Else
                args.IsValid = False
            End If
        ElseIf lstCondition.SelectedValue = GeneralManager.GetConditionTwoLevelAnd Or lstCondition.SelectedValue = GeneralManager.GetConditionTwoLevelOr Then
            If lstApprover1.SelectedValue = "" Or lstApprover2.SelectedValue = "" Then
                args.IsValid = False
            Else
                args.IsValid = True
            End If
        Else
            args.IsValid = True
        End If
    End Sub

    Protected Sub cvApproverConditionMulti_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        Dim gvRow As GridViewRow = CType(CType(source, Control).Parent.Parent, GridViewRow)
        Dim index As Integer = gvRow.RowIndex
        Dim lstCondition As DropDownList = CType(gvwServer.Rows(index).Cells(17).FindControl("lstCondition"), DropDownList)
        Dim lstApprover1 As DropDownList = CType(gvwServer.Rows(index).Cells(18).FindControl("lstApprover1"), DropDownList)
        Dim lstApprover2 As DropDownList = CType(gvwServer.Rows(index).Cells(19).FindControl("lstApprover2"), DropDownList)
        If lstCondition.SelectedValue = GeneralManager.GetConditionOneLevel Then
            If lstApprover1.SelectedValue <> "" Then
                args.IsValid = True
            Else
                args.IsValid = False
            End If
        ElseIf lstCondition.SelectedValue = GeneralManager.GetConditionTwoLevelAnd Or lstCondition.SelectedValue = GeneralManager.GetConditionTwoLevelOr Then
            If lstApprover1.SelectedValue = "" Or lstApprover2.SelectedValue = "" Then
                args.IsValid = False
            Else
                args.IsValid = True
            End If
        Else
            args.IsValid = True
        End If
    End Sub




#End Region

#Region "Sub / Function"

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Protected Sub gvwServer_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwServer.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim g As Integer = 2
            Dim txtConnPassword As TextBox = CType(e.Row.Cells(7).FindControl("txtConnPassword"), TextBox)
            Dim hidPassword As HiddenField = CType(e.Row.Cells(7).FindControl("hidPassword"), HiddenField)
            Dim txtConnPasswordReadOnly As TextBox = CType(e.Row.Cells(7).FindControl("txtConnPasswordReadOnly"), TextBox)

            Dim lblConnStatus As Label = CType(e.Row.Cells(1).FindControl("lblConnStatus"), Label)
            If lblConnStatus.Text = Resources.Caption.OK Then
                lblConnStatus.CssClass = "cssLabelOK"
            Else
                lblConnStatus.CssClass = "cssLabelError"
            End If

            txtConnPassword.Attributes.Add("value", hidPassword.Value)

            If Not txtConnPasswordReadOnly Is Nothing Then
                txtConnPasswordReadOnly.Attributes.Add("value", hidPassword.Value)
            End If


            Dim txtSystemDesc As TextBox = CType(e.Row.Cells(2).FindControl("txtSystemDesc"), TextBox)

            Dim txtSystemCompany As TextBox = CType(e.Row.Cells(3).FindControl("txtSystemCompany"), TextBox)
            Dim txtConnServer As TextBox = CType(e.Row.Cells(4).FindControl("txtConnServer"), TextBox)
            Dim txtConnDatabase As TextBox = CType(e.Row.Cells(5).FindControl("txtConnDatabase"), TextBox)
            Dim txtConnUserID As TextBox = CType(e.Row.Cells(6).FindControl("txtConnUserID"), TextBox)

            Dim txtAccessTableName As TextBox = CType(e.Row.Cells(8).FindControl("txtAccessTableName"), TextBox)
            Dim txtAccessUserIDField As TextBox = CType(e.Row.Cells(9).FindControl("txtAccessUserIDField"), TextBox)
            Dim txtAccessStatusField As TextBox = CType(e.Row.Cells(10).FindControl("txtAccessStatusField"), TextBox)
            Dim txtAccessStatusInactiveValue As TextBox = CType(e.Row.Cells(11).FindControl("txtAccessStatusInactiveValue"), TextBox)
            Dim txtRemark As TextBox = CType(e.Row.Cells(12).FindControl("txtRemark"), TextBox)
            Dim txtNavigateUrl As TextBox = CType(e.Row.Cells(13).FindControl("txtNavigateUrl"), TextBox)

            txtSystemDesc.Text = txtSystemDesc.Text
            txtSystemCompany.Text = txtSystemCompany.Text
            txtConnServer.Text = txtConnServer.Text
            txtConnDatabase.Text = txtConnDatabase.Text
            txtConnUserID.Text = txtConnUserID.Text
            txtAccessTableName.Text = txtAccessTableName.Text
            txtAccessUserIDField.Text = txtAccessUserIDField.Text
            txtAccessStatusField.Text = txtAccessStatusField.Text
            txtAccessStatusInactiveValue.Text = txtAccessStatusInactiveValue.Text
            txtRemark.Text = txtRemark.Text
            txtNavigateUrl.Text = txtNavigateUrl.Text

        End If


    End Sub

    Protected Sub gvwServer_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvwServer.RowEditing
        gvwServer.EditIndex = e.NewEditIndex
        gvwServer.DataBind()
    End Sub

    Protected Sub gvwServer_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwServer.Sorting

        'Dim strDirection As String

        'Select Case e.SortDirection
        '    Case "1" 'desc
        '        strDirection = " ▼"
        '    Case Else 'asc
        '        strDirection = " ▲"
        'End Select


        'For i = 0 To gvwServer.Columns.Count - 1
        '    gvwServer.Columns(i).HeaderText =
        '      gvwServer.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
        'Next


        'Select Case e.SortExpression
        '    Case "System_Description"
        '        gvwServer.Columns(0).HeaderText = gvwServer.Columns(0).HeaderText + strDirection
        '    Case "System_CompanyName"
        '        gvwServer.Columns(1).HeaderText = gvwServer.Columns(1).HeaderText + strDirection
        '    Case "Conn_ServerName"
        '        gvwServer.Columns(2).HeaderText = gvwServer.Columns(2).HeaderText + strDirection
        '    Case "Conn_DatabaseName"
        '        gvwServer.Columns(3).HeaderText = gvwServer.Columns(3).HeaderText + strDirection
        '    Case "Conn_UserID"
        '        gvwServer.Columns(4).HeaderText = gvwServer.Columns(4).HeaderText + strDirection
        '    Case "Conn_Password"
        '        gvwServer.Columns(5).HeaderText = gvwServer.Columns(5).HeaderText + strDirection
        '    Case "Access_TableName"
        '        gvwServer.Columns(6).HeaderText = gvwServer.Columns(6).HeaderText + strDirection
        '    Case "Access_UserIDField"
        '        gvwServer.Columns(7).HeaderText = gvwServer.Columns(7).HeaderText + strDirection
        '    Case "Access_StatusField"
        '        gvwServer.Columns(8).HeaderText = gvwServer.Columns(8).HeaderText + strDirection
        '    Case "Access_StatusInactiveValue"
        '        gvwServer.Columns(9).HeaderText = gvwServer.Columns(9).HeaderText + strDirection
        '    Case "Remark"
        '        gvwServer.Columns(10).HeaderText = gvwServer.Columns(10).HeaderText + strDirection
        '    Case "Navigate_Url"
        '        gvwServer.Columns(11).HeaderText = gvwServer.Columns(11).HeaderText + strDirection
        '    Case "UserID_Format"
        '        gvwServer.Columns(12).HeaderText = gvwServer.Columns(12).HeaderText + strDirection
        '    Case "Password_Type"
        '        gvwServer.Columns(13).HeaderText = gvwServer.Columns(13).HeaderText + strDirection
        '    Case "Status"
        '        gvwServer.Columns(14).HeaderText = gvwServer.Columns(14).HeaderText + strDirection
        '    Case "Approval_Condition"
        '        gvwServer.Columns(15).HeaderText = gvwServer.Columns(15).HeaderText + strDirection
        '    Case "Approver1"
        '        gvwServer.Columns(16).HeaderText = gvwServer.Columns(16).HeaderText + strDirection
        '    Case "Approver2"
        '        gvwServer.Columns(17).HeaderText = gvwServer.Columns(17).HeaderText + strDirection
        '    Case Else
        '        gvwServer.Columns(0).HeaderText = gvwServer.Columns(0).HeaderText + strDirection
        'End Select

    End Sub

    Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound

        If lstSearchStatus.Items.Count <> 0 Then
            If (lstSearchStatus.Items(0).Value <> "") Then
                Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetUserBrowseStatusDefault)
                lstSearchStatus.SelectedValue = GeneralManager.GetMasterBrowseStatusDefault
            Else
                lstSearchStatus.SelectedValue = GeneralManager.GetMasterBrowseStatusDefault
            End If
        End If
    End Sub

    Protected Sub dtsServers_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsServers.Selected

        If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
            Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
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

    Private Sub EnabledAddNewServer(ByVal rBlnValue As Boolean)
        rfvSystemDescNew.Enabled = rBlnValue
        rfvSystemCompanyNew.Enabled = rBlnValue
        rfvConnServerNew.Enabled = rBlnValue
        rfvConnDatabaseNew.Enabled = rBlnValue
        rfvConnUserIDNew.Enabled = rBlnValue
        rfvConnPasswordNew.Enabled = rBlnValue
        rfvAccessTableNameNew.Enabled = rBlnValue
        rfvAccessUserIDFieldNew.Enabled = rBlnValue
        rfvAccessStatusFieldNew.Enabled = rBlnValue
        rfvAccessStatusInactiveValueNew.Enabled = rBlnValue
        rfvStatusNew.Enabled = rBlnValue

        pnlAddNewServer.Visible = rBlnValue
        pnlAddNewServerTitle.Visible = rBlnValue
        If rBlnValue = False Then
            txtSystemDescNew.Text = ""
            txtSystemCompanyNew.Text = ""
            txtConnServerNew.Text = ""
            txtConnDatabaseNew.Text = ""
            txtConnUserIDNew.Text = ""
            txtConnPasswordNew.Text = ""
            txtAccessTableNameNew.Text = ""
            txtAccessUserIDFieldNew.Text = ""
            txtAccessStatusFieldNew.Text = ""
            txtAccessStatusInactiveValueNew.Text = ""
            txtRemarkNew.Text = ""
            txtNavigateUrlNew.Text = ""
            lstStatusNew.SelectedIndex = -1
        Else
            If gvwServer.Rows.Count > 0 Then
                pnlAddNewServerTitle.Visible = False
            Else
                pnlAddNewServerTitle.Visible = True
            End If
        End If

    End Sub

    Protected Sub RefreshGridServer()
        gvwServer.DataBind()
    End Sub

    'Protected Sub lstApprover_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Dim lstApprover As DropDownList = CType(sender, DropDownList)
    '    If lstApprover.Items.Count <> 0 Then
    '        If (lstApprover.Items(0).Value <> "") Then
    '            Call GeneralManager.AddBlankDropDown(lstApprover, "")
    '        End If
    '    End If
    'End Sub

    ' This method will be shared for both lstApprover1 and lstApprover2.
    Protected Sub lstApprover_DataBound(sender As Object, e As EventArgs)

        Dim ddl As DropDownList = CType(sender, DropDownList)

        Dim row As GridViewRow = CType(ddl.NamingContainer, GridViewRow)

        Dim dataItem As SystemAccess = CType(row.DataItem, SystemAccess)

        If dataItem IsNot Nothing Then
            Dim selectedValue As String = String.Empty

            If ddl.ID = "lstApprover1" Then
                selectedValue = dataItem.Approver1_By.ToString()
            ElseIf ddl.ID = "lstApprover2" Then
                selectedValue = dataItem.Approver2_By.ToString()
            End If

            If ddl.Items.FindByValue(selectedValue) Is Nothing Then
                Call GeneralManager.AddBlankDropDown(ddl, "")
                GeneralManager.Log($"ServerSetup: AppOwner: {selectedValue} is no longer valid")

            Else
                ddl.SelectedValue = selectedValue
            End If
        End If
    End Sub



#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_BrowseMode_Screen()

        Call UserManager.GetIsRestrictedAccess("MSYS001", False)

    End Sub

    Private Sub CheckRestriction_BrowseMode_AddNewSystemButton()

        If (UserManager.GetIsRestrictedAccess("MSYS004", True)) Then
            btnAddNewServer.Enabled = False
            btnAddNewServer.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_BrowseMode_AddUpdateConnStatusButton()

        If (UserManager.GetIsRestrictedAccess("MSYS010", True)) Then
            btnUpdateConnStatus.Enabled = False
            btnUpdateConnStatus.CssClass = "cssButtonLongDisabled"
        End If

    End Sub


    Private Sub CheckRestriction_BrowseMode_EditServerButton()

        If (UserManager.GetIsRestrictedAccess("MSYS007", True)) Then
            If Not gvwServer.HeaderRow Is Nothing Then
                Dim btnMultiEdit As ImageButton = CType(gvwServer.HeaderRow.Cells(0).FindControl("btnMultiEdit"), ImageButton)
                btnMultiEdit.Enabled = False
            End If

            For i As Integer = 0 To gvwServer.Rows.Count - 1
                Dim btnEdit As ImageButton = CType(gvwServer.Rows(i).Cells(0).FindControl("btnEdit"), ImageButton)
                btnEdit.Enabled = False
            Next
        End If

    End Sub

#End Region


End Class
