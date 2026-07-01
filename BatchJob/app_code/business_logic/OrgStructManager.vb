Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class OrgStructManager


#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Private Methods"

  Private Shared Function CacheSettingOrgStruct(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

#End Region

#Region "Public Methods"

  Public Shared Function GetOrgStructs(ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)

    Try

      rObjMessage = New MessageObject()
      lstOrgStruct = OrgStructDB.GetOrgStructs(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstOrgStruct

    Catch ex As Exception
      Return lstOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetSYS_OrgStructHeadStatus(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a OrgStruct record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetSYS_OrgStructHeadStatus(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStruct(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a OrgStruct record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetOrgStruct(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStructObjectProperty() As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of OrgStruct property.               ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = New OrgStruct()
    objOrgStruct.Section_ID = "ORGSTRUCTHEAD"

    Return objOrgStruct

  End Function

  Public Shared Function GetOrgStructCreationLastUpdated(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets OrgStruct audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetOrgStructCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      objOrgStruct.Creation_Date = Format(Convert.ToDateTime(objOrgStruct.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objOrgStruct.LastUpdated_Date = Format(Convert.ToDateTime(objOrgStruct.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateOrgStruct(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjOrgStruct.OrgStruct_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjOrgStruct.OrgStruct_Code), rObjOrgStruct.OrgStruct_Code)
      rObjOrgStruct.Created_By = GeneralManager.GetCurrentUserID
      rObjOrgStruct.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call OrgStructDB.InsertUpdateOrgStruct(rObjOrgStruct, objMessage)
     

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStruct(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStruct(rObjOrgStruct, objMessage)
     
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStructList() As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------



    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = OrgStructDB.GetOrgStructList(GeneralManager.GetCurrentCompanyCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetSYS_OrgStructHeadStatusList() As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim strCacheList As String = OrgStructManager.CacheSettingOrgStruct(OrgStructManager.GetOrgStructObjectProperty().Section_ID)

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    
      dtsThis = OrgStructDB.GetSYS_OrgStructHeadStatusList(GeneralManager.GetCurrentCompanyCode, objMessage)
  
    Return dtsThis
  End Function

  Public Shared Function IsOrgStructInUsed(ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a SystemAccess record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim blnResult As Boolean = True
    Try

      rObjMessage = New MessageObject()
      blnResult = OrgStructDB.IsOrgStructInUsed(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rObjMessage)
      Return blnResult

    Catch ex As Exception
      Return blnResult
      Throw
    End Try

  End Function

#End Region

#Region "Public Methods (Department)"

  Public Shared Function GetOrgStructDeptList(ByVal rStrOrgStructCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------



    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = OrgStructDB.GetOrgStructDeptList(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetOrgStructDepts(ByVal rStrOrgStructCode As String, ByVal rStrOrgStructName As String, ByVal rStrDepartmentName As String, ByVal rStrStatus As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)

    Try

      rObjMessage = New MessageObject()
      lstOrgStruct = OrgStructDB.GetOrgStructDepts(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrOrgStructName, rStrDepartmentName, rStrSystemCode, rStrStatus, rObjMessage, rStrSort)
      Return lstOrgStruct

    Catch ex As Exception
      Return lstOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStructDept(ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a OrgStruct record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetOrgStructDept(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrDeptCode, rObjMessage)
      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateOrgStructDept(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjOrgStruct.OrgStruct_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjOrgStruct.OrgStruct_Code), rObjOrgStruct.OrgStruct_Code)
      rObjOrgStruct.Created_By = GeneralManager.GetCurrentUserID
      rObjOrgStruct.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call OrgStructDB.InsertUpdateOrgStructDept(rObjOrgStruct, objMessage)
     
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStructDept(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStructDept(rObjOrgStruct, objMessage)
     
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStructDepts(ByVal rStrOrgStructCode As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStructDepts(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function IsDepartmentInUsed(ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a SystemAccess record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim blnResult As Boolean = True
    Try

      rObjMessage = New MessageObject()
      blnResult = OrgStructDB.IsDepartmentInUsed(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrDeptCode, rObjMessage)
      Return blnResult

    Catch ex As Exception
      Return blnResult
      Throw
    End Try

  End Function



#End Region

#Region "Public Methods (Default System)"

  Public Shared Function GetDefaultSystemList() As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------



    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = OrgStructDB.GetDefaultSystemList(GeneralManager.GetCurrentCompanyCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetOrgStructDefaultSystems(ByVal rStrOrgStructCode As String, ByVal rStrOrgStructName As String, ByVal rStrDepartmentName As String, ByVal rStrStatus As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of OrgStruct)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds OrgStruct browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstOrgStruct As List(Of OrgStruct) = New List(Of OrgStruct)

    Try

      rObjMessage = New MessageObject()
      lstOrgStruct = OrgStructDB.GetOrgStructDefaultSystems(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrOrgStructName, rStrDepartmentName, rStrStatus, rObjMessage, rStrSort)
      Return lstOrgStruct

    Catch ex As Exception
      Return lstOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function GetOrgStructDefaultSystem(ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As OrgStruct

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a OrgStruct record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objOrgStruct As OrgStruct = Nothing

    Try

      rObjMessage = New MessageObject()
      objOrgStruct = OrgStructDB.GetOrgStructDefaultSystem(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrDeptCode, rObjMessage)
      Return objOrgStruct

    Catch ex As Exception
      Return objOrgStruct
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateOrgStructDefaultSystem(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjOrgStruct.OrgStruct_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjOrgStruct.OrgStruct_Code), rObjOrgStruct.OrgStruct_Code)
      rObjOrgStruct.Created_By = GeneralManager.GetCurrentUserID
      rObjOrgStruct.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call OrgStructDB.InsertUpdateOrgStructDefaultSystem(rObjOrgStruct, objMessage)
     
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStructDefaultSystem(ByVal rObjOrgStruct As OrgStruct) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStructDefaultSystem(rObjOrgStruct, objMessage)
    
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteOrgStructDefaultSystems(ByVal rStrOrgStructCode As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs OrgStruct deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call OrgStructDB.DeleteOrgStructDefaultSystems(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function




#End Region

End Class
