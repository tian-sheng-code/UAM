Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Web.Configuration
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Data
Imports System.Collections.Generic
Imports CrystalDecisions.Web
Imports CrystalDecisions.ReportSource 
Imports System.IO

Partial Class CrystalReportView
  Inherits System.Web.UI.Page

  Dim cryRpt As ReportDocument = Nothing
  Private _objApproval As Approval

  Private Property objApproval As Approval
    Get
      Return _objApproval
    End Get
    Set(value As Approval)
      _objApproval = value
    End Set
  End Property

  Protected Sub cryViewer_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles cryViewer.Init
    Dim strReportID As String = Request.QueryString("id")
    If strReportID = "HISTORY_REPORT" Then
      CheckRestriction_BrowseMode("HHEA009")
    ElseIf strReportID = "CLEARANCE_REPORT" Then
      CheckRestriction_BrowseMode("SAMH006")
    ElseIf strReportID = "IFUND_APPROVALFORM" Then
      CheckRestriction_BrowseMode("IFUH009")
    ElseIf strReportID = "ACMS_APPROVALFORM" Then
      CheckRestriction_BrowseMode("ACUH009")
    ElseIf strReportID = "CFS_APPROVALFORM" Then
      CheckRestriction_BrowseMode("CFUH009")
    ElseIf strReportID = "CMS_APPROVALFORM" Then
      CheckRestriction_BrowseMode("CMUH009")
    ElseIf strReportID = "EXTERNAL_APPROVALFORM" Then
      CheckRestriction_BrowseMode("EXUH009")
    ElseIf strReportID = "FPS_APPROVALFORM" Then
      CheckRestriction_BrowseMode("FPUH009")
    ElseIf strReportID = "HDP_APPROVALFORM" Then
      CheckRestriction_BrowseMode("HDUH009")
    ElseIf strReportID = "HDPT_APPROVALFORM" Then
      CheckRestriction_BrowseMode("HDUH009")
    ElseIf strReportID = "ICP_APPROVALFORM" Then
      CheckRestriction_BrowseMode("ICUH009")
    ElseIf strReportID = "RCS_APPROVALFORM" Then
      CheckRestriction_BrowseMode("RCUH009")
    ElseIf strReportID = "RMI_APPROVALFORM" Then
      CheckRestriction_BrowseMode("RMUH009")
    ElseIf strReportID = "STANDARD_APPROVALFORM" Then
      CheckRestriction_BrowseMode("RMUH009")
    ElseIf strReportID = "ICTS_APPROVALFORM" Then
      CheckRestriction_BrowseMode("RMUH009")
    ElseIf strReportID = "EMPLOYEEITEMLIST_REPORT" Then
      CheckRestriction_BrowseMode("EMHD019")
    ElseIf strReportID = "EMPLOYEESYSTEMLIST_REPORT" Then
      CheckRestriction_BrowseMode("EMHD018")
    ElseIf strReportID = "CARPARK_LIST" Then
      CheckRestriction_BrowseMode("CPHD009")
    ElseIf strReportID = "MOBILEPLAN_LIST" Then
      CheckRestriction_BrowseMode("MPHD009")
    ElseIf strReportID = "APPROVALHISTORY_REPORT" Then
      CheckRestriction_BrowseMode("APRP001")
    End If

        Dim rObjMessage As New MessageObject
        cryRpt = ReportManager.GenerateReport(cryViewer, strReportID, Nothing, rObjMessage, Request)

    End Sub
   

  Private Sub CheckRestriction_BrowseMode(ByVal rStrObjectCode As String)

    UserManager.GetIsRestrictedAccess(rStrObjectCode, False)

  End Sub


  Private Function GetParameterValue(ByVal rStrValue As String) As String
    Dim lstValue As String() = rStrValue.Split(",")
    Dim rStrResult As String = ""
    For i As Integer = 0 To lstValue.Length - 1
      rStrResult = rStrResult & "'" & lstValue(i) & "',"
    Next
    If rStrResult.EndsWith(",") Then rStrResult = rStrResult.Remove(rStrResult.Length - 1, 1)
    If rStrResult = "" Then rStrResult = ""
    Return rStrResult
  End Function

  'Private Shared Sub ShowReport(ByVal dtsThis As DataTable, ByRef rCryViewer As CrystalReportViewer, ByRef rCryRpt As ReportDocument, ByVal rStrReportID As String)

  '  Dim objParamFields As ParameterFields = rCryViewer.ParameterFieldInfo
  '  Dim objParamField As ParameterField = Nothing
  '  Dim objParamFieldValue As ParameterDiscreteValue = Nothing
  '  Dim i As Integer = 0

  '  Try

  '    rCryViewer.ParameterFieldInfo.Clear()

  '    For i = 0 To dtsThis.Rows.Count - 1

  '      Dim strName As String = dtsThis.Rows(i).Item(0).ToString()
  '      Dim strValue As String = dtsThis.Rows(i).Item(1).ToString()

  '      If UCase(strName) = "REPORTSOURCE" Then

  '        'If Not Page.IsPostBack Then
  '        rCryRpt.Load(HttpContext.Current.Server.MapPath("app_reports\" & strValue))

  '        'End If

  '      Else
  '        objParamField = New ParameterField
  '        objParamFieldValue = New ParameterDiscreteValue

  '        objParamField.Name = strName
  '        objParamFieldValue.Value = strValue
  '        objParamField.CurrentValues.Add(objParamFieldValue)
  '        objParamFields.Add(objParamField)
  '      End If
  '    Next



  '    'Dim strServerName As String = HttpContext.Current.Request.ServerVariables("SERVER_NAME")
  '    'If LCase(strServerName) = "localhost" Then
  '    '  Dim strServerPort As String = HttpContext.Current.Request.ServerVariables("SERVER_PORT")
  '    '  strServerName = strServerName & ":" & strServerPort
  '    'End If

  '    'objParamField = New ParameterField
  '    'objParamFieldValue = New ParameterDiscreteValue

  '    'objParamField.Name = "para_ImageURL"
  '    'objParamFieldValue.Value = "http://" & strServerName & HttpContext.Current.Request.ServerVariables("URL").Replace("CrystalReportView.aspx", "") & "images/logo/report/" & GeneralManager.GetReportLogo
  '    'objParamField.CurrentValues.Add(objParamFieldValue)
  '    'objParamFields.Add(objParamField)
  '    'End If

  '  Catch ex As Exception
  '    '--- 
  '  End Try

  '  'HttpContext.Current.Request.ServerVariables("")
  'End Sub

  Protected Sub cryViewer_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles cryViewer.Unload
    If cryRpt IsNot Nothing Then
      cryRpt.Close()
      cryRpt.Dispose()
    End If
  End Sub

End Class
