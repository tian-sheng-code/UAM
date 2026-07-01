Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class ExitClearanceManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Functions (Exit Clearance Head)"
  Public Shared Function GetAutoExitClearanceID(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix

  End Function

  Public Shared Function GetExitClearanceObjectProperty() As ExitClearance

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Exit Clearance property.               ---
    '-----------------------------------------------------------------------------------------

    Dim objExitClearance As ExitClearance = New ExitClearance()
    objExitClearance.Section_ID = "EXITCLEARANCE"

    Return objExitClearance

  End Function

  Public Shared Function GetExitClearance(ByVal rStrExitClearanceSysNo As String, ByRef rObjMessage As MessageObject) As ExitClearance

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get ExitClearance Item record.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objExitClearance As ExitClearance = Nothing
    Try

      rObjMessage = New MessageObject()

      objExitClearance = ExitClearanceDB.GetExitClearance(GeneralManager.GetCurrentCompanyCode, rStrExitClearanceSysNo, rObjMessage)

      Return objExitClearance

    Catch ex As SqlException
      Return objExitClearance
      Throw
    End Try

  End Function

  Public Shared Function GetExitClearances(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                          ByVal rStrCompanyName As String, ByVal rStrDepartmentName As String, _
                                          ByVal rStrReportingToName As String, ByVal rStrHODName As String, _
                                          ByVal rStrStatusDesc As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                                          ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearance)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item Records                             ---
    '-----------------------------------------------------------------------------------------
    Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstExitClearance = ExitClearanceDB.GetExitClearances(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrCompanyName, rStrDepartmentName, rStrReportingToName, rStrHODName, rStrStatusDesc, rStrDateFrom, rStrDateTo, rStrSort, rObjMessage)


      Return lstExitClearance

    Catch ex As SqlException
      Return lstExitClearance
      Throw
    End Try

  End Function

  Public Shared Function UpdateExitClearance(ByVal rStrExitClearanceSysNo As String, ByVal rObjExitClearanceRemark As ExitClearanceRemark, ByVal rlstExitClearanceDetails As List(Of ExitClearanceDetail)) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs update                              ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call ExitClearanceDB.UpdateExitClearance(GeneralManager.GetCurrentCompanyCode, rStrExitClearanceSysNo, rObjExitClearanceRemark, rlstExitClearanceDetails, objMessage)

     
      objMessage.ReturnKey = rStrExitClearanceSysNo
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateExitClearance(ByVal rObjEmployee As Employee, ByVal rstrAction As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs ExitClearance insertion.                              ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ExitClearanceDB.InsertUpdateExitClearance(rObjEmployee, rstrAction, objMessage)
     
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteExitClearance(ByVal rObjEmployee As Employee) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs delete exit clearance.                            ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call ExitClearanceDB.DeleteExitClearance(rObjEmployee, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function
#End Region

End Class
