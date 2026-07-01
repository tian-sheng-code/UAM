
Partial Class ApprovalList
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

        'Dim objSystemAccess As SystemAccess

        'objSystemAccess = SystemAccessManager.GetServer("MS0135", Nothing)
        'Dim strEmpID As String
        'Dim strUserID As String
        'Dim strApprovalForm As String

        'Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
        ''Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, "ICOF-288", Nothing)
        'Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, "ICOF-238", Nothing)

        'If (objSystemUser Is Nothing) Then
        '    objSystemUser = objSystemUserManager.GetSystemUser("", "ICOF-238", Nothing)
        'End If
        'strEmpID = objSystemUser.Employee_ID
        'strUserID = objSystemUser.User_ID
        'strApprovalForm = objSystemUser.Approval_Form

        'Dim objRequest As SystemAccess = Nothing
        'objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", Nothing)



        'Dim rObjMessage As New MessageObject

        'If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID, "")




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
       
        lblSearchRequestCategory.Text = Resources.Caption.RequestCategory
        lblSearchRequestRefNo.Text = Resources.Caption.RequestRefNo
        lblSearchSystemDescription.Text = Resources.Caption.ItemProviderAppName
        lblSearchRequestType.Text = Resources.Caption.RequestType
        lblEmployeeName.Text = Resources.Caption.EmployeeName
        lblEmployeeID.Text = Resources.Caption.EmployeeID
        lblRequestDate.Text = Resources.Caption.RequestDate
        lblSearchRequestStatus.Text = Resources.Caption.RequestStatus
        lblSearchDateTo.Text = Resources.Caption._To

        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        btnSearch.Text = Resources.Caption.ButtonSearch

        If Request.QueryString("StatusType") = GeneralManager.GetRequestStatusCompleted Then
          lblPageTitle.Text = Resources.Caption.ViewFulfilledRequest
          Page.Title = Resources.Caption.ViewFulfilledRequest
          txtSearchDateFrom.Text = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
          txtSearchDateTo.Text = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
        ElseIf Request.QueryString("StatusType") = GeneralManager.GetRequestStatusRejected Then
          lblPageTitle.Text = Resources.Caption.ViewRejectedRequest
          Page.Title = Resources.Caption.ViewRejectedRequest
        Else
          lblPageTitle.Text = Resources.Caption.ViewModifyPendingRequest
          Page.Title = Resources.Caption.ViewModifyPendingRequest
        End If


        gvwApproval.Columns(0).HeaderText = Resources.Caption.RequestCategory '& " ▲"
        gvwApproval.Columns(1).HeaderText = Resources.Caption.RequestRefNo
        gvwApproval.Columns(2).HeaderText = Resources.Caption.RequestDate & " ▼"
        gvwApproval.Columns(3).HeaderText = Resources.Caption.EmployeeID
        gvwApproval.Columns(4).HeaderText = Resources.Caption.EmployeeName
        gvwApproval.Columns(5).HeaderText = Resources.Caption.RequestType
        gvwApproval.Columns(6).HeaderText = Resources.Caption.ItemProviderAppName
        gvwApproval.Columns(7).HeaderText = Resources.Caption.Status
        gvwApproval.Columns(8).HeaderText = Resources.Caption.View
        gvwApproval.EmptyDataText = Resources.Message.GridNoRecord

        SetEnableDisableButton()
        lblWarning.Text = ""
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

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    dtsApprovals.DataBind()

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnRequestForm_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim strRequestID As String = CType(sender, Button).CommandArgument
    Dim objApproval As Approval = ApprovalManager.GetRequestForm(strRequestID, Nothing)

    If Not objApproval Is Nothing AndAlso Not String.IsNullOrEmpty(objApproval.Content_Type) Then
      Response.Clear()
      Response.Buffer = True
      Response.ContentType = objApproval.Content_Type
      Response.AddHeader("Content-Disposition", "attachment; filename=""" & objApproval.File_Name & """")
      Response.OutputStream().Write(objApproval.File_Content, 0, objApproval.File_Content.Length)
      Response.Flush()
      Response.Close()
    Else
      Dim strPop As String = "<script type='text/javascript'>alert('" & Resources.Message.RecordNotFound & "')</script>"
      ClientScript.RegisterStartupScript(Me.GetType, "NotFound", strPop)
    End If
  End Sub

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    lblWarning.Text = ""
    dtsApprovals.SelectParameters("rStrItemProvider").DefaultValue = lstSearchSystemDescription.SelectedItem.Text
    dtsApprovals.DataBind()
    gvwApproval.DataBind()
    udpApproval.Update()

    SetEnableDisableButton()
  End Sub

  Protected Sub lstSearchSystemDescription_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If (lstSearchSystemDescription.Items(0).Value <> "") Then
      Call GeneralManager.AddBlankDropDownAll(lstSearchSystemDescription, "")
    End If

  End Sub

  Protected Sub lblSearchRequestType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If (lstSearchRequestType.Items(0).Value <> "") Then
      Call GeneralManager.AddBlankDropDownAll(lstSearchRequestType, "")
    End If
    If lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestResetPassword) IsNot Nothing Then
      lstSearchRequestType.Items.Remove(lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestResetPassword))
    End If
    If lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestMassDelete) IsNot Nothing Then
      lstSearchRequestType.Items.Remove(lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestMassDelete))
    End If
    If lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestDisable) IsNot Nothing Then
      lstSearchRequestType.Items.Remove(lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestDisable))
    End If
  End Sub

  Protected Sub lblSearchRequestStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If (lstSearchRequestStatus.Items(0).Value <> "") Then
      Call GeneralManager.AddBlankDropDownAll(lstSearchRequestStatus, "")
    End If
    Dim obj As ListItem
    Dim i As Integer
    If lstSearchRequestStatus.Items.Count > 0 Then
      If Request.QueryString("StatusType") = GeneralManager.GetRequestStatusCompleted Then
        For i = lstSearchRequestStatus.Items.Count - 1 To 0 Step -1

          obj = lstSearchRequestStatus.Items(i)

          If obj.Value <> GeneralManager.GetRequestStatusCancelled And obj.Value <> GeneralManager.GetRequestStatusCompleted Then
            lstSearchRequestStatus.Items.Remove(obj)
          End If
        Next
      ElseIf Request.QueryString("StatusType") = GeneralManager.GetRequestStatusRejected Then
        For i = lstSearchRequestStatus.Items.Count - 1 To 0 Step -1

          obj = lstSearchRequestStatus.Items(i)

          If obj.Value <> GeneralManager.GetRequestStatusRejected Then
            lstSearchRequestStatus.Items.Remove(obj)
          End If
        Next
      Else
        For i = lstSearchRequestStatus.Items.Count - 1 To 0 Step -1
          obj = lstSearchRequestStatus.Items(i)
          If obj.Value = GeneralManager.GetRequestStatusCancelled Or obj.Value = GeneralManager.GetRequestStatusCompleted Or obj.Value = GeneralManager.GetRequestStatusRejected Then
            lstSearchRequestStatus.Items.Remove(obj)

          End If
        Next
      End If
    End If
  
  
  End Sub


  Protected Sub cvSearchDateFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtSearchDateFrom.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If
  End Sub

  Protected Sub cvSearchDateTo_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtSearchDateTo.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub gvwApproval_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwApproval.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then

      Dim btnView As LinkButton = CType(e.Row.Cells(0).FindControl("btnView"), LinkButton)
      Dim btnModify As LinkButton = CType(e.Row.Cells(0).FindControl("btnModify"), LinkButton)
      Dim btnRequestForm As Button = CType(e.Row.Cells(0).FindControl("btnRequestForm"), Button)
      Dim hdnRequestCategory As HiddenField = CType(e.Row.Cells(0).FindControl("hdnRequestCategory"), HiddenField)
      Dim lblRequestCategory As Label = CType(e.Row.Cells(0).FindControl("lblRequestCategory"), Label)
      Dim txtSystemCode As HiddenField = CType(e.Row.Cells(1).FindControl("txtSystemCode"), HiddenField)
      Dim txtUserID As HiddenField = CType(e.Row.Cells(1).FindControl("txtUserID"), HiddenField)
      Dim txtUserType As HiddenField = CType(e.Row.Cells(1).FindControl("txtUserType"), HiddenField)
      Dim txtRequestSysNo As HiddenField = CType(e.Row.Cells(1).FindControl("txtRequestSysNo"), HiddenField)
      Dim lblEmpID As Label = CType(e.Row.Cells(0).FindControl("lblEmpID"), Label)
      Dim txtNavigateUrl As HiddenField = CType(e.Row.Cells(1).FindControl("txtNavigateUrl"), HiddenField)
      Dim txtRequestStatus As HiddenField = CType(e.Row.Cells(1).FindControl("txtRequestStatus"), HiddenField)
      Dim objMessage As MessageObject = New MessageObject
      Dim objSystemAccess As New SystemAccess
      Dim strTemporaryTable As String = ""
      Dim strResult As String = ""

      btnView.Text = Resources.Caption.ButtonView
      btnModify.Text = Resources.Caption.ButtonModify

      If hdnRequestCategory.Value.ToUpper = "SYSTEM" Then
        If Request.QueryString("StatusType") <> GeneralManager.GetRequestStatusCompleted Then

          strTemporaryTable = GeneralManager.GetTemporaryTable
        End If
        'btnView.PostBackUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&id=" & txtUserID.Value.Trim & "&type=O&sourceTable=" & strTemporaryTable & "&reqid=" & txtRequestSysNo.Value

        If txtNavigateUrl.Value.Contains("RCSUser") Then
          Dim intUserId = RCSManager.GetUserIDByEmployeeID(txtSystemCode.Value, lblEmpID.Text, objMessage)
          txtUserID.Value = intUserId
        ElseIf txtNavigateUrl.Value.Contains("HDPUser") Then
          Dim intUSerId = 0
          If txtUserType.Value = "T" Then
            intUSerId = HDPManager.GetTechnicianIDByEmployeeID(txtSystemCode.Value, lblEmpID.Text, objMessage)
            txtUserID.Value = "T" & intUSerId
          Else
            intUSerId = HDPManager.GetUserIDByEmployeeID(txtSystemCode.Value, lblEmpID.Text, objMessage)
            txtUserID.Value = intUserId
          End If
        End If

        btnModify.PostBackUrl = "~/" & txtNavigateUrl.Value.Replace("Browse", "Entry") & "?t=" & txtSystemCode.Value & "&id=" & txtUserID.Value.Trim & "&type=O&sourceTable=" & strTemporaryTable & "&reqid=" & txtRequestSysNo.Value
        'change to HDP Technician Entry page if the request is for technician 
        If txtUserID.Value.StartsWith("T") And txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx".Replace("Browse", "Entry")) Then
          btnModify.PostBackUrl = btnModify.PostBackUrl.Replace("User", "Technician").Replace("&id=T", "&id=")
        End If
        lblRequestCategory.Text = Resources.Caption.System
      Else
        'btnView.PostBackUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value & "&id=" & txtRequestSysNo.Value & "&type=O&eid=" & lblEmpID.Text.Trim
        btnModify.PostBackUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value & "&id=" & txtRequestSysNo.Value & "&type=O&eid=" & lblEmpID.Text.Trim
        lblRequestCategory.Text = Resources.Caption.Item
      End If

      Dim strScript As String = ""

      If txtRequestStatus.Value <> GeneralManager.GetRequestStatusNew And txtRequestStatus.Value <> GeneralManager.GetRequestStatusRejected Then
        strScript = ""
        strScript = strScript & "window.open("
        strScript = strScript & "'popup_pages/ViewRequestForm.aspx?"
        strScript = strScript & "reqid=" & txtRequestSysNo.Value & "&"
        strScript = strScript & "cat=" & hdnRequestCategory.Value & "&"
        strScript = strScript & "eid=" & txtUserID.Value & "&"
        strScript = strScript & "sb=" & 1 & "',"
        strScript = strScript & "'Details',"
        strScript = strScript & "'width=1000px,"
        strScript = strScript & "height=600px,"
        strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no, "
        strScript = strScript & "left=100px,"
        strScript = strScript & "top=100px');"
        'strScript = strScript & "'width=' + (screen.width - 100) + ',' + "
        'strScript = strScript & "'height=' + (screen.height - 100)+ ',' + "
        'strScript = strScript & "'scrollbars=no, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no'); "
        'strScript = strScript & "left=100px,"
        'strScript = strScript & "top=100px');"
        btnView.Attributes.Add("OnClick", strScript)
        btnView.Visible = True
        btnModify.Visible = False
      Else
        btnView.Visible = False
        btnModify.Visible = True
      End If


      strScript = ""
      strScript = strScript & "window.open("
      strScript = strScript & "'popup_pages/ApprovalForm.aspx?"
      strScript = strScript & "reqid=" & txtRequestSysNo.Value & "&"
      strScript = strScript & "cat=" & hdnRequestCategory.Value & "&"
      strScript = strScript & "eid=" & txtUserID.Value & "&"
      strScript = strScript & "sb=" & 1 & "',"
      strScript = strScript & "'Details',"
      strScript = strScript & "'width=800px,"
      strScript = strScript & "height=600px,"
      strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no,"
      strScript = strScript & "left=100px,"
      strScript = strScript & "top=100px');"



      btnRequestForm.Attributes.Add("OnClick", strScript)


      'If Request.QueryString("StatusType") <> GeneralManager.GetRequestStatusCompleted Then
      '  btnView.Visible = True
      '  btnRequestForm.Visible = False
      'Else
      '  btnView.Visible = False
      '  btnRequestForm.Visible = True
      'End If
      btnRequestForm.Visible = False
    End If
  End Sub

  Protected Sub gvwApproval_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwApproval.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwApproval.Columns.Count - 1
      Dim objColumn As DataControlField = gvwApproval.Columns(i)

      objColumn.HeaderText = objColumn.HeaderText.Replace(" ▼", "").Replace(" ▲", "")

      If objColumn.SortExpression = e.SortExpression Then objColumn.HeaderText = objColumn.HeaderText + strDirection
    Next
  End Sub

  Protected Sub dtsApprovals_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsApprovals.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If
  End Sub

  Protected Sub RefreshGridServer()
    gvwApproval.DataBind()
    udpApproval.Update()

  End Sub

 
  Private Sub SetEnableDisableButton()

  End Sub

  Protected Sub lstSearchRequestCategory_DataBound(sender As Object, e As EventArgs)
    Dim lst As DropDownList = DirectCast(sender, DropDownList)
    GeneralManager.AddBlankDropDownAll(lst, "")
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("APRL001", False)

  End Sub

#End Region

End Class


