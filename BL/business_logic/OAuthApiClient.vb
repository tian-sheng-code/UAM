Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Net.Security
Imports System.Text
Imports Newtonsoft.Json

Public Class OAuthApiClient

    Private ReadOnly _oAuthUrl As String
    Private ReadOnly _clientId As String
    Private ReadOnly _clientSecret As String
    Private ReadOnly _clientHostName As String
    Private ReadOnly _dssAgentUrl As String

    Private _accessToken As String
    Private _tokenExpiry As DateTime
    Private Shared ReadOnly _httpClient As HttpClient = CreateHttpClient()

    Public Sub New(oAuthUrl As String, clientId As String, clientSecret As String, clientHostName As String, dssAgentUrl As String)
        _oAuthUrl = oAuthUrl
        _clientId = clientId
        _clientSecret = clientSecret
        _clientHostName = clientHostName
        _dssAgentUrl = dssAgentUrl
    End Sub

    ' =========================
    ' PUBLIC API CALL METHOD
    ' =========================
    Public Async Function GetAsync(Optional url As String = Nothing) As Task(Of String)
        Return Await SendAsync(HttpMethod.Get, Nothing, url)
    End Function

    Public Async Function PostAsync(body As Object, Optional url As String = Nothing) As Task(Of String)
        Return Await SendAsync(HttpMethod.Post, body, url)
    End Function

    Public Async Function PutAsync(body As Object, Optional url As String = Nothing) As Task(Of String)
        Return Await SendAsync(HttpMethod.Put, body, url)
    End Function

    Public Async Function DeleteAsync(Optional url As String = Nothing) As Task(Of String)
        Return Await SendAsync(HttpMethod.Delete, Nothing, url)
    End Function

    Private Async Function SendAsync(method As HttpMethod, Optional body As Object = Nothing, Optional url As String = Nothing) As Task(Of String)
        Try
            Dim token = Await GetAccessTokenAsync()
            Dim finalUrl As String = _dssAgentUrl

            If Not String.IsNullOrWhiteSpace(url) Then
                If Uri.IsWellFormedUriString(url, UriKind.Absolute) Then
                    finalUrl = url
                Else
                    finalUrl = _dssAgentUrl.TrimEnd("/") & "/" & url.TrimStart("/")
                End If
            End If

            Dim request As New HttpRequestMessage(method, finalUrl)
            request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", token)

            If body IsNot Nothing Then
                Dim jsonBody = JsonConvert.SerializeObject(body)
                request.Content = New StringContent(jsonBody, Encoding.UTF8, "application/json")
            End If

            Dim response = Await _httpClient.SendAsync(request)
            Dim result = Await response.Content.ReadAsStringAsync()

            If Not response.IsSuccessStatusCode & response.StatusCode = "404 Not Found" & String.IsNullOrEmpty(result) Then
                Return result
            End If

            If Not response.IsSuccessStatusCode Then
                Throw New Exception($"API Error: {response.StatusCode} - {result}")
            End If

            Return result

        Catch ex As Exception
            Throw New Exception($"{method.Method} failed: " & ex.Message, ex)
        End Try

    End Function

    ' =========================
    ' TOKEN MANAGEMENT
    ' =========================
    Private Async Function GetAccessTokenAsync() As Task(Of String)

        ' Reuse token if still valid
        If Not String.IsNullOrEmpty(_accessToken) AndAlso DateTime.UtcNow < _tokenExpiry Then
            Return _accessToken
        End If

        Using client As New HttpClient()

            client.Timeout = TimeSpan.FromSeconds(30)
            client.BaseAddress = New Uri(_oAuthUrl)

            Dim clientSecretObj = New With {
                .clientSecret = _clientSecret,
                .clientHostName = _clientHostName
            }

            Dim requestData As New List(Of KeyValuePair(Of String, String)) From {
                New KeyValuePair(Of String, String)("grant_type", "client_credentials"),
                New KeyValuePair(Of String, String)("client_id", _clientId),
                New KeyValuePair(Of String, String)("client_secret", JsonConvert.SerializeObject(clientSecretObj)),
                New KeyValuePair(Of String, String)("username", _clientId)
            }

            Using content As New FormUrlEncodedContent(requestData)

                Dim response = Await client.PostAsync("jwtToken", content)
                Dim json = Await response.Content.ReadAsStringAsync()

                If Not response.IsSuccessStatusCode Then
                    Throw New Exception($"Token Error: {response.StatusCode} - {json}")
                End If

                Dim tokenObj = JsonConvert.DeserializeObject(Of OAuthToken)(json)

                _accessToken = tokenObj.access_token
                _tokenExpiry = DateTime.UtcNow.AddSeconds(tokenObj.expires_in - 60)

                Return _accessToken

            End Using
        End Using

    End Function

    Public Shared Function ExecuteDssQuery(client As OAuthApiClient, conn As String, query As String, parameters As Dictionary(Of String, Object)) As Integer

        Try
            Dim requestObj = New With {
                .query = query,
                .connectionString = GeneralManager.Encrypt(conn),
                .parameters = parameters
            }

            Dim result = client.PostAsync(requestObj).GetAwaiter().GetResult()

            Dim apiResponse As ApiResponse = JsonConvert.DeserializeObject(Of ApiResponse)(result)
            Dim strResult As String = GeneralManager.DecompressJson(apiResponse.Data)

            Dim obj As DssResult = JsonConvert.DeserializeObject(Of DssResult)(strResult)

            If obj IsNot Nothing AndAlso obj.success Then
                Return obj.affectedRows
            End If

            Return 0

        Catch ex As Exception
            GeneralManager.Log(ex)
            Return 0
        End Try

    End Function

    Public Shared Function ExecuteDssSelect(client As OAuthApiClient, conn As String, query As String, parameters As Dictionary(Of String, Object)) As List(Of Dictionary(Of String, Object))

        Try
            Dim requestObj = New With {
                .query = query,
                .connectionString = GeneralManager.Encrypt(conn),
                .parameters = parameters
            }

            Dim result As String = client.PostAsync(requestObj).GetAwaiter().GetResult()

            Dim apiResponse As ApiResponse = JsonConvert.DeserializeObject(Of ApiResponse)(result)
            Dim obj As Object = ParseDssResponse(Of Object)(apiResponse)

            If obj IsNot Nothing AndAlso obj.success Then
                Return obj.data
            End If

            Return Nothing

        Catch ex As Exception
            GeneralManager.Log(ex)
            Return Nothing
        End Try

    End Function

    Private Shared Function ParseDssResponse(Of T)(apiResponse As ApiResponse) As T
        If apiResponse Is Nothing OrElse apiResponse.Data Is Nothing Then
            Return Nothing
        End If

        Dim json As String = GeneralManager.DecompressJson(apiResponse.Data)

        If String.IsNullOrEmpty(json) Then
            Return Nothing
        End If

        Return JsonConvert.DeserializeObject(Of T)(json)
    End Function

    ' =========================
    ' PRIVATE FUNCTION
    ' =========================
    Private Shared Function CreateHttpClient() As HttpClient

        Dim handler As New HttpClientHandler()

        handler.ServerCertificateCustomValidationCallback = Function(sender, cert, chain, sslPolicyErrors) True

        Dim client As New HttpClient(handler)

        client.Timeout = TimeSpan.FromSeconds(60)
        client.DefaultRequestHeaders.Accept.Clear()
        client.DefaultRequestHeaders.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))

        Return client

    End Function
End Class

Public Class ApiResponse
    Public Property Mode As String
    Public Property Data As Byte()
End Class


Public Class DssResult
    Public Property success As Boolean
    Public Property type As String
    Public Property affectedRows As Integer
End Class

Public Class OAuthToken
    Public Property access_token As String
    Public Property token_type As String
    Public Property expires_in As Integer
End Class

Public Class OAuthApiConfig
    Public Property OAuthUrl As String
    Public Property ClientId As String
    Public Property ClientSecret As String
    Public Property ClientHostName As String
    Public Property DssAgentUrl As String
End Class