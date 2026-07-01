Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class MasterManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Private Methods"

  Private Shared Function CacheSettingMaster(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set Master Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

#End Region

#Region "Public Methods"

  Public Shared Function GetMasters(ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Master)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstMaster As List(Of Master) = New List(Of Master)

    Try

      rObjMessage = New MessageObject()
      lstMaster = MasterDB.GetMasters(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrDescription, rStrStatus, rStrSourceTable, rObjMessage, rStrSort)
      Return lstMaster

    Catch ex As Exception
      Return lstMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMaster(ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As Master

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As Master = Nothing

    Try

      rObjMessage = New MessageObject()
      objMaster = MasterDB.GetMaster(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrSourceTable, rObjMessage)
      Return objMaster

    Catch ex As Exception
      Return objMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterObjectProperty(ByVal rStrSourceTable As String) As Master

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of master property.               ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As Master = Nothing

    Select Case rStrSourceTable
      Case "MASTERCOUNTRY"
        objMaster = New Master
        objMaster.Code_MaxLength = 3
        objMaster.Description_MaxLength = 30
        objMaster.Description_Local_MaxLength = 30
        objMaster.Common1_TextBox_Width = 100
        objMaster.Common1_TextBox_Mandatory = "Y"
        objMaster.Common1_TextBox_Mandatory_Text = "SpecialCodeRequired"
        objMaster.Common1_TextBox_Flag = "Y"
        objMaster.Common1_TextBox_Label = "SpecialCode"
        objMaster.Common1_TextBox_Field = "Special_Code"
        objMaster.Common1_TextBox_MaxLength = 2
        objMaster.SQL_Table = "Master_Country"
        objMaster.Screen_Browse = "ScreenMasterCountryBrowse"
        objMaster.Screen_Entry = "ScreenMasterCountryEntry"
        objMaster.Screen_Audit = "ScreenMasterCountryAudit"
        objMaster.AccessControl_ScreenBrowse = "MCTY001"
        objMaster.AccessControl_ScreenEntryInsert = "MCTY002"
        objMaster.AccessControl_ScreenEntryEdit = "MCTY003"
        objMaster.AccessControl_ButtonAddNew = "MCTY004"
        objMaster.AccessControl_ButtonSave = "MCTY005"
        objMaster.AccessControl_ButtonDelete = "MCTY006"
        objMaster.AccessControl_ButtonLockMode = "MCTY007"
        objMaster.AccessControl_ButtonAudit = "MCTY008"
        objMaster.AccessControl_ButtonPrint = "MCTY009"
      Case "MASTERCURRENCY"
        objMaster = New Master
        objMaster.Code_MaxLength = 3
        objMaster.Description_MaxLength = 30
        objMaster.Description_Local_MaxLength = 30
        objMaster.Common1_TextBox_Width = 100
        objMaster.Common1_TextBox_Mandatory = "N"
        objMaster.Common1_TextBox_Mandatory_Text = "SpecialCodeRequired"
        objMaster.Common1_TextBox_Flag = "Y"
        objMaster.Common1_TextBox_Label = "SpecialCode"
        objMaster.Common1_TextBox_Field = "Special_Code"
        objMaster.Common1_TextBox_MaxLength = 4
        objMaster.SQL_Table = "Master_Currency"
        objMaster.Screen_Browse = "ScreenMasterCurrencyBrowse"
        objMaster.Screen_Entry = "ScreenMasterCurrencyEntry"
        objMaster.Screen_Audit = "ScreenMasterCurrencyAudit"
        objMaster.AccessControl_ScreenBrowse = "MCUR001"
        objMaster.AccessControl_ScreenEntryInsert = "MCUR002"
        objMaster.AccessControl_ScreenEntryEdit = "MCUR003"
        objMaster.AccessControl_ButtonAddNew = "MCUR004"
        objMaster.AccessControl_ButtonSave = "MCUR005"
        objMaster.AccessControl_ButtonDelete = "MCUR006"
        objMaster.AccessControl_ButtonLockMode = "MCUR007"
        objMaster.AccessControl_ButtonAudit = "MCUR008"
        objMaster.AccessControl_ButtonPrint = "MCUR009"
      Case "MASTERUSERGROUP"
        objMaster = New Master
        objMaster.Code_MaxLength = 12
        objMaster.Description_MaxLength = 30
        objMaster.Description_Local_MaxLength = 30
        objMaster.SQL_Table = "Master_UserGroup"
        objMaster.Screen_Browse = "ScreenMasterUserGroupBrowse"
        objMaster.Screen_Entry = "ScreenMasterUserGroupEntry"
        objMaster.Screen_Audit = "ScreenMasterUserGroupAudit"
        objMaster.AccessControl_ScreenBrowse = "MUGR001"
        objMaster.AccessControl_ScreenEntryInsert = "MUGR002"
        objMaster.AccessControl_ScreenEntryEdit = "MUGR003"
        objMaster.AccessControl_ButtonAddNew = "MUGR004"
        objMaster.AccessControl_ButtonSave = "MUGR005"
        objMaster.AccessControl_ButtonDelete = "MUGR006"
        objMaster.AccessControl_ButtonLockMode = "MUGR007"
        objMaster.AccessControl_ButtonAudit = "MUGR008"
        objMaster.AccessControl_ButtonPrint = "MUGR009"
      Case "MASTERPORT"
        objMaster = New Master
        objMaster.Code_MaxLength = 10
        objMaster.Description_MaxLength = 100
        objMaster.Description_Local_MaxLength = 100
        objMaster.Common1_DropDown_Code_Width = 450
        objMaster.Common1_DropDown_Code_Mandatory = "Y"
        objMaster.Common1_DropDown_Code_Mandatory_Text = "CountryRequired"
        objMaster.Common1_DropDown_Code_Flag = "Y"
        objMaster.Common1_DropDown_Code_Label = "Country"
        objMaster.Common1_DropDown_Code_Table = "MASTERCOUNTRY"
        objMaster.Common1_DropDown_Code_Field = "Country_Code"
        objMaster.SQL_Table = "Master_Port"
        objMaster.Screen_Browse = "ScreenMasterPortBrowse"
        objMaster.Screen_Entry = "ScreenMasterPortEntry"
        objMaster.Screen_Audit = "ScreenMasterPortAudit"
        objMaster.AccessControl_ScreenBrowse = "MPOR001"
        objMaster.AccessControl_ScreenEntryInsert = "MPOR002"
        objMaster.AccessControl_ScreenEntryEdit = "MPOR003"
        objMaster.AccessControl_ButtonAddNew = "MPOR004"
        objMaster.AccessControl_ButtonSave = "MPOR005"
        objMaster.AccessControl_ButtonDelete = "MPOR006"
        objMaster.AccessControl_ButtonLockMode = "MPOR007"
        objMaster.AccessControl_ButtonAudit = "MPOR008"
        objMaster.AccessControl_ButtonPrint = "MPOR009"
      Case "MASTEREXITCLEARANCE"
        objMaster = New Master
        objMaster.Code_MaxLength = 6
        objMaster.Description_MaxLength = 255
        objMaster.Description_Local_MaxLength = 255
        objMaster.Common1_DropDown_Code_Width = 450
        objMaster.Common1_DropDown_Code_Mandatory = "Y"
        objMaster.Common1_DropDown_Code_Mandatory_Text = "ExitClearanceHandlerRequired"
        objMaster.Common1_DropDown_Code_Flag = "Y"
        objMaster.Common1_DropDown_Code_Label = "Handler"
        objMaster.Common1_DropDown_Code_Table = "SYSEXITCLEARANCEHANDLER"
        objMaster.Common1_DropDown_Code_Field = "ExitClearanceHandler_Code"
        objMaster.Common2_DropDown_Code_Width = 150
        objMaster.Common2_DropDown_Code_Mandatory = "Y"
        objMaster.Common2_DropDown_Code_Mandatory_Text = "MandatoryRequired"
        objMaster.Common2_DropDown_Code_Flag = "Y"
        objMaster.Common2_DropDown_Code_Label = "Mandatory"
        objMaster.Common2_DropDown_Code_Table = "SYSYESNO"
        objMaster.Common2_DropDown_Code_Field = "Mandatory"
        objMaster.SQL_Table = "Master_ExitClearanceChecklist"
        objMaster.Screen_Browse = "ScreenMasterExitClearanceChecklistBrowse"
        objMaster.Screen_Entry = "ScreenMasterExitClearanceChecklistEntry"
        objMaster.Screen_Audit = "ScreenMasterExitClearanceChecklistAudit"
        objMaster.AccessControl_ScreenBrowse = "MECH001"
        objMaster.AccessControl_ScreenEntryInsert = "MECH002"
        objMaster.AccessControl_ScreenEntryEdit = "MECH003"
        objMaster.AccessControl_ButtonAddNew = "MECH004"
        objMaster.AccessControl_ButtonSave = "MECH005"
        objMaster.AccessControl_ButtonDelete = "MECH006"
        objMaster.AccessControl_ButtonLockMode = "MECH007"
        objMaster.AccessControl_ButtonAudit = "MECH008"
        objMaster.AccessControl_ButtonPrint = "MECH009"
      Case "EXTERNALMASTERUSERROLE"
        objMaster = New Master
        objMaster.Code_MaxLength = 12
        objMaster.Description_MaxLength = 30
        objMaster.Description_Local_MaxLength = 30
        objMaster.SQL_Table = "ExternalApp_Master_UserRole"
        objMaster.Screen_Browse = "ScreenMasterUserRoleBrowse"
        objMaster.Screen_Entry = "ScreenMasterUserRoleEntry"
        objMaster.Screen_Audit = "ScreenMasterUserRoleAudit"
        objMaster.AccessControl_ScreenBrowse = "EMUR001"
        objMaster.AccessControl_ScreenEntryInsert = "EMUR002"
        objMaster.AccessControl_ScreenEntryEdit = "EMUR003"
        objMaster.AccessControl_ButtonAddNew = "EMUR004"
        objMaster.AccessControl_ButtonSave = "EMUR005"
        objMaster.AccessControl_ButtonDelete = "EMUR006"
        objMaster.AccessControl_ButtonLockMode = "EMUR007"
        objMaster.AccessControl_ButtonAudit = "EMUR008"
        objMaster.AccessControl_ButtonPrint = "EMUR009"

      Case "EXTERNALMASTERUSERDB"
        objMaster = New Master
        objMaster.Code_MaxLength = 12
        objMaster.Description_MaxLength = 30
        objMaster.Description_Local_MaxLength = 30
        objMaster.SQL_Table = "ExternalApp_Master_UserDatabase"
        objMaster.Screen_Browse = "ScreenMasterUserDatabaseBrowse"
        objMaster.Screen_Entry = "ScreenMasterUserDatabaseEntry"
        objMaster.Screen_Audit = "ScreenMasterUserDatabaseAudit"
        objMaster.AccessControl_ScreenBrowse = "EMDB001"
        objMaster.AccessControl_ScreenEntryInsert = "EMDB002"
        objMaster.AccessControl_ScreenEntryEdit = "EMDB003"
        objMaster.AccessControl_ButtonAddNew = "EMDB004"
        objMaster.AccessControl_ButtonSave = "EMDB005"
        objMaster.AccessControl_ButtonDelete = "EMDB006"
        objMaster.AccessControl_ButtonLockMode = "EMDB007"
        objMaster.AccessControl_ButtonAudit = "EMDB008"
        objMaster.AccessControl_ButtonPrint = "EMDB009"
      Case "SYSMASTERSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_MasterStatus"
      Case "SYSCOMPANYHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_CompanyHeadStatus"
      Case "SYSUSERHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_UserHeadStatus"
      Case "SYSINVENTORYHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_InventoryHeadStatus"
      Case "SYSACCESSCONTROLSECTION"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_AccessControlSection"
      Case "SYSACCESSCONTROLUSERGROUPTYPE"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ACCESSCONTROLUSERGROUPTYPE"
      Case "SYSACCESSCONTROLVALUE"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ACCESSCONTROLVALUE"
      Case "SYSACCESSCONTROL"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ACCESSCONTROL"
      Case "SYSREQUESTTYPE"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_REQUESTTYPE"
      Case "SYSAPPROVALSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_APPROVALSTATUS"
      Case "SYSAPPROVALCONDITION"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_APPROVALCONDITION"
      Case "SYSYESNO"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_YESNO"
      Case "SYSUSERIDFORMAT"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_USERIDFORMAT"
      Case "SYSPOSITIONTYPE"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_POSITIONTYPE"
      Case "SYSREQUESTITEMDETAILSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_REQUESTITEMDETAILSTATUS"
      Case "SYSREQUESTITEMHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_REQUESTITEMHEADSTATUS"
      Case "SYSREQUESTITEMACTION"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_REQUESTITEMACTION"
      Case "SYSITEMPROVIDER"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMPROVIDER"
      Case "SYSITEMFORM"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMFORM"
      Case "SYSITEMCOLUMN"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMCOLUMN"
      Case "SYSITEMCATEGORYCUSTOMDROPDOWN"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMCATEGORYCUSTOMDROPDOWN"
      Case "SYSITEMAPPROVALMGT"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMAPPROVALMGT"
      Case "SYSHANDOVERITEMHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_HANDOVERITEMHEADSTATUS"
      Case "SYSHANDOVERITEMDETAILSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_HANDOVERITEMDETAILSTATUS"
      Case "SYSEXITCLEARANCEHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_EXITCLEARANCEHEADSTATUS"
      Case "SYSEXITCLEARANCEHANDLER"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_EXITCLEARANCEHANDLER"
      Case "SYSCONTROLTYPE"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_CONTROLTYPE"
      Case "SYSITEMHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMHEADSTATUS"
      Case "SYSEXITCLEARANCEHANDLER"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_EXITCLEARANCEHANDLER"

        'Seet
      Case "MASTERCUSTOMCORPSECBANK"
        objMaster = New Master
        objMaster.SQL_Table = "MASTER_CUSTOMCORPSECBANK"

      Case "MASTERCUSTOMCORPSECCOMPANY"
        objMaster = New Master
        objMaster.SQL_Table = "MASTER_CUSTOMCORPSECCOMPANY"

      Case "MASTERCUSTOMCORPSECTOKENRIGHT"
        objMaster = New Master
        objMaster.SQL_Table = "MASTER_CUSTOMCORPSECTOKENRIGHT"

      Case "SYSHANDOVERITEMHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_HANDOVERITEMHEADSTATUS"
      Case "SYSHANDOVERITEMDETAILSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_HANDOVERITEMDETAILSTATUS"
      Case "SYSITEMPROVIDER"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMPROVIDER"

    End Select

    objMaster.Section_ID = rStrSourceTable

    Return objMaster

  End Function

  Public Shared Function GetMasterCreationLastUpdated(ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As Master

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets master audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As Master = Nothing

    Try

      rObjMessage = New MessageObject()
      objMaster = MasterDB.GetMasterCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrSourceTable, rObjMessage)
      objMaster.Creation_Date = Format(Convert.ToDateTime(objMaster.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objMaster.LastUpdated_Date = Format(Convert.ToDateTime(objMaster.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objMaster

    Catch ex As Exception
      Return objMaster
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateMaster(ByVal rObjMaster As Master) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjMaster.Code), rObjMaster.Code)
      rObjMaster.Created_By = GeneralManager.GetCurrentUserID
      rObjMaster.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call MasterDB.InsertUpdateMaster(rObjMaster, objMessage)
      HttpContext.Current.Cache.Remove(MasterManager.CacheSettingMaster(MasterManager.GetMasterObjectProperty(rObjMaster.Source_Table).Section_ID))
      '--- release lock
      If (rObjMaster.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMaster.Company_Code
        objLocking.Section_ID = rObjMaster.Section_ID
        objLocking.Record_ID = rObjMaster.Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteMaster(ByVal rObjMaster As Master) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call MasterDB.DeleteMaster(rObjMaster, objMessage)
      HttpContext.Current.Cache.Remove(MasterManager.CacheSettingMaster(MasterManager.GetMasterObjectProperty(rObjMaster.Source_Table).Section_ID))
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMaster.Company_Code
      objLocking.Section_ID = rObjMaster.Section_ID
      objLocking.Record_ID = rObjMaster.Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetMasterList(ByVal rStrSourceTable As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim strCacheList As String = MasterManager.CacheSettingMaster(MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID)

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    If (HttpContext.Current.Cache(strCacheList) IsNot Nothing) Then
      Return CType(HttpContext.Current.Cache(strCacheList), DataSet)
    Else
      dtsThis = MasterDB.GetMasterList(GeneralManager.GetCurrentCompanyCode, rStrSourceTable, objMessage)
      HttpContext.Current.Cache.Insert(strCacheList, dtsThis, Nothing, DateTime.Now.AddMinutes(GeneralManager.GetDropDownTimeSpanMinuteConfig), TimeSpan.Zero)
      Return dtsThis
    End If

  End Function

  Public Shared Function GetMasterListByParameter(ByVal rStrSourceTable As String, ByVal rStrParameterField As String, ByVal rStrParameterValue As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list by parameter.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = MasterDB.GetMasterListByParameter(GeneralManager.GetCurrentCompanyCode, rStrSourceTable, "", rStrParameterField, rStrParameterValue, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetSYS_AccessControlList(ByVal rStrObjectDesc As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds SYS_AccessControl List.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = Nothing

    Try

      dtsThis = MasterDB.GetSYS_AccessControlList(GeneralManager.GetCurrentCompanyCode, rStrObjectDesc, rObjMessage, rStrSort)

    Catch ex As Exception
      Throw
    End Try

    Return dtsThis

  End Function

  Public Shared Function GetSYS_UserHeadStatus(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Master

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As Master = Nothing

    Try

      rObjMessage = New MessageObject()
      objMaster = MasterDB.GetSYS_UserHeadStatus(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objMaster

    Catch ex As Exception
      Return objMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterListActive(ByVal rStrSourceTable As String) As DataSet
    '-----------------------------------------------------------------------------------------
    '--- 1. This section binds master list. ---
    '--- 2. Please note that cache is being used. ---
    '-----------------------------------------------------------------------------------------
    Dim strCacheList As String = MasterManager.CacheSettingMaster(MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID)
    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing
    objMessage = New MessageObject()
    If (HttpContext.Current.Cache(strCacheList) IsNot Nothing) Then
      Return CType(HttpContext.Current.Cache(strCacheList), DataSet)
    Else
      dtsThis = MasterDB.GetMasterListActive(GeneralManager.GetCurrentCompanyCode, rStrSourceTable, objMessage)
      HttpContext.Current.Cache.Insert(strCacheList, dtsThis, Nothing, DateTime.Now.AddMinutes(GeneralManager.GetDropDownTimeSpanMinuteConfig), TimeSpan.Zero)
      Return dtsThis
    End If
  End Function



#End Region

End Class
