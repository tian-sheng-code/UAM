Imports System.Collections.Generic
Imports System.IO
Partial Class MasterBankTokenDeptBrowse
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
        btnAddNewBankTokenDept.Text = Resources.Caption.ButtonAddNew
        btnSaveBankTokenDept.Text = Resources.Caption.ButtonSave
        btnLockModeBankTokenDept.Text = Resources.Caption.ButtonEdit
        btnCloseBankTokenDept.Text = Resources.Caption.ButtonClose
        lblPageTitle.Text = Resources.Caption.ScreenBankTokenDept
        Page.Title = Resources.Caption.ScreenBankTokenDept

        gvwBankTokenDeptBrowse.Columns(1).HeaderText = Resources.Caption.Department
        gvwBankTokenDeptBrowse.EmptyDataText = Resources.Message.GridNoRecord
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
      Call SetEnableLockUnlockButton(False) '--- this sub must be executed before CheckRestriction
      Call CheckRestriction_EditMode_LockModeSystemButton()
    End If


  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    If Not IsPostBack Then
      BindGridViewDB()
    End If
  End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"


#End Region

#Region "Item Inserted, Updated, Deleted"


#End Region

#Region "Button Action"

  Protected Sub btnCloseBankTokenDept_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewBankTokenDept_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    GetUserGroupFromControl(-1)
  End Sub

  Protected Sub btnDeleteBankTokenDept_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstBankTokenDepts As List(Of MasterBankTokenEntityGroup) = CType(Session("BankTokenDept"), List(Of MasterBankTokenEntityGroup))
    Dim lblBankTokenDeptCode As Label = CType(sender.Parent.FindControl("lblBankTokenDeptCode"), Label)

    For intIndex As Integer = 0 To lstBankTokenDepts.Count - 1
      If lstBankTokenDepts(intIndex).Dept_Code = lblBankTokenDeptCode.Text Then
        lstBankTokenDepts.RemoveAt(intIndex)
        Exit For
      End If
    Next

    BindGridview(lstBankTokenDepts)

  End Sub

  Protected Sub btnLockModeBankTokenDept_Click()


    If (btnLockModeBankTokenDept.CommandArgument = "View") Then
      BindGridViewDB()
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord() 

    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveSystemButton()


    End If

  End Sub

  Protected Sub btnSaveBankTokenDept_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    SaveBankTokenDepts(True)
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

    Response.Redirect("Default.aspx")

  End Sub

  Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section controls Lock Unlock Button Enablement.                           ---
    '-----------------------------------------------------------------------------------------

    Lock_Mode = rBlnValue
    btnSaveBankTokenDept.Visible = rBlnValue
    btnCloseBankTokenDept.Visible = Not rBlnValue

    btnSaveBankTokenDept.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")

    btnCloseBankTokenDept.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeBankTokenDept.CommandArgument = "View"
      btnLockModeBankTokenDept.Text = Resources.Caption.ViewMode
      btnLockModeBankTokenDept.CssClass = "cssButtonMid"

    Else
      btnLockModeBankTokenDept.CommandArgument = "Edit"
      btnLockModeBankTokenDept.Text = Resources.Caption.EditMode
      ' LockingManager.SetEnableDisableObjectOnForm(ctrSystemDeptBrowse, rBlnValue)

      btnLockModeBankTokenDept.CssClass = "cssButton"
    End If

    'LockingManager.SetEnableDisableObjectOnForm(ctrSystemDeptBrowse, rBlnValue)
    LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
    LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

  End Sub


  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

#Region "Other Events"

  Protected Sub lstBankTokenDept_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstBankTokenDept As DropDownList = CType(sender, DropDownList)

        GeneralManager.AddBlankDropDown(lstBankTokenDept, lstBankTokenDept.SelectedValue)
  End Sub



  Protected Sub lstBankTokenDept_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstBankTokenDept As DropDownList = CType(sender, DropDownList)
    Dim gvrRow As GridViewRow = CType(lstBankTokenDept.NamingContainer, GridViewRow)
    Dim lblBankTokenDeptCode As Label = CType(gvrRow.FindControl("lblBankTokenDeptCode"), Label)
    Dim lblBankTokenDeptDesc As Label = CType(gvrRow.FindControl("lblBankTokenDeptDesc"), Label)

    lblBankTokenDeptCode.Text = lstBankTokenDept.SelectedValue.ToString
    lblBankTokenDeptDesc.Text = lstBankTokenDept.SelectedItem.Text.ToString

    SaveBankTokenDepts(False)
  End Sub


  Private Sub GetUserGroupFromControl(ByRef i As Integer)
    btnAddNewBankTokenDept.Visible = Lock_Mode
    Dim lstBankTokenDepts As List(Of MasterBankTokenEntityGroup) = CType(Session("BankTokenDept"), List(Of MasterBankTokenEntityGroup))
    If lstBankTokenDepts Is Nothing Then lstBankTokenDepts = New List(Of MasterBankTokenEntityGroup)
    If i < 0 Then
      AddNewRow(i, lstBankTokenDepts)
    Else : AddNewRow(lstBankTokenDepts.Count, lstBankTokenDepts)
    End If

  End Sub

  Public Sub BindGridview(ByVal lstBankTokenDepts As List(Of MasterBankTokenEntityGroup))
    Session("BankTokenDept") = lstBankTokenDepts
    gvwBankTokenDeptBrowse.DataSource = lstBankTokenDepts
    gvwBankTokenDeptBrowse.DataBind()

  End Sub

 

  Private Sub AddNewRow(ByVal intListCount As Integer, ByVal lstBankTokenDepts As List(Of MasterBankTokenEntityGroup))
    'If objSystemAccess.MultipleRole = GeneralManager.GetNoCode Then
    '  If intListCount < 1 Then
    '    lstBankTokenDepts.Add(New MasterBankTokenEntityGroup())
    '  End If
    '  btnAddNewUserGroup.Visible = False
    'Else
    If intListCount = -1 Then
      lstBankTokenDepts.Add(New MasterBankTokenEntityGroup())
    End If
    'End If
    BindGridview(lstBankTokenDepts)
  End Sub

  Public Sub BindGridViewDB()

    Dim objMessage As MessageObject = Nothing
    Dim lstBankTokenDepts As List(Of MasterBankTokenEntityGroup) = MasterBankTokenEntityGroupManager.GetMasterBankTokenDepts(objMessage, "")
    BindGridview(lstBankTokenDepts)

  End Sub


  Public Sub SaveBankTokenDepts(Optional ByVal saveDB As Boolean = True)
    Dim lstBankTokenDepts As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)
    Dim lstBankTokenDeptsAdded As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0
    Dim isValid As Boolean

    Dim objBankTokenDept As MasterBankTokenEntityGroup
    Dim objMessage As MessageObject = Nothing

    lstBankTokenDepts = MasterBankTokenEntityGroupManager.GetMasterBankTokenDepts(objMessage, "")
    For Each objBankTokenDept In lstBankTokenDepts
      If saveDB Then objMessage = MasterBankTokenEntityGroupManager.DeleteMasterBankTokenDept(objBankTokenDept)

    Next

    If objMessage.MsgCode = "" Then
      For intRow As Integer = 0 To gvwBankTokenDeptBrowse.Rows.Count - 1
        Dim lstBankTokenDept As DropDownList = CType(gvwBankTokenDeptBrowse.Rows(intRow).Cells(0).FindControl("lstBankTokenDept"), DropDownList)

        isValid = True
        If lstBankTokenDept.SelectedValue = "" Then isValid = False
        If isValid And lstBankTokenDeptsAdded IsNot Nothing Then
          For Each objBankTokenDept In lstBankTokenDeptsAdded
            If objBankTokenDept.Dept_Code = lstBankTokenDept.SelectedValue Then
              isValid = False
              Exit For
            End If
          Next
        End If
        If Not isValid Then Continue For

        objBankTokenDept = New MasterBankTokenEntityGroup
        objBankTokenDept.Action = "INSERT"
        objBankTokenDept.Company_Code = GeneralManager.GetCurrentCompanyCode
        objBankTokenDept.Dept_Code = lstBankTokenDept.SelectedValue
        objBankTokenDept.Dept_Desc = lstBankTokenDept.SelectedItem.Text.ToString
        objBankTokenDept.Status = GeneralManager.GetStatusActive

        If saveDB Then
          objMessage = MasterBankTokenEntityGroupManager.InsertUpdateMasterBankTokenDept(objBankTokenDept)

          If (objMessage.MsgCode = "") Then '--- Check For Error      
            intSuccess = intSuccess + 1
          Else
            intFail = intFail + 1
          End If
        End If

        lstBankTokenDeptsAdded.Add(objBankTokenDept)

      Next

      BindGridview(lstBankTokenDeptsAdded)
    End If
    If saveDB Then
      If (intFail = 0) Then '--- Check For Error      
        Lock_Mode = False
        BindGridViewDB()
        Call SetEnableLockUnlockButton(False)
      Else
        Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
      End If
    End If
  End Sub

  Public Sub DeleteUserRoles()
    Dim lstBankTokenDepts As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)

    Dim objMessage As MessageObject = Nothing

    lstBankTokenDepts = MasterBankTokenEntityGroupManager.GetMasterBankTokenDepts(objMessage, "")
    For Each objUserGroup In lstBankTokenDepts
      objMessage = MasterBankTokenEntityGroupManager.DeleteMasterBankTokenDept(objUserGroup)

    Next
    If objMessage.MsgCode <> "" Then
      Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End If

  End Sub

  Protected Sub gvwBankTokenDeptBrowse_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwBankTokenDeptBrowse.RowDataBound
    For intRow = 0 To gvwBankTokenDeptBrowse.Rows.Count - 1
      Dim btnDeleteBankTokenDept As ImageButton = CType(gvwBankTokenDeptBrowse.Rows(intRow).Cells(2).FindControl("btnDeleteBankTokenDept"), ImageButton)
      'If objSystemAccess.MultipleRole = GeneralManager.GetNoCode Then
      '  gvwUserGroupBrowse.Columns(2).Visible = False
      'Else
      btnDeleteBankTokenDept.Visible = Lock_Mode
      'End If
      Dim lblBankTokenDeptCode As Label = CType(gvwBankTokenDeptBrowse.Rows(intRow).Cells(2).FindControl("lblBankTokenDeptCode"), Label)
      Dim lblBankTokenDeptDesc As Label = CType(gvwBankTokenDeptBrowse.Rows(intRow).Cells(2).FindControl("lblBankTokenDeptDesc"), Label)
      Dim lstBankTokenDept As DropDownList = CType(gvwBankTokenDeptBrowse.Rows(intRow).Cells(2).FindControl("lstBankTokenDept"), DropDownList)

      lblBankTokenDeptDesc.Visible = Not Lock_Mode
      lstBankTokenDept.Visible = Lock_Mode

      If lstBankTokenDept.Visible Then lstBankTokenDept.SelectedValue = lblBankTokenDeptCode.Text
    Next
  End Sub

  Protected Sub lstUserGroup_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstUserGroup As DropDownList = CType(sender, DropDownList)
    GeneralManager.AddBlankDropDown(lstUserGroup, lstUserGroup.SelectedValue)
  End Sub

   



  Protected Sub gvwBankTokenDeptBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwBankTokenDeptBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwBankTokenDeptBrowse.Columns(0).HeaderText = gvwBankTokenDeptBrowse.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwBankTokenDeptBrowse.Columns(1).HeaderText = gvwBankTokenDeptBrowse.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Group_Code"
        gvwBankTokenDeptBrowse.Columns(0).HeaderText = gvwBankTokenDeptBrowse.Columns(0).HeaderText + strDirection
      Case "Group_Desc"
        gvwBankTokenDeptBrowse.Columns(1).HeaderText = gvwBankTokenDeptBrowse.Columns(1).HeaderText + strDirection
    End Select

  End Sub


  Public Function GetSelectedUserGroupCount() As Integer
    Dim lstBankTokenDepts As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)
    lstBankTokenDepts = Session("BankTokenDept")
    Return lstBankTokenDepts.Count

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

      Dim objLocking As Locking = Nothing
      Dim strLockedMessage As String = ""

      Dim strSessionID As String = MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID
      Dim strRecordID As String = ""


      objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

      If (objLocking Is Nothing) Then '--- Lock the record
        Call SetEnableLockUnlockButton(True)
        Call LockingManager.LockRecord(GeneralManager.GetCurrentCompanyCode, MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID, "", tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
      Else '--- Reactivate previous locked-record
        If (objLocking.Using_Previous_Session = "Y") Then
          Call SetEnableLockUnlockButton(True)
          Call LockingManager.ReactivatePreviousLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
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
