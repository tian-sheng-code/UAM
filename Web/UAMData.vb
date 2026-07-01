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

  <WebMethod()>
  Public Function EmployeeCorpCardStatus(ByVal rStrEmpID As String) As Boolean
        'For RCS
        Dim strUserIP As String = ""
        Dim strUserHostName As String = ""
        Dim userAgent As String = ""

        Dim objMessage As MessageObject = New MessageObject

        'If Not CheckIP() Then Return Nothing

        EmployeeCorpCardStatus = False

        Try

            strUserIP = HttpContext.Current.Request.UserHostAddress
            strUserHostName = HttpContext.Current.Request.UserHostName
            userAgent = HttpContext.Current.Request.UserAgent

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
        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "Err - EmployeeCorpCardStatus - " + rStrEmpID, $"UserIP:{strUserIP}<br>UserHostName:{strUserHostName}<br>UserAgent:{userAgent}<br><br>{ex.ToString}")
        End Try


    End Function


  <WebMethod()>
  Public Function EmployeeStatus(ByVal rStrEmpID As String) As Boolean
    'For RCS
    Dim objMessage As MessageObject = New MessageObject

    'If Not CheckIP() Then Return Nothing

    EmployeeStatus = False
    Dim objEmployee As Employee = New Employee
    objEmployee = EmployeeManager.GetEmployee(rStrEmpID, objMessage)
    If objEmployee IsNot Nothing Then
      EmployeeStatus = True
      If objEmployee.Status = GeneralManager.GetStatusInactive Then
        EmployeeStatus = False
      End If
    End If

  End Function



  <WebMethod()> _
  Public Function GetEmployeeData(ByVal rStrEmpID As String) As DataTable
    Dim objMessage As MessageObject = New MessageObject
    Dim dtResult As DataTable = Nothing
    Dim dtsResult As DataSet = Nothing

    'If Not CheckIP() Then Return Nothing

    dtsResult = EmployeeManager.GetEmployeeData(rStrEmpID)
    If dtsResult IsNot Nothing Then
      dtResult = dtsResult.Tables(0)
    End If
    Return dtResult
  End Function



  <WebMethod()> _
  Public Function GetCaller() As String
    Dim strUserIP As String = HttpContext.Current.Request.UserHostAddress
    Dim strUserHostName As String = HttpContext.Current.Request.UserHostName

    Return strUserIP & " " & strUserHostName

  End Function

  <WebMethod()> _
  Public Function CheckIP() As Boolean
    Dim strUserIP As String = HttpContext.Current.Request.UserHostAddress
    Dim strUserHostName As String = HttpContext.Current.Request.UserHostName
    Dim objMessage As MessageObject = New MessageObject


    Dim lstWebServiceClient As List(Of String) = New List(Of String)
    lstWebServiceClient = GeneralManager.GetWebServiceClient(objMessage)
    If lstWebServiceClient.Count = 0 Then
      Return True
    Else
      If lstWebServiceClient.Contains(strUserIP) Or lstWebServiceClient.Contains(strUserHostName) Then
        Return True
      Else
        Return False
      End If
    End If
    Return False
  End Function

  ' for Application DashBoard
  <WebMethod()> _
  Public Function GetApplicationListByADAccount(ByVal rStrADAccount As String, ByVal rStrSystemDesc As String) As DataTable
    Dim objMessage As MessageObject = New MessageObject
    Dim dtResult As DataTable = Nothing
    Dim dtsResult As DataSet = Nothing

    'If Not CheckIP() Then Return Nothing

    dtsResult = WebServiceManager.GetApplicationListByADAccount(rStrADAccount, rStrSystemDesc)
    If dtsResult IsNot Nothing Then
      
      If dtsResult.Tables.Count > 0 Then
        dtResult = dtsResult.Tables(0)
        dtResult.DefaultView.Sort = dtResult.Columns(0).ColumnName
        dtResult = dtResult.DefaultView.ToTable(True, dtResult.Columns(0).ColumnName, dtResult.Columns(1).ColumnName, dtResult.Columns(2).ColumnName, dtResult.Columns(3).ColumnName, dtResult.Columns(4).ColumnName)

        'dtResult = dtsResult.Tables(0)
      End If

    End If
    Return dtResult
  End Function

  <WebMethod()>
  Public Function GetApplicationListByGroup(ByVal rStrADAccount As String, ByVal rStrGroupCode As String, ByVal rStrSearch As String) As DataTable
    'For Application DASHBOARD
    Dim objMessage As MessageObject = New MessageObject
    Dim dtResult As DataTable = Nothing
    Dim dtsResult As DataSet = Nothing

    'If Not CheckIP() Then Return Nothing

    dtsResult = WebServiceManager.GetApplicationListByGroup(rStrADAccount, rStrGroupCode, rStrSearch)
    If dtsResult IsNot Nothing Then
      If dtsResult.Tables.Count > 0 Then
        dtResult = dtsResult.Tables(0)
        dtResult.DefaultView.Sort = dtResult.Columns(0).ColumnName
        dtResult = dtResult.DefaultView.ToTable(True, dtResult.Columns(0).ColumnName, dtResult.Columns(1).ColumnName, dtResult.Columns(2).ColumnName)

      End If

    End If
    Return dtResult
  End Function

  <WebMethod()> _
  Public Function GetConnStrByADAccount(ByVal rStrADAccount As String) As ArrayList
    Dim strUserIP As String = HttpContext.Current.Request.UserHostAddress
    Dim strUserHostName As String = HttpContext.Current.Request.UserHostName
    Dim objMessage As MessageObject = New MessageObject
    Dim arrList As ArrayList = Nothing
 

    arrList = WebServiceManager.GetConnStrByADAccount(rStrADAccount)
   
    Return arrList
  End Function

  <WebMethod()>
  Public Function GetAllEmployeeData(ByVal rStrSite As String, ByVal rStrName As String, ByVal rStrCompany As String, ByVal rStrDepartment As String, ByVal rStrHODOnly As String) As DataTable
    ' Used by OAS to retrieve employee list 
    Dim objMessage As MessageObject = New MessageObject
    Dim dtResult As DataTable = Nothing
    Dim dtsResult As DataSet = Nothing

    'If Not CheckIP() Then Return Nothing

    dtsResult = WebServiceManager.GetAllEmployeeData(rStrSite, rStrName, rStrCompany, rStrDepartment, rStrHODOnly)
    If dtsResult IsNot Nothing Then
      If dtsResult.Tables.Count > 0 Then
        dtResult = dtsResult.Tables(0)
        'dtResult.DefaultView.Sort = dtResult.Columns(0).ColumnName
        'dtResult = dtResult.DefaultView.ToTable(True, dtResult.Columns(0).ColumnName, dtResult.Columns(1).ColumnName, dtResult.Columns(2).ColumnName)

      End If

    End If
    Return dtResult
  End Function

  <WebMethod()>
  Public Function GetAllCompanyDepartment(ByVal rStrSite As String, ByVal rStrCompany As String, ByVal rStrDepartment As String) As DataTable
    Dim objMessage As MessageObject = New MessageObject
    Dim dtResult As DataTable = Nothing
    Dim dtsResult As DataSet = Nothing

    'If Not CheckIP() Then Return Nothing

    dtsResult = WebServiceManager.GetAllCompanyDepartment(rStrSite, rStrCompany, rStrDepartment)
    If dtsResult IsNot Nothing Then
      If dtsResult.Tables.Count > 0 Then
        dtResult = dtsResult.Tables(0)
        'dtResult.DefaultView.Sort = dtResult.Columns(0).ColumnName
        'dtResult = dtResult.DefaultView.ToTable(True, dtResult.Columns(0).ColumnName, dtResult.Columns(1).ColumnName, dtResult.Columns(2).ColumnName)

      End If

    End If
    Return dtResult
  End Function

  <WebMethod()>
  Public Function GetEmployeeDetailList(dtEmpID As DataTable) As DataTable
    ' Used by OAS to retrieve employee list 
    Dim objMessage As MessageObject = New MessageObject
    Dim dtResult As DataTable = Nothing
    Dim dtsResult As DataSet = Nothing

    'If Not CheckIP() Then Return Nothing

    dtsResult = WebServiceManager.GetEmployeeDetailList(dtEmpID)
    If dtsResult IsNot Nothing Then
      If dtsResult.Tables.Count > 0 Then
        dtResult = dtsResult.Tables(0)
        'dtResult.DefaultView.Sort = dtResult.Columns(0).ColumnName
        'dtResult = dtResult.DefaultView.ToTable(True, dtResult.Columns(0).ColumnName, dtResult.Columns(1).ColumnName, dtResult.Columns(2).ColumnName)

      End If

    End If
    Return dtResult
  End Function

End Class