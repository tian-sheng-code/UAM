
Public Class Login
  Inherits Page

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    'Temporary set. To be removed
    If Not Page.IsPostBack Then
      'txtUserID.Text = "ADMIN"
      'txtPassword.TextMode = TextBoxMode.SingleLine
      'txtPassword.Text = "123456"

      If (HttpContext.Current.Request.ServerVariables("URL").StartsWith("/uam_other/", StringComparison.OrdinalIgnoreCase)) Then
        'pnlLoginBox.BackColor = Drawing.Color.OrangeRed
      ElseIf (HttpContext.Current.Request.ServerVariables("URL").StartsWith("/uam_europe/", StringComparison.OrdinalIgnoreCase)) Then
        'pnlLoginBox.BackColor = Drawing.Color.LightBlue
      Else

      End If
    End If

    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call ExecutePageLoad()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblUserID.Text = Resources.Caption.UserID
      If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
        lblPassword.Text = Resources.Caption.EmailPassord
        rfvPassword.ErrorMessage = Resources.Message.EmailPasswordRequired
      Else
        lblPassword.Text = Resources.Caption.Password
        rfvPassword.ErrorMessage = Resources.Message.PasswordRequired
      End If
      lnkForgotPassword.Text = Resources.Caption.ButtonForgotPassword
      btnLogin.Text = Resources.Caption.ButtonLogin
      lblLanguage.Text = Resources.Caption.Language

      lblLoginTitle.Text = Resources.Caption.LoginTitle
      If (HttpContext.Current.Request.ServerVariables("URL").ToLower.Contains("/uam_europe/")) Then
        lblLoginTitle.Text += " <br>Europe"
        pnlLoginBox.BackColor = Drawing.Color.LightBlue
      ElseIf (HttpContext.Current.Request.ServerVariables("URL").ToLower.Contains("/uam_other/")) Then
        lblLoginTitle.Text += " <br>Others"
        pnlLoginBox.BackColor = Drawing.Color.LightGreen
      ElseIf (HttpContext.Current.Request.ServerVariables("URL").ToLower.Contains("/uam/")) Then
        lblLoginTitle.Text += ""
      End If

      'If GeneralManager.GetCompanyGroup = "UAM" Then
      '  lblLoginTitle.Text += "MMH"
      'ElseIf GeneralManager.GetCompanyGroup = "UAM-Other" Then
      '  lblLoginTitle.Text += "Others"
      'ElseIf GeneralManager.GetCompanyGroup = "UAM-Europe" Then
      '  lblLoginTitle.Text += "Europe"
      'Else
      'End If
      lblLoginVersion.Text = Resources.Caption.Version & " " & GeneralManager.GetVersion
      Page.Title = Resources.Caption.LoginTitle

      rfvUserID.ErrorMessage = Resources.Message.UserIDRequired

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

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLogin = New User()
    Session("gSessionLogin") = objLogin

    If Not Page.IsPostBack Then

      lstLanguage.Items.Add(New ListItem("English", GeneralManager.GetENLanguage))
      If GeneralManager.GetCultureCode.ToLower() <> GeneralManager.GetENLanguage.ToLower() Then lstLanguage.Items.Add(New ListItem("中文(简体)", "zh-CN"))
      lstLanguage.DataBind()

    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnLogin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLogin.Click

    Dim objLogin As User = Nothing
    Dim strUserID = txtUserID.Text
    Dim strPassword = txtPassword.Text
    Dim objMessage As MessageObject = Nothing
    Dim objApprover As User = Nothing
    Dim objRequester As User = Nothing
    Dim objItemReviewer As User = Nothing
    Dim objItemProvider As User = Nothing
    Dim objLimitedAdmin As User = Nothing

    objLogin = UserManager.ValidateUserLogin(strUserID, strPassword, objMessage)

    If (Not objLogin Is Nothing) And (objMessage.MsgCode = "") Then
      '--- valid login   
      Session("gSessionLogin").User_ID = objLogin.User_ID
      Session("gSessionLogin").User_Name = objLogin.User_Name
      Session("gSessionLogin").Company_Code = objLogin.Company_Code
      Session("gSessionLogin").PopupMessage_Content = ""
      Session("gSessionLogin").PopupMessage_Type = ""
      Session("gSessionLogin").Login = "Y"
      Session("gSessionLogin").Culture_Code = lstLanguage.SelectedValue
      GeneralManager.SetCulture()

      objLimitedAdmin = UserManager.GetUserGroup(objLogin.User_ID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      objApprover = UserManager.GetUserGroup(objLogin.User_ID, GeneralManager.GetGroupApprover, objMessage)
      objRequester = UserManager.GetUserGroup(objLogin.User_ID, GeneralManager.GetGroupRequester, objMessage)
      objItemReviewer = UserManager.GetUserGroup(objLogin.User_ID, GeneralManager.GetGroupItemReviewerIT, objMessage)
      If objItemReviewer Is Nothing Then objItemReviewer = UserManager.GetUserGroup(objLogin.User_ID, GeneralManager.GetGroupItemReviewerHR, objMessage)
      If objItemReviewer Is Nothing Then objItemReviewer = UserManager.GetUserGroup(objLogin.User_ID, GeneralManager.GetGroupItemReviewerCS, objMessage)
      objItemProvider = UserManager.GetUserGroup(objLogin.User_ID, GeneralManager.GetGroupItemProviderIT, objMessage)
      If objItemProvider Is Nothing Then objItemProvider = UserManager.GetUserGroup(objLogin.User_ID, GeneralManager.GetGroupItemProviderHR, objMessage)
      If objItemProvider Is Nothing Then objItemProvider = UserManager.GetUserGroup(objLogin.User_ID, GeneralManager.GetGroupItemProviderCS, objMessage)
      If objApprover IsNot Nothing Then
        Response.Redirect("ApprovalBrowse.aspx")
      ElseIf objItemReviewer IsNot Nothing Then
        Response.Redirect("ReviewList.aspx")
      ElseIf objItemProvider IsNot Nothing Then
        Response.Redirect("ProcessRequestBrowse.aspx")
      ElseIf objRequester IsNot Nothing Then
        Response.Redirect("ApprovalList.aspx")
      ElseIf objLimitedAdmin IsNot Nothing Then
        Response.Redirect("SystemUserBrowse.aspx")
      Else
        Response.Redirect("Default.aspx")
      End If

    Else
      '--- invalid user/password
      popShowPopup.Show(Resources.Message.LoginInvalid, "E")
    End If

  End Sub

  Protected Sub lnkForgotPassword_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkForgotPassword.Click
    Dim strMessage As String = IIf(GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL, Resources.Message.ForgotEmailPassword, Resources.Message.ForgotPassword)
    popShowPopup.Show(strMessage, "I")
  End Sub

#End Region

End Class