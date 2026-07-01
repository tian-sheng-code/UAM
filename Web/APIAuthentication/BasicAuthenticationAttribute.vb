

Imports System.Security.Principal
Imports System.Text
Imports System.Threading
Imports System.Web.Http.Filters
Imports System.Web.Http.Controllers
Imports System.Net.Http
Imports System.Net


Namespace WebApiOauth2.Filters

    Public Class BasicAuthenticationAttribute
        Inherits AuthorizationFilterAttribute

        Private response As Response = New Response

        Public Overrides Sub OnAuthorization(ByVal actionContext As HttpActionContext)
            Dim authHeader = actionContext.Request.Headers.Authorization
            If (Not (authHeader) Is Nothing) Then
                Try
                    Dim authenticationToken = actionContext.Request.Headers.Authorization.Parameter
                    Dim decodedAuthenticationToken = Encoding.UTF8.GetString(Convert.FromBase64String(authenticationToken))
                    Dim usernamePasswordArray = decodedAuthenticationToken.Split(GeneralManager.GetAPI_TokenDelim)
                    Dim userName = usernamePasswordArray(0)
                    Dim password = usernamePasswordArray(1)
                    Dim isValid = ((userName.ToUpper = GeneralManager.GetAPI_TokenUserName) AndAlso (password.ToUpper = GeneralManager.GetAPI_TokenUserPassword))
                    If isValid Then
                        Dim principal = New GenericPrincipal(New GenericIdentity(userName), Nothing)
                        Thread.CurrentPrincipal = principal
                        Return
                    End If

                Catch ex As Exception
                    response.Success = False
                    response.Code = "-1"
                    response.Message = ex.Message
                    actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.BadRequest, New Object() {response})
                    Return
                End Try

            End If

            BasicAuthenticationAttribute.HandleUnathorized(actionContext)
        End Sub

        Private Shared Sub HandleUnathorized(ByVal actionContext As HttpActionContext)
            Dim response As Response = New Response
            response.Success = False
            response.Code = "1"
            response.Message = "Unauthorized"
            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, New Object() {response})
        End Sub
    End Class
End Namespace
