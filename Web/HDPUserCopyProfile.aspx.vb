Imports System.IO
Imports System.Collections.Generic
Partial Class HDPUserCopyProfile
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

      If Request.QueryString("t") Is Nothing Then
        GeneralManager.RedirectToErrorPage()

      End If
      If Request.QueryString("id") IsNot Nothing Then
        If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
          frmUser.DataBind()
        Else
          GeneralManager.RedirectToErrorPage()
        End If
      Else
        GeneralManager.RedirectToErrorPage()
      End If
      If (frmUser.DataItemCount = 0) Then
        GeneralManager.RedirectToErrorPage()
      End If
      Dim objHDP As HDP
      ''If Current User is Limited Admin, Should not be able to copy profile LimitedAdmin or Admin
      Dim objUser As User
      Dim objMessage As MessageObject = New MessageObject
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser IsNot Nothing Then
        objHDP = HDPManager.GetUser(Request.QueryString("t"), "", Request.QueryString("id"), objMessage)
        If objHDP.User_Login_ID.Contains("Administrator") Then
          Dim mpeAdminCopy As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("mpeAdminCopy"), AjaxControlToolkit.ModalPopupExtender)
          mpeAdminCopy.Show()
        End If
      End If
    End If

  End Sub

  Private Sub SetHandler()

  End Sub

  Protected Sub frmUser_DataBound() Handles frmUser.DataBound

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
      Dim lblPageTitle As Label = CType(frmUser.FindControl("lblPageTitle"), Label)
      Dim lblSystemCompanyName As Label = CType(frmUser.FindControl("lblSystemCompanyName"), Label)
      Dim lblExistingUser As Label = CType(frmUser.FindControl("lblExistingUser"), Label)
      Dim lblExistingUserID As Label = CType(frmUser.FindControl("lblExistingUserID"), Label)
      Dim lblExistingUserName As Label = CType(frmUser.FindControl("lblExistingUserName"), Label)
      Dim lblExistingEmail As Label = CType(frmUser.FindControl("lblExistingEmail"), Label)
      Dim lblNewUser As Label = CType(frmUser.FindControl("lblNewUser"), Label)
      Dim lblUserID As Label = CType(frmUser.FindControl("lblUserID"), Label)
      Dim lblUserName As Label = CType(frmUser.FindControl("lblUserName"), Label)
      Dim lblEmail As Label = CType(frmUser.FindControl("lblEmail"), Label)
      Dim lblEmployeeID As Label = CType(frmUser.FindControl("lblEmployeeID"), Label)
      Dim lblPhoneNo As Label = CType(frmUser.FindControl("lblPhoneNo"), Label)
      Dim lblMobileNo As Label = CType(frmUser.FindControl("lblMobileNo"), Label)
      Dim lblIPAddress As Label = CType(frmUser.FindControl("lblIPAddress"), Label)
      Dim lblJobTitle As Label = CType(frmUser.FindControl("lblJobTitle"), Label)
      Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)
      Dim btnCloseUser As Button = CType(frmUser.FindControl("btnCloseUser"), Button)
      Dim rfvUserName As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserName"), RequiredFieldValidator)
      Dim rfvEmail As RequiredFieldValidator = CType(frmUser.FindControl("rfvEmail"), RequiredFieldValidator)
      Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)

      Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
      Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
      Dim txtCompanyCode As HiddenField = CType(frmUser.FindControl("txtCompanyCode"), HiddenField)

      Dim btnSaveUserOK As Button = CType(frmUser.FindControl("btnSaveUserOK"), Button)
      Dim btnSaveUserCancel As Button = CType(frmUser.FindControl("btnSaveUserCancel"), Button)
      Dim lblSaveUserTitle As Label = CType(frmUser.FindControl("lblSaveUserTitle"), Label)
      Dim litSaveUserConfirmation As Literal = CType(frmUser.FindControl("litSaveUserConfirmation"), Literal)

      Dim btnUserExistOK As Button = CType(frmUser.FindControl("btnUserExistOK"), Button)
      Dim btnUserExistCancel As Button = CType(frmUser.FindControl("btnUserExistCancel"), Button)
      Dim lblUserExistTitle As Label = CType(frmUser.FindControl("lblUserExistTitle"), Label)
      Dim litUserExist As Literal = CType(frmUser.FindControl("litUserExist"), Literal)

      Dim btnAdminCopyOK As Button = CType(frmUser.FindControl("btnAdminCopyOK"), Button)
      Dim btnAdminCopyCancel As Button = CType(frmUser.FindControl("btnAdminCopyCancel"), Button)
      Dim lblAdminCopyTitle As Label = CType(frmUser.FindControl("lblAdminCopyTitle"), Label)
      Dim litAdminCopyWarning As Literal = CType(frmUser.FindControl("litAdminCopyWarning"), Literal)

      '--- Set Language

      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      Dim txtSystemDesc As TextBox = CType(frmUser.FindControl("txtSystemDesc"), TextBox)
      Dim txtSystemCompanyName As TextBox = CType(frmUser.FindControl("txtSystemCompanyName"), TextBox)
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.HDPCaption.ScreenRequesterBrowse & " > " & objSystemAccess.System_Description & " " & Resources.HDPCaption.ScreenRequesterEntry & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenCopyProfile
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenCopyProfile

      lblExistingUser.Text = Resources.Caption.ExistingUser
      lblExistingUserID.Text = Resources.Caption.UserID
      lblExistingUserName.Text = Resources.Caption.UserName
      lblExistingEmail.Text = Resources.Caption.Email

      lblNewUser.Text = Resources.Caption.NewUserInformation
      lblUserID.Text = Resources.Caption.UserID
      lblUserName.Text = Resources.Caption.UserName
      lblEmail.Text = Resources.Caption.Email
      lblEmployeeID.Text = Resources.Caption.EmployeeID
      lblPhoneNo.Text = Resources.Caption.PhoneNo
      lblMobileNo.Text = Resources.HDPCaption.MobileNo
      lblIPAddress.Text = Resources.HDPCaption.IPAddress
      lblJobTitle.Text = Resources.HDPCaption.JobTitle

      btnSaveUser.Text = Resources.Caption.ButtonSave
      btnCloseUser.Text = Resources.Caption.ButtonClose

      rfvUserName.ErrorMessage = Resources.Message.UserNameRequired
      rfvEmail.ErrorMessage = Resources.Message.EmailRequired
      revEmail.ErrorMessage = Resources.Message.RegularExpressionValidatorEmail

      rfvUserID.ErrorMessage = Resources.Message.UserIDRequired
      revUserID.ErrorMessage = Resources.Message.RegularExpressionValidatorURL
      txtCompanyCode.Value = GeneralManager.GetCurrentCompanyCode

      btnSaveUserOK.Text = Resources.Caption.ButtonOK
      btnSaveUserCancel.Text = Resources.Caption.ButtonCancel
      lblSaveUserTitle.Text = Resources.Caption.Confirmation
      litSaveUserConfirmation.Text = Resources.Message.CopyProfileConfirmation

      btnUserExistOK.Text = Resources.Caption.ButtonOK
      btnUserExistCancel.Text = Resources.Caption.ButtonCancel
      lblUserExistTitle.Text = Resources.Caption.Warning
      litUserExist.Text = Resources.Message.DuplicationRecordUser & "<br />" & Resources.Message.ExistingUserSetupConfirmation

      btnAdminCopyOK.Text = Resources.Caption.ButtonOK
      btnAdminCopyCancel.Text = Resources.Caption.ButtonCancel
      lblAdminCopyTitle.Text = Resources.Caption.Warning
      litAdminCopyWarning.Text = Resources.Message.CopyProfileAdminError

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
    Call CheckRestriction_InsertMode_Screen()
    Call CheckRestriction_EditMode_SaveUserButton()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim revUserID As RegularExpressionValidator = CType(frmUser.FindControl("revUserID"), RegularExpressionValidator)
    Dim rfvUserID As RequiredFieldValidator = CType(frmUser.FindControl("rfvUserID"), RequiredFieldValidator)
    Dim revEmail As RegularExpressionValidator = CType(frmUser.FindControl("revEmail"), RegularExpressionValidator)
    Dim revEmployeeID As RegularExpressionValidator = CType(frmUser.FindControl("revEmployeeID"), RegularExpressionValidator)
    'Dim revADAccount As RegularExpressionValidator = CType(frmUser.FindControl("revADAccount"), RegularExpressionValidator)

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim cexEffectiveDate As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexEffectiveDate"), AjaxControlToolkit.CalendarExtender)
    cexEffectiveDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
    '--- Set expression
    revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
    revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
    revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
    'revADAccount.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
    If Not Page.IsPostBack Then
      Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
      Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)
      gppUser.TargetControlID = txtSelectedUserID.ClientID
    End If
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnCloseUser_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub btnSaveUser_Click()

    Dim objHDP As HDP
    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim txtMobileNo As TextBox = CType(frmUser.FindControl("txtMobileNo"), TextBox)
    Dim txtIPAddress As TextBox = CType(frmUser.FindControl("txtIPAddress"), TextBox)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim objMessage As MessageObject = New MessageObject
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)
    Dim dteEffective As Date = Date.Now


    'If UserManager.ValidateActiveDirectoryUser(txtUserID.Text, objMessage) = False Then
    '  If objMessage.MsgCode <> "" Then
    '    Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
    '  Else
    '    Call ShowPopupMessage(Resources.HDPMessage.InvalidUserID, "E")
    '  End If
    '  Exit Sub
    'End If
    If HDPManager.GetUserIDByLoginID(Request.QueryString("t"), txtUserID.Text, objMessage) <> 0 Then
      Dim mpeUserExist As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("mpeUserExist"), AjaxControlToolkit.ModalPopupExtender)
      mpeUserExist.Show()
      Exit Sub
      'Call ShowPopupMessage(Resources.Message.DuplicationRecordUser, "E")
      'Exit Sub
    End If
    If HDPManager.GetTechnicianIDByLoginID(Request.QueryString("t"), txtUserID.Text, objMessage) <> 0 Then
      Dim mpeUserExist As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("mpeUserExist"), AjaxControlToolkit.ModalPopupExtender)
      mpeUserExist.Show()
      Exit Sub
    End If
    'If HDPManager.GetUserIDByADAccount(Request.QueryString("t"), txtUserID.Text, objMessage) <> 0 Then
    '  Call ShowPopupMessage(Resources.Message.DuplicationRecordUser, "E")
    '  Exit Sub
    'End If


    objHDP = HDPManager.GetUser(Request.QueryString("t"), "", Request.QueryString("id"), objMessage)

    objHDP.Company_Code = GeneralManager.GetCurrentCompanyCode
    objHDP.Action = "INSERT"
    objHDP.User_ID = 0
    objHDP.User_Login_ID = txtUserID.Text
    objHDP.User_Name = txtUserName.Text
    objHDP.Contact_No = txtPhoneNo.Text
    objHDP.Mobile_No = txtMobileNo.Text
    objHDP.IP_Address = txtIPAddress.Text
    objHDP.Job_Title = txtJobTitle.Text

    objHDP.Email = txtEmail.Text
    objHDP.Employee_ID = txtEmployeeID.Text

    objHDP.Status_User = True
    If txtEffectiveDate.Text <> "" Then
      objHDP.Effective_Date = txtEffectiveDate.Text
      objHDP.Effective_Time = txtEffectiveTime.Text
    Else
      objHDP.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objHDP.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If
    objMessage = HDPManager.InsertUpdateUser(objHDP)
    If objMessage.MsgCode = "" Then
      Dim rStrUserID As String = objMessage.ReturnKey
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferHDPUsers(objSystemAccess, "", objMessage)
        Response.Redirect("HDPUserEntry.aspx?id=" & rStrUserID & "&t=" & Request.QueryString("t") & "&sourceTable=")
      Else
        Response.Redirect("HDPUserEntry.aspx?id=" & rStrUserID & "&t=" & Request.QueryString("t") & "&sourceTable=" & GeneralManager.GetTemporaryTable)
      End If
    Else
      If (objMessage.MsgType = "W") Then '--- Duplication of Record
        'Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        Dim mpeUserExist As AjaxControlToolkit.ModalPopupExtender = CType(frmUser.FindControl("mpeUserExist"), AjaxControlToolkit.ModalPopupExtender)
        mpeUserExist.Show()
      Else '--- Other Errors
        Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
      End If
    End If
  End Sub

  Protected Sub btnUserExistOK_Click()
    Dim objMessage As MessageObject = Nothing
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)

    Dim intUserID As Integer = 0
    intUserID = HDPManager.GetUserIDByLoginID(Request.QueryString("t"), txtUserID.Text, objMessage)
    Dim objHDP As HDP = HDPManager.GetUser(Request.QueryString("t"), "", intUserID, objMessage)
    If objHDP Is Nothing Then
      'objHDP = HDPManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
      Response.Redirect("HDPUserEntry.aspx?id=" & intUserID & "&t=" & Request.QueryString("t") & "&sourceTable=" & GeneralManager.GetTemporaryTable)
    Else
      If objHDP.User_ID = 0 Then
        'objHDP = HDPManager.GetUser(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Text, objMessage)
        Response.Redirect("HDPUserEntry.aspx?id=" & intUserID & "&t=" & Request.QueryString("t") & "&sourceTable=" & GeneralManager.GetTemporaryTable)
      Else
        Response.Redirect("HDPUserEntry.aspx?id=" & objHDP.User_ID & "&t=" & Request.QueryString("t") & "&sourceTable=")
      End If
    End If
  End Sub

  Protected Sub btnAdminCopyOK_Click()
    BackToBrowsePage()
  End Sub

#End Region

#Region "OnChanged Handler"
  Protected Sub txtSelectedUserID_OnValueChanged()
    Dim gppUser As TextBoxPopup = CType(frmUser.FindControl("gppUser"), TextBoxPopup)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim txtPhoneNo As TextBox = CType(frmUser.FindControl("txtPhoneNo"), TextBox)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    Dim txtJobTitle As TextBox = CType(frmUser.FindControl("txtJobTitle"), TextBox)
    Dim txtSelectedUserID As HiddenField = CType(frmUser.FindControl("txtSelectedUserID"), HiddenField)
    Dim strUserID As String = ""
    Dim objMessage As MessageObject = New MessageObject
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
    If objSystemAccess IsNot Nothing Then
      If gppUser IsNot Nothing Then
        If gppUser.SelectedDescription <> "" Then
          Select Case objSystemAccess.UserID_Format
            Case "1"
              txtUserID.Text = txtSelectedUserID.Value
            Case "2"
              If gppUser.SelectedEmail.Contains("@") Then
                strUserID = gppUser.SelectedEmail
                strUserID = strUserID.Substring(0, strUserID.IndexOf("@"))
                If strUserID.Length > 12 Then strUserID = strUserID.Substring(0, 12)
              End If
              txtUserID.Text = strUserID
            Case Else
              txtUserID.Text = ""
          End Select

          txtUserName.Text = gppUser.SelectedDescription
          txtEmail.Text = gppUser.SelectedEmail
          txtEmployeeID.Text = gppUser.SelectedCode

          'If gppUser.SelectedEmail.Contains("@") Then
          '  strUserID = gppUser.SelectedEmail
          '  strUserID = strUserID.Substring(0, strUserID.IndexOf("@"))
          '  'If strUserID.Length > 12 Then strUserID = strUserID.Substring(0, 12)
          'End If
          ''txtADAccount.Text = strUserID
          'txtUserID.Text = strUserID
          'Dim objUser As User
          'Dim intDepartmentID As Integer = 1
          'objUser = UserManager.GetActiveDirectoryUser(strUserID, objMessage)
          'If objUser.Employee_ID <> "" Then
          '  txtPhoneNo.Text = objUser.Section_ID
          '  'intDepartmentID = HDPManager.GetDepartmentCode(Request.QueryString("t"), objUser.Group_Desc, objMessage)
          '  'If Not lstDepartment.Items.FindByValue(intDepartmentID) Is Nothing Then
          '  '  lstDepartment.SelectedValue = intDepartmentID
          '  'End If
          '  txtJobTitle.Text = objUser.Section_Desc
          'End If

        End If
      End If
    End If
  End Sub


  Protected Sub cvEffectiveDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)

    If IsDate(txtEffectiveDate.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If

  End Sub

 

  Protected Sub txtEffectiveDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim cvEffectiveDate As CustomValidator = CType(frmUser.FindControl("cvEffectiveDate"), CustomValidator)

    If IsDate(txtEffectiveDate.Text) Then
      txtEffectiveDate.Text = Format(Convert.ToDateTime(txtEffectiveDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    Else
      cvEffectiveDate.ErrorMessage = Resources.Message.DateFormat
    End If
  End Sub

  Protected Sub lstLocation_DropDownCode_DataBound()

    'Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)

    'If (lstLocation.Items(0).Value <> "") Then
    '  lstLocation.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    'Else
    '  lstLocation.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    'End If

  End Sub


  Protected Sub lstDepartment_DropDownCode_DataBound()

    'Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)

    'If (lstDepartment.Items(0).Value <> "") Then
    '  lstDepartment.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
    'Else
    '  lstDepartment.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
    'End If

  End Sub

  Protected Sub cvLocation_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim lstLocation As DropDownList = CType(frmUser.FindControl("lstLocation"), DropDownList)
    args.IsValid = False
    If Not lstLocation.SelectedItem Is Nothing Then
      If Not lstLocation.SelectedItem.Text.Contains("--") Then
        args.IsValid = True
      End If
    End If
  End Sub

  Protected Sub cvDepartment_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim lstDepartment As DropDownList = CType(frmUser.FindControl("lstDepartment"), DropDownList)
    args.IsValid = False
    If Not lstDepartment.SelectedItem Is Nothing Then
      If Not lstDepartment.SelectedItem.Text.Contains("--") Then
        args.IsValid = True
      End If
    End If
  End Sub
#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------
    Response.Redirect("HDPUserEntry.aspx?id=" & Request.QueryString("id") & "&t=" & Request.QueryString("t") & "&sourceTable=")

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("HDUC002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)

    If (UserManager.GetIsRestrictedAccess("HDUC005", True)) Then
      btnSaveUser.Enabled = False
      btnSaveUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region
End Class
