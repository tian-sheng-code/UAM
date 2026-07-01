Imports Microsoft.VisualBasic
Imports System.Data

Public Class ExportDataManager

#Region "Public Methods"
  Public Shared Function GetUserSystemAccessReport(ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = Nothing

    rObjMessage = New MessageObject()

    dtsThis = ExportDataDB.GetUserSystemAccessReport(rStrOrgStructCode, rStrDepartmentCode, rStrSystemCode, rStrEmployeeID, rObjMessage)

    Return dtsThis

  End Function

  Public Shared Function GetUserSystemAccessReportData(ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrSeparatorType As String = ",") As DataSet
    rObjMessage = New MessageObject()
    Return ExportDataDB.GetUserSystemAccessReportData(rStrOrgStructCode, rStrDepartmentCode, rStrSystemCode, rStrEmployeeID, rStrStatus, rObjMessage, rStrSeparatorType)
  End Function

  Public Shared Function GetBankTokenReportData(ByVal rStrBank As String, ByVal rStrEntityGroupCode As String, ByVal rStrEntityCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As DataSet
    rObjMessage = New MessageObject()
    Return ExportDataDB.GetBankTokenReportData(rStrBank, rStrEntityGroupCode, rStrEntityCode, rStrEmployeeID, rObjMessage)
  End Function

  Public Shared Function GetEmployeeData(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                         ByVal rStrPseudoID As String, ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, _
                                         ByVal rStrStatus As String, ByVal rStrReportingTo As String, _
                                         ByVal rStrHODID As String, ByVal rStrJoinedDateFrom As String, _
                                         ByVal rStrJoinedDateTo As String, ByRef rObjMessage As MessageObject) As DataSet
    rObjMessage = New MessageObject()
    Return ExportDataDB.GetEmployeeData(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrPseudoID, rStrOrgStructCode, rStrDeptCode, rStrStatus, rStrReportingTo, rStrHODID, rStrJoinedDateFrom, rStrJoinedDateTo, rObjMessage)
  End Function

  Public Shared Function GetEmployeeBankTokenReportData(ByVal rStrBank As String, ByVal rStrEntityGroupCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As DataSet
    rObjMessage = New MessageObject()
    Return ExportDataDB.GetEmployeeBankTokenReportData(rStrBank, rStrEntityGroupCode, rStrEmployeeID, rObjMessage)
  End Function

  Public Shared Function GetOutstandingRequestReport(ByVal rIntDays As Integer, ByRef rObjMessage As MessageObject) As DataSet
    rObjMessage = New MessageObject()
    Return ExportDataManager.GetOutstandingRequestReport(GeneralManager.GetConnectionString, rIntDays, rObjMessage)
  End Function


  Public Shared Function GetOutstandingRequestReport(ByVal rStrConn As String, ByVal rIntDays As Integer, ByRef rObjMessage As MessageObject) As DataSet
    rObjMessage = New MessageObject()
    Return ExportDataDB.GetOutstandingRequestReport(rStrConn, rIntDays, rObjMessage)
  End Function

  Public Shared Function GetOutstandingExitClearanceReport(ByVal rStrConn As String, ByRef rObjMessage As MessageObject) As DataSet
    rObjMessage = New MessageObject()
    Return ExportDataDB.GetOutstandingExitClearanceReport(rStrConn, rObjMessage)
  End Function
#End Region

End Class
