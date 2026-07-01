<%@ WebHandler Language="VB" Class="Handler" %>

Imports System
Imports System.Web

Public Class Handler : Implements IHttpHandler, IReadOnlySessionState

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        Try

            Dim strFileName As String = context.Request.QueryString("filename")
            Dim strContentType As String = context.Request.QueryString("contenttype")
            'Dim strContents As String = context.Session(context.Request.QueryString("id"))
            Dim objContents As Object = context.Session(context.Request.QueryString("id"))

            Dim blnEncrypt As Boolean = False 'CBool(context.Request.QueryString("enc"))
            Dim strAttachment As String = "attachment; filename=" & strFileName

            context.Response.Clear()
            context.Response.ClearHeaders()
            context.Response.ClearContent()
            context.Response.AddHeader("content-disposition", strAttachment)
            context.Response.ContentType = strContentType '"text/csv"
            'context.Response.AddHeader("Content-Type", strContentType)
            'context.Response.AddHeader("Pragma", "public")

            'If blnEncrypt Then
            '    'Encrypt and write
            '    Dim strDataEncrypted As Byte() = EncryptionManager.EncryptStringToBytes(strContents)
            '    context.Response.BinaryWrite(strDataEncrypted)
            'Else
            'No encrypt
            ' context.Response.Write(strContents)
            ' End If

            context.Response.BinaryWrite(TryCast(objContents, Byte()))
            'context.Response.Write(TryCast(objContents, String))
            context.Response.Flush()
            'context.Response.[End]()
            context.ApplicationInstance.CompleteRequest() ' Replaces Response.End()
        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary(), "[" + GeneralManager.GetUAMSiteName + "] IHttpHandler.ProcessRequest Handler Error", ex.ToString())
        End Try


    End Sub

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class