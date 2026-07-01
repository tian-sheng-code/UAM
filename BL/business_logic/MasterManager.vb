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

  Private Shared Sub ClearMasterCache(ByVal rStrSourceTable As String)
    Dim strCacheList As String = MasterManager.CacheSettingMaster(MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID)
    CacheManager.RemoveCache(strCacheList)
  End Sub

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
      Case "MASTERMOBILEPHONEBRAND"
        objMaster = New Master
        objMaster.Code_MaxLength = 6
        objMaster.Description_MaxLength = 50
        objMaster.Description_Local_MaxLength = 50
        objMaster.SQL_Table = "Master_ItemMobilePhone"
        objMaster.Screen_Browse = "ScreenMasterItemMobilePhoneBrowse"
        objMaster.Screen_Entry = "ScreenMasterItemMobilePhoneEntry"
        objMaster.Screen_Audit = "ScreenMasterItemMobilePhoneAudit"
        objMaster.ButtonAddNew_Caption = "Mobile Phone"
        objMaster.AccessControl_ScreenBrowse = "MPBR001"
        objMaster.AccessControl_ScreenEntryInsert = "MPBR002"
        objMaster.AccessControl_ScreenEntryEdit = "MPBR003"
        objMaster.AccessControl_ButtonAddNew = "MPBR004"
        objMaster.AccessControl_ButtonSave = "MPBR005"
        objMaster.AccessControl_ButtonDelete = "MPBR006"
        objMaster.AccessControl_ButtonLockMode = "MPBR007"
        objMaster.AccessControl_ButtonAudit = "MPBR008"
        objMaster.AccessControl_ButtonPrint = "MPBR009"
        objMaster.CheckActive_LinkedTables = "Item_MobilePhone_Head.Brand_Code"

      Case "MASTERMOBILEPROVIDER"
        objMaster = New Master
        objMaster.Code_MaxLength = 6
        objMaster.Description_MaxLength = 50
        objMaster.Description_Local_MaxLength = 50
        objMaster.SQL_Table = "Master_ItemMobileProvider"
        objMaster.Screen_Browse = "ScreenMasterItemMobileProviderBrowse"
        objMaster.Screen_Entry = "ScreenMasterItemMobileProviderEntry"
        objMaster.Screen_Audit = "ScreenMasterItemMobileProviderAudit"
        objMaster.ButtonAddNew_Caption = "Mobile Provider"
        objMaster.AccessControl_ScreenBrowse = "MMPR001"
        objMaster.AccessControl_ScreenEntryInsert = "MMPR002"
        objMaster.AccessControl_ScreenEntryEdit = "MMPR003"
        objMaster.AccessControl_ButtonAddNew = "MMPR004"
        objMaster.AccessControl_ButtonSave = "MMPR005"
        objMaster.AccessControl_ButtonDelete = "MMPR006"
        objMaster.AccessControl_ButtonLockMode = "MMPR007"
        objMaster.AccessControl_ButtonAudit = "MMPR008"
        objMaster.AccessControl_ButtonPrint = "MMPR009"
        objMaster.CheckActive_LinkedTables = "Item_MobilePlan_Head.ItemMobileProvider_Code,Item_MobilePhone_Head.ItemMobileProvider_Code"

      Case "MASTERMOBILEPLANVALUEADD"
        objMaster = New Master
        objMaster.Code_MaxLength = 6
        objMaster.Description_MaxLength = 30
        objMaster.Description_Local_MaxLength = 30
        objMaster.SQL_Table = "Master_ItemMobilePlanValueAdded"
        objMaster.Screen_Browse = "ScreenMasterItemMobilePlanValueAddedBrowse"
        objMaster.Screen_Entry = "ScreenMasterItemMobilePlanValueAddedEntry"
        objMaster.Screen_Audit = "ScreenMasterItemMobilePlanValueAddedAudit"
        objMaster.ButtonAddNew_Caption = "Mobile Value Added"
        objMaster.Common2_DropDown_Code_Width = 150
        objMaster.Common2_DropDown_Code_Mandatory = "Y"
        objMaster.Common2_DropDown_Code_Mandatory_Text = "DefaultValueAddedRequired"
        objMaster.Common2_DropDown_Code_Flag = "Y"
        objMaster.Common2_DropDown_Code_Label = "DefaultValueAdded"
        objMaster.Common2_DropDown_Code_Table = "SYSYESNO"
        objMaster.Common2_DropDown_Code_Field = "Default_ValueAdded"
        objMaster.AccessControl_ScreenBrowse = "MMVA001"
        objMaster.AccessControl_ScreenEntryInsert = "MMVA002"
        objMaster.AccessControl_ScreenEntryEdit = "MMVA003"
        objMaster.AccessControl_ButtonAddNew = "MMVA004"
        objMaster.AccessControl_ButtonSave = "MMVA005"
        objMaster.AccessControl_ButtonDelete = "MMVA006"
        objMaster.AccessControl_ButtonLockMode = "MMVA007"
        objMaster.AccessControl_ButtonAudit = "MMVA008"
        objMaster.AccessControl_ButtonPrint = "MMVA009"
        objMaster.CheckActive_LinkedTables = "Item_MobilePlan_ValueAdded.ValueAdded_Code"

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
        objMaster.ButtonAddNew_Caption = "Country"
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
        objMaster.ButtonAddNew_Caption = "Currency"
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
        objMaster.Screen_Browse = "ScreenMasterUserRoleBrowse"
        objMaster.Screen_Entry = "ScreenMasterUserRoleEntry"
        objMaster.Screen_Audit = "ScreenMasterUserRoleAudit"
        objMaster.ButtonAddNew_Caption = "User Role"
        objMaster.AccessControl_ScreenBrowse = "MUGR001"
        objMaster.AccessControl_ScreenEntryInsert = "MUGR002"
        objMaster.AccessControl_ScreenEntryEdit = "MUGR003"
        objMaster.AccessControl_ButtonAddNew = "MUGR004"
        objMaster.AccessControl_ButtonSave = "MUGR005"
        objMaster.AccessControl_ButtonDelete = "MUGR006"
        objMaster.AccessControl_ButtonLockMode = "MUGR007"
        objMaster.AccessControl_ButtonAudit = "MUGR008"
        objMaster.AccessControl_ButtonPrint = "MUGR009"

        'Case "MASTERPORT"
        '  objMaster = New Master
        '  objMaster.Code_MaxLength = 10
        '  objMaster.Description_MaxLength = 100
        '  objMaster.Description_Local_MaxLength = 100
        '  objMaster.Common1_DropDown_Code_Width = 450
        '  objMaster.Common1_DropDown_Code_Mandatory = "Y"
        '  objMaster.Common1_DropDown_Code_Mandatory_Text = "CountryRequired"
        '  objMaster.Common1_DropDown_Code_Flag = "Y"
        '  objMaster.Common1_DropDown_Code_Label = "Country"
        '  objMaster.Common1_DropDown_Code_Table = "MASTERCOUNTRY"
        '  objMaster.Common1_DropDown_Code_Field = "Country_Code"
        '  objMaster.SQL_Table = "Master_Port"
        '  objMaster.Screen_Browse = "ScreenMasterPortBrowse"
        '  objMaster.Screen_Entry = "ScreenMasterPortEntry"
        '  objMaster.Screen_Audit = "ScreenMasterPortAudit"
        '  objMaster.AccessControl_ScreenBrowse = "MPOR001"
        '  objMaster.AccessControl_ScreenEntryInsert = "MPOR002"
        '  objMaster.AccessControl_ScreenEntryEdit = "MPOR003"
        '  objMaster.AccessControl_ButtonAddNew = "MPOR004"
        '  objMaster.AccessControl_ButtonSave = "MPOR005"
        '  objMaster.AccessControl_ButtonDelete = "MPOR006"
        '  objMaster.AccessControl_ButtonLockMode = "MPOR007"
        '  objMaster.AccessControl_ButtonAudit = "MPOR008"
        '  objMaster.AccessControl_ButtonPrint = "MPOR009"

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
        objMaster.ButtonAddNew_Caption = "Clearance Checklist"
        objMaster.AccessControl_ScreenBrowse = "MECH001"
        objMaster.AccessControl_ScreenEntryInsert = "MECH002"
        objMaster.AccessControl_ScreenEntryEdit = "MECH003"
        objMaster.AccessControl_ButtonAddNew = "MECH004"
        objMaster.AccessControl_ButtonSave = "MECH005"
        objMaster.AccessControl_ButtonDelete = "MECH006"
        objMaster.AccessControl_ButtonLockMode = "MECH007"
        objMaster.AccessControl_ButtonAudit = "MECH008"
        objMaster.AccessControl_ButtonPrint = "MECH009"

      Case "CORPPASSMASTERAGENCY"
        objMaster = New Master
        objMaster.Code_MaxLength = 50
        objMaster.Description_MaxLength = 200
        objMaster.Description_Local_MaxLength = 200
        objMaster.SQL_Table = "CorpPass_Agency"
        objMaster.Screen_Browse = "ScreenCorpPassMasterAgencyBrowse"
        objMaster.Screen_Entry = "ScreenCorpPassMasterAgencyEntry"
        objMaster.Screen_Audit = "ScreenCorpPassMasterAgencyAudit"
        objMaster.AccessControl_ScreenBrowse = "CPMA001"
        objMaster.AccessControl_ScreenEntryInsert = "CPMA002"
        objMaster.AccessControl_ScreenEntryEdit = "CPMA003"
        objMaster.AccessControl_ButtonAddNew = "CPMA004"
        objMaster.AccessControl_ButtonSave = "CPMA005"
        objMaster.AccessControl_ButtonDelete = "CPMA006"
        objMaster.AccessControl_ButtonLockMode = "CPMA007"
        objMaster.AccessControl_ButtonAudit = "CPMA008"
        objMaster.AccessControl_ButtonPrint = "CPMA009"

      Case "CORPPASSMASTERAPP"
        objMaster = New Master
        objMaster.Code_MaxLength = 50
        objMaster.Description_MaxLength = 200
        objMaster.Description_Local_MaxLength = 200
        objMaster.SQL_Table = "CorpPass_Application"
        objMaster.Screen_Browse = "ScreenCorpPassMasterAppBrowse"
        objMaster.Screen_Entry = "ScreenCorpPassMasterAppEntry"
        objMaster.Screen_Audit = "ScreenCorpPassMasterAppAudit"
        objMaster.AccessControl_ScreenBrowse = "CPMP001"
        objMaster.AccessControl_ScreenEntryInsert = "CPMP002"
        objMaster.AccessControl_ScreenEntryEdit = "CPMP003"
        objMaster.AccessControl_ButtonAddNew = "CPMP004"
        objMaster.AccessControl_ButtonSave = "CPMP005"
        objMaster.AccessControl_ButtonDelete = "CPMP006"
        objMaster.AccessControl_ButtonLockMode = "CPMP007"
        objMaster.AccessControl_ButtonAudit = "CPMP008"
        objMaster.AccessControl_ButtonPrint = "CPMP009"

      Case "CORPPASSMASTERROLE"
        objMaster = New Master
        objMaster.Code_MaxLength = 50
        objMaster.Description_MaxLength = 200
        objMaster.Description_Local_MaxLength = 200
        objMaster.SQL_Table = "CorpPass_Role"
        objMaster.Screen_Browse = "ScreenCorpPassMasterRoleBrowse"
        objMaster.Screen_Entry = "ScreenCorpPassMasterRoleEntry"
        objMaster.Screen_Audit = "ScreenCorpPassMasterRoleAudit"
        objMaster.AccessControl_ScreenBrowse = "CPMR001"
        objMaster.AccessControl_ScreenEntryInsert = "CPMR002"
        objMaster.AccessControl_ScreenEntryEdit = "CPMR003"
        objMaster.AccessControl_ButtonAddNew = "CPMR004"
        objMaster.AccessControl_ButtonSave = "CPMR005"
        objMaster.AccessControl_ButtonDelete = "CPMR006"
        objMaster.AccessControl_ButtonLockMode = "CPMR007"
        objMaster.AccessControl_ButtonAudit = "CPMR008"
        objMaster.AccessControl_ButtonPrint = "CPMR009"

      Case "SHAREPOINTMASTERGROUP"
        objMaster = New Master
        objMaster.Code_MaxLength = 50
        objMaster.Description_MaxLength = 200
        objMaster.Description_Local_MaxLength = 200
        objMaster.SQL_Table = "SharePoint_Group"
        objMaster.Screen_Browse = "ScreenSharePointMasterGroupBrowse"
        objMaster.Screen_Entry = "ScreenSharePointMasterGroupEntry"
        objMaster.Screen_Audit = "ScreenSharePointMasterGroupAudit"
        objMaster.AccessControl_ScreenBrowse = "SPMA001"
        objMaster.AccessControl_ScreenEntryInsert = "SPMA002"
        objMaster.AccessControl_ScreenEntryEdit = "SPMA003"
        objMaster.AccessControl_ButtonAddNew = "SPMA004"
        objMaster.AccessControl_ButtonSave = "SPMA005"
        objMaster.AccessControl_ButtonDelete = "SPMA006"
        objMaster.AccessControl_ButtonLockMode = "SPMA007"
        objMaster.AccessControl_ButtonAudit = "SPMA008"
        objMaster.AccessControl_ButtonPrint = "SPMA009"

      Case "SHAREPOINTMASTERACCESSRIGHT"
        objMaster = New Master
        objMaster.Code_MaxLength = 50
        objMaster.Description_MaxLength = 200
        objMaster.Description_Local_MaxLength = 200
        objMaster.SQL_Table = "SharePoint_AccessRight"
        objMaster.Screen_Browse = "ScreenSharePointMasterAccessRightBrowse"
        objMaster.Screen_Entry = "ScreenSharePointMasterAccessRightEntry"
        objMaster.Screen_Audit = "ScreenSharePointMasterAccessRightAudit"
        objMaster.AccessControl_ScreenBrowse = "SPMG001"
        objMaster.AccessControl_ScreenEntryInsert = "SPMG002"
        objMaster.AccessControl_ScreenEntryEdit = "SPMG003"
        objMaster.AccessControl_ButtonAddNew = "SPMG004"
        objMaster.AccessControl_ButtonSave = "SPMG005"
        objMaster.AccessControl_ButtonDelete = "SPMG006"
        objMaster.AccessControl_ButtonLockMode = "SPMG007"
        objMaster.AccessControl_ButtonAudit = "SPMG008"
        objMaster.AccessControl_ButtonPrint = "SPMG009"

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

      Case "SYSEMPLOYEEHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_EmployeeHeadStatus"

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
      Case "SYSTRANSTYPE"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_TRANSTYPE"
      Case "SYSREQUESTTYPE"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_REQUESTTYPE"
      Case "SYSREQUESTSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_REQUESTSTATUS"
      Case "SYSREQUESTSTATUSSEQUENCE"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_REQUESTSTATUSSEQUENCE"
      Case "SYSAPPROVALSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_APPROVALSTATUS"
      Case "SYSAPPROVALITEMSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_APPROVALITEMSTATUS"
      Case "SYSAPPROVALCONDITION"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_APPROVALCONDITION"
      Case "SYSYESNO"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_YESNO"
      Case "SYSUSERIDFORMAT"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_USERIDFORMAT"
      Case "SYSPASSWORDTYPE"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_PASSWORDTYPE"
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
      Case "SYSITEMMOBILEPHONEHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMMOBILEPHONEHEADSTATUS"
      Case "SYSITEMMOBILEPLANHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMMOBILEPLANHEADSTATUS"
      Case "SYSITEMMOBILEPLANDETAILSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMMOBILEPLANDETAILSTATUS"
      Case "SYSITEMCARPARKHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMCARPARKHEADSTATUS"
      Case "SYSITEMCORPORATECARDHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMCORPORATECARDHEADSTATUS"

      Case "SYSLOCKERHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_LOCKERHEADSTATUS"
      Case "SYSITEMBANKTOKENHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMBANKTOKENHEADSTATUS"
      Case "SYSITEMPROVIDERREVIEWSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ITEMPROVIDERREVIEWSTATUS"

      Case "SYSREQUESTITEMBANKTOKENSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_RequestItemBankTokenStatus"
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


      Case "SYSREQUESTCATEGORY"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_RequestCategory"
      Case "SYSITEMREQUESTFILTER"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_ItemRequestFilter"
      Case "MASTERCUSTOMKEYLOCATION"
        objMaster = New Master
        objMaster.SQL_Table = "Master_CustomKeyLocation"
      Case "MASTERCUSTOMKEYTYPE"
        objMaster = New Master
        objMaster.SQL_Table = "Master_CustomKeyType"
      Case "MASTERCUSTOMKEYNAME"
        objMaster = New Master
        objMaster.SQL_Table = "Master_CustomKeyName"

      Case "MASTERBANKTOKENBANK"
        objMaster = New Master
        objMaster.ShowDescriptionLocal = False
        objMaster.ShowSequence = False
        objMaster.SQL_Table = "Master_BankTokenBank"
        objMaster.Code_MaxLength = 6
        objMaster.Description_Caption = "BankName"
        objMaster.Description_Required = "BankNameRequired"
        objMaster.Description_MaxLength = 50
        objMaster.Description_Local_MaxLength = 50
        objMaster.Screen_Browse = "ScreenMasterBankTokenBankBrowse"
        objMaster.Screen_Entry = "ScreenMasterBankTokenBankEntry"
        objMaster.Screen_Audit = "ScreenMasterBankTokenBankAudit"
        objMaster.ButtonAddNew_Caption = "Bank"
        objMaster.AccessControl_ScreenBrowse = "MBTB001"
        objMaster.AccessControl_ScreenEntryInsert = "MBTB002"
        objMaster.AccessControl_ScreenEntryEdit = "MBTB003"
        objMaster.AccessControl_ButtonAddNew = "MBTB004"
        objMaster.AccessControl_ButtonSave = "MBTB005"
        objMaster.AccessControl_ButtonDelete = "MBTB006"
        objMaster.AccessControl_ButtonLockMode = "MBTB007"
        objMaster.AccessControl_ButtonAudit = "MBTB008"
        objMaster.AccessControl_ButtonPrint = "MBTB009"
        'objMaster.Common1_TextBox_Field = "Location"
        'objMaster.Common1_TextBox_Flag = "Y"
        'objMaster.Common1_TextBox_Label = "Location"
        'objMaster.Common1_TextBox_Mandatory = "Y"
        'objMaster.Common1_TextBox_Mandatory_Text = "MandatoryRequired"
        'objMaster.Common1_TextBox_MaxLength = 100
        'objMaster.Common1_TextBox_Width = 200
        objMaster.CheckActive_LinkedTables = "Master_BankTokenEntityGroup.Bank_Code"

      Case "MASTERBANKTOKENENTITY"
        objMaster = New Master
        objMaster.ShowDescriptionLocal = False
        objMaster.ShowSequence = False
        objMaster.SQL_Table = "Master_BankTokenEntity"
        objMaster.Code_MaxLength = 12
        objMaster.Description_Caption = "CompanyName"
        objMaster.Description_Required = "CompanyNameRequired"
        objMaster.Description_MaxLength = 100
        objMaster.Description_Local_MaxLength = 100
        objMaster.Screen_Browse = "ScreenMasterBankTokenEntityBrowse"
        objMaster.Screen_Entry = "ScreenMasterBankTokenEntityEntry"
        objMaster.Screen_Audit = "ScreenMasterBankTokenEntityAudit"
        objMaster.ButtonAddNew_Caption = "Bank Token Company"
        objMaster.AccessControl_ScreenBrowse = "MBTE001"
        objMaster.AccessControl_ScreenEntryInsert = "MBTE002"
        objMaster.AccessControl_ScreenEntryEdit = "MBTE003"
        objMaster.AccessControl_ButtonAddNew = "MBTE004"
        objMaster.AccessControl_ButtonSave = "MBTE005"
        objMaster.AccessControl_ButtonDelete = "MBTE006"
        objMaster.AccessControl_ButtonLockMode = "MBTE007"
        objMaster.AccessControl_ButtonAudit = "MBTE008"
        objMaster.AccessControl_ButtonPrint = "MBTE009"
        objMaster.CheckActive_LinkedTables = "Master_BankTokenEntityDetail.Entity_Code,Request_Item_BankToken.Entity_Code"

      Case "MASTERBANKTOKENLOCATION"
        objMaster = New Master
        objMaster.ShowDescriptionLocal = False
        objMaster.ShowSequence = False
        objMaster.SQL_Table = "Master_BankTokenBankLocation"
        objMaster.Code_MaxLength = 6
        objMaster.Description_Caption = "Location"
        objMaster.Description_Required = "LocationRequired"
        objMaster.Description_MaxLength = 50
        objMaster.Description_Local_MaxLength = 50
        objMaster.Screen_Browse = "ScreenMasterBankTokenBankLocationBrowse"
        objMaster.Screen_Entry = "ScreenMasterBankTokenBankLocationEntry"
        objMaster.Screen_Audit = "ScreenMasterBankTokenBankLocationAudit"
        objMaster.ButtonAddNew_Caption = "Bank Location"
        objMaster.AccessControl_ScreenBrowse = "MBTA001"
        objMaster.AccessControl_ScreenEntryInsert = "MBTA002"
        objMaster.AccessControl_ScreenEntryEdit = "MBTA003"
        objMaster.AccessControl_ButtonAddNew = "MBTA004"
        objMaster.AccessControl_ButtonSave = "MBTA005"
        objMaster.AccessControl_ButtonDelete = "MBTA006"
        objMaster.AccessControl_ButtonLockMode = "MBTA007"
        objMaster.AccessControl_ButtonAudit = "MBTA008"
        objMaster.AccessControl_ButtonPrint = "MBTA009"
        objMaster.CheckActive_LinkedTables = "Item_BankToken_Detail.Location_Code,Master_BankTokenEntityGroupDetail.Location_Code"

      Case "MASTERBANKTOKENENTITYGROUP"
        objMaster = New Master
        objMaster.ShowDescriptionLocal = False
        objMaster.ShowSequence = False
        objMaster.SQL_Table = "Master_BankTokenEntityGroup"
        objMaster.Code_MaxLength = 12
        objMaster.Description_MaxLength = 50
        objMaster.Description_Local_MaxLength = 50
        objMaster.Screen_Browse = "ScreenMasterBankTokenEntityGroupBrowse"
        objMaster.Screen_Entry = "ScreenMasterBankTokenEntityGroupEntry"
        objMaster.Screen_Audit = "ScreenMasterBankTokenEntityGroupAudit"
        objMaster.ButtonAddNew_Caption = "Entity Group"
        objMaster.AccessControl_ScreenBrowse = "MBTG001"
        objMaster.AccessControl_ScreenEntryInsert = "MBTG002"
        objMaster.AccessControl_ScreenEntryEdit = "MBTG003"
        objMaster.AccessControl_ButtonAddNew = "MBTG004"
        objMaster.AccessControl_ButtonSave = "MBTG005"
        objMaster.AccessControl_ButtonDelete = "MBTG006"
        objMaster.AccessControl_ButtonLockMode = "MBTG007"
        objMaster.AccessControl_ButtonAudit = "MBTG008"
        objMaster.AccessControl_ButtonPrint = "MBTG009"
        objMaster.Common1_DropDown_Code = "Bank_Code"
        objMaster.Common1_DropDown_Code_Field = "Bank_Code"
        objMaster.Common1_DropDown_Code_Flag = "Y"
        objMaster.Common1_DropDown_Code_Label = "Bank"
        objMaster.Common1_DropDown_Code_Mandatory = "Y"
        objMaster.Common1_DropDown_Code_Mandatory_Text = "MandatoryRequired"
        objMaster.Common1_DropDown_Code_Table = "MASTERBANKTOKENBANK"
        objMaster.Common1_DropDown_Code_Width = 200
        objMaster.CheckActive_LinkedTables = "Item_BankToken_Head.EntityGroup_Code,Request_Item_BankToken.EntityGroup_Code"

      Case "MASTERKEYNAME"
        objMaster = New Master
        objMaster.ShowDescriptionLocal = False
        objMaster.ShowSequence = False
        objMaster.SQL_Table = "Master_CustomKeyName"
        objMaster.Code_MaxLength = 50
        objMaster.Description_Caption = "KeyName"
        objMaster.Description_Required = "KeyNameRequired"
        objMaster.Description_MaxLength = 50
        objMaster.Description_Local_MaxLength = 50
        objMaster.Screen_Browse = "ScreenMasterKeyNameBrowse"
        objMaster.Screen_Entry = "ScreenMasterKeyNameEntry"
        objMaster.Screen_Audit = "ScreenMasterKeyNameAudit"
        objMaster.ButtonAddNew_Caption = ""
        objMaster.AccessControl_ScreenBrowse = "MKEN001"
        objMaster.AccessControl_ScreenEntryInsert = "MKEN002"
        objMaster.AccessControl_ScreenEntryEdit = "MKEN003"
        objMaster.AccessControl_ButtonAddNew = "MKEN004"
        objMaster.AccessControl_ButtonSave = "MKEN005"
        objMaster.AccessControl_ButtonDelete = "MKEN006"
        objMaster.AccessControl_ButtonLockMode = "MKEN007"
        objMaster.AccessControl_ButtonAudit = "MKEN008"
        objMaster.AccessControl_ButtonPrint = "MKEN009"
        objMaster.CheckActive_LinkedTables = "Item_CustomDropDown.Custom_Value"

      Case "MASTERKEYLOCATION"
        objMaster = New Master
        objMaster.ShowDescriptionLocal = False
        objMaster.ShowSequence = False
        objMaster.SQL_Table = "Master_CustomKeyLocation"
        objMaster.Code_MaxLength = 50
        objMaster.Description_Caption = "KeyLocation"
        objMaster.Description_Required = "KeyLocationRequired"
        objMaster.Description_MaxLength = 50
        objMaster.Description_Local_MaxLength = 50
        objMaster.Screen_Browse = "ScreenMasterKeyLocationBrowse"
        objMaster.Screen_Entry = "ScreenMasterKeyLocationEntry"
        objMaster.Screen_Audit = "ScreenMasterKeyLocationAudit"
        objMaster.ButtonAddNew_Caption = ""
        objMaster.AccessControl_ScreenBrowse = "MKEL001"
        objMaster.AccessControl_ScreenEntryInsert = "MKEL002"
        objMaster.AccessControl_ScreenEntryEdit = "MKEL003"
        objMaster.AccessControl_ButtonAddNew = "MKEL004"
        objMaster.AccessControl_ButtonSave = "MKEL005"
        objMaster.AccessControl_ButtonDelete = "MKEL006"
        objMaster.AccessControl_ButtonLockMode = "MKEL007"
        objMaster.AccessControl_ButtonAudit = "MKEL008"
        objMaster.AccessControl_ButtonPrint = "MKEL009"
        objMaster.CheckActive_LinkedTables = "Item_CustomDropDown.Custom_Value"

      Case "MASTERKEYTYPE"
        objMaster = New Master
        objMaster.ShowDescriptionLocal = False
        objMaster.ShowSequence = False
        objMaster.SQL_Table = "Master_CustomKeyType"
        objMaster.Code_MaxLength = 50
        objMaster.Description_Caption = "KeyType"
        objMaster.Description_Required = "KeyTypeRequired"
        objMaster.Description_MaxLength = 50
        objMaster.Description_Local_MaxLength = 50
        objMaster.Screen_Browse = "ScreenMasterKeyTypeBrowse"
        objMaster.Screen_Entry = "ScreenMasterKeyTypeEntry"
        objMaster.Screen_Audit = "ScreenMasterKeyTypeAudit"
        objMaster.ButtonAddNew_Caption = ""
        objMaster.AccessControl_ScreenBrowse = "MKET001"
        objMaster.AccessControl_ScreenEntryInsert = "MKET002"
        objMaster.AccessControl_ScreenEntryEdit = "MKET003"
        objMaster.AccessControl_ButtonAddNew = "MKET004"
        objMaster.AccessControl_ButtonSave = "MKET005"
        objMaster.AccessControl_ButtonDelete = "MKET006"
        objMaster.AccessControl_ButtonLockMode = "MKET007"
        objMaster.AccessControl_ButtonAudit = "MKET008"
        objMaster.AccessControl_ButtonPrint = "MKET009"
        objMaster.CheckActive_LinkedTables = "Item_CustomDropDown.Custom_Value"


      Case "SYSBANKTOKENACCESSRIGHT"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_BankTokenAccessRight"


      Case "MASTERBANKTOKENLOCATION"
        objMaster = New Master
        objMaster.SQL_Table = "Master_BankTokenBankLocation"

      Case "MASTERTELPNOHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_TelephoneNumberHeadStatus"
        
      Case "MASTERITEMCATEGORY"
        objMaster = New Master
        objMaster.SQL_Table = "Master_ItemCategory"

      Case "SYSREQUESTLOSTHEADITEMSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_RequestLostHeadItemStatus"

      Case "SYSREQUESTLOSTHEADSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_RequestLostHeadStatus"
      Case "SYSSEARCHAPPROVALSTATUS"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_SearchApprovalStatus"
      Case "SYSREQUESTCLASSIFICATION"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_RequestClassification"

      Case "SYSDISPOSALSOURCE"
        objMaster = New Master
        objMaster.SQL_Table = "SYS_DisposalSource"

      Case "MASTERSYSTEMGROUP"
        objMaster = New Master
        objMaster.ShowDescriptionLocal = False
        objMaster.ShowSequence = False
        objMaster.SQL_Table = "Master_SystemGroup"
        objMaster.Code_MaxLength = 12
        objMaster.Description_Caption = "SystemGroup"
        objMaster.Description_Required = "SystemGroupRequired"
        objMaster.Description_MaxLength = 50
        objMaster.Description_Local_MaxLength = 50
        objMaster.Screen_Browse = "ScreenMasterSystemGroupBrowse"
        objMaster.Screen_Entry = "ScreenMasterSystemGroupEntry"
        objMaster.Screen_Audit = "ScreenMasterSystemGroupAudit"
        objMaster.ButtonAddNew_Caption = ""
        objMaster.AccessControl_ScreenBrowse = "MSGR001"
        objMaster.AccessControl_ScreenEntryInsert = "MSGR002"
        objMaster.AccessControl_ScreenEntryEdit = "MSGR003"
        objMaster.AccessControl_ButtonAddNew = "MSGR004"
        objMaster.AccessControl_ButtonSave = "MSGR005"
        objMaster.AccessControl_ButtonDelete = "MSGR006"
        objMaster.AccessControl_ButtonLockMode = "MSGR007"
        objMaster.AccessControl_ButtonAudit = "MSGR008"
        objMaster.AccessControl_ButtonPrint = "MSGR009"

      Case "MASTEREMPLOYEELOCATION"
        objMaster = New Master
        objMaster.ShowDescriptionLocal = False
        objMaster.ShowSequence = False
        objMaster.SQL_Table = "Master_EmployeeLocation"
        objMaster.Code_MaxLength = 12
        objMaster.Description_Caption = "Location"
        objMaster.Description_Required = "LocationRequired"
        objMaster.Description_MaxLength = 50
        objMaster.Description_Local_MaxLength = 50
        objMaster.Screen_Browse = "ScreenMasterEmployeeLocationBrowse"
        objMaster.Screen_Entry = "ScreenMasterEmployeeLocationEntry"
        objMaster.Screen_Audit = "ScreenMasterEmployeeLocationAudit"
        objMaster.ButtonAddNew_Caption = ""
        objMaster.AccessControl_ScreenBrowse = "MELO001"
        objMaster.AccessControl_ScreenEntryInsert = "MELO002"
        objMaster.AccessControl_ScreenEntryEdit = "MELO003"
        objMaster.AccessControl_ButtonAddNew = "MELO004"
        objMaster.AccessControl_ButtonSave = "MELO005"
        objMaster.AccessControl_ButtonDelete = "MELO006"
        objMaster.AccessControl_ButtonLockMode = "MELO007"
        objMaster.AccessControl_ButtonAudit = "MELO008"
        objMaster.AccessControl_ButtonPrint = "MELO009"
       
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
      CacheManager.RemoveCache(MasterManager.CacheSettingMaster(MasterManager.GetMasterObjectProperty(rObjMaster.Source_Table).Section_ID) & GeneralManager.GetUserCulture)
      '--- release lock
      If (rObjMaster.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMaster.Company_Code
        objLocking.Section_ID = rObjMaster.Section_ID
        objLocking.Record_ID = rObjMaster.Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      ClearMasterCache(rObjMaster.Source_Table)

      Return objMessage

    Catch ex As Exception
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
      CacheManager.RemoveCache(MasterManager.CacheSettingMaster(MasterManager.GetMasterObjectProperty(rObjMaster.Source_Table).Section_ID))
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMaster.Company_Code
      objLocking.Section_ID = rObjMaster.Section_ID
      objLocking.Record_ID = rObjMaster.Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      ClearMasterCache(rObjMaster.Source_Table)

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

    Dim strSection As String = MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID & GeneralManager.GetUserCulture
    Dim strCacheList As String = MasterManager.CacheSettingMaster(strSection)

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    If CacheManager.HasKey(strCacheList) Then
      Return CType(CacheManager.GetCache(strCacheList), DataSet)
    Else
      dtsThis = MasterDB.GetMasterList(GeneralManager.GetCurrentCompanyCode, rStrSourceTable, objMessage)
      CacheManager.AddCache(strCacheList, dtsThis, GeneralManager.GetDropDownTimeSpanMinuteConfig)
      Return dtsThis
    End If

  End Function

  Public Shared Function GetMasterListByParameter(ByVal rStrSourceTable As String, ByVal rStrParameterField As String, ByVal rStrParameterValue As String, ByVal rStrConnString As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list by parameter.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = MasterDB.GetMasterListByParameter(GeneralManager.GetCurrentCompanyCode, rStrSourceTable, "", rStrParameterField, rStrParameterValue, rStrConnString, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetMasterListByParameter(ByVal rStrSourceTable As String, ByVal rStrParameterField As String, ByVal rStrParameterValue As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list by parameter.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = Nothing
    dtsThis = GetMasterListByParameter(rStrSourceTable, rStrParameterField, rStrParameterValue, GeneralManager.GetConnectionString)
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

  Public Shared Function GetMasterListActive(ByVal rStrSourceTable As String, ByVal rStrCultureCode As String) As DataSet
    '-----------------------------------------------------------------------------------------
    '--- 1. This section binds master list. ---
    '--- 2. Please note that cache is being used. ---
    '-----------------------------------------------------------------------------------------
    Dim strCacheList As String = MasterManager.CacheSettingMaster(MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID)
    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing
    objMessage = New MessageObject()

    If CacheManager.HasKey(strCacheList) Then
      Return CType(CacheManager.GetCache(strCacheList), DataSet)
    Else
            dtsThis = MasterDB.GetMasterListActive(GeneralManager.GetCurrentCompanyCode, rStrSourceTable, rStrCultureCode, objMessage)
            'If (rStrSourceTable = " SYSITEMPROVIDER") Then

            '    For Each row In dtsThis.Tables(0).Select("Code = '" & "CORSEC" & "'")
            '        row("Description") = "BankToken Admin"
            '    Next
            '    dtsThis.Tables(0).AcceptChanges()

            'End If

            CacheManager.AddCache(strCacheList, dtsThis, GeneralManager.GetDropDownTimeSpanMinuteConfig)
      Return dtsThis
    End If
  End Function

  Public Shared Function GetSYS_HandoverItemDetailStatus(ByVal rStrCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    'Dim rStrSourceTable As String

    'rStrSourceTable = "SYSHANDOVERITEMDETAILSTATUS"
    rStrCode = IIf(rStrCode Is Nothing, "", rStrCode)
    'Dim strCacheList As String = MasterManager.CacheSettingMaster(MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID & rStrCode)

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    'If CacheManager.HasKey(strCacheList) Then
    'Return CType(CacheManager.GetCache(strCacheList), DataSet)
    'Else
    dtsThis = MasterDB.GetSYS_HandoverItemDetailStatus(GeneralManager.GetCurrentCompanyCode, rStrCode, objMessage)
    'CacheManager.AddCache(strCacheList, dtsThis, GeneralManager.GetDropDownTimeSpanMinuteConfig)
    Return dtsThis
    'End If

  End Function


  Public Shared Function GetSYS_UAMInstance(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)

    Try

      rObjMessage = New MessageObject()
      lstSystemAccess = MasterDB.GetSYS_UAMInstance(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return lstSystemAccess

    Catch ex As Exception
      Return lstSystemAccess
      Throw
    End Try

  End Function
  
#End Region

End Class
