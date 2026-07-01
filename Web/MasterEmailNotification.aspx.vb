Imports System.Collections.Generic
Imports System.IO
Partial Class MasterEmailNotification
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
      If Request.QueryString("id") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
          If Request.QueryString("id") = "ORGSTRUCTDEPTNOTIFICATION" Then
            Dim lstEmail As List(Of String) = New List(Of String)
            lstEmail = GeneralManager.GetDepartmentUpdateEmailRecipients.Split(";").ToList()
            gvwEmailList.DataSource = lstEmail
            gvwEmailList.DataBind()
            'Dim strEmailList As String = GeneralManager.GetDepartmentUpdateEmailRecipients
            'Dim lstEmail As String() = strEmailList.Split(";")
            'gvwEmailList.DataSource = lstEmail
            'Dim dtEmail As DataTable = New DataTable("Email")
            'For Each strEmail In lstEmail
            '  dtEmail.Rows.Add(strEmail)
            'Next
            'Dim dsEmail As DataSet = New DataSet()
            'dsEmail.Tables.Add(dtEmail)
            'gvwEmailList.DataSource = dsEmail
            'gvwEmailList.DataBind()
          End If
        End If
        End If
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
        btnAddNewEmail.Text = Resources.Caption.ButtonAddNew
        btnSaveEmail.Text = Resources.Caption.ButtonSave
        btnLockModeEmail.Text = Resources.Caption.ButtonEdit
        btnCloseEmail.Text = Resources.Caption.ButtonClose
        lblPageTitle.Text = Resources.Caption.Email
        Page.Title = Resources.Caption.Email

        gvwEmailList.Columns(0).HeaderText = Resources.Caption.Email
        gvwEmailList.EmptyDataText = Resources.Message.GridNoRecord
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

  Protected Sub btnCloseEmail_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnAddNewEmail_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    GetUserGroupFromControl(-1)
  End Sub

  Protected Sub btnDeleteEmail_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstEmails As List(Of String) = CType(ViewState("EmailNotification"), List(Of String))
    Dim txtEmail As TextBox = CType(sender.Parent.FindControl("txtEmail"), TextBox)

    For intIndex As Integer = 0 To lstEmails.Count - 1
      If lstEmails(intIndex) = txtEmail.Text Then
        lstEmails.RemoveAt(intIndex)
        Exit For
      End If
    Next

    BindGridview(lstEmails)

  End Sub

  Protected Sub btnLockModeEmail_Click()


    If (btnLockModeEmail.CommandArgument = "View") Then
      BindGridViewDB()
      Call SetEnableLockUnlockButton(False)
      Call UnlockRecord()

    Else
      Call CheckLockedRecord()
      Call CheckRestriction_EditMode_SaveSystemButton()


    End If

  End Sub

  Protected Sub btnSaveEmail_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    SaveEmails(True)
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
    btnSaveEmail.Visible = rBlnValue
    btnCloseEmail.Visible = Not rBlnValue

    btnSaveEmail.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")

    btnCloseEmail.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")

    If (rBlnValue) Then
      btnLockModeEmail.CommandArgument = "View"
      btnLockModeEmail.Text = Resources.Caption.ViewMode
      btnLockModeEmail.CssClass = "cssButtonMid"

    Else
      btnLockModeEmail.CommandArgument = "Edit"
      btnLockModeEmail.Text = Resources.Caption.EditMode
      ' LockingManager.SetEnableDisableObjectOnForm(ctrSystemDeptBrowse, rBlnValue)

      btnLockModeEmail.CssClass = "cssButton"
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

  Protected Sub lstEmail_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim lstEmail As DropDownList = CType(sender, DropDownList)
    GeneralManager.AddBlankDropDown(lstEmail, lstEmail.SelectedValue)
  End Sub



  Protected Sub lstEmail_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstEmail As DropDownList = CType(sender, DropDownList)
    Dim gvrRow As GridViewRow = CType(lstEmail.NamingContainer, GridViewRow)
    Dim lblEmailCode As Label = CType(gvrRow.FindControl("lblEmailCode"), Label)
    Dim lblEmailDesc As Label = CType(gvrRow.FindControl("lblEmailDesc"), Label)

    lblEmailCode.Text = lstEmail.SelectedValue.ToString
    lblEmailDesc.Text = lstEmail.SelectedItem.Text.ToString

    SaveEmails(False)
  End Sub


  Private Sub GetUserGroupFromControl(ByRef i As Integer)
    btnAddNewEmail.Visible = Lock_Mode
    Dim lstEmails As List(Of String) = CType(ViewState("EmailNotification"), List(Of String))
    If lstEmails Is Nothing Then lstEmails = New List(Of String)
    If i < 0 Then
      AddNewRow(i, lstEmails)
    Else : AddNewRow(lstEmails.Count, lstEmails)
    End If

  End Sub

  Public Sub BindGridview(ByVal lstEmails As List(Of String))
    ViewState("EmailNotification") = lstEmails
    gvwEmailList.DataSource = lstEmails
    gvwEmailList.DataBind()

  End Sub



  Private Sub AddNewRow(ByVal intListCount As Integer, ByVal lstEmails As List(Of String))
    'If objSystemAccess.MultipleRole = GeneralManager.GetNoCode Then
    '  If intListCount < 1 Then
    '    lstEmails.Add(New MasterBankTokenEntityGroup())
    '  End If
    '  btnAddNewUserGroup.Visible = False
    'Else
    If intListCount = -1 Then
      lstEmails.Add("")
    End If
    'End If
    BindGridview(lstEmails)
  End Sub

  Public Sub BindGridViewDB()

    Dim objMessage As MessageObject = Nothing
    Dim lstEmails As List(Of String) = New List(Of String)
    If Request.QueryString("id") = "ORGSTRUCTDEPTNOTIFICATION" Then
      lstEmails = GeneralManager.GetDepartmentUpdateEmailRecipients.Split(";").ToList()
    End If
    BindGridview(lstEmails)

  End Sub


  Public Sub SaveEmails(Optional ByVal saveDB As Boolean = True)
    Dim lstEmails As List(Of String) = New List(Of String)
    Dim lstEmailsAdded As List(Of String) = New List(Of String)
    Dim intSuccess As Integer = 0
    Dim intFail As Integer = 0
    Dim isValid As Boolean

    Dim objEmail As String
    Dim objMessage As MessageObject = Nothing


    For intRow As Integer = 0 To gvwEmailList.Rows.Count - 1
      Dim txtEmail As TextBox = CType(gvwEmailList.Rows(intRow).Cells(0).FindControl("txtEmail"), TextBox)

      isValid = True
      If txtEmail.Text = "" Then isValid = False
      If isValid And lstEmailsAdded IsNot Nothing Then
        For Each objEmail In lstEmailsAdded
          If objEmail = txtEmail.Text Then
            isValid = False
            Exit For
          End If
        Next
      End If
      If Not isValid Then Continue For


      lstEmailsAdded.Add(txtEmail.Text)

    Next

    BindGridview(lstEmailsAdded)

    If saveDB Then
      Dim strEmailNotification As String = ""


      For intRow As Integer = 0 To gvwEmailList.Rows.Count - 1
        Dim txtEmail As TextBox = CType(gvwEmailList.Rows(intRow).Cells(0).FindControl("txtEmail"), TextBox)
        strEmailNotification = strEmailNotification & ";" & txtEmail.Text
      Next
      If Request.QueryString("id") = "ORGSTRUCTDEPTNOTIFICATION" Then
        GeneralManager.SetConfig("DEPARTMENT_UPDATE_EMAIL_RECIPIENTS", strEmailNotification.Substring(1))
      End If

      If (intFail = 0) Then '--- Check For Error      
        Lock_Mode = False
        BindGridViewDB()
        Call SetEnableLockUnlockButton(False)
      Else
        Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
      End If
    End If
  End Sub

  Protected Sub gvwEmailList_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwEmailList.RowDataBound
    For intRow = 0 To gvwEmailList.Rows.Count - 1
      Dim btnDeleteEmail As ImageButton = CType(gvwEmailList.Rows(intRow).Cells(1).FindControl("btnDeleteEmail"), ImageButton)
      'If objSystemAccess.MultipleRole = GeneralManager.GetNoCode Then
      '  gvwUserGroupBrowse.Columns(2).Visible = False
      'Else
      btnDeleteEmail.Visible = Lock_Mode
      'End If
      Dim txtEmail As TextBox = CType(gvwEmailList.Rows(intRow).Cells(1).FindControl("txtEmail"), TextBox)

      txtEmail.ReadOnly = Not Lock_Mode
    Next
  End Sub



  Protected Sub gvwEmailList_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwEmailList.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwEmailList.Columns(0).HeaderText = gvwEmailList.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Email"
        gvwEmailList.Columns(0).HeaderText = gvwEmailList.Columns(0).HeaderText + strDirection

    End Select

  End Sub


  Public Function GetSelectedUserGroupCount() As Integer
    Dim lstEmails As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)
    lstEmails = ViewState("EmailNotification")
    Return lstEmails.Count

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

    If Request.QueryString("id") = "ORGSTRUCTDEPTNOTIFICATION" Then

    End If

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
