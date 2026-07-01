Public Class Redirect
  Inherits BasePage

    'Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    '    Dim strSite As String = Request("id")
    '    Dim strToken As String = Request("token")

    '    If Not strSite Is Nothing Then
    '        Dim strURL As String = DeploymentManager.DeploymentConfiguration("URL", strSite)
    '        Dim objUser As User = CType(Session("gSessionLogin"), User)
    '        If objUser Is Nothing Then Response.Redirect("~/Login.aspx")
    '        strToken = SystemAccessManager.GetPasswordEncryption(objUser.User_ID & vbTab & objUser.Password & vbTab & objUser.Culture_Code, Now.ToString("dd-MMM-yyyy"))
    '        Response.Redirect(strURL & "Redirect.aspx?token=" & HttpUtility.UrlEncode(strToken))

    '    ElseIf Not strToken Is Nothing Then
    '        strToken = SystemAccessManager.GetPasswordDecryption(strToken, Now.ToString("dd-MMM-yyyy"))
    '        Dim arrToken() As String = strToken.Split(vbTab)

    '        Login.CheckLogin(arrToken(0), arrToken(1), "Redirect", arrToken(2))
    '    End If

    '    Response.Redirect("~/Login.aspx")
    'End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim strSite As String = Request("id")
        Dim strToken As String = Request("token")

        If Not strSite Is Nothing Then
            Dim strURL As String = DeploymentManager.DeploymentConfiguration("URL", strSite)
            Dim finalBaseUrl As String = strURL

            Try
                ' Try to get current request host
                If HttpContext.Current IsNot Nothing AndAlso HttpContext.Current.Request IsNot Nothing Then
                    Dim currentHost As String = HttpContext.Current.Request.Url.Host
                    Dim uri As New Uri(strURL)
                    Dim configHost As String = uri.Host

                    If Not currentHost.Equals(configHost, StringComparison.OrdinalIgnoreCase) Then
                        ' Keep only the base folder, not full page
                        Dim basePath As String = uri.AbsolutePath.Substring(0, uri.AbsolutePath.LastIndexOf("/") + 1)
                        finalBaseUrl = uri.Scheme & "://" & currentHost & basePath
                    End If
                End If
            Catch ex As Exception
                finalBaseUrl = strURL
            End Try

            ' Build token
            Dim objUser As User = CType(Session("gSessionLogin"), User)
            If objUser Is Nothing Then
                Response.Redirect("~/Login.aspx")
                Exit Sub
            End If

            strToken = SystemAccessManager.GetPasswordEncryption(
            objUser.User_ID & vbTab & objUser.Password & vbTab & objUser.Culture_Code,
            Now.ToString("dd-MMM-yyyy")
        )

            ' Redirect using final URL
            Response.Redirect(finalBaseUrl & "Redirect.aspx?token=" & HttpUtility.UrlEncode(strToken))
            Exit Sub

        ElseIf Not strToken Is Nothing Then
            strToken = SystemAccessManager.GetPasswordDecryption(strToken, Now.ToString("dd-MMM-yyyy"))
            Dim arrToken() As String = strToken.Split(vbTab)
            Login.CheckLogin(arrToken(0), arrToken(1), "Redirect", arrToken(2))
            Exit Sub
        End If

        ' Default redirect if nothing matched
        Response.Redirect("~/Login.aspx")
    End Sub

End Class