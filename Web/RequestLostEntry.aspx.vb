Imports System.IO
Imports System.Collections.Generic
Imports AjaxControlToolkit

Partial Class RequestLostEntry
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
        lblDepartment.Text = Resources.Caption.Department
        lblEmail.Text = Resources.Caption.EmailAccount
        lblHOD.Text = Resources.Caption.HOD
        lblOrgStruct.Text = Resources.Caption.Company
        lblReportingTo.Text = Resources.Caption.ReportingTo

        btnSubmitRequestLost.Text = Resources.Caption.ButtonSubmit
        btnCloseRequestLost.Text = Resources.Caption.ButtonCancel
        btnSubmitOK.Text = Resources.Caption.ButtonOK
        btnSubmitCancel.Text = Resources.Caption.ButtonCancel

        lblPageTitle.Text = Resources.Caption.ScreenRequestLostEntry
        Page.Title = Resources.Caption.ScreenRequestLostEntry

        gvwDataConfirmation.Columns(0).HeaderText = Resources.Caption.Item
        gvwDataConfirmation.Columns(1).HeaderText = Resources.Caption.Details
        gvwDataConfirmation.Columns(2).HeaderText = Resources.Caption.Status
        gvwDataConfirmation.Columns(3).HeaderText = Resources.Caption.ReplacementRequired
        gvwDataConfirmation.Columns(4).HeaderText = Resources.Caption.StatusDate
        gvwDataConfirmation.Columns(5).HeaderText = Resources.Caption.Remarks
        gvwDataConfirmation.EmptyDataText = Resources.Message.GridNoRecord

        lblSubmitTitle.Text = Resources.Caption.Confirmation
        litSubmitConfirmation.Text = Resources.Message.ContinueConfirmationMessage
        btnOK.Text = Resources.Caption.ButtonOK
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

    'Call CheckRestriction_BrowseMode_Screen()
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
      lstEmployeeList = EmployeeManager.GetEmployees("", "", "", "", "", "A", strReportingTo, strHOD, "", "", objMessage, "")

      lstEmployee.DataSource = lstEmployeeList
      lstEmployee.DataValueField = "Employee_ID"
      lstEmployee.DataTextField = "Employee_Name"
      lstEmployee.DataBind()

      If Request.QueryString("eid") <> "" Then
        lstEmployee.SelectedValue = Request.QueryString("eid")
        lstEmployee_OnSelectedIndexChanged(Nothing, Nothing)
      End If

      txtSelectedUserID_OnValueChanged()

      If btnSubmitOK IsNot Nothing Then btnSubmitOK.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSubmitOK, Nothing) + "; document.getElementById('" & btnSubmitOK.ClientID & "').disabled = true; document.getElementById('" & btnSubmitCancel.ClientID & "').className='cssButtonDisabled';")
      If btnSubmitCancel IsNot Nothing Then btnSubmitCancel.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSubmitCancel, Nothing) + "; document.getElementById('" & btnSubmitOK.ClientID & "').disabled = true; document.getElementById('" & btnSubmitCancel.ClientID & "').className='cssButtonDisabled';")

      If btnSubmitRequestLost IsNot Nothing And btnCloseRequestLost IsNot Nothing Then
        btnSubmitRequestLost.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSubmitRequestLost, Nothing) + "; document.getElementById('" & btnCloseRequestLost.ClientID & "').disabled = true; document.getElementById('" & btnCloseRequestLost.ClientID & "').className='cssButtonDisabled';")
        btnCloseRequestLost.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnCloseRequestLost, Nothing) + "; document.getElementById('" & btnCloseRequestLost.ClientID & "').disabled = true; document.getElementById('" & btnCloseRequestLost.ClientID & "').className='cssButtonDisabled';")
      End If

      If txtSelectedUserID IsNot Nothing Then gppUser.TargetControlID = txtSelectedUserID.ClientID
    End If
  End Sub



#End Region

#Region "Button Action"

   
  Protected Sub btnCloseRequestLost_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("AcknowledgementLost.aspx?uid=VIEW")
  End Sub

  Protected Sub btnSubmitRequestLost_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If ucRequestLostList.ValidateDetail() = "" Then
      Dim lstDetails As List(Of RequestLost) = New List(Of RequestLost)
      lstDetails = ucRequestLostList.GetDetail()
      If lstDetails.Count > 0 Then
        gvwDataConfirmation.DataSource = lstDetails
        gvwDataConfirmation.DataBind()
        mpeSubmit.Show()
      Else
        'ShowPopupMessage(Resources.Message.MessageSelectItemStatus, "E")
        litError.Text = Resources.Message.MessageSelectItemStatus
        mpeError.Show()
      End If
    Else
      'ShowPopupMessage(ucRequestLostList.ValidateDetail(), "E")
      litError.Text = ucRequestLostList.ValidateDetail()
      mpeError.Show()
    End If

  End Sub

  Protected Sub btnSubmitOK_Click(sender As Object, e As EventArgs)
    ucRequestLostList.SaveDetail()
    btnCloseRequestLost_Click(Nothing, Nothing)
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub gvwDataConfirmation_RowDataBound(ByVal sender As Object, e As GridViewRowEventArgs) Handles gvwDataConfirmation.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim lblDetails As Label = CType(e.Row.Cells(1).FindControl("lblDetails"), Label)
      lblDetails.Text = GeneralManager.GetLocalizedItemInfo(lblDetails.Text, GeneralManager.GetUserCulture)
      lblDetails.Text = HttpUtility.HtmlDecode(lblDetails.Text)
    End If
  End Sub
#End Region


#Region "Other Events"

  Protected Sub txtSelectedUserID_OnValueChanged() 
    Dim objMessage As MessageObject = New MessageObject

    txtEmployeeID.Text = txtSelectedUserID.Value
    Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage) 

    If objEmployee IsNot Nothing Then

      txtOrgStructDesc.Text = objEmployee.OrgStruct_Short_Name
      txtDepartment.Text = objEmployee.Department_Desc
      txtReportingTo.Text = objEmployee.ReportingTo_Name
      txtHOD.Text = objEmployee.HOD_Name
      txtEmail.Text = objEmployee.Email
      txtEmployeeName.Text = objEmployee.Employee_Name
      ucRequestLostList.Emp_ID = txtSelectedUserID.Value

      If txtSelectedUserID.Value <> lstEmployee.SelectedValue Then
        'lstEmployee.SelectedValue = txtSelectedUserID.Value
        lstEmployee.SelectedIndex = lstEmployee.Items.IndexOf(lstEmployee.Items.FindByValue(txtSelectedUserID.Value))
      End If
    End If

    If ucRequestLostList.Count < 1 Then
      btnSubmitRequestLost.Visible = False
    Else
      btnSubmitRequestLost.Visible = True
    End If

  End Sub

  Protected Sub lstEmployee_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    If txtSelectedUserID.Value <> lstEmployee.SelectedValue Then
      txtSelectedUserID.Value = lstEmployee.SelectedValue
      txtSelectedUserID_OnValueChanged()
    End If

  End Sub

  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If sender.Items.Count > 0 Then
      If (lstEmployee.Items(0).Value <> "") Then
        Call GeneralManager.AddBlankDropDown(lstEmployee, "")
      End If
    Else
      Call GeneralManager.AddBlankDropDown(lstEmployee, "")
    End If 
  End Sub



#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("RLDE001", False)

  End Sub

#End Region


End Class
