Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class ExitClearanceRemarkManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Functions (Exit Clearance Remark)"

  Public Shared Function GetExitClearanceRemarks(ByVal rStrExitClearanceSysNo As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearanceRemark)
    Dim lstExitClearanceRemark As List(Of ExitClearanceRemark) = New List(Of ExitClearanceRemark)
    Dim objExitClearanceRemark As ExitClearanceRemark = Nothing
    Try

      rObjMessage = New MessageObject()

      lstExitClearanceRemark = ExitClearanceRemarkDB.GetExitClearanceRemarks(GeneralManager.GetCurrentCompanyCode, rStrExitClearanceSysNo, rObjMessage)

      Return lstExitClearanceRemark

    Catch ex As SqlException
      Return lstExitClearanceRemark
      Throw
    End Try
  End Function

  Public Shared Function UpdateExitClearanceRemark(ByVal rObjExitClearanceRemark As ExitClearanceRemark, ByVal rConSQL As SqlConnection, ByVal rTrnSQL As SqlTransaction) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs update                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjExitClearanceRemark.Company_Code = GeneralManager.GetCurrentCompanyCode

      Call ExitClearanceRemarkDB.UpdateExitClearanceRemark(rObjExitClearanceRemark, rConSQL, rTrnSQL, objMessage)

      objMessage.ReturnKey = rObjExitClearanceRemark.ExitClearanceHandler_Code
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function
#End Region
End Class
