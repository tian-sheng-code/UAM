Imports System.Collections.Generic
Partial Class EmployeeImport
    Inherits System.Web.UI.Page


  Public Sub Page_Load() Handles Me.Load
    Dim objImport As EmployeeImportManager = New EmployeeImportManager()
    Dim lstAllMsg As List(Of String) = New List(Of String)()
    Dim strError As String = ""
    Session("gSessionLogin") = UserManager.GetUser("ADMIN", Nothing) 
    Session("gSessionLogin").Login = "Y"
    Session("gSessionLogin").Culture_Code = GeneralManager.GetENLanguage 

    objImport.ImportData(lstAllMsg)

    For Each strMsg In lstAllMsg 
      strError = strError & strMsg
    Next
    Response.Write(strError)

  End Sub


End Class
