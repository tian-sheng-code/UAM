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

  Public Shared Function GetUserSystemAccessReportData(ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As DataSet
    rObjMessage = New MessageObject()
    Return ExportDataDB.GetUserSystemAccessReportData(rStrOrgStructCode, rStrDepartmentCode, rStrSystemCode, rStrEmployeeID, rObjMessage)
  End Function

  Public Shared Function GetBankTokenReportData(ByVal rStrBank As String, ByVal rStrEntityGroupCode As String, ByVal rStrEntityCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As DataSet
    rObjMessage = New MessageObject()
    Return ExportDataDB.GetBankTokenReportData(rStrBank, rStrEntityGroupCode, rStrEntityCode, rStrEmployeeID, rObjMessage)
  End Function

#End Region
End Class
