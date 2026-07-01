

Public Class Login
    Inherits Page

#Region "Page Standard"

    Protected Sub Page_Init(sender As Object, e As EventArgs) Handles Me.Init
        ' Generate token if not exist
        If Session("CsrfToken") Is Nothing Then
            Session("CsrfToken") = Guid.NewGuid().ToString("N")
        End If

        ' Set hidden field value
        csrfToken.Value = Session("CsrfToken").ToString()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        '-----------------------------------------------------------------------------------------
        '---  1. Called when the page is being loaded.                                         ---
        '-----------------------------------------------------------------------------------------

        If Request.HttpMethod = "POST" Then
            Dim postedToken As String = Request.Form(csrfToken.ID) ' match hidden field ID
            Dim sessionToken As String = TryCast(Session("CsrfToken"), String)

            If String.IsNullOrEmpty(postedToken) OrElse postedToken <> sessionToken Then
                Response.StatusCode = 400
                Response.StatusDescription = "Bad Request"
                Response.Write("Invalid CSRF token")
                Response.End()
            End If
        End If

        ' existing code continues...

        ' No need to inject JS manually anymore since scripts are inline in the page with nonce
        ' Dim nonce As String = String.Empty
        ' If HttpContext.Current.Items("CspNonce") IsNot Nothing Then
        '     nonce = HttpContext.Current.Items("CspNonce").ToString()
        ' End If
        ' If litLoginScript IsNot Nothing Then
        '     Dim jsContent As String = litLoginScript.Text
        '     Dim scriptHtml As String = String.Format("<script type='text/javascript' nonce='{0}'>{1}</script>", nonce, jsContent)
        '     Dim scriptLiteral As New LiteralControl(scriptHtml)
        '     ScriptPlaceholder.Controls.Add(scriptLiteral)
        ' End If

        ' Temporary set. To be removed
        If Not Page.IsPostBack Then

            If (GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL) Then
                txtPassword.Attributes.Add("placeholder", "Email Password")
            End If

            If (HttpContext.Current.Request.ServerVariables("URL").StartsWith("/uam_other/", StringComparison.OrdinalIgnoreCase)) Then
                'pnlLoginBox.BackColor = Drawing.Color.OrangeRed
            ElseIf (HttpContext.Current.Request.ServerVariables("URL").StartsWith("/uam_europe/", StringComparison.OrdinalIgnoreCase)) Then
                'pnlLoginBox.BackColor = Drawing.Color.LightBlue
            Else
            End If

            txtVIPAccess.Visible = False
            If (GeneralManager.GetUse2FA = "Y") Then
                txtVIPAccess.Visible = True
            End If
        End If

        ' Call helper methods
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

            'If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
            '    lblPassword.Text = Resources.Caption.EmailPassord
            '    rfvPassword.ErrorMessage = Resources.Message.EmailPasswordRequired
            'Else
            '    lblPassword.Text = Resources.Caption.Password
            '    rfvPassword.ErrorMessage = Resources.Message.PasswordRequired
            'End If
            lnkForgotPassword.Text = Resources.Caption.ButtonForgotPassword
            btnLogin.Text = Resources.Caption.ButtonLogin
            'lblLanguage.Text = Resources.Caption.Language

            lblLoginTitle.Text = GeneralManager.GetApplicationTitle.Replace(" - ", "<BR>")

            'lblLoginTitle.Text = Resources.Caption.ApplicationTitle
            'If (HttpContext.Current.Request.ServerVariables("URL").ToLower.Contains("/uam_europe/")) Then
            '  lblLoginTitle.Text += " <br>Europe"
            '  pnlLoginBox.BackColor = Drawing.Color.LightBlue
            'ElseIf (HttpContext.Current.Request.ServerVariables("URL").ToLower.Contains("/uam_malaysia/")) Then
            '  lblLoginTitle.Text += " <br>Malaysia"
            '  pnlLoginBox.BackColor = Drawing.Color.LightGray
            'ElseIf (HttpContext.Current.Request.ServerVariables("URL").ToLower.Contains("/uam_other/")) Then
            '  lblLoginTitle.Text += " <br>Others"
            '  pnlLoginBox.BackColor = Drawing.Color.LightGreen
            'ElseIf (HttpContext.Current.Request.ServerVariables("URL").ToLower.Contains("/uam_vietnam/")) Then
            '  lblLoginTitle.Text += " <br>Vietnam"
            '  pnlLoginBox.BackColor = Drawing.Color.LightSlateGray
            'ElseIf (HttpContext.Current.Request.ServerVariables("URL").ToLower.Contains("/uam/")) Then
            '  lblLoginTitle.Text += ""

            'Else
            '  ' pnlLoginBox.BackColor = Drawing.Color.LightSlateGray
            'End If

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
        Dim rtn As String = ""


        rtn = CheckLogin(txtUserID.Text, txtPassword.Text, txtVIPAccess.Text, lstLanguage.SelectedValue)



        If Not String.IsNullOrEmpty(rtn) Then
            popShowPopup.Show(rtn, "E")
        End If

        Dim strPop As String = "<script type='text/javascript'>login_click('hide')</script>"
        ClientScript.RegisterStartupScript(Me.GetType, "CheckLogin", strPop)


    End Sub

    Public Shared Function CheckLogin(ByVal rStrUserID As String, ByVal rStrPassword As String, ByVal rStrVIPAccessCode As String, ByVal rStrLanguage As String) As String

        Dim objLogin As User = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim objApprover As User = Nothing
        Dim objRequester As User = Nothing
        Dim objItemReviewer As User = Nothing
        Dim objItemProvider As User = Nothing
        Dim objLimitedAdmin As User = Nothing
        Dim Session As HttpSessionState = HttpContext.Current.Session
        Dim Response As HttpResponse = HttpContext.Current.Response

        objLogin = UserManager.ValidateUserLogin(rStrUserID, rStrPassword, rStrVIPAccessCode, objMessage)



        If objLogin Is Nothing Or Not String.IsNullOrEmpty(objMessage.MsgCode) Then Return objMessage.MsgCode

        '--- valid login   
        Session("gSessionLogin") = objLogin
        Session("gSessionLogin").Culture_Code = rStrLanguage
        Session("gSessionLogin").Password = rStrPassword
        Session("gSessionLogin").PopupMessage_Content = ""
        Session("gSessionLogin").PopupMessage_Type = ""
        Session("gSessionLogin").Login = "Y"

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




        'If (HttpContext.Current IsNot Nothing AndAlso HttpContext.Current.Request.ServerVariables("SERVER_NAME") = "localhost") Then
        '    GeneralManager.code_test()
        'End If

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




        Return ""
    End Function



    Protected Sub lnkForgotPassword_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkForgotPassword.Click
        Dim strMessage As String = IIf(GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL, Resources.Message.ForgotEmailPassword, Resources.Message.ForgotPassword)
        popShowPopup.Show(strMessage, "I")
    End Sub

#End Region

End Class