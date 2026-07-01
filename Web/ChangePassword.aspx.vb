
Partial Class ChangePassword

  Inherits BasePage

#Region "Page Standard"
  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call SetUserInterfaceLanguage()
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

      '--- Set Language

      lblPageTitle.Text = Resources.Caption.ScreenChangePassword
      lblPassword.Text = Resources.Caption.Password
      lblNewPassword.Text = Resources.Caption.NewPassword
      lnkCfmPassword.Text = Resources.Caption.ConfirmPassword
      btnChangePassword.Text = Resources.Caption.ChangePassword
      btnCancel.Text = Resources.Caption.ButtonCancel

      rfvPassword.ErrorMessage = Resources.Message.PasswordRequired
      rfvNewPassword.ErrorMessage = Resources.Message.NewPasswordRequired
      revNewPassword.ErrorMessage = Resources.Message.RegularExpressionValidatorPassword
      rfvCfmPassword.ErrorMessage = Resources.Message.ConfirmPasswordRequired
      cmpPassword.ErrorMessage = Resources.Message.CompareValidatorPassword

    End If

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      '--- Set expression
      revNewPassword.ValidationExpression = GeneralManager.GetRegularExpressionValidatorPasswordConfig
    End If

  End Sub
#End Region

#Region "Button Action"

  Protected Sub btnChangePassword_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnChangePassword.Click

    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = Nothing

    objMessage = New MessageObject()
        objUser = UserManager.ValidateUserLogin(GeneralManager.GetCurrentUserID, txtPassword.Text, "ChangePassword", objMessage)

        If Not objUser Is Nothing Then
      Call UserManager.ChangePassword(txtNewPassword.Text, objMessage)
      '--- Check For Error
      If (objMessage.MsgCode <> "") Then
        Call ShowPopupMessage(objMessage.MsgCode, objMessage.MsgType)
      Else
        '--- Password changed successfully
        Call ShowPopupMessage(Resources.Message.PasswordChanged, "I")
      End If
    Else
      '--- User validation failed
      Call ShowPopupMessage(Resources.Message.PasswordIncorrect, "E")
    End If

  End Sub

  Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
    Response.Redirect("Default.aspx")
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

#End Region

End Class
