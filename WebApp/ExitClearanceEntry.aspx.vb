Imports System.IO
Imports System.Collections.Generic
Imports System.Data

Partial Class ExitClearanceEntry
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call CheckParameter()
    Call SetHandler()

  End Sub

  Private Sub CheckSecurity()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures security is taken care.                                   ---
    '---  2. Object authorization will be handled by SetAuthorization sub.                 ---
    '-----------------------------------------------------------------------------------------

    Call UserManager.CheckSecurity()

  End Sub

  Private Sub CheckParameter()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures parameters are correctly passed.                          ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      If Request.QueryString("id") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) And Request.QueryString("id") <> "" Then
          frmExitClearance.DefaultMode = FormViewMode.Edit
          frmExitClearance.DataBind()
        End If
      End If

      If (frmExitClearance.DefaultMode = FormViewMode.Edit) And (frmExitClearance.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetHandler()
    If (frmExitClearance.CurrentMode = FormViewMode.Edit) Then
      AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
      AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
    End If
  End Sub

  Protected Sub frmExitClearance_DataBound() Handles frmExitClearance.DataBound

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

      '--- Control Declarations
      Dim lblPageTitle As Label = CType(frmExitClearance.FindControl("lblPageTitle"), Label)
      Dim lblEmployeeName As Label = CType(frmExitClearance.FindControl("lblEmployeeName"), Label)
      Dim lblLastDayofService As Label = CType(frmExitClearance.FindControl("lblLastDayofService"), Label)
      Dim lblCompany As Label = CType(frmExitClearance.FindControl("lblCompany"), Label)
      Dim lblDepartment As Label = CType(frmExitClearance.FindControl("lblDepartment"), Label)
      Dim lblReportingTo As Label = CType(frmExitClearance.FindControl("lblReportingTo"), Label)
      Dim lblHOD As Label = CType(frmExitClearance.FindControl("lblHOD"), Label)
      Dim btnPrint As Button = CType(frmExitClearance.FindControl("btnPrint"), Button)
      Dim btnClose As Button = CType(frmExitClearance.FindControl("btnClose"), Button)

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenExitClearanceEntry
      Page.Title = Resources.Caption.ScreenExitClearanceEntry
      lblEmployeeName.Text = Resources.Caption.EmployeeName
      lblLastDayofService.Text = Resources.Caption.LastDayofService
      lblCompany.Text = Resources.Caption.CompanyName
      lblDepartment.Text = Resources.Caption.Department
      lblReportingTo.Text = Resources.Caption.Supervisor
      lblHOD.Text = Resources.Caption.HOD
      btnClose.Text = Resources.Caption.ButtonClose
      btnPrint.Text = Resources.Caption.ButtonPrint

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
    '---  2. Please note that the rest of the Check Restriction are controlled in          ---
    '---     Sub btnLockModeUser_Click                                                     ---
    '-----------------------------------------------------------------------------------------

    If (frmExitClearance.CurrentMode = FormViewMode.Edit) Then '--- EDIT
      Dim txtExitClearanceSysNo As HiddenField = CType(frmExitClearance.FindControl("txtExitClearanceSysNo"), HiddenField)
      Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = ExitClearanceManager.GetExitClearanceObjectProperty().Section_ID AndAlso _
                                       Session("gSessionLogin").LockedSection_Key = txtExitClearanceSysNo.Value, True, False)

      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(blnEditMode) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_PrintButton()

      If (blnEditMode) Then
        Call CheckLockedRecord()
      End If

    Else '--- NEW

    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
     
  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

#End Region

#Region "Item Inserted, Updated, Deleted"

  Protected Sub dtsExitClearance_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsExitClearance.Selected
    If e.OutputParameters("rObjMessage").MsgCode = "NoDataIsRetrieved" Then
      GeneralManager.RedirectToErrorPage()
    ElseIf (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub
#End Region

#Region "Button Action"

  Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnSetClear_Command(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.CommandEventArgs)
    Dim strExitClearanceHandler_Code As String = CStr(e.CommandArgument)
    Dim txtSaveExitClearanceHandlerCode As HiddenField = CType(frmExitClearance.FindControl("txtSaveExitClearanceHandlerCode"), HiddenField)
    txtSaveExitClearanceHandlerCode.Value = strExitClearanceHandler_Code
    Dim mpeSaveExitClearance As AjaxControlToolkit.ModalPopupExtender = CType(frmExitClearance.FindControl("mpeSaveExitClearance"), AjaxControlToolkit.ModalPopupExtender)
    mpeSaveExitClearance.Show()
  End Sub

  Protected Sub btnSaveExitClearanceOK_Click()
    Dim txtSaveExitClearanceHandlerCode As HiddenField = CType(frmExitClearance.FindControl("txtSaveExitClearanceHandlerCode"), HiddenField)
    Dim txtExitClearanceSysNo As HiddenField = CType(frmExitClearance.FindControl("txtExitClearanceSysNo"), HiddenField)
    Dim gvwExitClearanceRemark As GridView = CType(frmExitClearance.FindControl("gvwExitClearanceRemark"), GridView)
    Dim objExitClearanceRemark As ExitClearanceRemark = Nothing
    Dim lstExitClearanceDetail As List(Of ExitClearanceDetail) = New List(Of ExitClearanceDetail)
    Dim txtEmployeeID As TextBox = CType(frmExitClearance.FindControl("txtEmployeeID"), TextBox)
    For Each gvrItem As GridViewRow In gvwExitClearanceRemark.Rows
      Dim StrExitClearancehandlercode As String = gvwExitClearanceRemark.DataKeys(gvrItem.RowIndex)("ExitClearanceHandler_Code").ToString()
      If StrExitClearancehandlercode = txtSaveExitClearanceHandlerCode.Value Then
        Dim txtRemark As TextBox = CType(gvrItem.Cells(0).FindControl("txtRemark"), TextBox)
        objExitClearanceRemark = New ExitClearanceRemark
        objExitClearanceRemark.ExitClearance_SysNo = txtExitClearanceSysNo.Value
        objExitClearanceRemark.ExitClearanceHandler_Code = txtSaveExitClearanceHandlerCode.Value
        objExitClearanceRemark.Status = GeneralManager.GetYesCode
        objExitClearanceRemark.Remark = txtRemark.Text
        objExitClearanceRemark.Section_ID = ExitClearanceManager.GetExitClearanceObjectProperty().Section_ID

        Dim gvwExitClearanceDetail As GridView = CType(gvrItem.Cells(0).FindControl("gvwExitClearanceDetail"), GridView)
        Dim objExitClearanceDetail As ExitClearanceDetail = Nothing
        For Each gvrItemDetail As GridViewRow In gvwExitClearanceDetail.Rows
          Dim chkRequest As CheckBox = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
          Dim txtExitClearanceMandatory As HiddenField = CType(gvrItemDetail.Cells(0).FindControl("txtExitClearanceMandatory"), HiddenField)
          If (txtExitClearanceMandatory.Value = GeneralManager.GetYesCode) And (chkRequest.Checked = False) Then
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString("MandatoryValue"), "E")
            Exit Sub
          End If
          If chkRequest.Checked = True Then
            Dim txtExitClearanceChecklistCode As HiddenField = CType(gvrItemDetail.Cells(0).FindControl("txtExitClearanceChecklistCode"), HiddenField)
            objExitClearanceDetail = New ExitClearanceDetail
            objExitClearanceDetail.ExitClearance_SysNo = txtExitClearanceSysNo.Value
            objExitClearanceDetail.ExitClearanceCheckList_Code = txtExitClearanceChecklistCode.Value
            objExitClearanceDetail.ExitClearanceCheckList_Value = GeneralManager.GetYesCode
            lstExitClearanceDetail.Add(objExitClearanceDetail)
          End If
        Next
      End If
    Next

    If objExitClearanceRemark Is Nothing = False Then
      Dim objMessage As MessageObject = Nothing
      objMessage = ExitClearanceManager.UpdateExitClearance(txtExitClearanceSysNo.Value, txtEmployeeID.Text, objExitClearanceRemark, lstExitClearanceDetail)
      If objMessage.MsgCode <> "" Then
        If objMessage.MsgType = "W" Then
          Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        Else
          Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        End If
        Exit Sub
      End If

      Response.Redirect("ExitClearanceEntry.aspx?id=" & txtExitClearanceSysNo.Value)
    End If

  End Sub

  Protected Sub btnPrint_Click()
    Dim txtExitClearanceSysNo As HiddenField = CType(frmExitClearance.FindControl("txtExitClearanceSysNo"), HiddenField)
    Dim objMessage As MessageObject = Nothing
    Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=EXITCLEARANCEFORM&stat=I&para1=" & txtExitClearanceSysNo.Value & " ','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

  End Sub

  Protected Sub btnLockMode_Click()

    Dim btnLockMode As Button = CType(frmExitClearance.FindControl("btnLockMode"), Button)

    If (btnLockMode.CommandArgument = "View") Then
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()
      Call CheckRestriction_EditMode_PrintButton()
    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_PrintButton()
    End If
    frmExitClearance.DataBind()
  End Sub
#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------
    Response.Redirect("ExitClearanceBrowse.aspx")
  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------
    Dim btnLockMode As Button = CType(frmExitClearance.FindControl("btnLockMode"), Button)
    Dim btnClose As Button = CType(frmExitClearance.FindControl("btnClose"), Button)

    btnClose.Visible = Not rBlnValue
    btnClose.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
    If (rBlnValue) Then
      btnLockMode.CommandArgument = "View"
      btnLockMode.Text = Resources.Caption.ViewMode
      btnLockMode.CssClass = "cssButtonMid" 
    Else
      btnLockMode.CommandArgument = "Edit"
      btnLockMode.Text = Resources.Caption.EditMode
      btnLockMode.CssClass = "cssButton" 

    End If
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    'LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
    Call CheckRestriction_EditMode_Screen()

  End Sub

  Private Sub EnableDisableGridViewHyperlink(ByVal rBlnEdit As Boolean)
    Dim gvwExitClearanceRemark As GridView = CType(frmExitClearance.FindControl("gvwExitClearanceRemark"), GridView)
    Dim gvrItem As GridViewRow
    Dim chkRequest As CheckBox
    For Each gvrItem In gvwExitClearanceRemark.Rows
      Dim StrExitClearancehandlercode As String = gvwExitClearanceRemark.DataKeys(gvrItem.RowIndex)("ExitClearanceHandler_Code").ToString()
      Dim gvwExitClearanceDetail As GridView = CType(gvrItem.Cells(0).FindControl("gvwExitClearanceDetail"), GridView)

      dtsExitClearanceDetail.SelectParameters().Item("rStrExitClearancehandlercode").DefaultValue = StrExitClearancehandlercode
      gvwExitClearanceDetail.DataSource = dtsExitClearanceDetail
      gvwExitClearanceDetail.DataBind()
      
      Dim btnSetClear As Button = CType(gvrItem.Cells(0).FindControl("btnSetClear"), Button)
      Dim txtRemark As TextBox = CType(gvrItem.Cells(0).FindControl("txtRemark"), TextBox)
      Dim hlkPendingItem As HyperLink = CType(gvrItem.Cells(0).FindControl("hlkPendingItem"), HyperLink)
      hlkPendingItem.Enabled = Not rBlnEdit
      txtRemark.ReadOnly = Not rBlnEdit
      btnSetClear.Visible = rBlnEdit
      btnSetClear.CssClass = IIf(rBlnEdit, "cssButton", "cssButtonDisabled") 

      For Each gvrItemDetail In gvwExitClearanceDetail.Rows
        chkRequest = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
        chkRequest.Enabled = rBlnEdit
      Next

       
    Next

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

#Region "Other Events"

  Protected Sub gvwExitClearanceRemark_RowDataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim txtExitClearanceSysNo As HiddenField = CType(frmExitClearance.FindControl("txtExitClearanceSysNo"), HiddenField)
    Dim btnLockMode As Button = CType(frmExitClearance.FindControl("btnLockMode"), Button)
    Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = ExitClearanceManager.GetExitClearanceObjectProperty().Section_ID AndAlso _
                                     Session("gSessionLogin").LockedSection_Key = txtExitClearanceSysNo.Value, True, False)

    Call EnableDisableGridViewHyperlink(blnEditMode)
    Dim txtEmployeeID As TextBox = CType(frmExitClearance.FindControl("txtEmployeeID"), TextBox)
    Dim txtExitClearanceStatus As HiddenField = CType(frmExitClearance.FindControl("txtExitClearanceStatus"), HiddenField)
    Dim txtReportingToID As HiddenField = CType(frmExitClearance.FindControl("txtReportingToID"), HiddenField)
    Dim txtHODID As HiddenField = CType(frmExitClearance.FindControl("txtHODID"), HiddenField)
    Dim btnPrint As Button = CType(frmExitClearance.FindControl("btnPrint"), Button)
    Dim gvwExitClearanceRemark As GridView = CType(frmExitClearance.FindControl("gvwExitClearanceRemark"), GridView)
    Dim objMessage As MessageObject = Nothing
    Dim blnHRActive As Boolean = True
    Dim blnActiveUser As Boolean = False
    Dim objHRGroup As User = Nothing

    objHRGroup = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, objMessage)

    If objHRGroup Is Nothing Then btnPrint.Visible = False

    Dim lstActiveSystemAccess As List(Of SystemAccess) = SystemAccessManager.GetActiveSystemAccessS(txtEmployeeID.Text, objMessage, "")
    blnActiveUser = IIf(lstActiveSystemAccess.Count > 0, True, False)

    If txtExitClearanceStatus.Value = GeneralManager.GetStatusInactive Then
      gvwExitClearanceRemark.Enabled = False

      btnPrint.Visible = False
    Else
      For Each gvrItem As GridViewRow In gvwExitClearanceRemark.Rows
        Dim StrExitClearancehandlercode As String = gvwExitClearanceRemark.DataKeys(gvrItem.RowIndex)("ExitClearanceHandler_Code").ToString()
        Dim gvwExitClearanceDetail As GridView = CType(gvrItem.Cells(0).FindControl("gvwExitClearanceDetail"), GridView)

        dtsExitClearanceDetail.SelectParameters().Item("rStrExitClearancehandlercode").DefaultValue = StrExitClearancehandlercode
        gvwExitClearanceDetail.DataSource = dtsExitClearanceDetail
        gvwExitClearanceDetail.DataBind()

        Dim txtTotalPendingItems As HiddenField = CType(gvrItem.Cells(0).FindControl("txtTotalPendingItems"), HiddenField)
        Dim txtHandOverSysNo As HiddenField = CType(gvrItem.Cells(0).FindControl("txtHandOverSysNo"), HiddenField)
        Dim btnSetClear As Button = CType(gvrItem.Cells(0).FindControl("btnSetClear"), Button)
        Dim txtRemark As TextBox = CType(gvrItem.Cells(0).FindControl("txtRemark"), TextBox)
        Dim hlkPendingItem As HyperLink = CType(gvrItem.Cells(0).FindControl("hlkPendingItem"), HyperLink)
        Dim hlkMassUserAccess As HyperLink = CType(gvrItem.Cells(0).FindControl("hlkMassUserAccess"), HyperLink)

        If btnSetClear IsNot Nothing Then btnSetClear.Text = Resources.Caption.ButtonSetAsClear

        If txtTotalPendingItems.Value > 0 Then
          btnSetClear.Visible = False
          btnSetClear.CssClass = "cssButtonDisabled"
          btnSetClear.Text = Resources.Caption.ButtonSetAsClear
          txtRemark.ReadOnly = True
          hlkPendingItem.Text = txtTotalPendingItems.Value.ToString.Trim + IIf(txtTotalPendingItems.Value = 1, " Item", " Items")
          'hlkPendingItem.Target = "_blank" 
          hlkPendingItem.NavigateUrl = "~\HandoverItemEntry.aspx?id=" + txtHandOverSysNo.Value + "&s=" + txtExitClearanceSysNo.Value
          'hlkPendingItem.Visible = True
          For Each gvrItemDetail As GridViewRow In gvwExitClearanceDetail.Rows
            Dim chkRequest As CheckBox = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
            chkRequest.Enabled = False
          Next
        Else
          'btnSetClear.Enabled = True
          'btnSetClear.CssClass = "cssButton"
          hlkPendingItem.Visible = False
          hlkPendingItem.Text = ""
          hlkPendingItem.NavigateUrl = ""
        End If
        Dim lblStatus As Label = CType(gvrItem.Cells(0).FindControl("lblStatus"), Label)

        If String.Compare(lblStatus.Text, Resources.Caption.Pending, True) = 0 Then
          lblStatus.ForeColor = Drawing.Color.Red
          'txtRemark.ReadOnly = False
        Else
          lblStatus.ForeColor = Drawing.Color.Green
          btnSetClear.Visible = False
          btnSetClear.CssClass = "cssButtonDisabled"
          txtRemark.ReadOnly = True
          For Each gvrItemDetail As GridViewRow In gvwExitClearanceDetail.Rows
            Dim chkRequest As CheckBox = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
            chkRequest.Enabled = False
          Next
        End If

        If StrExitClearancehandlercode <> GeneralManager.GetExitClearanceHandlerHR Then
          If String.Compare(lblStatus.Text, Resources.Caption.Pending, True) = 0 Then
            blnHRActive = False
          End If
        Else

          If blnHRActive = False And String.Compare(lblStatus.Text, Resources.Caption.Pending, True) Then
            btnSetClear.Visible = False
            btnSetClear.CssClass = "cssButtonDisabled"
            txtRemark.ReadOnly = True
            For Each gvrItemDetail As GridViewRow In gvwExitClearanceDetail.Rows
              Dim chkRequest As CheckBox = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
              chkRequest.Enabled = False
            Next
          End If

          If objHRGroup Is Nothing Then
            btnSetClear.Visible = False
            btnSetClear.CssClass = "cssButtonDisabled"
            txtRemark.ReadOnly = True
            For Each gvrItemDetail As GridViewRow In gvwExitClearanceDetail.Rows
              Dim chkRequest As CheckBox = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
              chkRequest.Enabled = False
            Next
          End If

        End If

        If StrExitClearancehandlercode = GeneralManager.GetExitClearanceHandlerSupervisor Then
          If txtReportingToID.Value <> GeneralManager.GetCurrentUserID And txtHODID.Value <> GeneralManager.GetCurrentUserID Then
            Dim blnDelegate As Boolean = False
            Dim lstDelegateeSup As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(txtReportingToID.Value, objMessage)
            Dim lstDelegateeHOD As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(txtHODID.Value, objMessage)
            For Each objEmp As Employee In lstDelegateeSup
              If objEmp.Delegatee_ID = GeneralManager.GetCurrentUserID Then
                blnDelegate = True
              End If
            Next
            If blnDelegate = False Then
              For Each objEmp As Employee In lstDelegateeHOD
                If objEmp.Delegatee_ID = GeneralManager.GetCurrentUserID Then
                  blnDelegate = True
                End If
              Next
            End If

            If blnDelegate = False Then
              btnSetClear.Visible = False
              btnSetClear.CssClass = "cssButtonDisabled"
              txtRemark.ReadOnly = True
              For Each gvrItemDetail As GridViewRow In gvwExitClearanceDetail.Rows
                Dim chkRequest As CheckBox = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
                chkRequest.Enabled = False
              Next
            End If
          Else
            If lblStatus.Text <> GeneralManager.GetExitClearancePendingStatus And objHRGroup Is Nothing Then btnLockMode.Visible = False
          End If
        ElseIf StrExitClearancehandlercode = GeneralManager.GetExitClearanceHandlerHR Then

          If objHRGroup Is Nothing Then
            btnSetClear.Visible = False
            btnSetClear.CssClass = "cssButtonDisabled"
            txtRemark.ReadOnly = True
            For Each gvrItemDetail As GridViewRow In gvwExitClearanceDetail.Rows
              Dim chkRequest As CheckBox = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
              chkRequest.Enabled = False
            Next
          Else
            If String.Compare(lblStatus.Text, Resources.Caption.Pending, True) <> 0 Then btnLockMode.Visible = False
          End If
        Else

          If UserManager.IsHandlerActive(GeneralManager.GetCurrentUserID, StrExitClearancehandlercode, objMessage) = False Then
            btnSetClear.Visible = False
            btnSetClear.CssClass = "cssButtonDisabled"
            txtRemark.ReadOnly = True
            For Each gvrItemDetail As GridViewRow In gvwExitClearanceDetail.Rows
              Dim chkRequest As CheckBox = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
              chkRequest.Enabled = False
            Next
          Else
            If String.Compare(lblStatus.Text, Resources.Caption.Pending, True) <> 0 And objHRGroup Is Nothing Then btnLockMode.Visible = False
          End If

          hlkPendingItem.Enabled = False

          If StrExitClearancehandlercode = GeneralManager.GetExitClearanceHandlerHR And UserManager.IsHandlerActive(GeneralManager.GetCurrentUserID, StrExitClearancehandlercode, objMessage) Then
            'btnPrint.Visible = True
            'btnPrint.CssClass = "cssButtonMid"
            hlkPendingItem.Enabled = True
          End If
          If StrExitClearancehandlercode = GeneralManager.GetExitClearanceHandlerSupervisor And UserManager.IsHandlerActive(GeneralManager.GetCurrentUserID, StrExitClearancehandlercode, objMessage) Then
            If txtTotalPendingItems.Value > 0 Then
              hlkPendingItem.Enabled = True
            End If

          End If
          If StrExitClearancehandlercode = GeneralManager.GetExitClearanceHandlerITHD And UserManager.IsHandlerActive(GeneralManager.GetCurrentUserID, StrExitClearancehandlercode, objMessage) Then
            If (blnActiveUser) Then
              hlkMassUserAccess.Text = "Mass User Access"
              hlkMassUserAccess.NavigateUrl = "~\DisableUserAccess.aspx?id=" & txtEmployeeID.Text
              hlkMassUserAccess.Visible = True

              'Indri 20141029 WI 1450 - disable set clear button when there's active account
              btnSetClear.Visible = False
              btnSetClear.CssClass = "cssButtonDisabled"
              txtRemark.ReadOnly = True
              For Each gvrItemDetail As GridViewRow In gvwExitClearanceDetail.Rows
                Dim chkRequest As CheckBox = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
                chkRequest.Enabled = False
              Next
            End If
            If txtTotalPendingItems.Value > 0 Then
              hlkPendingItem.Enabled = True
            End If
          End If
          If StrExitClearancehandlercode = GeneralManager.GetExitClearanceHandlerCORSEC And UserManager.IsHandlerActive(GeneralManager.GetCurrentUserID, StrExitClearancehandlercode, objMessage) Then
            If txtTotalPendingItems.Value > 0 Then
              hlkPendingItem.Enabled = True
            End If
          End If
          If StrExitClearancehandlercode = GeneralManager.GetExitClearanceHandlerAdmin And UserManager.IsHandlerActive(GeneralManager.GetCurrentUserID, StrExitClearancehandlercode, objMessage) Then
            'btnPrint.Visible = True
            'btnPrint.CssClass = "cssButtonMid"
            hlkPendingItem.Enabled = True
          End If
        End If

        txtRemark.CssClass = IIf(txtRemark.ReadOnly = True, "cssTextBoxReadOnly", "cssTextBox")

        If btnSetClear.Visible = False Then
          For Each gvrItemDetail As GridViewRow In gvwExitClearanceDetail.Rows
            Dim chkRequest As CheckBox = CType(gvrItemDetail.Cells(0).FindControl("chkRequest"), CheckBox)
            chkRequest.Enabled = False
          Next
        End If
      Next




      Dim objExitClearances As List(Of ExitClearanceRemark)
      'Dim objExitClearance As ExitClearanceRemark
      objExitClearances = ExitClearanceRemarkManager.GetExitClearanceRemarks(txtExitClearanceSysNo.Value, objMessage)

      '[Fransisca commented] allow HR to print, even if the clearance hasn't complete yet 
      'For Each objExitClearance In objExitClearances
      '  If objExitClearance.Status = GeneralManager.GetNoCode Then
      '    btnPrint.Enabled = False
      '    btnPrint.CssClass = "cssButtonDisabled"
      '    Exit Sub
      '  End If
      'Next
    End If

  End Sub

  Protected Sub gvwExitClearanceDetail_RowDataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim LblLegend As Label = CType(frmExitClearance.FindControl("LblLegend"), Label)
    Dim LblLegend1 As Label = CType(frmExitClearance.FindControl("LblLegend1"), Label)
    LblLegend1.Text = Resources.Caption.Mandatory
    For Each gvrItem As GridViewRow In sender.Rows
      Dim txtExitClearanceChecklistValue As HiddenField = CType(gvrItem.Cells(0).FindControl("txtExitClearanceChecklistValue"), HiddenField)
      Dim chkRequest As CheckBox = CType(gvrItem.Cells(0).FindControl("chkRequest"), CheckBox)
      If txtExitClearanceChecklistValue.Value = GeneralManager.GetYesCode Then
        chkRequest.Checked = True
      Else
        chkRequest.Checked = False
      End If
      Dim txtExitClearanceMandatory As HiddenField = CType(gvrItem.Cells(0).FindControl("txtExitClearanceMandatory"), HiddenField)
      Dim lblMandatory As Label = CType(gvrItem.Cells(0).FindControl("lblMandatory"), Label)
      If txtExitClearanceMandatory.Value = GeneralManager.GetYesCode Then
        lblMandatory.Visible = True
        LblLegend.Visible = True
        LblLegend1.Visible = True
      Else
        lblMandatory.Visible = False
      End If
    Next
  End Sub

  Protected Sub gvwExitClearanceRemark_RowDataBound1(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
    If e.Row.RowType = DataControlRowType.Header Then
      e.Row.Cells(0).Text = Resources.Caption.Department
      e.Row.Cells(1).Text = Resources.Caption.Status
      e.Row.Cells(2).Text = Resources.Caption.CheckList
    ElseIf e.Row.RowType = DataControlRowType.DataRow Then
      Dim lblRemark As Label = CType(e.Row.Cells(2).FindControl("lblRemark"), Label)
      lblRemark.Text = Resources.Caption.Remark
    End If

  End Sub
#End Region

#Region "Locking & Timers"

  Protected Sub tmrSessionExpiration_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session expiration timer is up.                 ---
    '-----------------------------------------------------------------------------------------

    tmrSessionExpiration.Enabled = False
    popShowSessionExtensionPopup.Hide()
    popShowSessionExpirationPopup.Show(Resources.Message.SessionExpiration, "I")
    Call UnlockRecord()

  End Sub

  Protected Sub tmrSessionExtension_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '-----------------------------------------------------------------------------------------
    '---  1. This section is triggered when session extension / warning popup timer is up.  ---
    '-----------------------------------------------------------------------------------------

    tmrSessionExtension.Enabled = False
    popShowSessionExtensionPopup.Show(Resources.Message.SessionExtension, "C")

  End Sub

  Protected Sub SessionExpirationOK(ByVal sender As Object, ByVal e As System.EventArgs)

    '---------------------------------------------------------------------------------------------
    '---  1. This section will be triggered when user clicks on OK button (expiration prompt).  ---
    '---------------------------------------------------------------------------------------------

    Call BackToBrowsePage()

  End Sub

  Protected Sub SessionExtensionOK(ByVal sender As Object, ByVal e As System.EventArgs)

    '--------------------------------------------------------------------------------------------
    '---  1. This section will be triggered when user clicks on OK button (extension prompt).  ---
    '--------------------------------------------------------------------------------------------

    Dim txtCompanyCode As HiddenField = CType(frmExitClearance.FindControl("txtCompanyCode"), HiddenField)
    Dim txtExitClearanceSysNo As HiddenField = CType(frmExitClearance.FindControl("txtExitClearanceSysNo"), HiddenField)
    Dim objMessage As MessageObject = Nothing

    Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, ExitClearanceManager.GetExitClearanceObjectProperty().Section_ID, txtExitClearanceSysNo.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

  End Sub

  Private Sub CheckLockedRecord()

    '--------------------------------------------------------------------------------------------
    '---  1. This section checks whether or not record is being locked.                        ---
    '---  2. If not locked, then lock the record now.                                         ---
    '---  3. If locked, check whether was it locked by the same user. if yes then reactivate. ---
    '---  4. If locked by other people then check the expiration, if expire then release.     ---
    '---  5. If locked by other people and not expire, then pop-up a message.                 ---
    '---  6. Open a form which is the part of the previous for will be considered as          ---
    '---     continuing the previous lock                                                     ---
    '--------------------------------------------------------------------------------------------
    Dim objMessage As MessageObject = Nothing

    Try

      Dim objLocking As Locking = Nothing
      Dim txtCompanyCode As HiddenField = CType(frmExitClearance.FindControl("txtCompanyCode"), HiddenField)
      Dim txtExitClearanceSysNo As HiddenField = CType(frmExitClearance.FindControl("txtExitClearanceSysNo"), HiddenField)
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = ExitClearanceManager.GetExitClearanceObjectProperty().Section_ID
      Dim strExitClearanceSysNo As String = txtExitClearanceSysNo.Value

      objLocking = LockingManager.GetLocking(strSessionID, strExitClearanceSysNo, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(txtCompanyCode.Value, strSessionID, strExitClearanceSysNo, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

      Else '--- Reactivate previous locked-record
        If (objLocking.Using_Previous_Session = "Y") Then
          Call SetEnableLockUnlockButton(True)
          If HttpContext.Current.Session("gSessionLogin").LockedStarting_Time = "" Then
            '--- Reactivate previous session
            Call LockingManager.ReactivatePreviousLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
          Else
            '--- Continue previous session
            Call LockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
          End If
        Else '--- Show locked-record message
          strLockedMessage = strLockedMessage & Resources.Message.LockLine01 & " " & objLocking.User_Name & " " & Resources.Message.LockLine02 & " " & Format(Convert.ToDateTime(objLocking.Locked_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
          Call ShowPopupMessage(strLockedMessage, "I")
        End If
      End If

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

  Private Sub UnlockRecord()

    '--------------------------------------------------------------------------------------------
    '---  1. This section unlocks locked-record.                                               ---
    '--------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      Dim txtCompanyCode As HiddenField = CType(frmExitClearance.FindControl("txtCompanyCode"), HiddenField)
      Dim txtExitClearanceSysNo As HiddenField = CType(frmExitClearance.FindControl("txtExitClearanceSysNo"), HiddenField)

      Call LockingManager.UnlockRecord(txtCompanyCode.Value, ExitClearanceManager.GetExitClearanceObjectProperty().Section_ID, txtExitClearanceSysNo.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)

    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_EditMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ECHE001", False)
    Dim objMessage As MessageObject = New MessageObject
    'If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupADMIN, objMessage) IsNot Nothing Then
    '  Dim btnLockMode As Button = CType(frmExitClearance.FindControl("btnLockMode"), Button)
    '  btnLockMode.Enabled = False
    '  btnLockMode.CssClass = "cssButtonDisabledMid"
    'End If
  End Sub

  Private Sub CheckRestriction_EditMode_PrintButton()

    Dim btnPrint As Button = CType(frmExitClearance.FindControl("btnPrint"), Button)

    If (UserManager.GetIsRestrictedAccess("ECHE002", True)) Then
      btnPrint.Visible = False
      btnPrint.CssClass = "cssButtonDisabled"
    End If
    Dim objMessage As MessageObject = New MessageObject
    'If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupADMIN, objMessage) IsNot Nothing Then
    '  If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupHR, objMessage) Is Nothing Then
    '    btnPrint.Visible = False
    '    btnPrint.CssClass = "cssButtonDisabled"
    '  End If
    'End If

  End Sub

#End Region


End Class


