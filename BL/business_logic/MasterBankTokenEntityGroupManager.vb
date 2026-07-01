Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic


Public Class MasterBankTokenEntityGroupManager

#Region "Private Methods (MasterBankTokenEntityGroup)"

  Private Shared Function CacheSettingMasterBankTokenEntityGroup(ByVal rStrSection As String) As String
    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection
  End Function

#End Region

#Region "Public Methods (Department)"

  Public Shared Function GetMasterBankTokenDepts(ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of MasterBankTokenEntityGroup)
    Dim lstMasterBankTokenEntityGroup As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)
    Try
      rObjMessage = New MessageObject()
      lstMasterBankTokenEntityGroup = MasterBankTokenEntityGroupDB.GetMasterBankTokenDepts(GeneralManager.GetCurrentCompanyCode, rObjMessage, rStrSort)
      Return lstMasterBankTokenEntityGroup
    Catch ex As Exception
      Return lstMasterBankTokenEntityGroup
    End Try
  End Function


  Public Shared Function InsertUpdateMasterBankTokenDept(ByVal rObjMasterBankTokenEntityGroup As MasterBankTokenEntityGroup) As MessageObject
    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Try
      objMessage = New MessageObject()
      If GeneralManager.GetIsUpperCaseCodeConfig Then rObjMasterBankTokenEntityGroup.Code = UCase(rObjMasterBankTokenEntityGroup.Code)
      rObjMasterBankTokenEntityGroup.Created_By = GeneralManager.GetCurrentUserID
      rObjMasterBankTokenEntityGroup.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call MasterBankTokenEntityGroupDB.InsertUpdateMasterBankTokenDept(rObjMasterBankTokenEntityGroup, objMessage)
      '--- release lock
      If (rObjMasterBankTokenEntityGroup.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMasterBankTokenEntityGroup.Company_Code
        objLocking.Section_ID = rObjMasterBankTokenEntityGroup.Section_ID
        objLocking.Record_ID = ""
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock
      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try
  End Function

  Public Shared Function DeleteMasterBankTokenDept(ByVal rObjMasterBankTokenEntityGroup As MasterBankTokenEntityGroup) As MessageObject
    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Try
      objMessage = New MessageObject()
      Call MasterBankTokenEntityGroupDB.DeleteMasterBankTokenDept(rObjMasterBankTokenEntityGroup, objMessage)
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMasterBankTokenEntityGroup.Company_Code
      objLocking.Section_ID = rObjMasterBankTokenEntityGroup.Section_ID
      objLocking.Record_ID = ""
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock
      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try
  End Function

  Public Shared Function GetMasterBankTokenDeptObjectProperty() As MasterBankTokenEntityGroup
    Dim obj As MasterBankTokenEntityGroup = New MasterBankTokenEntityGroup
    obj.Section_ID = "MASTERBANKTOKENENTITYDEPT"
    Return obj
  End Function

#End Region


#Region "Public Methods (MasterBankTokenEntityGroup)"


  Public Shared Function GetAutoBankTokenGroupDetailNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)

  End Function


  Public Shared Function GetAutoBankTokenGroupHeadNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)

  End Function

  Public Shared Function GetAutoSysNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String
    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)
  End Function

  Public Shared Function GetMasterBankTokenEntityGroup(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As MasterBankTokenEntityGroup
    Dim objMasterBankTokenEntityGroup As MasterBankTokenEntityGroup = Nothing
    Try
      rObjMessage = New MessageObject()
      objMasterBankTokenEntityGroup = MasterBankTokenEntityGroupDB.GetMasterBankTokenEntityGroup(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      If objMasterBankTokenEntityGroup Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If
      Return objMasterBankTokenEntityGroup
    Catch ex As Exception
      Return objMasterBankTokenEntityGroup
    End Try
  End Function

  Public Shared Function GetMasterBankTokenEntityGroupList(ByVal rStrGroupCode As String, ByVal rStrGroupDescription As String, ByVal rStrBankCode As String, ByVal rStrLocationCode As String, ByVal rStrOrgStructCode As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of MasterBankTokenEntityGroup)
    Dim lstMasterBankTokenEntityGroup As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)
    Try
      rObjMessage = New MessageObject()
      lstMasterBankTokenEntityGroup = MasterBankTokenEntityGroupDB.GetMasterBankTokenEntityGroupList(GeneralManager.GetCurrentCompanyCode, rStrGroupCode, rStrGroupDescription, rStrBankCode, rStrLocationCode, rStrOrgStructCode, rStrStatus, rObjMessage, rStrSort)
      Return lstMasterBankTokenEntityGroup
    Catch ex As Exception
      Return lstMasterBankTokenEntityGroup
    End Try
  End Function

  Public Shared Function InsertUpdateMasterBankTokenEntityGroup(ByVal rObjMasterBankTokenEntityGroup As MasterBankTokenEntityGroup) As MessageObject
    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Try
      objMessage = New MessageObject()
      If GeneralManager.GetIsUpperCaseCodeConfig Then rObjMasterBankTokenEntityGroup.Code = UCase(rObjMasterBankTokenEntityGroup.Code)
      rObjMasterBankTokenEntityGroup.Created_By = GeneralManager.GetCurrentUserID
      rObjMasterBankTokenEntityGroup.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call MasterBankTokenEntityGroupDB.InsertUpdateMasterBankTokenEntityGroup(rObjMasterBankTokenEntityGroup, objMessage)
      CacheManager.RemoveCache(MasterBankTokenEntityGroupManager.CacheSettingMasterBankTokenEntityGroup(MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID))
      '--- release lock
      If (rObjMasterBankTokenEntityGroup.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMasterBankTokenEntityGroup.Company_Code
        objLocking.Section_ID = rObjMasterBankTokenEntityGroup.Section_ID
        objLocking.Record_ID = rObjMasterBankTokenEntityGroup.Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock
      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try
  End Function

  Public Shared Function DeleteMasterBankTokenEntityGroup(ByVal rObjMasterBankTokenEntityGroup As MasterBankTokenEntityGroup) As MessageObject
    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Try
      objMessage = New MessageObject()
      Call MasterBankTokenEntityGroupDB.DeleteMasterBankTokenEntityGroup(rObjMasterBankTokenEntityGroup, objMessage)
      CacheManager.RemoveCache(MasterBankTokenEntityGroupManager.CacheSettingMasterBankTokenEntityGroup(MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroupObjectProperty().Section_ID))
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMasterBankTokenEntityGroup.Company_Code
      objLocking.Section_ID = rObjMasterBankTokenEntityGroup.Section_ID
      objLocking.Record_ID = rObjMasterBankTokenEntityGroup.Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock
      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try
  End Function

  Public Shared Function GetMasterBankTokenEntityGroupObjectProperty() As MasterBankTokenEntityGroup
    Dim obj As MasterBankTokenEntityGroup = New MasterBankTokenEntityGroup
    obj.Section_ID = "MASTERBANKTOKENENTITYGROUP"
    Return obj
  End Function

  Public Shared Function CheckEntityGroupInUsed(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Boolean
    Try
      Return MasterBankTokenEntityGroupDB.CheckEntityGroupInUsed(GeneralManager.GetCurrentCompanyCode(), rStrCode, rObjMessage)

    Catch ex As Exception

    End Try
    Return True

  End Function

  Public Shared Function CheckGroupDetailInUsed(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Boolean
    Try
      Return MasterBankTokenEntityGroupDB.CheckGroupDetailInUsed(GeneralManager.GetCurrentCompanyCode(), rStrCode, rObjMessage)

    Catch ex As Exception

    End Try
    Return True

  End Function

  Public Shared Function GetMasterBankTokenEntityDetailSet(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As DataSet
    Dim dtsThis As DataSet = Nothing
    Try
      rObjMessage = New MessageObject()
      dtsThis = MasterBankTokenEntityGroupDB.GetMasterBankTokenEntityDetailSet(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      If dtsThis Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If
      Return dtsThis
    Catch ex As Exception
      Return dtsThis
    End Try
  End Function
#End Region


#Region "Bank Token Access Right"
  Public Shared Function GetMasterBankTokenAccessRightList(ByRef rObjMessage As MessageObject) As List(Of MasterBankTokenEntityGroup)
    Dim lstMasterBankTokenEntityGroup As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)
    Try
      rObjMessage = New MessageObject()
      lstMasterBankTokenEntityGroup = MasterBankTokenEntityGroupDB.GetMasterBankTokenAccessRightList(GeneralManager.GetCurrentCompanyCode, rObjMessage)
      Return lstMasterBankTokenEntityGroup
    Catch ex As Exception
      Return lstMasterBankTokenEntityGroup
    End Try
  End Function
#End Region

End Class
