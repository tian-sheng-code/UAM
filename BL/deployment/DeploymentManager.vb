Imports System.Web
Imports System.Configuration

Public Class DeploymentManager

  Public Shared ReadOnly Property DeploymentConfiguration(ByVal rStrKey As String, Optional ByVal rStrSite As String = "") As String
    Get
      Dim strBaseUrl As String = ""
      Dim strValue As String = ""
      Dim strPrefix As String = ""
      Dim blnUseDefault As Boolean = True

      If Not String.IsNullOrEmpty(rStrSite) Then
        strPrefix = "[" & rStrSite.ToUpper() & "]"
        blnUseDefault = False
      Else
        Try
          'virtual path may not work in windows service environment
          strBaseUrl = VirtualPathUtility.ToAbsolute("~/")
        Catch ex As Exception
        End Try
        strPrefix = "[" & strBaseUrl.Replace("/", "").ToUpper() & "]"
      End If

      strValue = ConfigurationManager.AppSettings(strPrefix & rStrKey) 'try get config for the specified web site
      If String.IsNullOrEmpty(strValue) And blnUseDefault Then strValue = ConfigurationManager.AppSettings(rStrKey) 'if not found, use default config

      Return strValue

    End Get
  End Property

End Class
