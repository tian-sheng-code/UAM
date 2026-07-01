Public Class WebServiceManager

  Public Shared Function GetApplicationListByADAccount(ByVal rStrADAccount As String, ByVal rStrSystemDesc As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds application list by ADAccount                                                                                
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = WebServiceDB.GetApplicationListByADAccount(GeneralManager.GetCurrentCompanyCode, rStrADAccount, rStrSystemDesc, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetApplicationListByGroup(ByVal rStrADAccount As String, ByVal rStrGroupCode As String, ByVal rStrSearch As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds application list by group code                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = WebServiceDB.GetApplicationListByGroup(GeneralManager.GetCurrentCompanyCode, rStrADAccount, rStrGroupCode, rStrSearch, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetConnStrByADAccount(ByVal rStrADAccount As String) As ArrayList

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim arrList As ArrayList = Nothing

    objMessage = New MessageObject()

    arrList = WebServiceDB.GetConnStrByADAccount(GeneralManager.GetCurrentCompanyCode, rStrADAccount, objMessage)

    Return arrList

  End Function

  Public Shared Function GetAllEmployeeData(ByVal rStrSite As String, ByVal rStrName As String, ByVal rStrCompany As String, ByVal rStrDepartment As String, ByVal rStrHODOnly As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds application list by ADAccount                                                                                
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = WebServiceDB.GetAllEmployeeData(GeneralManager.GetCurrentCompanyCode, rStrSite, rStrName, rStrCompany, rStrDepartment, rStrHODOnly, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetAllCompanyDepartment(ByVal rStrSite As String, ByVal rStrCompany As String, ByVal rStrDepartment As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds application list by ADAccount                                                                                
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = WebServiceDB.GetAllCompanyDepartment(GeneralManager.GetCurrentCompanyCode, rStrSite, rStrCompany, rStrDepartment, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetEmployeeDetailList(dtEmpID As DataTable) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds application list by ADAccount                                                                                
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = WebServiceDB.GetEmployeeDetailList(dtEmpID, objMessage)

    Return dtsThis

  End Function
End Class
