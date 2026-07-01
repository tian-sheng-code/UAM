Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class ExitClearanceDetailManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Functions (Exit Clearance Detail)"
  Public Shared Function GetExitClearanceDetails(ByVal rStrExitClearanceSysNo As String, ByVal rStrExitClearancehandlercode As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearanceDetail)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Exit Clearance Details                        ---
    '-----------------------------------------------------------------------------------------
    Dim lstExitClearanceDetail As List(Of ExitClearanceDetail) = Nothing
    Dim objExitClearanceDetail As ExitClearanceDetail = Nothing

    Try

      rObjMessage = New MessageObject()

      lstExitClearanceDetail = ExitClearanceDetailDB.GetExitClearanceDetails(GeneralManager.GetCurrentCompanyCode, rStrExitClearanceSysNo, rStrExitClearancehandlercode, rObjMessage)

      Return lstExitClearanceDetail

    Catch ex As SqlException
      Return lstExitClearanceDetail
      Throw
    End Try

  End Function

  Public Shared Function UpdateExitClearanceDetail(ByVal rObjExitClearanceDetail As ExitClearanceDetail, ByVal rConSQL As SqlConnection, ByVal rTrnSQL As SqlTransaction) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs update.                              ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjExitClearanceDetail.Company_Code = GeneralManager.GetCurrentCompanyCode

      Call ExitClearanceDetailDB.UpdateExitClearanceDetail(rObjExitClearanceDetail, rConSQL, rTrnSQL, objMessage)

      objMessage.ReturnKey = rObjExitClearanceDetail.ExitClearance_SysNo
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function
#End Region

#Region "Public Functions (Exit Clearance Master)"
  Public Shared Function GetMasterExitClearances(ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrHandler As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ExitClearanceDetail)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstMaster As List(Of ExitClearanceDetail) = New List(Of ExitClearanceDetail)

    Try

      rObjMessage = New MessageObject()
      lstMaster = ExitClearanceDetailDB.GetMasterExitClearances(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrDescription, rStrHandler, rStrStatus, rObjMessage, rStrSort)
      Return lstMaster

    Catch ex As Exception
      Return lstMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterExitClearance(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As ExitClearanceDetail

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As ExitClearanceDetail = Nothing

    Try

      rObjMessage = New MessageObject()
      objMaster = ExitClearanceDetailDB.GetMasterExitClearance(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objMaster

    Catch ex As Exception
      Return objMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterExitClearanceCreationLastUpdated(ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As ExitClearanceDetail

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets master audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As ExitClearanceDetail = Nothing

    Try

      rObjMessage = New MessageObject()
      objMaster = ExitClearanceDetailDB.GetMasterCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrSourceTable, rObjMessage)
      objMaster.Creation_Date = Format(Convert.ToDateTime(objMaster.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objMaster.LastUpdated_Date = Format(Convert.ToDateTime(objMaster.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objMaster

    Catch ex As Exception
      Return objMaster
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateMasterExitClearance(ByVal rObjMaster As ExitClearanceDetail) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.ExitClearanceCheckList_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjMaster.ExitClearanceCheckList_Code), rObjMaster.ExitClearanceCheckList_Code)
      rObjMaster.Created_By = GeneralManager.GetCurrentUserID
      rObjMaster.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call ExitClearanceDetailDB.InsertUpdateMasterExitClearance(rObjMaster, objMessage)
     

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteMasterExitClearance(ByVal rObjMaster As ExitClearanceDetail) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ExitClearanceDetailDB.DeleteMasterExitClearance(rObjMaster, objMessage)
      

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region
End Class
