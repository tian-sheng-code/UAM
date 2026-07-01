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

    Dim objLocking As Locking = Nothing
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

  Public Shared Function GetExitClearanceChecklistDetails(ByVal rStrExitClearanceSysNo As String, ByVal rStrCultureCode As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearanceDetail)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Exit Clearance Details                        ---
    '-----------------------------------------------------------------------------------------
    Dim lstExitClearanceDetail As List(Of ExitClearanceDetail) = Nothing
    Dim objExitClearanceDetail As ExitClearanceDetail = Nothing

    Try

      rObjMessage = New MessageObject()

      lstExitClearanceDetail = ExitClearanceDetailDB.GetExitClearanceChecklistDetails(GeneralManager.GetCurrentCompanyCode, rStrExitClearanceSysNo, rStrCultureCode, rObjMessage)

      Return lstExitClearanceDetail

    Catch ex As SqlException
      Return lstExitClearanceDetail
      Throw
    End Try

  End Function

  Public Shared Function GetExitClearanceDetailKeepEmailDistributionList(ByVal rStrExitClearanceSysNo As String, ByRef rObjMessage As MessageObject) As ExitClearanceDetail

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Exit Clearance Details                        ---
    '-----------------------------------------------------------------------------------------
    Dim objExitClearanceDetail As ExitClearanceDetail = Nothing

    Try

      rObjMessage = New MessageObject()

      objExitClearanceDetail = ExitClearanceDetailDB.GetExitClearanceDetailKeepEmailDistributionList(GeneralManager.GetCurrentCompanyCode, rStrExitClearanceSysNo, rObjMessage)

      Return objExitClearanceDetail

    Catch ex As SqlException
      Return objExitClearanceDetail
      Throw
    End Try

  End Function

#End Region

#Region "Public Functions (Exit Clearance Master)"


  Private Shared Function CacheSettingMasterExitClearance(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

  Public Shared Function GetMasterExitClearanceObjectProperty() As Item

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Item Category property.         ---
    '-----------------------------------------------------------------------------------------

    Dim objItemCategory As Item = Nothing

    objItemCategory = New Item
    objItemCategory.Section_ID = "MASTEREXITCLEARANCE"

    Return objItemCategory

  End Function

  Public Shared Function GetMasterExitClearances(ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrHandler As String, ByVal rStrStatus As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ExitClearanceDetail)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstMaster As List(Of ExitClearanceDetail) = New List(Of ExitClearanceDetail)

    Try

      rObjMessage = New MessageObject()
      lstMaster = ExitClearanceDetailDB.GetMasterExitClearances(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrDescription, rStrHandler, rStrStatus, rStrUserID, rObjMessage, rStrSort)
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

      If objMaster Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If
      Return objMaster

    Catch ex As Exception
      Return objMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterExitClearanceCreationLastUpdated(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As ExitClearanceDetail

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets master audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As ExitClearanceDetail = Nothing

    Try

      rObjMessage = New MessageObject()
      objMaster = ExitClearanceDetailDB.GetMasterExitClearanceCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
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

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.ExitClearanceCheckList_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjMaster.ExitClearanceCheckList_Code), rObjMaster.ExitClearanceCheckList_Code)
      rObjMaster.Created_By = GeneralManager.GetCurrentUserID
      rObjMaster.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call ExitClearanceDetailDB.InsertUpdateMasterExitClearance(rObjMaster, objMessage)
      '--- release lock
      If (rObjMaster.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMaster.Company_Code
        objLocking.Section_ID = rObjMaster.Section_ID
        objLocking.Record_ID = rObjMaster.ExitClearanceCheckList_Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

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

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ExitClearanceDetailDB.DeleteMasterExitClearance(rObjMaster, objMessage)
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMaster.Company_Code
      objLocking.Section_ID = rObjMaster.Section_ID
      objLocking.Record_ID = rObjMaster.ExitClearanceCheckList_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetUserHandlerList(ByVal rStrUserID As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds User's Handler Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    If rStrUserID Is Nothing Then
      rStrUserID = GeneralManager.GetCurrentUserID
    End If
    dtsThis = ExitClearanceDetailDB.GetUserHandlerProviderList(GeneralManager.GetCurrentCompanyCode, rStrUserID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function IsExitClearanceChecklistUsed(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Boolean

    Dim blnFlag As Boolean = Nothing

    Try

      rObjMessage = New MessageObject()
      blnFlag = ExitClearanceDetailDB.IsExitClearanceChecklistUsed(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return blnFlag

    Catch ex As Exception
      Return blnFlag
      Throw
    End Try

  End Function
#End Region
End Class
