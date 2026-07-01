
Partial Class CommonMasterPage
  Inherits System.Web.UI.MasterPage

  Public Event ShowPopup_btnOK_Click As EventHandler

  Public Sub ShowPopup(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    popShowPopup.Show(rStrMessage, rStrMsgType)
  End Sub
  Protected Sub Page_Init(sender As Object, e As EventArgs) Handles Me.Init
    ' Generate CSRF token if feature is enabled
    If IsFeatureEnabled("EnableCSRF", True) Then
      If Session("CsrfToken") Is Nothing Then
        Session("CsrfToken") = Guid.NewGuid().ToString("N")
      End If

      ' Set hidden field value for form verification
      csrfToken.Value = Session("CsrfToken").ToString()
    End If
  End Sub

  Protected Sub popShowPopup_btnOK_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles popShowPopup.btnOK_Click
    RaiseEvent ShowPopup_btnOK_Click(Me, EventArgs.Empty)
  End Sub

  ' CSRF Protection Setup
  Protected Overrides Sub OnInit(e As EventArgs)
    MyBase.OnInit(e)
    If IsFeatureEnabled("EnableCSRF", True) Then
      EnableCsrfProtection()
    End If
  End Sub

  Private Sub EnableCsrfProtection()
    If Session IsNot Nothing Then
      Page.ViewStateUserKey = Session.SessionID
    End If
  End Sub

  Protected Sub Page_Load() Handles Me.Load
    ' Only validate CSRF if enabled
    If IsFeatureEnabled("EnableCSRF", True) AndAlso Request.HttpMethod = "POST" Then
      Dim postedToken As String = Request.Form(csrfToken.UniqueID)
      Dim sessionToken As String = TryCast(Session("CsrfToken"), String)

      If String.IsNullOrEmpty(postedToken) OrElse postedToken <> sessionToken Then
        Response.StatusCode = 400
        Response.StatusDescription = "Bad Request"
        Response.Write("Invalid CSRF token")
        Response.End()
      End If
    End If

    Page.ClientScript.RegisterStartupScript(Me.[GetType](), "close", "<script language=javascript>scrollToErr();</script>")
  End Sub

  Protected Overrides Sub Render(writer As HtmlTextWriter)
    ' Inject CSP nonce if enabled and nonce exists
    If IsFeatureEnabled("EnableCSP", True) Then
      Dim nonce As String = TryCast(HttpContext.Current.Items("CspNonce"), String)
      If Not String.IsNullOrEmpty(nonce) Then
        Dim sb As New System.Text.StringBuilder()
        Using sw As New IO.StringWriter(sb)
          Using htw As New HtmlTextWriter(sw)
            MyBase.Render(htw)
          End Using
        End Using

        Dim html As String = sb.ToString()

        ' Inject nonce into script tags
        html = System.Text.RegularExpressions.Regex.Replace(
            html,
            "<script(?![^>]*nonce=)",
            $"<script nonce=""{nonce}""",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase
        )

        ' Inject nonce into style tags
        html = System.Text.RegularExpressions.Regex.Replace(
            html,
            "<style(?![^>]*nonce=)",
            $"<style nonce=""{nonce}""",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase
        )

        writer.Write(html)
        Return
      End If
    End If

    MyBase.Render(writer)
  End Sub

  Private Function IsFeatureEnabled(key As String, defaultValue As Boolean) As Boolean
    Dim val As String = System.Configuration.ConfigurationManager.AppSettings(key)
    If String.IsNullOrEmpty(val) Then Return defaultValue
    Return val.Trim().ToLower() = "true"
  End Function

End Class

