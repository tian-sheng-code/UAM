Imports System.Collections.Generic
Imports System.IO

Public Class LockerAssignmentEntry
  Inherits BasePage

  Dim _lock_mode As Boolean = False

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call CheckParameter()
    Call SetHandler()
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

  Private Sub CheckParameter()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures parameters are correctly passed.                          ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      LoadEmployeeList()


      If Request.QueryString("eid") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("eid")) = Request.QueryString("eid")) And Request.QueryString("eid") <> "" Then
          txtSelectedUserID.Value = Request.QueryString("eid")
          txtSelectedUserID_OnValueChanged()
        Else

          'LockingManager.SetEnableDisableMenu(Me.Master, False)

          SetEnableLockUnlockButton(True)
        End If
      Else

        'LockingManager.SetEnableDisableMenu(Me.Master, False)

        SetEnableLockUnlockButton(True)
      End If
      'If txtSelectedUserID IsNot Nothing Then gppUser.TargetControlID = txtSelectedUserID.ClientID

    End If

  End Sub

  Private Sub SetHandler()

    '-----------------------------------------------------------------------------------------
    '---  1. This section loads init box.                                                  ---
    '-----------------------------------------------------------------------------------------

    AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
    AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Control Declarations

      '--- Set Language
      If Not IsPostBack Then
        btnDetailAddNew.Text = Resources.Caption.ButtonAddNew
        btnSaveLockerAssignment.Text = Resources.Caption.ButtonSave
        btnLockModeLockerAssignment.Text = Resources.Caption.ButtonEdit
        btnCloseLockerAssignment.Text = Resources.Caption.ButtonClose
        lblPageTitle.Text = Resources.Caption.ScreenLockerAssignment
        Page.Title = Resources.Caption.ScreenLockerAssignment

        lblUserRole.Text = Resources.Caption.Locker

        gvwDetailEdit.Columns(1).HeaderText = Resources.Caption.Locker
        gvwDetailEdit.EmptyDataText = Resources.Message.GridNoRecord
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
    '---  2. Please note that the rest of the Check Restriction are controlled in          ---
    '---     Sub btnLockModeSystem_Click                                                   ---
    '-----------------------------------------------------------------------------------------

    If Not IsPostBack Then
      Call CheckRestriction_EditMode_Screen()
      Call SetEnableLockUnlockButton(True)
      'Call SetEnableLockUnlockButton(False) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeSystemButton()
    End If


  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    If Not IsPostBack Then
      If Session("SelectedLockerList") Is Nothing Then
        BindGridViewDB()
      Else
        Dim lstLocker As List(Of Locker) = CType(Session("SelectedLockerList"), List(Of Locker))
        BindGridview(lstLocker)
      End If

    End If
  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"


#End Region

#Region "Item Inserted, Updated, Deleted"


#End Region

#Region "Button Action"

  Protected Sub btnCloseLockerAssignment_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnDetailAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    GetUserGroupFromControl(-1)
  End Sub

  Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstLocker As List(Of Locker) = CType(Session("SelectedLockerList"), List(Of Locker))
    Dim txtLockerSysNo As HiddenField = CType(sender.Parent.FindControl("txtLockerSysNo"), HiddenField)

    For intIndex As Integer = 0 To lstLocker.Count - 1
      If lstLocker(intIndex).Locker_SysNo = txtLockerSysNo.Value Then
        lstLocker.RemoveAt(intIndex)
        Exit For
      End If
    Next

    BindGridview(lstLocker)

  End Sub

  Protected Sub btnLockModeLockerAssignment_Click()

    If (btnLockModeLockerAssignment.CommandArgument = "View") Then
      BindGridViewDB()
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()

    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveSystemButton()

    End If

  End Sub

  Protected Sub btnSaveLockerAssignment_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    SaveLockers(True)
  End Sub

#End Region

#Region "Sub / Function"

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

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------
    Session("SelectedLockerList") = Nothing
    Response.Redirect("LockerMasterBrowse.aspx")

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Lock_Mode = rBlnValue
    btnSaveLockerAssignment.Visible = rBlnValue
    'btnCloseLockerAssignment.Visible = Not rBlnValue
    btnCloseLockerAssignment.Visible = True
    btnLockModeLockerAssignment.Visible = False
    btnSaveLockerAssignment.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")

    'btnCloseLockerAssignment.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeLockerAssignment.CommandArgument = "View"
      btnLockModeLockerAssignment.Text = Resources.Caption.ViewMode
      btnLockModeLockerAssignment.CssClass = "cssButton"

    Else
      btnLockModeLockerAssignment.CommandArgument = "Edit"
      btnLockModeLockerAssignment.Text = Resources.Caption.EditMode
      ' LockingManager.SetEnableDisableObjectOnForm(ctrSystemDeptBrowse, rBlnValue)

      btnLockModeLockerAssignment.CssClass = "cssButton"
    End If

    'LockingManager.SetEnableDisableObjectOnForm(ctrSystemDeptBrowse, rBlnValue)
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

  End Sub


  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub LoadEmployeeList()
    If lstEmployee.Items.Count = 0 Then
      Dim objMessage As MessageObject = New MessageObject
      Dim lstEmployeeList As List(Of Employee) = New List(Of Employee)
      lstEmployeeList = EmployeeManager.GetEmployeesExceptPendingExitClearance("", "", "", "", "A", "", "", "", "", objMessage, True, "")

      lstEmployee.DataSource = lstEmployeeList
      lstEmployee.DataValueField = "Employee_ID"
      lstEmployee.DataTextField = "Employee_Name"
      lstEmployee.DataBind()
    End If


  End Sub

#End Region


#Region "OnChanged Handler"
  Protected Sub txtSelectedUserID_OnValueChanged()

    Dim objMessage As MessageObject = New MessageObject


    If Request.QueryString("eid") Is Nothing Then
      Response.Redirect("LockerAssignmentEntry.aspx?eid=" & txtSelectedUserID.Value)
    ElseIf Request.QueryString("eid") <> txtSelectedUserID.Value Then
      Response.Redirect("LockerAssignmentEntry.aspx?eid=" & txtSelectedUserID.Value)
    End If


    txtEmployeeID.Text = txtSelectedUserID.Value
    Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
    Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")

    txtEmployeeName.Text = objEmployee.Employee_Name
    txtCompanyName.Text = objEmployee.OrgStruct_Short_Name
    txtDepartmentName.Text = objEmployee.Department_Desc
    txtReportingToName.Text = objEmployee.ReportingTo_Name
    txtHODName.Text = objEmployee.HOD_Name
    If lstEmployeeEmail.Count > 0 Then
      txtEmailAccount.Text = lstEmployeeEmail.Item(0).Email
    End If

    If txtSelectedUserID.Value <> lstEmployee.SelectedValue Then
      lstEmployee.SelectedValue = txtSelectedUserID.Value
    End If

  End Sub

#End Region

#Region "Other Events"

  Protected Sub lstLockerCode_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    'Dim lstLockerCode As DropDownList = CType(sender, DropDownList)
    'GeneralManager.AddBlankDropDown(lstLockerCode, lstLockerCode.SelectedValue)
  End Sub



  Protected Sub lstLockerCode_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstLockerCode As DropDownList = CType(sender, DropDownList)
    Dim gvrRow As GridViewRow = CType(lstLockerCode.NamingContainer, GridViewRow)
    Dim lblLockerCode As Label = CType(gvrRow.FindControl("lblLockerCode"), Label)
    Dim txtLockerSysNo As HiddenField = CType(gvrRow.FindControl("txtLockerSysNo"), HiddenField)

    txtLockerSysNo.Value = lstLockerCode.SelectedValue.ToString
    lblLockerCode.Text = lstLockerCode.SelectedItem.Text.ToString

    SaveLockers(False)
  End Sub


  Private Sub GetUserGroupFromControl(ByRef i As Integer)
    btnDetailAddNew.Visible = Lock_Mode
    Dim lstLocker As List(Of Locker) = CType(Session("SelectedLockerList"), List(Of Locker))
    If lstLocker Is Nothing Then lstLocker = New List(Of Locker)
    If i < 0 Then
      AddNewRow(i, lstLocker)
    Else : AddNewRow(lstLocker.Count, lstLocker)
    End If

  End Sub

  Public Sub BindGridview(ByVal lstLocker As List(Of Locker))
    Session("SelectedLockerList") = lstLocker
    gvwDetailEdit.DataSource = lstLocker
    gvwDetailEdit.DataBind()

  End Sub



  Private Sub AddNewRow(ByVal intListCount As Integer, ByVal lstLocker As List(Of Locker))
    'If objSystemAccess.MultipleRole = GeneralManager.GetNoCode Then
    '  If intListCount < 1 Then
    '    lstBankTokenDepts.Add(New MasterBankTokenEntityGroup())
    '  End If
    '  btnAddNewUserGroup.Visible = False
    'Else
    If intListCount = -1 Then
      lstLocker.Add(New Locker())
    End If
    'End If
    If lstLocker.Count > 0 Then
      lstLocker.Item(lstLocker.Count - 1).Action = "INSERT"
    End If

    BindGridview(lstLocker)
  End Sub

  Public Sub BindGridViewDB()
    If txtEmployeeID.Text = "" Then Exit Sub
    Dim objMessage As MessageObject = Nothing
    Dim lstLocker As List(Of Locker) = LockerManager.GetLockerListByEmployeeID(txtEmployeeID.Text, objMessage, "")
    BindGridview(lstLocker)


    For intRow = 0 To gvwDetailEdit.Rows.Count - 1

      Dim lblLockerCode As Label = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("lblLockerCode"), Label)
      Dim txtLockerSysNo As HiddenField = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("txtLockerSysNo"), HiddenField)
      Dim lstLockerCode As DropDownList = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("lstLockerCode"), DropDownList)
      Dim pnlEditLocker As Panel = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("pnlEditLocker"), Panel)
      lblLockerCode.Visible = True 'Not Lock_Mode
      pnlEditLocker.Visible = False

      If lstLockerCode.Visible Then lstLockerCode.SelectedValue = txtLockerSysNo.Value
    Next

  End Sub


  Public Sub SaveLockers(Optional ByVal saveDB As Boolean = True)
    If rfvUserID.IsValid = False Then
      Exit Sub
    End If

    Dim lstLocker As List(Of Locker) = New List(Of Locker)
    Dim lstLockerAdded As List(Of Locker) = New List(Of Locker)
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0
    Dim isValid As Boolean

    Dim objLocker As Locker
    Dim objMessage As MessageObject = Nothing
    Dim lstLockerCode As DropDownList
    Dim txtLockerSysNo As HiddenField
    lstLocker = LockerManager.GetLockerListByEmployeeID(txtEmployeeID.Text, objMessage, "")
    For Each objLocker In lstLocker
      Dim blnRemove As Boolean = True
      For intRow As Integer = 0 To gvwDetailEdit.Rows.Count - 1
        lstLockerCode = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("lstLockerCode"), DropDownList)
        txtLockerSysNo = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("txtLockerSysNo"), HiddenField)
        If txtLockerSysNo.Value = objLocker.Locker_SysNo Then
          blnRemove = False
          Exit For
        End If

      Next
      If blnRemove = True Then
        UnassignLocker(objLocker.Locker_SysNo)
      End If
    Next

    If objMessage.MsgCode = "" Then
      For intRow As Integer = 0 To gvwDetailEdit.Rows.Count - 1
        lstLockerCode = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("lstLockerCode"), DropDownList)
        txtLockerSysNo = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("txtLockerSysNo"), HiddenField)

        isValid = True
        If txtLockerSysNo.Value = "" Then isValid = False
        If isValid And lstLockerAdded IsNot Nothing Then
          For Each objLocker In lstLockerAdded
            If objLocker.Locker_SysNo = txtLockerSysNo.Value Then
              isValid = False
              Exit For
            End If
          Next
        End If
        If Not isValid Then Continue For

        objLocker = New Locker
        objLocker.Action = "INSERT"
        objLocker.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocker.Locker_SysNo = txtLockerSysNo.Value
        objLocker.Emp_ID = txtEmployeeID.Text
        objLocker.Locker_Assignment_Action = GeneralManager.GetLockerActionAssign
        objLocker.Status = GeneralManager.GetStatusActive

        If saveDB Then
          objMessage = LockerManager.InsertUpdateLockerAssignment(objLocker)

          If (objMessage.MsgCode = "") Then '--- Check For Error    
            Dim objLockerMaster As Locker = LockerManager.GetLocker(txtLockerSysNo.Value, objMessage)
            objLockerMaster.Emp_ID = txtEmployeeID.Text
            objLockerMaster.Emp_Name = txtEmployeeName.Text
            objLockerMaster.Status = GeneralManager.GetLockerStatusIssued
            objMessage = LockerManager.InsertUpdateLocker(objLockerMaster)

            intSuccess = intSuccess + 1
          Else
            intFail = intFail + 1
          End If
        End If

        lstLockerAdded.Add(objLocker)

      Next

      BindGridview(lstLockerAdded)
    End If
    If saveDB Then
      If (intFail = 0) Then '--- Check For Error      
        Lock_Mode = False
        BindGridViewDB()
        'Call SetEnableLockUnlockButton(False)
        BackToBrowsePage()
      Else
        Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
      End If
    End If
  End Sub

  Public Sub UnassignLocker(ByVal rStrLockerSysNo As String)


    Dim objMessage As MessageObject = New MessageObject

    Dim objLockerAction As Locker = New Locker
    objLockerAction.Company_Code = GeneralManager.GetCurrentCompanyCode
    objLockerAction.Locker_SysNo = rStrLockerSysNo
    objLockerAction.Emp_ID = txtEmployeeID.Text
    objLockerAction.Locker_Assignment_Action = GeneralManager.GetLockerActionUnassign
    objLockerAction.Action = "INSERT"
    objMessage = LockerManager.InsertUpdateLockerAssignment(objLockerAction)

    If objMessage.MsgCode = "" Then
      Dim objLocker As Locker = LockerManager.GetLocker(rStrLockerSysNo, objMessage)
      objLocker.Emp_ID = ""
      objLocker.Emp_Name = ""
      objLocker.Status = GeneralManager.GetLockerStatusAvailable
      objMessage = LockerManager.InsertUpdateLocker(objLocker)
    End If
    If objMessage.MsgCode <> "" Then
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

  End Sub

  Protected Sub gvwDetailEdit_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwDetailEdit.RowDataBound
    For intRow = 0 To gvwDetailEdit.Rows.Count - 1
      Dim btnDelete As Button = CType(gvwDetailEdit.Rows(intRow).Cells(1).FindControl("btnDelete"), Button)

      btnDelete.Visible = Lock_Mode

      Dim lblLockerCode As Label = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("lblLockerCode"), Label)
      Dim txtLockerSysNo As HiddenField = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("txtLockerSysNo"), HiddenField)
      Dim lstLockerCode As DropDownList = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("lstLockerCode"), DropDownList)
      Dim pnlEditLocker As Panel = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("pnlEditLocker"), Panel)
      Dim txtAction As HiddenField = CType(gvwDetailEdit.Rows(intRow).Cells(0).FindControl("txtAction"), HiddenField)

      'lblLockerCode.Visible = Not Lock_Mode
      'lstLockerCode.Visible = Lock_Mode

      If txtAction.Value = "INSERT" Then
        lblLockerCode.Visible = False
        pnlEditLocker.Visible = True
      Else
        lblLockerCode.Visible = True
        pnlEditLocker.Visible = False
      End If
      If pnlEditLocker.Visible And txtLockerSysNo.Value <> "" Then lstLockerCode.SelectedValue = txtLockerSysNo.Value
    Next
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
    End If


  End Sub

  Protected Sub gvwDetailEdit_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwDetailEdit.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwDetailEdit.Columns(0).HeaderText = gvwDetailEdit.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Locker_Code"
        gvwDetailEdit.Columns(0).HeaderText = gvwDetailEdit.Columns(0).HeaderText + strDirection
      Case Else
        gvwDetailEdit.Columns(0).HeaderText = gvwDetailEdit.Columns(0).HeaderText + strDirection
    End Select

  End Sub


  Public Function GetSelectedUserGroupCount() As Integer
    Dim lstLocker As List(Of Locker) = New List(Of Locker)
    lstLocker = Session("SelectedLockerList")
    Return lstLocker.Count

  End Function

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


    Dim objMessage As MessageObject = Nothing

    objMessage = New MessageObject()
    Call LockingManager.ExtendLockRecord(GeneralManager.GetCurrentCompanyCode, MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID, "", tmrSessionExpiration, txtStartSessionExpiration, objMessage)

  End Sub

  Private Sub CheckLockedRecord()

    '--------------------------------------------------------------------------------------------
    '---  1. This section checks whether or not record is being locked.                       ---
    '---  2. If not locked, then lock the record now.                                         ---
    '---  3. If locked, check whether was it locked by the same user. if yes then reactivate. ---
    '---  4. If locked by other people then check the expiration, if expire then release.     ---
    '---  5. If locked by other people and not expire, then pop-up a message.                 ---
    '--------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      'Dim objLocking As Locking = Nothing
      'Dim strLockedMessage As String = ""

      'Dim strSessionID As String = MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID
      'Dim strRecordID As String = ""


      'objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      'If (objLocking Is Nothing) Then '--- Lock the record
      Call SetEnableLockUnlockButton(True)
      '  Call LockingManager.LockRecord(GeneralManager.GetCurrentCompanyCode, MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID, "", tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
      'Else '--- Reactivate previous locked-record
      '  If (objLocking.Using_Previous_Session = "Y") Then
      '    Call SetEnableLockUnlockButton(True)
      '    Call LockingManager.ReactivatePreviousLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
      '  Else '--- Show locked-record message
      '    strLockedMessage = strLockedMessage & Resources.Message.LockLine01 & " " & objLocking.User_Name & " " & Resources.Message.LockLine02 & " " & Format(Convert.ToDateTime(objLocking.Locked_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      '    Call ShowPopupMessage(strLockedMessage, "I")
      '  End If
      'End If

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


      Call LockingManager.UnlockRecord(GeneralManager.GetCurrentCompanyCode, MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID, "", tmrSessionExpiration, tmrSessionExtension, objMessage)
    Catch ex As Exception

      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

    End Try

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    'Call UserManager.GetIsRestrictedAccess("MSYS003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_Screen()

    'Call UserManager.GetIsRestrictedAccess("MSYS003", False)

  End Sub

  Private Sub CheckRestriction_EditMode_LockModeSystemButton()

    'Dim btnLockModeSystem As Button = CType(frmSystem.FindControl("btnLockModeSystem"), Button)

    'If (UserManager.GetIsRestrictedAccess("MSYS007", True)) Then
    '  btnLockModeSystem.Visible = False
    '  btnLockModeSystem.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_EditMode_SaveSystemButton()

    'Dim btnSaveSystem As Button = CType(frmSystem.FindControl("btnSaveSystem"), Button)

    'If (UserManager.GetIsRestrictedAccess("MSYS004", True)) Then
    '  btnSaveSystem.Visible = False
    '  btnSaveSystem.CssClass = "cssButtonDisabled"
    'End If

  End Sub


#End Region

End Class