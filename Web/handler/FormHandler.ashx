<%@ WebHandler Language="VB" Class="FormHandler" %>

Imports System
Imports System.Web
Imports System.Collections.Generic

Public Class FormHandler : Implements IHttpHandler, IRequiresSessionState

    Public Sub ProcessRequest(context As HttpContext) Implements IHttpHandler.ProcessRequest

        Try

            Dim objApproval As Approval = Nothing
            If context.Request.QueryString("reqid") IsNot Nothing Then
                objApproval = ApprovalManager.GetRequestForm(context.Request.QueryString("reqid"), Nothing)
            ElseIf context.Request.QueryString("hoid") IsNot Nothing Then
                Dim objHandover As HandoverItem = HandoverItemManager.GetHandoverItem(context.Request.QueryString("hoid"), Nothing)
                Dim lstPara As New Dictionary(Of String, String)
                lstPara.Add("RequestSysNo", objHandover.Request_SysNo)
                lstPara.Add("para1", context.Request.QueryString("hoid"))
                lstPara.Add("Popup", True)
                objApproval = ReportManager.GetReportFile("PR", "PURCHASE_FORM", lstPara)
            End If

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
                'context.Response.[End]()
                context.ApplicationInstance.CompleteRequest() ' Replaces Response.End()
            Else
                'Dim strPop As String = "<script type='text/javascript'>alert('" & Resources.Message.RecordNotFound & "')</script>"
                'ClientScript.RegisterStartupScript(Me.GetType, "NotFound", strPop)
            End If
        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary(), "[" + GeneralManager.GetUAMSiteName + "] IHttpHandler.ProcessRequest FormHandler Error", ex.ToString())
        End Try



    End Sub

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class