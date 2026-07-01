<%@ WebHandler Language="VB" Class="FormHandler" %>

Imports System
Imports System.Web

Public Class FormHandler : Implements IHttpHandler
    
  Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest
    
    Dim objApproval As Approval = ApprovalManager.GetRequestForm(context.Request.QueryString("reqid"), Nothing)

    If Not objApproval Is Nothing AndAlso Not String.IsNullOrEmpty(objApproval.Content_Type) Then
      context.Response.Buffer = True
      context.Response.Charset = ""
      If context.Request.QueryString("download") = "1" Then
        context.Response.AppendHeader("Content-Disposition", Convert.ToString("attachment; filename=") & objApproval.File_Name)
      End If
      context.Response.Cache.SetCacheability(HttpCacheability.NoCache)
      context.Response.ContentType = "application/pdf"
      context.Response.BinaryWrite(objApproval.File_Content)
      context.Response.Flush()
      context.Response.[End]()
    Else
      'Dim strPop As String = "<script type='text/javascript'>alert('" & Resources.Message.RecordNotFound & "')</script>"
      'ClientScript.RegisterStartupScript(Me.GetType, "NotFound", strPop)
    End If
 

  End Sub
 
  Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
    Get
      Return False
    End Get
  End Property

End Class