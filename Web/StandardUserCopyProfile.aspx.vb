Imports System.IO
Imports System.Collections.Generic
Partial Class StandardUserCopyProfile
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

      ''If Current User is Limited Admin, Should not be able to copy profile LimitedAdmin or Admin
      Dim objUser As User
      Dim objMessage As MessageObject = New MessageObject
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser IsNot Nothing Then

        If StandardUserManager.GetUserGroup(Request.QueryString("t"), "", Request.QueryString("id"), GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Or StandardUserManager.GetUserGroup(Request.QueryString("t"), "", Request.QueryString("id"), GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Then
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

      lblPageTitle.Text = objSystemAccess.System_Description & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenCopyProfile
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

    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim cexEffectiveDate As AjaxControlToolkit.CalendarExtender = CType(frmUser.FindControl("cexEffectiveDate"), AjaxControlToolkit.CalendarExtender)
    cexEffectiveDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
    '--- Set expression
    revUserID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig
    revEmail.ValidationExpression = GeneralManager.GetRegularExpressionValidatorEmailConfig
    revEmployeeID.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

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
    Dim objStandardUser As StandardUser
    Dim txtSaveNew As HiddenField = CType(frmUser.FindControl("txtSaveNew"), HiddenField)
    Dim txtUserID As TextBox = CType(frmUser.FindControl("txtUserID"), TextBox)
    Dim txtUserName As TextBox = CType(frmUser.FindControl("txtUserName"), TextBox)
    Dim txtEmail As TextBox = CType(frmUser.FindControl("txtEmail"), TextBox)
    Dim txtEmployeeID As TextBox = CType(frmUser.FindControl("txtEmployeeID"), TextBox)
    Dim dteEffective As Date = Date.Now
    Dim objMessage As MessageObject = New MessageObject
    Dim txtEffectiveDate As TextBox = CType(frmUser.FindControl("txtEffectiveDate"), TextBox)
    Dim txtEffectiveTime As TextBox = CType(frmUser.FindControl("txtEffectiveTime"), TextBox)

    objStandardUser = StandardUserManager.GetUser(Request.QueryString("t"), "", Request.QueryString("id"), objMessage)
    objStandardUser.Action = "INSERT"

    objStandardUser.User_ID = txtUserID.Text
    objStandardUser.User_Name = txtUserName.Text
    objStandardUser.Email = txtEmail.Text
    objStandardUser.Status = GeneralManager.GetStatusActive
    objStandardUser.Employee_ID = txtEmployeeID.Text
    If txtEffectiveDate.Text <> "" Then
      objStandardUser.Effective_Date = txtEffectiveDate.Text
      objStandardUser.Effective_Time = txtEffectiveTime.Text
    Else
      objStandardUser.Effective_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      objStandardUser.Effective_Time = Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig)
    End If

    objMessage = StandardUserManager.InsertUpdateUser(objStandardUser)

    If objMessage.MsgCode = "" Then

      Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
      lstStandardUser = StandardUserManager.GetUserGroups(Request.QueryString("t"), "", Request.QueryString("id"), objMessage, "")
      For Each objStandardUser In lstStandardUser
        objStandardUser = StandardUserManager.GetUserGroup(Request.QueryString("t"), "", Request.QueryString("id"), objStandardUser.Group_Code, objMessage)
        objStandardUser.User_ID = txtUserID.Text
        objStandardUser.Action = "INSERT"
        objMessage = StandardUserManager.InsertUpdateUserGroup(objStandardUser)
        If (objMessage.MsgCode <> "") Then
          If (objMessage.MsgType = "W") Then '--- Duplication of Record
            Call ShowPopupMessage(Resources.CLSMessage.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
          Else '--- Other Errors
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
          End If
        End If
      Next

      lstStandardUser = StandardUserManager.GetUserSectionOwners(Request.QueryString("t"), "", Request.QueryString("id"), objMessage, "")
      For Each objStandardUser In lstStandardUser
        objStandardUser = StandardUserManager.GetUserSectionOwner(Request.QueryString("t"), "", Request.QueryString("id"), objStandardUser.Section_ID, objMessage)
        objStandardUser.User_ID = txtUserID.Text
        objStandardUser.Action = "INSERT"
        objMessage = StandardUserManager.InsertUpdateUserSectionOwner(objStandardUser)
        If (objMessage.MsgCode <> "") Then
          If (objMessage.MsgType = "W") Then '--- Duplication of Record
            Call ShowPopupMessage(Resources.CLSMessage.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
          Else '--- Other Errors
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
          End If
        End If
      Next
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)

      If txtEffectiveDate.Text <> "" Then dteEffective = DateTime.Parse(txtEffectiveDate.Text & " " & txtEffectiveTime.Text)
      If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
        'ApprovalManager.TransferEffectiveUser(True, objMessage)
        ApprovalManager.TransferStandardUsers(objSystemAccess, "", objMessage)
        Response.Redirect("StandardUserEntry.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t") & "&sourceTable=")
      Else
        Response.Redirect("StandardUserEntry.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t") & "&sourceTable=" & GeneralManager.GetTemporaryTable)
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
    Dim objStandardUser As StandardUser = StandardUserManager.GetUser(Request.QueryString("t"), "", txtUserID.Text, objMessage)
    If objStandardUser Is Nothing Then
      Response.Redirect("StandardUserEntry.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t") & "&sourceTable=" & GeneralManager.GetTemporaryTable)
    Else
      If objStandardUser.User_ID = "" Then
        Response.Redirect("StandardUserEntry.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t") & "&sourceTable=" & GeneralManager.GetTemporaryTable)
      Else
        Response.Redirect("StandardUserEntry.aspx?id=" & txtUserID.Text & "&t=" & Request.QueryString("t") & "&sourceTable=")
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
#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------
    Response.Redirect("StandardUserEntry.aspx?id=" & Request.QueryString("id") & "&t=" & Request.QueryString("t") & "&sourceTable=")

  End Sub

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_InsertMode_Screen()

    Call UserManager.GetIsRestrictedAccess("SDUC002", False)

  End Sub

  Private Sub CheckRestriction_EditMode_SaveUserButton()

    Dim btnSaveUser As Button = CType(frmUser.FindControl("btnSaveUser"), Button)

    If (UserManager.GetIsRestrictedAccess("SDUC005", True)) Then
      btnSaveUser.Enabled = False
      btnSaveUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region
End Class
