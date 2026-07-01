Imports System.IO
Imports System.Web
Imports System.Web.Services

Public Class DownloadHandler : Implements IHttpHandler, IReadOnlySessionState

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

        Try
            Dim type As String = context.Request.QueryString("type")

            context.Response.Clear()
            context.Response.Buffer = True

            If type = "Email" Then
                Dim param As String = context.Request.QueryString("param")

                Dim objEmail As Email = EmailManager.GetEmailHistory(param, Nothing)
                If objEmail IsNot Nothing AndAlso Not String.IsNullOrEmpty(objEmail.Email_Content) Then
                    Dim strFileName As String = HttpUtility.UrlEncode(param & ".eml")
                    context.Response.AppendHeader("Content-Disposition", $"attachment; filename={strFileName}")
                    context.Response.ContentType = "message/rfc822"
                    context.Response.OutputStream.Write(objEmail.Email_Content_Byte, 0, objEmail.Email_Content_Byte.Length)
                    context.Response.Flush()
                End If
            ElseIf type = "EmployeeInfoRpt" Then
                Dim strEmpID As String = context.Request.QueryString("strEmpID")
                Dim strEmpName As String = context.Request.QueryString("strEmpName")
                Dim strFileName As String = context.Request.QueryString("strFileName")

                If File.Exists(strFileName) Then
                    Dim bytes As Byte() = File.ReadAllBytes(strFileName)
                    context.Response.ContentType = "application/pdf"
                    context.Response.AddHeader("Content-Disposition", $"attachment;filename=""{strEmpID} - {strEmpName}.pdf""")
                    context.Response.OutputStream.Write(bytes, 0, bytes.Length)
                    context.Response.Flush()
                End If
            End If


            context.ApplicationInstance.CompleteRequest()

        Catch ex As Exception

            GeneralManager.sentEmail_direct(
            GeneralManager.GetTechnicalSupportEmail_Secondary(),
            $"[{GeneralManager.GetUAMSiteName}] IHttpHandler.ProcessRequest DownloadHandler Error",
            ex.ToString()
        )
        End Try

    End Sub


    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class