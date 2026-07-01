Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Collections.Generic

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
' <System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Public Class UAMData
     Inherits System.Web.Services.WebService

  <WebMethod()> _
  Public Function EmployeeCorpCardStatus(ByVal rStrEmpID As String) As Boolean
    Dim strUserIP As String = HttpContext.Current.Request.UserHostAddress
    Dim strUserHostName As String = HttpContext.Current.Request.UserHostName
    Dim objMessage As MessageObject = New MessageObject


    Dim lstWebServiceClient As List(Of String) = New List(Of String)
    lstWebServiceClient = GeneralManager.GetWebServiceClient(objMessage)
    If lstWebServiceClient.Count = 0 Then
    Else
      If lstWebServiceClient.Contains(strUserIP) Or lstWebServiceClient.Contains(strUserHostName) Then
      Else
        Return False
      End If
    End If
    EmployeeCorpCardStatus = False

    Dim lstHandover As List(Of HandoverItem) = New List(Of HandoverItem)
    lstHandover = HandoverItemManager.GetHandoverItemDetailsByEmployeeID(rStrEmpID, objMessage, "")
    For Each objHandoverItem In lstHandover
      If objHandoverItem.Item_Code = GeneralManager.GetItemCorporateCard Then
        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusIssued Then
          EmployeeCorpCardStatus = True
          Exit For
        End If
      End If
    Next

  End Function

  <WebMethod()> _
  Public Function CheckCaller() As String
    Dim strUserIP As String = HttpContext.Current.Request.UserHostAddress
    Dim strUserHostName As String = HttpContext.Current.Request.UserHostName

    Return strUserIP & " " & strUserHostName

  End Function

  <WebMethod()> _
  Public Function CheckIP(strUserIP As String) As Boolean
    Dim objMessage As MessageObject = New MessageObject


    Dim lstWebServiceClient As List(Of String) = New List(Of String)
    lstWebServiceClient = GeneralManager.GetWebServiceClient(objMessage)
    If lstWebServiceClient.Count = 0 Then
    Else
      If lstWebServiceClient.Contains(strUserIP) Or lstWebServiceClient.Contains(strUserIP) Then
        Return True
      Else
        Return False
      End If
    End If
    Return False
  End Function

End Class