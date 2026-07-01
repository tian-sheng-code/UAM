
Partial Class DelegationRequesterSetup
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
        lblSearchRequester.Text = Resources.Caption.Requester
        lblSearchDelegatee.Text = Resources.Caption.Delegatee

        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        btnSearch.Text = Resources.Caption.ButtonSearch
        btnAddNew.Text = Resources.Caption.ButtonAddNew
        lblPageTitle.Text = Resources.Caption.ScreenRequesterDelegationBrowse
        Page.Title = Resources.Caption.ScreenDelegationBrowse

        gvwDelegation.Columns(0).HeaderText = Resources.Caption.Requester & " ▲"
        gvwDelegation.Columns(1).HeaderText = Resources.Caption.Delegatee
        gvwDelegation.Columns(2).HeaderText = Resources.Caption.DelegatePeriodFrom
        gvwDelegation.Columns(3).HeaderText = Resources.Caption.DelegatePeriodTo
        gvwDelegation.EmptyDataText = Resources.Message.GridNoRecord

        lblRequesterTitle.Text = Resources.Caption.Requester
        lblDelegateeTitle.Text = Resources.Caption.Delegatee
        lblDelegateFromTitle.Text = Resources.Caption.DelegatePeriodFrom
        lblDelegateToTile.Text = Resources.Caption.DelegatePeriodTo

        lblPopupTitle.Text = Resources.Caption.Confirmation
        lblStopDelegationTitle.Text = Resources.Caption.Confirmation
        litStopDelegationConfirmation.Text = Resources.Message.StopDelegationConfirmation
        btnStopDelegationOK.Text = Resources.Caption.ButtonStop
        btnStopDelegationCancel.Text = Resources.Caption.ButtonCancel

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
    Call CheckRestriction_BrowseMode_AddNewDelegationButton()
    Call CheckRestriction_BrowseMode_EditDelegationButton()
    Call CheckRequester()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim i As Integer = 0
    cexPeriodFromNew.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexPeriodToNew.Format = GeneralManager.GetDateTimeEntryFormatConfig

    For i = 0 To gvwDelegation.Rows.Count - 1
      Dim cexPeriodFrom As AjaxControlToolkit.CalendarExtender = CType(gvwDelegation.Rows(i).Cells(0).FindControl("cexPeriodFrom"), AjaxControlToolkit.CalendarExtender)
      Dim cexPeriodTo As AjaxControlToolkit.CalendarExtender = CType(gvwDelegation.Rows(i).Cells(0).FindControl("cexPeriodTo"), AjaxControlToolkit.CalendarExtender)
      cexPeriodFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
      cexPeriodTo.Format = GeneralManager.GetDateTimeEntryFormatConfig
    Next
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwDelegation.DataBind()
  End Sub

  Protected Sub btnMultiEdit_Click()
    isEditMode = True
    gvwDelegation.DataBind()
    For i As Integer = 0 To gvwDelegation.Columns.Count - 1
      gvwDelegation.Columns(i).SortExpression = ""
    Next
  End Sub

  Protected Sub btnMultiCancel_Click()
    isEditMode = False
    gvwDelegation.DataBind()
  End Sub

  Protected Sub btnMultiUpdate_Click()

    Dim i As Integer = 0

    For i = 0 To gvwDelegation.Rows.Count - 1
      Dim cvPeriodFromMulti As CustomValidator = CType(gvwDelegation.Rows(i).Cells(2).FindControl("cvPeriodFromMulti"), CustomValidator)
      Dim cvPeriodToMulti As CustomValidator = CType(gvwDelegation.Rows(i).Cells(2).FindControl("cvPeriodToMulti"), CustomValidator)
      Dim cvDelegateeMulti As CustomValidator = CType(gvwDelegation.Rows(i).Cells(2).FindControl("cvDelegateeMulti"), CustomValidator)
      If cvPeriodFromMulti.IsValid = False Or cvPeriodToMulti.IsValid = False Or cvDelegateeMulti.IsValid = False Then
        Exit Sub
      End If
    Next
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0

    Dim objDelegation As New Employee
    Dim objMessage As MessageObject = Nothing

    For i = 0 To gvwDelegation.Rows.Count - 1
      Dim txtUnikey As HiddenField = CType(gvwDelegation.Rows(i).Cells(0).FindControl("txtUnikey"), HiddenField)
      Dim lstRequester As DropDownList = CType(gvwDelegation.Rows(i).Cells(0).FindControl("lstRequester"), DropDownList)
      Dim lstDelegatee As DropDownList = CType(gvwDelegation.Rows(i).Cells(1).FindControl("lstDelegatee"), DropDownList)
      Dim txtPeriodFrom As TextBox = CType(gvwDelegation.Rows(i).Cells(2).FindControl("txtPeriodFrom"), TextBox)
      Dim txtPeriodTo As TextBox = CType(gvwDelegation.Rows(i).Cells(3).FindControl("txtPeriodTo"), TextBox)

      objDelegation.Action = "UPDATE"
      objDelegation.Unikey = txtUnikey.Value
      objDelegation.Company_Code = GeneralManager.GetCurrentCompanyCode
      objDelegation.Requester_ID = lstRequester.SelectedValue
      objDelegation.Delegatee_ID = lstDelegatee.SelectedValue
      objDelegation.Delegate_Period_From = txtPeriodFrom.Text
      objDelegation.Delegate_Period_To = txtPeriodTo.Text

      objMessage = EmployeeManager.InsertUpdateRequesterDelegation(objDelegation)

      If (objMessage.MsgCode = "") Then '--- Check For Error      
        intSuccess = intSuccess + 1
      Else
        intFail = intFail + 1
      End If

    Next

    If (intSuccess > 0) Then '--- Check For Error      
      isEditMode = False
      gvwDelegation.DataBind()
    Else
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

  End Sub

  Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim cvDelegatee As CustomValidator = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(2).FindControl("cvDelegatee"), CustomValidator)
    Dim cvPeriodFrom As CustomValidator = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(2).FindControl("cvPeriodFrom"), CustomValidator)
    Dim cvPeriodTo As CustomValidator = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(2).FindControl("cvPeriodTo"), CustomValidator)
    If cvPeriodFrom.IsValid = False Or cvPeriodTo.IsValid = False Or cvDelegatee.IsValid = False Then
      Exit Sub
    End If

    Dim objDelegation As New Employee
    Dim objMessage As MessageObject = Nothing
    Dim txtUnikey As HiddenField = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(0).FindControl("txtUnikey"), HiddenField)
    Dim lstRequester As DropDownList = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(0).FindControl("lstRequester"), DropDownList)
    Dim lstDelegatee As DropDownList = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(1).FindControl("lstDelegatee"), DropDownList)
    Dim txtPeriodFrom As TextBox = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(2).FindControl("txtPeriodFrom"), TextBox)
    Dim txtPeriodTo As TextBox = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(3).FindControl("txtPeriodTo"), TextBox)

    objDelegation.Action = "UPDATE"
    objDelegation.Unikey = txtUnikey.Value
    objDelegation.Company_Code = GeneralManager.GetCurrentCompanyCode
    objDelegation.Requester_ID = lstRequester.SelectedValue
    objDelegation.Delegatee_ID = lstDelegatee.SelectedValue
    objDelegation.Delegate_Period_From = txtPeriodFrom.Text
    objDelegation.Delegate_Period_To = txtPeriodTo.Text

    objMessage = EmployeeManager.InsertUpdateRequesterDelegation(objDelegation)

    If (objMessage.MsgCode = "") Then '--- Check For Error 
      objMessage = EmployeeManager.SendEmailAddNewDelegation(objDelegation)
      gvwDelegation.EditIndex = -1
      gvwDelegation.DataBind()
    Else
      Response.Redirect("MessagePage.aspx?msgcode=" & Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode))
          End If

  End Sub

  Protected Sub btnStop_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim btnStop As ImageButton = CType(sender, ImageButton)
    btnStopDelegationOK.CommandArgument = btnStop.CommandArgument
    mpeStopDelegation.Show()
  End Sub
  Protected Sub btnStopDelegationOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim btnStopDelegationOK As Button = CType(sender, Button)
    Dim objDelegation As New Employee
    Dim objMessage As MessageObject = Nothing

    If btnStopDelegationOK.CommandArgument <> "" Then
      objDelegation = EmployeeManager.GetRequesterDelegation(btnStopDelegationOK.CommandArgument, objMessage)
      If objMessage.MsgCode <> "" Then
        ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), "E")
        Exit Sub
      End If
      'objDelegation.Action = "UPDATE"
      'Dim dtFrom As Date = CDate(objDelegation.Delegate_Period_From)
      ''If dtFrom > Date.Now Then objDelegation.Delegate_Period_From = Format(DateAdd(DateInterval.Day, -1, Date.Now), GeneralManager.GetDateTimeEntryFormatConfig)
      ''objDelegation.Delegate_Period_To = Format(DateAdd(DateInterval.Day, -1, Date.Now), GeneralManager.GetDateTimeEntryFormatConfig)
      'If dtFrom > Date.Now Then objDelegation.Delegate_Period_From = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      'objDelegation.Delegate_Period_To = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

      objMessage = EmployeeManager.DeleteRequesterDelegation(objDelegation)

      If (objMessage.MsgCode = "") Then '--- Check For Error    
        EmployeeManager.SendEmailStopDelegation(objDelegation)
        gvwDelegation.EditIndex = -1
        gvwDelegation.DataBind()
      Else
        ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), "E")
      End If
    End If
  End Sub


  Protected Sub btnAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    EnabledAddNewServer(True)
    '----prevent multiple click
    btnAddDelegation.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnAddDelegation, Nothing) + ";")

    '----End prevent multiple click
  End Sub

  Protected Sub btnCancelDelegation_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    EnabledAddNewServer(False)
  End Sub

  Protected Sub btnAddDelegation_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    If Not Page.IsValid Then Exit Sub

    Dim objDelegation As New Employee
    Dim objMessage As MessageObject = Nothing

    objDelegation.Action = "INSERT"
    objDelegation.Company_Code = GeneralManager.GetCurrentCompanyCode
    objDelegation.Requester_ID = lstRequesterNew.SelectedValue
    objDelegation.Requester_Name = lstRequesterNew.SelectedItem.Text
    objDelegation.Delegatee_ID = lstDelegateeNew.SelectedValue
    objDelegation.Delegatee_Name = lstDelegateeNew.SelectedItem.Text
    objDelegation.Delegate_Period_From = txtPeriodFromNew.Text
    objDelegation.Delegate_Period_To = txtPeriodToNew.Text

    objMessage = EmployeeManager.InsertUpdateRequesterDelegation(objDelegation)

    If (objMessage.MsgCode = "") Then '--- Check For Error   
      '--- Notify Delegatee
      EmployeeManager.SendEmailAddNewDelegation(objDelegation)
      EnabledAddNewServer(False)
      RefreshGridServer()
    Else

      Dim strMsg As String = Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode)

      If objMessage.MsgBody = "" Then
        ShowMessage(strMsg, "E")
      Else
        ShowMessage(objMessage.MsgBody, "E")
      End If
    End If
  End Sub

#End Region

#Region "OnChanged Handlers"

  Protected Sub cvPeriodFromNew_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtPeriodFromNew.Text) Then
      Dim dtFrom As Date = CDate(txtPeriodFromNew.Text)
      Dim dtNow As Date = New Date(Date.Now.Year, Date.Now.Month, Date.Now.Day, 0, 0, 0)
      If dtFrom >= dtNow Then
        args.IsValid = True
      Else
        args.IsValid = False
      End If
    Else
      args.IsValid = False
    End If
  End Sub

  Protected Sub cvPeriodToNew_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtPeriodToNew.Text) Then
      Dim dtTo As Date = CDate(txtPeriodToNew.Text)
      Dim dtNow As Date = New Date(Date.Now.Year, Date.Now.Month, Date.Now.Day, 0, 0, 0)
      If dtTo >= dtNow Then
        args.IsValid = True
      Else
        args.IsValid = False
      End If
    Else
      args.IsValid = False
    End If
    If args.IsValid = True Then
      If txtPeriodFromNew.Text IsNot String.Empty And txtPeriodToNew.Text IsNot String.Empty Then
        Dim dtFrom As DateTime
        Dim dtTo As DateTime
        Try
          Dim objCultureInfo As New System.Globalization.CultureInfo(GeneralManager.GetCultureCode)
          dtFrom = Convert.ToDateTime(txtPeriodFromNew.Text, objCultureInfo)
          dtTo = Convert.ToDateTime(txtPeriodToNew.Text, objCultureInfo)
          If dtTo < dtFrom Then
            args.IsValid = False
          Else
            args.IsValid = True
          End If
        Catch ex As Exception
          args.IsValid = False
        End Try
      Else
        args.IsValid = True
      End If
    End If

  End Sub

  Protected Sub cvPeriodFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtPeriodFrom As TextBox = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(2).FindControl("txtPeriodFrom"), TextBox)
    If IsDate(txtPeriodFrom.Text) Then
      Dim dtFrom As Date = CDate(txtPeriodFrom.Text)
      Dim dtNow As Date = New Date(Date.Now.Year, Date.Now.Month, Date.Now.Day, 0, 0, 0)
      If dtFrom >= dtNow Then
        args.IsValid = True
      Else
        args.IsValid = False
      End If
    Else
      args.IsValid = False
    End If
  End Sub

  Protected Sub cvPeriodFromMulti_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim cvPeriodFromMulti As CustomValidator = CType(source, CustomValidator)
    Dim txtPeriodFrom As TextBox = CType(FindControl(cvPeriodFromMulti.UniqueID.Remove(cvPeriodFromMulti.UniqueID.LastIndexOf("$") + 1, cvPeriodFromMulti.UniqueID.Length - cvPeriodFromMulti.UniqueID.LastIndexOf("$") - 1) & "txtPeriodFrom"), TextBox)
    If IsDate(txtPeriodFrom.Text) Then
      Dim dtFrom As Date = CDate(txtPeriodFrom.Text)
      Dim dtNow As Date = New Date(Date.Now.Year, Date.Now.Month, Date.Now.Day, 0, 0, 0)
      If dtFrom >= dtNow Then
        args.IsValid = True
      Else
        args.IsValid = False
      End If
    Else
      args.IsValid = False
    End If
  End Sub

  Protected Sub cvPeriodTo_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtPeriodFrom As TextBox = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(2).FindControl("txtPeriodFrom"), TextBox)
    Dim txtPeriodTo As TextBox = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(2).FindControl("txtPeriodTo"), TextBox)
    If IsDate(txtPeriodTo.Text) Then
      Dim dtTo As Date = CDate(txtPeriodTo.Text)
      Dim dtNow As Date = New Date(Date.Now.Year, Date.Now.Month, Date.Now.Day, 0, 0, 0)
      If dtTo >= dtNow Then
        args.IsValid = True
      Else
        args.IsValid = False
      End If
    Else
      args.IsValid = False
    End If
    If txtPeriodFrom.Text IsNot String.Empty And txtPeriodTo.Text IsNot String.Empty Then
      Dim dtFrom As DateTime
      Dim dtTo As DateTime
      Try
        Dim objCultureInfo As New System.Globalization.CultureInfo(GeneralManager.GetCultureCode)
        dtFrom = Convert.ToDateTime(txtPeriodFrom.Text, objCultureInfo)
        dtTo = Convert.ToDateTime(txtPeriodTo.Text, objCultureInfo)
        If dtTo < dtFrom Then
          args.IsValid = False
        Else
          args.IsValid = True
        End If
      Catch ex As Exception
        args.IsValid = False
      End Try
    Else
      args.IsValid = True
    End If
  End Sub

  Protected Sub cvPeriodToMulti_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim cvPeriodToMulti As CustomValidator = CType(source, CustomValidator)
    Dim txtPeriodFrom As TextBox = CType(FindControl(cvPeriodToMulti.UniqueID.Remove(cvPeriodToMulti.UniqueID.LastIndexOf("$") + 1, cvPeriodToMulti.UniqueID.Length - cvPeriodToMulti.UniqueID.LastIndexOf("$") - 1) & "txtPeriodFrom"), TextBox)
    Dim txtPeriodTo As TextBox = CType(FindControl(cvPeriodToMulti.UniqueID.Remove(cvPeriodToMulti.UniqueID.LastIndexOf("$") + 1, cvPeriodToMulti.UniqueID.Length - cvPeriodToMulti.UniqueID.LastIndexOf("$") - 1) & "txtPeriodTo"), TextBox)
    If IsDate(txtPeriodTo.Text) Then
      Dim dtTo As Date = CDate(txtPeriodTo.Text)
      Dim dtNow As Date = New Date(Date.Now.Year, Date.Now.Month, Date.Now.Day, 0, 0, 0)
      If dtTo >= dtNow Then
        args.IsValid = True
      Else
        args.IsValid = False
      End If
    Else
      args.IsValid = False
    End If
    If txtPeriodFrom.Text IsNot String.Empty And txtPeriodTo.Text IsNot String.Empty Then
      Dim dtFrom As DateTime
      Dim dtTo As DateTime
      Try
        Dim objCultureInfo As New System.Globalization.CultureInfo(GeneralManager.GetCultureCode)
        dtFrom = Convert.ToDateTime(txtPeriodFrom.Text, objCultureInfo)
        dtTo = Convert.ToDateTime(txtPeriodTo.Text, objCultureInfo)
        If dtTo < dtFrom Then
          args.IsValid = False
        Else
          args.IsValid = True
        End If
      Catch ex As Exception
        args.IsValid = False
      End Try
    Else
      args.IsValid = True
    End If
  End Sub

  Protected Sub cvDelegateeNew_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If lstRequesterNew.SelectedValue = lstDelegateeNew.SelectedValue Then
      args.IsValid = False
    Else
      args.IsValid = True
    End If
  End Sub

  Protected Sub cvDelegatee_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim lstRequester As DropDownList = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(1).FindControl("lstRequester"), DropDownList)
    Dim lstDelegatee As DropDownList = CType(gvwDelegation.Rows(gvwDelegation.EditIndex).Cells(1).FindControl("lstDelegatee"), DropDownList)
    If lstRequester.SelectedValue = lstDelegatee.SelectedValue Then
      args.IsValid = False
    Else
      args.IsValid = True
    End If
  End Sub

  Protected Sub cvDelegateeMulti_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim cvDelegateeMulti As CustomValidator = CType(source, CustomValidator)
    Dim lstRequester As DropDownList = CType(FindControl(cvDelegateeMulti.UniqueID.Remove(cvDelegateeMulti.UniqueID.LastIndexOf("$") + 1, cvDelegateeMulti.UniqueID.Length - cvDelegateeMulti.UniqueID.LastIndexOf("$") - 1) & "lstRequester"), DropDownList)
    Dim lstDelegatee As DropDownList = CType(FindControl(cvDelegateeMulti.UniqueID.Remove(cvDelegateeMulti.UniqueID.LastIndexOf("$") + 1, cvDelegateeMulti.UniqueID.Length - cvDelegateeMulti.UniqueID.LastIndexOf("$") - 1) & "lstDelegatee"), DropDownList)

    If lstRequester.SelectedValue = lstDelegatee.SelectedValue Then
      args.IsValid = False
    Else
      args.IsValid = True
    End If
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwDelegation_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwDelegation.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim lstRequester As DropDownList = CType(e.Row.Cells(0).FindControl("lstRequester"), DropDownList)
      Dim lstDelegatee As DropDownList = CType(e.Row.Cells(0).FindControl("lstDelegatee"), DropDownList)
      Dim cexPeriodFrom As AjaxControlToolkit.CalendarExtender = CType(e.Row.Cells(0).FindControl("cexPeriodFrom"), AjaxControlToolkit.CalendarExtender)
      Dim cexPeriodTo As AjaxControlToolkit.CalendarExtender = CType(e.Row.Cells(0).FindControl("cexPeriodTo"), AjaxControlToolkit.CalendarExtender)
      Dim txtPeriodFrom As TextBox = CType(e.Row.Cells(2).FindControl("txtPeriodFrom"), TextBox)
      Dim txtPeriodTo As TextBox = CType(e.Row.Cells(3).FindControl("txtPeriodTo"), TextBox)
      Dim btnStop As ImageButton = CType(e.Row.Cells(4).FindControl("btnStop"), ImageButton)
      If txtRequesterID.Value <> "" Then
        lstRequester.Enabled = False
        lstDelegatee.Items.Remove(lstDelegatee.Items.FindByValue(GeneralManager.GetCurrentUserID))
        If lstDelegatee.Items.FindByValue(txtRequesterID.Value) Is Nothing Then
          lstDelegatee.Items.Add(txtRequesterID.Value)
        End If
      End If

      cexPeriodFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
      cexPeriodTo.Format = GeneralManager.GetDateTimeEntryFormatConfig

      'Dim dtDatePeriodTo As Date = CDate(txtPeriodTo.Text)
      'If dtDatePeriodTo <= Date.Now Then
      '  btnStop.Visible = False
      'End If

      btnStopDelegationOK.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnStopDelegationOK, Nothing) + ";")
      btnStopDelegationOK.CommandArgument = btnStop.CommandArgument
    End If

  End Sub

  Protected Sub gvwDelegation_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvwDelegation.RowEditing
    gvwDelegation.EditIndex = e.NewEditIndex
    gvwDelegation.DataBind()
  End Sub

  Protected Sub gvwDelegation_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwDelegation.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select


    For i = 0 To gvwDelegation.Columns.Count - 1
      gvwDelegation.Columns(i).HeaderText = _
        gvwDelegation.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next


    Select Case e.SortExpression
      Case "Requester_Name"
        gvwDelegation.Columns(0).HeaderText = gvwDelegation.Columns(0).HeaderText + strDirection
      Case "Delegatee_Name"
        gvwDelegation.Columns(1).HeaderText = gvwDelegation.Columns(1).HeaderText + strDirection
      Case "Delegate_From"
        gvwDelegation.Columns(2).HeaderText = gvwDelegation.Columns(2).HeaderText + strDirection
      Case "Delegate_To"
        gvwDelegation.Columns(3).HeaderText = gvwDelegation.Columns(3).HeaderText + strDirection
      Case Else
        gvwDelegation.Columns(0).HeaderText = gvwDelegation.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstRequesterNew_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstRequesterNew.DataBound

    If lstRequesterNew.Items.Count <> 0 Then
      If (lstRequesterNew.Items(0).Value <> "") Then
        Call GeneralManager.AddBlankDropDown(lstRequesterNew, "")
      End If
      Dim objUser As User
      Dim objUserLimitedAdmin As User
      Dim objMessage As MessageObject = New MessageObject
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
      objUserLimitedAdmin = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser Is Nothing And objUserLimitedAdmin Is Nothing Then
        lstRequesterNew.SelectedValue = GeneralManager.GetCurrentUserID
        lstRequesterNew.Enabled = False
        lstRequesterNew.CssClass = "cssDropdownReadOnly"
        lstRequesterNew_SelectedIndexChanged(Me, Nothing)
      End If
    End If
  End Sub


  Protected Sub lstRequesterNew_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstRequesterNew.SelectedIndexChanged
    If lstRequesterNew.SelectedValue <> "" Then
      Dim objUser As User
      Dim objEmployee As Employee
      Dim objMessage As MessageObject = New MessageObject
      objUser = UserManager.GetUser(lstRequesterNew.SelectedValue, objMessage)
      objEmployee = EmployeeManager.GetEmployee(objUser.Employee_ID, objMessage)
      If objEmployee IsNot Nothing Then
        dtsDelegateeList.SelectParameters(1).DefaultValue = objEmployee.OrgStruct_Code
        dtsDelegateeList.SelectParameters(2).DefaultValue = objEmployee.Department_Code
        dtsDelegateeList.SelectParameters(3).DefaultValue = objEmployee.Department_Desc
        dtsDelegateeList.DataBind()
      End If

      lstDelegateeNew.DataSource = dtsDelegateeList
      lstDelegateeNew.DataValueField = "User_ID"
      lstDelegateeNew.DataTextField = "User_Name"
      lstDelegateeNew.DataBind()
      lstDelegateeNew.Items.Remove(lstRequesterNew.SelectedItem)
    Else
      lstDelegateeNew.DataSource = Nothing
      lstDelegateeNew.Items.Clear()
    End If
  End Sub
  Protected Sub lstDelegateeNew_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstDelegateeNew.DataBound


    If lstDelegateeNew.Items.Count <> 0 Then
      If (lstDelegateeNew.Items(0).Value <> "") Then
        Call GeneralManager.AddBlankDropDown(lstDelegateeNew, "")
      End If
    End If
  End Sub

  Protected Sub dtsDelegations_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsDelegations.Selected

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
    Dim objUser As User = Nothing
    Dim objUserLimitedAdmin As User = Nothing
    Dim objMessage As MessageObject = Nothing
    rfvRequesterNew.Enabled = rBlnValue
    rfvDelegateeNew.Enabled = rBlnValue
    rfvPeriodFromNew.Enabled = rBlnValue
    rfvPeriodToNew.Enabled = rBlnValue

    rfvRequesterNew.ErrorMessage = Resources.Message.RequesterRequired
    rfvDelegateeNew.ErrorMessage = Resources.Message.DelegateeRequired
    rfvPeriodFromNew.ErrorMessage = Resources.Message.DelegationPeriodFromRequired
    rfvPeriodToNew.ErrorMessage = Resources.Message.DelegationPeriodToRequired
    cvDelegateeNew.ErrorMessage = Resources.Message.RequesterCheck
    cvPeriodFromNew.ErrorMessage = Resources.Message.InvalidDate
    cvPeriodToNew.ErrorMessage = Resources.Message.InvalidDate

    pnlAddNewDelegation.Visible = rBlnValue
    pnlAddNewDelegationTitle.Visible = rBlnValue
    If rBlnValue = False Then
      lstRequesterNew.SelectedIndex = 0
      lstDelegateeNew.SelectedIndex = 0
      txtPeriodFromNew.Text = ""
      txtPeriodToNew.Text = ""
    Else
      If gvwDelegation.Rows.Count > 0 Then
        pnlAddNewDelegationTitle.Visible = False
      Else
        pnlAddNewDelegationTitle.Visible = True
      End If
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
      objUserLimitedAdmin = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser Is Nothing And objUserLimitedAdmin Is Nothing Then
        lstRequesterNew.SelectedValue = GeneralManager.GetCurrentUserID
        lstRequesterNew.Enabled = False
        lstRequesterNew.CssClass = "cssDropdownReadOnly"
      End If
    End If

  End Sub

  Protected Sub RefreshGridServer()
    gvwDelegation.DataBind()
  End Sub

  Private Sub ShowMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim lblErrorMessage As Label = CType(pnlErrorMessage.FindControl("lblPopupMessage"), Label)
    lblErrorMessage.Text = rStrMessage
    mpeErrorMessage.Show()
  End Sub
  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)

    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)

  End Sub

  Protected Sub CheckRequester()

    Dim objUser As User
    Dim objMessage As MessageObject = New MessageObject

    objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage)
    If objUser Is Nothing Then
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, objMessage)
      If objUser IsNot Nothing Then
        txtRequesterID.Value = GeneralManager.GetCurrentUserID
        lstRequesterNew.SelectedValue = GeneralManager.GetCurrentUserID
        lstRequesterNew.Enabled = False
        lstDelegateeNew.Items.Remove(lstDelegateeNew.Items.FindByValue(GeneralManager.GetCurrentUserID))
      End If
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("RDEL001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewDelegationButton()

    If (UserManager.GetIsRestrictedAccess("RDEL004", True)) Then
      btnAddNew.Enabled = False
      btnAddNew.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditDelegationButton()

    If (UserManager.GetIsRestrictedAccess("RDEL007", True)) Then
      If Not gvwDelegation.HeaderRow Is Nothing Then
        Dim btnMultiEdit As ImageButton = CType(gvwDelegation.HeaderRow.Cells(3).FindControl("btnMultiEdit"), ImageButton)
        btnMultiEdit.Enabled = False
      End If

      For i As Integer = 0 To gvwDelegation.Rows.Count - 1
        Dim btnEdit As ImageButton = CType(gvwDelegation.Rows(i).Cells(3).FindControl("btnEdit"), ImageButton)
        btnEdit.Enabled = False
      Next
    End If

  End Sub

#End Region


End Class


