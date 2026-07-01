Imports System.Web.Routing
Imports System.Web.Http
Imports AppMon.Model
Imports AppMonProfilerNET48
Imports System.Security.Cryptography

Public Class Global_asax
    Inherits System.Web.HttpApplication

    ' === CSP Settings Class ===
    Public Class CspSettings
        Public Property GenerateNonce As Boolean
        Public Property ReportOnly As Boolean
        Public Property Policy As String
    End Class

    ' === Build CSP Policy ===
    Private Function GetCspSettings() As CspSettings
    Dim policyString As String =
            "default-src 'self'; " &
            "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdnjs.cloudflare.com https://cdn.jsdelivr.net https://unpkg.com; " &
            "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com https://cdnjs.cloudflare.com https://cdn.jsdelivr.net; " &
            "font-src 'self' https://fonts.gstatic.com https://fonts.googleapis.com https://cdnjs.cloudflare.com https://cdn.jsdelivr.net; " &
            "img-src 'self' data: https://webapp1.mmh-global.com https://apdb650ihauat01.icofgroup.coe.local; " &
            "connect-src 'self'; " &
            "object-src 'self'; " &
            "frame-src 'self'; " &
            "base-uri 'self'; " &
            "frame-ancestors 'self'; " &
            "form-action 'self';"

    Return New CspSettings With {
            .GenerateNonce = True,
            .ReportOnly = False,
            .Policy = policyString
        }
    End Function

    ' === Application Start ===
    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        RouteTable.Routes.MapHttpRoute(
            "DefaultApi",
            "api/{controller}/{action}/{id}",
            defaults:=New With {.id = System.Web.Http.RouteParameter.Optional})

        If (GeneralManager.GetAppMonProfilerEnable = "Y") Then
            AppMonLogging.AppMonProfiler_Init()
        End If

        If (GeneralManager.GetITSMClientEnable = "Y") Then
            ITSMLogging.CreateLogger(Of ITSMLogging)()
            GlobalExceptionHandler.Register()
        End If
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        Dim SessionId = Session.SessionID
    End Sub

    ' === Begin Request ===
    Sub Application_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
        SanitizeTsmToken(HttpContext.Current)

        Dim nonce As String = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(Guid.NewGuid().ToString()))
        HttpContext.Current.Items("CspNonce") = nonce

        ' --- Enable CORS / CSP based on Web.config ---
        Dim enableCors As Boolean = IsFeatureEnabled("EnableCORS", True)
        Dim enableCsp As Boolean = IsFeatureEnabled("EnableCSP", True)

        If enableCors Then
            HandleCorsWhitelistCheck(HttpContext.Current)
            HandlePreflightRequest(HttpContext.Current)
        End If

        If enableCsp Then
            AddCspHeaderToResponse()
        End If
    End Sub

    ' === CSP Helper ===
    Private Sub AddCspHeaderToResponse()
        Dim cspSettings = GetCspSettings()
        If cspSettings IsNot Nothing Then
            Dim nonce As String = TryCast(HttpContext.Current.Items("CspNonce"), String)
            Dim policy As String = cspSettings.Policy
            If Not String.IsNullOrEmpty(nonce) Then
                policy = policy.Replace("{nonce}", nonce)
            End If

            Dim headerType As String = If(cspSettings.ReportOnly, "Content-Security-Policy-Report-Only", "Content-Security-Policy")
            If Not Response.Headers.AllKeys.Contains(headerType) Then
                Response.Headers.Add(headerType, policy)
            End If

            ' --- Security headers ---
            If Not Response.Headers.AllKeys.Contains("X-Content-Type-Options") Then Response.Headers.Add("X-Content-Type-Options", "nosniff")
            If Not Response.Headers.AllKeys.Contains("X-Frame-Options") Then Response.Headers.Add("X-Frame-Options", "SAMEORIGIN")
            If Not Response.Headers.AllKeys.Contains("X-XSS-Protection") Then Response.Headers.Add("X-XSS-Protection", "1; mode=block")
            If Not Response.Headers.AllKeys.Contains("Referrer-Policy") Then Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin")
            If Not Response.Headers.AllKeys.Contains("Permissions-Policy") Then Response.Headers.Add("Permissions-Policy", "geolocation=(), microphone=(), camera=()")

            ' --- Remove server info ---
            Response.Headers.Remove("Server")
            Response.Headers.Remove("X-AspNet-Version")
            Response.Headers.Remove("X-AspNetMvc-Version")
            Response.Headers.Remove("X-Powered-By")
        End If
    End Sub

    Sub Application_PreSendRequestHeaders(ByVal sender As Object, ByVal e As EventArgs)
        If IsFeatureEnabled("EnableCSP", True) AndAlso Not Response.Headers.AllKeys.Contains("Content-Security-Policy") Then
            AddCspHeaderToResponse()
        End If
    End Sub

    ' === Token Sanitizer ===
    Private Sub SanitizeTsmToken(ctx As HttpContext)
        If ctx Is Nothing OrElse ctx.Request Is Nothing Then Return

        If ctx.Request.Path.EndsWith("ScriptResource.axd", StringComparison.OrdinalIgnoreCase) _
            OrElse ctx.Request.Path.EndsWith("WebResource.axd", StringComparison.OrdinalIgnoreCase) Then
            Return
        End If

        Dim rawTsm As String = If(ctx.Request.QueryString("_TSM_CombinedScripts_"), String.Empty)
        If String.IsNullOrEmpty(rawTsm) Then Return
        If rawTsm.Contains(":") OrElse rawTsm.Contains(";") Then Return

        Try
            rawTsm = HttpUtility.UrlDecode(rawTsm).Trim()
        Catch
            rawTsm = String.Empty
        End Try

        Dim allowedPattern As String = "^[-A-Za-z0-9_=:/.,()%]*$"
        Dim maxLen As Integer = 1024

        If rawTsm.Length > maxLen OrElse Not System.Text.RegularExpressions.Regex.IsMatch(rawTsm, allowedPattern) Then
            Try
                Dim ip = If(ctx.Request.UserHostAddress, "unknown")
                Dim msg = $"Rejected _TSM_CombinedScripts_ from {ip}; len={rawTsm.Length}"
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "UAM SanitizeTsmToken", msg & " | value: " & rawTsm)
            Catch exLog As Exception
                System.Diagnostics.Debug.WriteLine("Sanitizer log failed: " & exLog.ToString())
            End Try

            ctx.Response.Clear()
            ctx.Response.StatusCode = 400
            ctx.Response.StatusDescription = "Bad Request"
            ctx.Response.Write("Bad Request")
            ctx.ApplicationInstance.CompleteRequest()
        End If
    End Sub

    ' === CORS ===
    Private Sub HandleCorsWhitelistCheck(context As HttpContext)
        Dim origin As String = context.Request.Headers("Origin")
        If String.IsNullOrEmpty(origin) Then Return

        origin = origin.TrimEnd("/"c)
        Dim allowedOriginsConfig As String = System.Configuration.ConfigurationManager.AppSettings("CORS:AllowedOrigins")
        Dim allowedOrigins As New List(Of String)

        If Not String.IsNullOrEmpty(allowedOriginsConfig) Then
            allowedOrigins = allowedOriginsConfig.Split(","c) _
                .Select(Function(o) o.Trim().TrimEnd("/"c)) _
                .Where(Function(o) Not String.IsNullOrEmpty(o)).ToList()
        End If

        If allowedOrigins.Contains(origin) Then
            context.Response.AddHeader("Access-Control-Allow-Origin", origin)
            context.Response.AddHeader("Access-Control-Allow-Credentials", "true")
            context.Response.AddHeader("Vary", "Origin")
            LogCorsAccess(origin, True, context.Request.HttpMethod, context.Request.Url.ToString())
        Else
            LogCorsAccess(origin, False, context.Request.HttpMethod, context.Request.Url.ToString())
        End If
    End Sub

    Private Sub HandlePreflightRequest(context As HttpContext)
        If context.Request.HttpMethod = "OPTIONS" Then
            Dim allowedMethods As String = System.Configuration.ConfigurationManager.AppSettings("CORS:AllowedMethods")
            If String.IsNullOrEmpty(allowedMethods) Then allowedMethods = "GET, POST, PUT, DELETE, OPTIONS"

            Dim allowedHeaders As String = System.Configuration.ConfigurationManager.AppSettings("CORS:AllowedHeaders")
            If String.IsNullOrEmpty(allowedHeaders) Then allowedHeaders = "Content-Type, Authorization, X-Requested-With"

            context.Response.AddHeader("Access-Control-Allow-Methods", allowedMethods)
            context.Response.AddHeader("Access-Control-Allow-Headers", allowedHeaders)
            context.Response.AddHeader("Access-Control-Max-Age", "86400")
            context.Response.StatusCode = 204
            context.Response.End()
        End If
    End Sub

    Private Sub LogCorsAccess(origin As String, allowed As Boolean, method As String, requestUrl As String)
        Try
            Dim enableLogging As String = System.Configuration.ConfigurationManager.AppSettings("CORS:EnableLogging")
            If enableLogging IsNot Nothing AndAlso enableLogging.ToLower() = "false" Then Return

            Dim logBlockedOnly As String = System.Configuration.ConfigurationManager.AppSettings("CORS:LogBlockedOnly")
            If logBlockedOnly IsNot Nothing AndAlso logBlockedOnly.ToLower() = "true" AndAlso allowed Then Return

            Dim status As String = If(allowed, "ALLOWED", "BLOCKED")
            Dim logMessage As String = $"[CORS {status}] Origin: {origin} | Method: {method} | URL: {requestUrl} | Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}"

            Dim logFilePath As String = Context.Server.MapPath("~/App_Data/Logs/CORS_Access.log")
            Dim logDirectory As String = IO.Path.GetDirectoryName(logFilePath)
            If Not IO.Directory.Exists(logDirectory) Then IO.Directory.CreateDirectory(logDirectory)
            IO.File.AppendAllText(logFilePath, logMessage & Environment.NewLine)

            If Not allowed AndAlso GeneralManager.GetITSMClientEnable = "Y" Then
                ITSMLogging.Log(New Exception($"Blocked CORS request from: {origin}"))
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error logging CORS access: {ex.Message}")
        End Try
    End Sub

    ' === Utility ===
    Private Function IsFeatureEnabled(key As String, defaultValue As Boolean) As Boolean
        Dim val As String = System.Configuration.ConfigurationManager.AppSettings(key)
        If String.IsNullOrEmpty(val) Then Return defaultValue
        Return val.Trim().ToLower() = "true"
    End Function
End Class
