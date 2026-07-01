Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography
Imports System.ComponentModel

Public Class CMSManager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Enumerators"
  Public Enum EnmMenuAccessMode As Long
    Master = 1
    Maintenance = 2
    Tools = 4
    Report = 8
    Setup = 16
  End Enum

  Public Enum EnmFormAccessMode As Long
    ' Master
    Basis = 1
    Budget = 2
    BusinessPartner = 4
    ContractTerms = 8
    Country = 16
    Currency = 32
    PaymentTerms = 64
    Port = 128
    Product = 256
    TradeOffice = 512
    Trader = 1024
    Vessel = 2048
    WeightQuality = 4096
    ExchangeRate = 2147483648

    ' Maintenance
    TradeReportEnquiry = 8192
    TradeReport = 16384
    VesselRegister = 32768
    ' Tools
    BLUpdating = 65536
    DeclareTCPC = 131072
    ' Report
    TRReport = 262144
    TCPCReport = 524288
    ShipmentScheduleReport = 1048576
    AuditReport = 2097152
    ContractListing = 4194304
    ' Setup
    DefaultValueSetup = 8388608
    ResetUserPassword = 16777216
    UserGroupAccessRights = 33554432
    UserSetup = 67108864

    ' Addtional on 3 Dec 2010
    ' Maintenance
    FOREX = 134217728
    OSFOREXTrade = 268435456
    ThirdPartyPurchaseReport = 536870912
    TradeConcludedForICOFSG = 1073741824
  End Enum

  Public Enum EnmFunctionAccessMode As Long
    ' TR
    CreateUpdateTR = 1
    ConfirmTR = 2
    CopyTR = 4
    DefaultTR = 8
    DeleteTR = 16
    SplitTR = 32
    AccessTROnly = 64
    ' TC/PC
    CreateUpdateTCPC = 128
    CopyPC = 256
    DeleteTCPC = 512
    SplitTCPC = 1024
    LinkUnlinkTRTCPC = 2048
    ' Other
    GenerateDraftTC = 4096
    LinkUnlinkDraftTC = 8192
    UpdateGoldenRulesSupplierPrice = 16384
    MatchUnmatchedQty = 32768
    ' Audit
    TRAudit = 65536
    VRAudit = 131072

    ' Addtional on 3 Dec 2010
    ' FOREX
    UpdateTRFOREX = 262144
    AddRemoveTRFOREX = 524288 ' Hardcode in proFOREX, check before amend
    AddRemoveTRFOREXConfirmed = 1048576
    UnlockTRFOREX = 2097152
    ConfirmTRFOREX = 4194304
    ConfirmFX = 8388608
    CreateFOREXFX = 16777216
    UpdateFX = 33554432
    DeleteFX = 67108864
    DeleteFOREX = 134217728

    ' Default TC - Added on 13 Mar 2012
    DefaultTCPC = 268435456
    ' Limited Access Admin - Added on 14 Jun 2012
    LimitedAccessAdmin = 536870912
    ' Admin - Added on 14 Jun 2012
    Admin = 1073741824
  End Enum
#End Region

#Region "Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrDepartment As String, ByVal rStrUserGroup As String, ByVal rStrDeleted As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CMS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstCMS As List(Of CMS) = New List(Of CMS)

    Try

      rObjMessage = New MessageObject()
      lstCMS = CMSDB.GetUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrDepartment, rStrUserGroup, rStrDeleted, rObjMessage, rStrSort)
      Return lstCMS

    Catch ex As Exception
      Return lstCMS
      Throw
    End Try

  End Function


  Public Shared Function UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      CMSDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetAccessDataSet(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()
    dtsThis = CMSDB.GetAccessDataSet(rStrSystemCode, rStrSourceTableType, rStrUserID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As CMS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objCMS As CMS = Nothing
    Dim objCMSGroup As CMS = Nothing
    Try

      rObjMessage = New MessageObject()
      objCMS = CMSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      If objCMS.User_Group_ID <> "" Then
        objCMSGroup = CMSManager.GetUserGroup(rStrSystemCode, objCMS.User_Group_ID, rObjMessage)

        objCMS.Menu_Master = objCMSGroup.Menu_Master
        objCMS.Menu_Maintenance = objCMSGroup.Menu_Maintenance
        objCMS.Menu_Tools = objCMSGroup.Menu_Tools
        objCMS.Menu_Reports = objCMSGroup.Menu_Reports
        objCMS.Menu_Setup = objCMSGroup.Menu_Setup
        objCMS.Form_Basis = objCMSGroup.Form_Basis
        objCMS.Form_Budget = objCMSGroup.Form_Budget
        objCMS.Form_Business_Partner = objCMSGroup.Form_Business_Partner
        objCMS.Form_Contract_Terms = objCMSGroup.Form_Contract_Terms
        objCMS.Form_Country = objCMSGroup.Form_Country
        objCMS.Form_Currency = objCMSGroup.Form_Currency
        objCMS.Form_Payment_Terms = objCMSGroup.Form_Payment_Terms
        objCMS.Form_Port = objCMSGroup.Form_Port
        objCMS.Form_Product = objCMSGroup.Form_Product
        objCMS.Form_Trade_Office = objCMSGroup.Form_Trade_Office
        objCMS.Form_Trader = objCMSGroup.Form_Trader
        objCMS.Form_Vessel = objCMSGroup.Form_Vessel
        objCMS.Form_Weight_Quality = objCMSGroup.Form_Weight_Quality
        objCMS.Form_Exchange_Rate = objCMSGroup.Form_Exchange_Rate
        objCMS.Form_Trade_Report_Enquiry = objCMSGroup.Form_Trade_Report_Enquiry
        objCMS.Form_Trade_Report = objCMSGroup.Form_Trade_Report
        objCMS.Form_Vessel_Register = objCMSGroup.Form_Vessel_Register
        objCMS.Form_BL_Updating = objCMSGroup.Form_BL_Updating
        objCMS.Form_Declare_TCPC = objCMSGroup.Form_Declare_TCPC
        objCMS.Form_TR_Report = objCMSGroup.Form_TR_Report
        objCMS.Form_TCPC_Report = objCMSGroup.Form_TCPC_Report
        objCMS.Form_Shipment_Schedule_Report = objCMSGroup.Form_Shipment_Schedule_Report
        objCMS.Form_Audit_Report = objCMSGroup.Form_Audit_Report
        objCMS.Form_OSFOREX_Trade = objCMSGroup.Form_OSFOREX_Trade
        objCMS.Form_Third_Party_Purchase_Report = objCMSGroup.Form_Third_Party_Purchase_Report
        objCMS.Form_Trade_Concluded_ICOF_SG = objCMSGroup.Form_Trade_Concluded_ICOF_SG
        objCMS.Form_Contract_Listing = objCMSGroup.Form_Contract_Listing
        objCMS.Form_Default_Value_Setup = objCMSGroup.Form_Default_Value_Setup
        objCMS.Form_User_Group_Access_Rights = objCMSGroup.Form_User_Group_Access_Rights
        objCMS.Form_Reset_User_Password = objCMSGroup.Form_Reset_User_Password
        objCMS.Form_User_Setup = objCMSGroup.Form_User_Setup
        objCMS.Form_Forex = objCMSGroup.Form_Forex

        ' End of Form

        ' Function
        objCMS.Function_Create_Update_TR = objCMSGroup.Function_Create_Update_TR
        objCMS.Function_Confirm_TR = objCMSGroup.Function_Confirm_TR
        objCMS.Function_Copy_TR = objCMSGroup.Function_Copy_TR
        objCMS.Function_Default_TR = objCMSGroup.Function_Default_TR
        objCMS.Function_Delete_TR = objCMSGroup.Function_Delete_TR
        objCMS.Function_Split_TR = objCMSGroup.Function_Split_TR
        objCMS.Function_Access_TR_Only = objCMSGroup.Function_Access_TR_Only
        objCMS.Function_Create_Update_TCPC = objCMSGroup.Function_Create_Update_TCPC
        objCMS.Function_Copy_PC = objCMSGroup.Function_Copy_PC
        objCMS.Function_Delete_TCPC = objCMSGroup.Function_Delete_TCPC
        objCMS.Function_Default_TCPC = objCMSGroup.Function_Default_TCPC
        objCMS.Function_Split_TCPC = objCMSGroup.Function_Split_TCPC
        objCMS.Function_Link_Unlink_TR_TCPC = objCMSGroup.Function_Link_Unlink_TR_TCPC
        objCMS.Function_Generate_Draft_TC = objCMSGroup.Function_Generate_Draft_TC
        objCMS.Function_Link_Unlink_Draft_TC = objCMSGroup.Function_Link_Unlink_Draft_TC
        objCMS.Function_Update_Golden_Rules_Price = objCMSGroup.Function_Update_Golden_Rules_Price
        objCMS.Function_Match_Unmatched_Qty = objCMSGroup.Function_Match_Unmatched_Qty
        objCMS.Function_TR_Audit = objCMSGroup.Function_TR_Audit
        objCMS.Function_VR_Audit = objCMSGroup.Function_VR_Audit
        objCMS.Function_Update_TR_Forex = objCMSGroup.Function_Update_TR_Forex
        objCMS.Function_Add_Remove_TR_Forex = objCMSGroup.Function_Add_Remove_TR_Forex
        objCMS.Function_Add_Remove_TR_Forex_Confirmed = objCMSGroup.Function_Add_Remove_TR_Forex_Confirmed
        objCMS.Function_Unlock_TR_Forex = objCMSGroup.Function_Unlock_TR_Forex
        objCMS.Function_Confirm_TR_Forex = objCMSGroup.Function_Confirm_TR_Forex
        objCMS.Function_Confirm_FX = objCMSGroup.Function_Confirm_FX
        objCMS.Function_Delete_Forex = objCMSGroup.Function_Delete_Forex
        objCMS.Function_Create_Forex_FX = objCMSGroup.Function_Create_Forex_FX
        objCMS.Function_Update_FX = objCMSGroup.Function_Update_FX
        objCMS.Function_Delete_FX = objCMSGroup.Function_Delete_FX
        objCMS.Function_Admin = objCMSGroup.Function_Admin

        objCMS.Function_Limited_Admin = objCMSGroup.Function_Limited_Admin
      End If
      Return objCMS

    Catch ex As Exception
      Return objCMS
      Throw
    End Try

  End Function

  Public Shared Function GetNewPassword(ByVal rIntLength As Integer) As String

    Dim strResult As String = System.Guid.NewGuid().ToString()
    strResult = strResult.Replace("-", String.Empty)
    If rIntLength <= 0 OrElse rIntLength > strResult.Length Then
      Throw New ArgumentException("Length must be between 1 and " & strResult.Length)
    End If
    Return strResult.Substring(0, rIntLength)
  End Function

  Public Shared Function InsertUpdateUser(ByVal rObjCMS As CMS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objCMSLive As CMS = Nothing
    Dim objCMSTemp As CMS = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim rdmClass As New Random()
    Dim strPassword As String = ""
    Try

      objMessage = New MessageObject()
      rObjCMS.Created_By = GeneralManager.GetCurrentUserID
      rObjCMS.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      rObjCMS.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjCMS.LastUpdated_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjCMS.System_Code, objMessage)

      '--- create new password
      If rObjCMS.Action = "INSERT" Then
        strPassword = GetNewPassword(GeneralManager.GetPasswordLength)
        rObjCMS.Password = EncryptPassword(strPassword)

      ElseIf rObjCMS.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjCMS.Action = "UPDATE"
      End If
      ' Insert/Update to Temp Table
      If rObjCMS.Action = "INSERT" Then
        'INSERT 
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable
        objCMSTemp = GetUser(rObjCMS.System_Code, GeneralManager.GetTemporaryTable, rObjCMS.User_ID, objMessage)
        objCMSLive = GetUser(rObjCMS.System_Code, "", rObjCMS.User_ID, objMessage)
        If objCMSLive IsNot Nothing Then
          If objCMSLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objCMSTemp IsNot Nothing Then
          If objCMSTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE 
        If rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjCMS.Action = "UPDATE"
          rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objCMSTemp = GetUser(rObjCMS.System_Code, GeneralManager.GetTemporaryTable, rObjCMS.User_ID, objMessage)
          If objCMSTemp.User_ID <> "" Then
            'User is already on TEMP TABLE
            rObjCMS.Action = "UPDATE"
            rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjCMS.Action = "INSERT"
            objCMSLive = GetUser(rObjCMS.System_Code, "", rObjCMS.User_ID, objMessage)
            If objCMSLive IsNot Nothing Then
              rObjCMS.Password = objCMSLive.Password
              rObjCMS.Created_By = objCMSLive.Created_By
              rObjCMS.Creation_Date = objCMSLive.Creation_Date
            End If
            rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
        End If
      End If

      Call CMSDB.InsertUpdateUser(rObjCMS, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage


      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjCMS.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjCMS.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjCMS.User_ID
      If rObjCMS.Action = "INSERT" And rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjCMS.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjCMS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCMS.Effective_Date & " " & rObjCMS.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjCMS.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjCMS.Action = "UPDATE" And rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjCMS.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjCMS.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjCMS.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjCMS.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjCMS.Effective_Date & " " & rObjCMS.Effective_Time
        objSystemAccess.Request_Remarks = rObjCMS.Request_Remarks

        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
     If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjCMS.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjCMS.Company_Code
        objHistory.System_Code = rObjCMS.System_Code
        objHistory.User_ID_Value = rObjCMS.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjCMS.Deleted.ToString

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjCMS.Effective_Date, rObjCMS.Effective_Time)
      End If



      '--- release lock
      If (rObjCMS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjCMS.Section_ID
        objLocking.Record_ID = rObjCMS.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjCMS As CMS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objCMSTemp As CMS = Nothing
    Dim objCMSLive As CMS = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Try

      objMessage = New MessageObject()
      rObjCMS.Created_By = GeneralManager.GetCurrentUserID
      rObjCMS.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      rObjCMS.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjCMS.System_Code, objMessage)

      If rObjCMS.Action = "INSERT" Then
        strPassword = GetNewPassword(GeneralManager.GetPasswordLength)
        rObjCMS.Password = EncryptPassword(strPassword)
      End If
      If rObjCMS.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If
      'UPDATE
      If rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjCMS.Action = "UPDATE"
        rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE, from Actual screen
        objCMSTemp = GetUser(rObjCMS.System_Code, GeneralManager.GetTemporaryTable, rObjCMS.User_ID, objMessage)
        If objCMSTemp.User_ID <> "" Then
          'User is already on TEMP TABLE
          rObjCMS.Action = "UPDATE"
          rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjCMS.Action = "INSERT"
          objCMSLive = GetUser(rObjCMS.System_Code, "", rObjCMS.User_ID, objMessage)
          If objCMSLive IsNot Nothing Then
            rObjCMS.Password = objCMSLive.Password
            rObjCMS.Created_By = objCMSLive.Created_By
            rObjCMS.Creation_Date = objCMSLive.Creation_Date
          End If
          rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable
        End If

      End If

      Call CMSDB.InsertUpdateUser(rObjCMS, objMessage)

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjCMS.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjCMS.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjCMS.User_ID
      objSystemAccess.Employee_ID = rObjCMS.Employee_ID

      If objMessage.MsgCode = "" Then
        If rObjCMS IsNot Nothing Then
          objSystemAccess.Previous_Status = rObjCMS.Approval_Status
        End If

        If rObjCMS.Action = "INSERT" And rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjCMS.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjCMS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCMS.Effective_Date & " " & rObjCMS.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjCMS.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjCMS.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjCMS.Action = "UPDATE" And rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjCMS.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjCMS.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjCMS.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjCMS.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjCMS.Effective_Date & " " & rObjCMS.Effective_Time
          objSystemAccess.Request_Remarks = rObjCMS.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        End If


        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferCMSUsers(objSystemAccess, "", objMessage)
        End If

        'objApproval = ApprovalManager.GetApproval(objApproval.Unikey, objMessage)

        BaseUserManager.InsertUpdateRequestUser(rObjCMS)
      End If

      '--- release lock
      'If (rObjCMS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjCMS.Section_ID
      objLocking.Record_ID = rObjCMS.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    Catch exMsg As Exception
      Return objMessage
      Throw
    End Try

  End Function

 Public Shared Function ResetUserPassword(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section reset password.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objCMS As CMS = Nothing
    Dim strPassword As String = ""

    Try

      rObjMessage = New MessageObject()
      objCMS = CMSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

      '--- create new password
      strPassword = GetNewPassword(intPasswordLength)
      objCMS.Password = EncryptPassword(strPassword)

      '--- Update User password
      objCMS.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call CMSDB.UpdateUserPassword(objCMS, rObjMessage, rBlnSendEmail)
      If rBlnSendEmail = True Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objCMS.System_Code
        objHistory.User_ID_Value = objCMS.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objCMS.Deleted

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objCMS.Email
        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubjectApp")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessageApp")


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objCMS.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objCMS.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objCMS.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objCMS.System_Description & "(" & objCMS.User_ID & ")")
        '--- end of Email password to user
      End If
      Return strPassword

    Catch ex As Exception
      Return strPassword
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjCMS As CMS, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objCMSTemp As CMS = Nothing
    Dim objApproval As Approval = Nothing
    Dim objUser As User = Nothing
    Dim objSystemAccess As SystemAccess
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""
    Dim strDomainURL As String = ""
    Dim strApproverName As String = ""

    Try

      objMessage = New MessageObject()

      objSystemAccess = SystemAccessManager.GetServer(rObjCMS.System_Code, objMessage)
      objCMSTemp = GetUser(rObjCMS.System_Code, "", rObjCMS.User_ID, objMessage)

      rObjCMS.Created_By = GeneralManager.GetCurrentUserID
      rObjCMS.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      rObjCMS.LastUpdated_By = GeneralManager.GetCurrentUserID
      If objCMSTemp IsNot Nothing Then
        rObjCMS.Password = objCMSTemp.Password
        rObjCMS.Created_By = objCMSTemp.Created_By
        rObjCMS.Creation_Date = objCMSTemp.Creation_Date
      End If

      Call CMSDB.DeleteUser(rObjCMS, rMassDisabled, objMessage)
      If rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'ApprovalManager.DeleteApproval(rObjCMS.System_Code, rObjCMS.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjCMS.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjCMS.Company_Code
          objHistory.System_Code = rObjCMS.System_Code
          objHistory.User_ID_Value = rObjCMS.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjCMS.Deleted.ToString

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjCMS.Effective_Date, rObjCMS.Effective_Time)
        End If
        objSystemAccess.User_ID = rObjCMS.User_ID
        objSystemAccess.Employee_ID = rObjCMS.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjCMS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCMS.Effective_Date & " " & rObjCMS.Effective_Time)

        objSystemAccess.Request_Remarks = rObjCMS.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If

      '--- release lock
      'If (rObjCMS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjCMS.Section_ID
      objLocking.Record_ID = rObjCMS.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjCMS As CMS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjCMS.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjCMS.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjCMS.Deleted = False
      'rObjCMS.Action = "UPDATE"
      rObjCMS.Action = GeneralManager.GetRequestReactivate
      'Call CMSDB.ReactivateUser(rObjCMS, objMessage)
      objMessage = CMSManager.InsertUpdateUser(rObjCMS)
      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjCMS.Company_Code
      'objHistory.System_Code = rObjCMS.System_Code
      'objHistory.User_ID_Value = rObjCMS.User_ID
      'objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Status_Value = rObjCMS.Deleted.ToString

      'objMessage = SystemAccessManager.InsertHistory(objHistory)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetUserListByReportingTo(ByVal rStrSystemCode As String, ByVal rStrRequesterID As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = CMSDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function TransferUser(ByVal rObjCMS As CMS) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As CMS
    Try
      'Transfer CMS User
      rObjCMS.Action = "UPDATE"
      objUser = CMSManager.GetUser(rObjCMS.System_Code, "", rObjCMS.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjCMS.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjCMS.Action = "INSERT"
        End If
      End If
      rObjCMS.Source_Table_Type = ""
      CMSDB.InsertUpdateUser(rObjCMS, objMessage)
      rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable
      CMSDB.DeleteUser(rObjCMS, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjCMS.System_Code, rObjCMS.User_ID)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function EncryptPassword(ByVal rStrTextToBeEncrypted As String) As String
    Dim objCrypto As New SHA1CryptoServiceProvider
    Dim objUTF8Enc As New UTF8Encoding
    Dim arrByte() As Byte

    arrByte = objCrypto.ComputeHash(objUTF8Enc.GetBytes(rStrTextToBeEncrypted))
    EncryptPassword = System.Convert.ToBase64String(arrByte)
  End Function

#End Region

#Region "Public Methods (User Group)"

  Public Shared Function GetUserGroupList(ByVal rStrSystemCode As String, ByVal rStrType As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()
    If rStrType = "ALL" Then
      dtsThis = CMSDB.GetUserGroupList(rStrSystemCode, -1, objMessage)
    Else
      dtsThis = CMSDB.GetUserGroupList(rStrSystemCode, EnmFunctionAccessMode.LimitedAccessAdmin, objMessage)
    End If


    Return dtsThis

  End Function

  Public Shared Function GetUserGroups(ByVal rStrSystemCode As String, ByVal rStrUserGroupID As String, ByVal rStrUserGroupName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CMS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstCMS As List(Of CMS) = New List(Of CMS)

    Try

      rObjMessage = New MessageObject()
      lstCMS = CMSDB.GetUserGroups(rStrSystemCode, rStrUserGroupID, rStrUserGroupName, rObjMessage, rStrSort)
      Return lstCMS

    Catch ex As Exception
      Return lstCMS
      Throw
    End Try

  End Function

  Public Shared Function GetAdminUserGroups(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of CMS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstCMS As List(Of CMS) = New List(Of CMS)

    Try

      rObjMessage = New MessageObject()
      lstCMS = CMSDB.GetUserGroupsByAccess(rStrSystemCode, EnmFunctionAccessMode.Admin, rObjMessage)
      Return lstCMS

    Catch ex As Exception
      Return lstCMS
      Throw
    End Try

  End Function

  Public Shared Function GetLimitedAdminUserGroups(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of CMS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstCMS As List(Of CMS) = New List(Of CMS)

    Try

      rObjMessage = New MessageObject()
      lstCMS = CMSDB.GetUserGroupsByAccess(rStrSystemCode, EnmFunctionAccessMode.LimitedAccessAdmin, rObjMessage)
      Return lstCMS

    Catch ex As Exception
      Return lstCMS
      Throw
    End Try

  End Function

  Public Shared Function GetUserGroup(ByVal rStrSystemCode As String, ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject) As CMS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objCMS As CMS = Nothing

    Try

      rObjMessage = New MessageObject()
      objCMS = CMSDB.GetUserGroup(rStrSystemCode, rStrUserGroupID, rObjMessage)

      If CLng(EnmMenuAccessMode.Master And objCMS.Menu_Access_Mode) = EnmMenuAccessMode.Master Then
        objCMS.Menu_Master = True
      Else
        objCMS.Menu_Master = False
      End If
      If CLng(EnmMenuAccessMode.Maintenance And objCMS.Menu_Access_Mode) = EnmMenuAccessMode.Maintenance Then
        objCMS.Menu_Maintenance = True
      Else
        objCMS.Menu_Maintenance = False
      End If

      If CLng(EnmMenuAccessMode.Tools And objCMS.Menu_Access_Mode) = EnmMenuAccessMode.Tools Then
        objCMS.Menu_Tools = True
      Else
        objCMS.Menu_Tools = False
      End If

      If CLng(EnmMenuAccessMode.Report And objCMS.Menu_Access_Mode) = EnmMenuAccessMode.Report Then
        objCMS.Menu_Reports = True
      Else
        objCMS.Menu_Reports = False
      End If

      If CLng(EnmMenuAccessMode.Setup And objCMS.Menu_Access_Mode) = EnmMenuAccessMode.Setup Then
        objCMS.Menu_Setup = True
      Else
        objCMS.Menu_Setup = False
      End If

      If CLng(EnmFormAccessMode.Basis And objCMS.Form_Access_Mode) = EnmFormAccessMode.Basis Then
        objCMS.Form_Basis = True
      Else
        objCMS.Form_Basis = False
      End If

      If CLng(EnmFormAccessMode.Budget And objCMS.Form_Access_Mode) = EnmFormAccessMode.Budget Then
        objCMS.Form_Budget = True
      Else
        objCMS.Form_Budget = False
      End If


      If CLng(EnmFormAccessMode.BusinessPartner And objCMS.Form_Access_Mode) = EnmFormAccessMode.BusinessPartner Then
        objCMS.Form_Business_Partner = True
      Else
        objCMS.Form_Business_Partner = False
      End If

      If CLng(EnmFormAccessMode.ContractTerms And objCMS.Form_Access_Mode) = EnmFormAccessMode.ContractTerms Then
        objCMS.Form_Contract_Terms = True
      Else
        objCMS.Form_Contract_Terms = False
      End If

      If CLng(EnmFormAccessMode.Country And objCMS.Form_Access_Mode) = EnmFormAccessMode.Country Then
        objCMS.Form_Country = True
      Else
        objCMS.Form_Country = False
      End If

      If CLng(EnmFormAccessMode.Currency And objCMS.Form_Access_Mode) = EnmFormAccessMode.Currency Then
        objCMS.Form_Currency = True
      Else
        objCMS.Form_Currency = False
      End If

      If CLng(EnmFormAccessMode.PaymentTerms And objCMS.Form_Access_Mode) = EnmFormAccessMode.PaymentTerms Then
        objCMS.Form_Payment_Terms = True
      Else
        objCMS.Form_Payment_Terms = False
      End If

      If CLng(EnmFormAccessMode.Port And objCMS.Form_Access_Mode) = EnmFormAccessMode.Port Then
        objCMS.Form_Port = True
      Else
        objCMS.Form_Port = False
      End If

      If CLng(EnmFormAccessMode.Product And objCMS.Form_Access_Mode) = EnmFormAccessMode.Product Then
        objCMS.Form_Product = True
      Else
        objCMS.Form_Product = False
      End If

      If CLng(EnmFormAccessMode.TradeOffice And objCMS.Form_Access_Mode) = EnmFormAccessMode.TradeOffice Then
        objCMS.Form_Trade_Office = True
      Else
        objCMS.Form_Trade_Office = False
      End If

      If CLng(EnmFormAccessMode.Trader And objCMS.Form_Access_Mode) = EnmFormAccessMode.Trader Then
        objCMS.Form_Trader = True
      Else
        objCMS.Form_Trader = False
      End If

      If CLng(EnmFormAccessMode.Vessel And objCMS.Form_Access_Mode) = EnmFormAccessMode.Vessel Then
        objCMS.Form_Vessel = True
      Else
        objCMS.Form_Vessel = False
      End If

      If CLng(EnmFormAccessMode.WeightQuality And objCMS.Form_Access_Mode) = EnmFormAccessMode.WeightQuality Then
        objCMS.Form_Weight_Quality = True
      Else
        objCMS.Form_Weight_Quality = False
      End If


      If CLng(EnmFormAccessMode.ExchangeRate And objCMS.Form_Access_Mode) = EnmFormAccessMode.ExchangeRate Then
        objCMS.Form_Exchange_Rate = True
      Else
        objCMS.Form_Exchange_Rate = False
      End If

      If CLng(EnmFormAccessMode.TradeReportEnquiry And objCMS.Form_Access_Mode) = EnmFormAccessMode.TradeReportEnquiry Then
        objCMS.Form_Trade_Report_Enquiry = True
      Else
        objCMS.Form_Trade_Report_Enquiry = False
      End If

      If CLng(EnmFormAccessMode.TradeReport And objCMS.Form_Access_Mode) = EnmFormAccessMode.TradeReport Then
        objCMS.Form_Trade_Report = True
      Else
        objCMS.Form_Trade_Report = False
      End If

      If CLng(EnmFormAccessMode.VesselRegister And objCMS.Form_Access_Mode) = EnmFormAccessMode.VesselRegister Then
        objCMS.Form_Vessel_Register = True
      Else
        objCMS.Form_Vessel_Register = False
      End If

      If CLng(EnmFormAccessMode.BLUpdating And objCMS.Form_Access_Mode) = EnmFormAccessMode.BLUpdating Then
        objCMS.Form_BL_Updating = True
      Else
        objCMS.Form_BL_Updating = False
      End If

      If CLng(EnmFormAccessMode.DeclareTCPC And objCMS.Form_Access_Mode) = EnmFormAccessMode.DeclareTCPC Then
        objCMS.Form_Declare_TCPC = True
      Else
        objCMS.Form_Declare_TCPC = False
      End If

      If CLng(EnmFormAccessMode.TRReport And objCMS.Form_Access_Mode) = EnmFormAccessMode.TRReport Then
        objCMS.Form_TR_Report = True
      Else
        objCMS.Form_TR_Report = False
      End If

      If CLng(EnmFormAccessMode.TCPCReport And objCMS.Form_Access_Mode) = EnmFormAccessMode.TCPCReport Then
        objCMS.Form_TCPC_Report = True
      Else
        objCMS.Form_TCPC_Report = False
      End If

      If CLng(EnmFormAccessMode.ShipmentScheduleReport And objCMS.Form_Access_Mode) = EnmFormAccessMode.ShipmentScheduleReport Then
        objCMS.Form_Shipment_Schedule_Report = True
      Else
        objCMS.Form_Shipment_Schedule_Report = False
      End If

      If CLng(EnmFormAccessMode.AuditReport And objCMS.Form_Access_Mode) = EnmFormAccessMode.AuditReport Then
        objCMS.Form_Audit_Report = True
      Else
        objCMS.Form_Audit_Report = False
      End If

      If CLng(EnmFormAccessMode.OSFOREXTrade And objCMS.Form_Access_Mode) = EnmFormAccessMode.OSFOREXTrade Then
        objCMS.Form_OSFOREX_Trade = True
      Else
        objCMS.Form_OSFOREX_Trade = False
      End If

      If CLng(EnmFormAccessMode.ThirdPartyPurchaseReport And objCMS.Form_Access_Mode) = EnmFormAccessMode.ThirdPartyPurchaseReport Then
        objCMS.Form_Third_Party_Purchase_Report = True
      Else
        objCMS.Form_Third_Party_Purchase_Report = False
      End If

      If CLng(EnmFormAccessMode.TradeConcludedForICOFSG And objCMS.Form_Access_Mode) = EnmFormAccessMode.TradeConcludedForICOFSG Then
        objCMS.Form_Trade_Concluded_ICOF_SG = True
      Else
        objCMS.Form_Trade_Concluded_ICOF_SG = False
      End If

      If CLng(EnmFormAccessMode.ContractListing And objCMS.Form_Access_Mode) = EnmFormAccessMode.ContractListing Then
        objCMS.Form_Contract_Listing = True
      Else
        objCMS.Form_Contract_Listing = False
      End If

      If CLng(EnmFormAccessMode.DefaultValueSetup And objCMS.Form_Access_Mode) = EnmFormAccessMode.DefaultValueSetup Then
        objCMS.Form_Default_Value_Setup = True
      Else
        objCMS.Form_Default_Value_Setup = False
      End If

      If CLng(EnmFormAccessMode.UserGroupAccessRights And objCMS.Form_Access_Mode) = EnmFormAccessMode.UserGroupAccessRights Then
        objCMS.Form_User_Group_Access_Rights = True
      Else
        objCMS.Form_User_Group_Access_Rights = False
      End If

      If CLng(EnmFormAccessMode.ResetUserPassword And objCMS.Form_Access_Mode) = EnmFormAccessMode.ResetUserPassword Then
        objCMS.Form_Reset_User_Password = True
      Else
        objCMS.Form_Reset_User_Password = False
      End If

      If CLng(EnmFormAccessMode.UserSetup And objCMS.Form_Access_Mode) = EnmFormAccessMode.UserSetup Then
        objCMS.Form_User_Setup = True
      Else
        objCMS.Form_User_Setup = False
      End If

      If CLng(EnmFormAccessMode.FOREX And objCMS.Form_Access_Mode) = EnmFormAccessMode.FOREX Then
        objCMS.Form_Forex = True
      Else
        objCMS.Form_Forex = False
      End If

      ' End of Form

      ' Function
      If CLng(EnmFunctionAccessMode.CreateUpdateTR And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.CreateUpdateTR Then
        objCMS.Function_Create_Update_TR = True
      Else
        objCMS.Function_Create_Update_TR = False
      End If

      If CLng(EnmFunctionAccessMode.ConfirmTR And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.ConfirmTR Then
        objCMS.Function_Confirm_TR = True
      Else
        objCMS.Function_Confirm_TR = False
      End If

      If CLng(EnmFunctionAccessMode.CopyTR And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.CopyTR Then
        objCMS.Function_Copy_TR = True
      Else
        objCMS.Function_Copy_TR = False
      End If

      If CLng(EnmFunctionAccessMode.DefaultTR And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.DefaultTR Then
        objCMS.Function_Default_TR = True
      Else
        objCMS.Function_Default_TR = False
      End If

      If CLng(EnmFunctionAccessMode.DeleteTR And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.DeleteTR Then
        objCMS.Function_Delete_TR = True
      Else
        objCMS.Function_Delete_TR = False
      End If

      If CLng(EnmFunctionAccessMode.SplitTR And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.SplitTR Then
        objCMS.Function_Split_TR = True
      Else
        objCMS.Function_Split_TR = False
      End If

      If CLng(EnmFunctionAccessMode.AccessTROnly And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.AccessTROnly Then
        objCMS.Function_Access_TR_Only = True
      Else
        objCMS.Function_Access_TR_Only = False
      End If

      If CLng(EnmFunctionAccessMode.CreateUpdateTCPC And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.CreateUpdateTCPC Then
        objCMS.Function_Create_Update_TCPC = True
      Else
        objCMS.Function_Create_Update_TCPC = False
      End If

      If CLng(EnmFunctionAccessMode.CopyPC And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.CopyPC Then
        objCMS.Function_Copy_PC = True
      Else
        objCMS.Function_Copy_PC = False
      End If

      If CLng(EnmFunctionAccessMode.DeleteTCPC And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.DeleteTCPC Then
        objCMS.Function_Delete_TCPC = True
      Else
        objCMS.Function_Delete_TCPC = False
      End If

      If CLng(EnmFunctionAccessMode.DefaultTCPC And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.DefaultTCPC Then
        objCMS.Function_Default_TCPC = True
      Else
        objCMS.Function_Default_TCPC = False
      End If

      If CLng(EnmFunctionAccessMode.SplitTCPC And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.SplitTCPC Then
        objCMS.Function_Split_TCPC = True
      Else
        objCMS.Function_Split_TCPC = False
      End If

      If CLng(EnmFunctionAccessMode.LinkUnlinkTRTCPC And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.LinkUnlinkTRTCPC Then
        objCMS.Function_Link_Unlink_TR_TCPC = True
      Else
        objCMS.Function_Link_Unlink_TR_TCPC = False
      End If

      If CLng(EnmFunctionAccessMode.GenerateDraftTC And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.GenerateDraftTC Then
        objCMS.Function_Generate_Draft_TC = True
      Else
        objCMS.Function_Generate_Draft_TC = False
      End If

      If CLng(EnmFunctionAccessMode.LinkUnlinkDraftTC And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.LinkUnlinkDraftTC Then
        objCMS.Function_Link_Unlink_Draft_TC = True
      Else
        objCMS.Function_Link_Unlink_Draft_TC = False
      End If

      If CLng(EnmFunctionAccessMode.UpdateGoldenRulesSupplierPrice And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.UpdateGoldenRulesSupplierPrice Then
        objCMS.Function_Update_Golden_Rules_Price = True
      Else
        objCMS.Function_Update_Golden_Rules_Price = False
      End If

      If CLng(EnmFunctionAccessMode.MatchUnmatchedQty And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.MatchUnmatchedQty Then
        objCMS.Function_Match_Unmatched_Qty = True
      Else
        objCMS.Function_Match_Unmatched_Qty = False
      End If

      If CLng(EnmFunctionAccessMode.TRAudit And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.TRAudit Then
        objCMS.Function_TR_Audit = True
      Else
        objCMS.Function_TR_Audit = False
      End If

      If CLng(EnmFunctionAccessMode.VRAudit And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.VRAudit Then
        objCMS.Function_VR_Audit = True
      Else
        objCMS.Function_VR_Audit = False
      End If

      ' FOREX function
      If CLng(EnmFunctionAccessMode.UpdateTRFOREX And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.UpdateTRFOREX Then
        objCMS.Function_Update_TR_Forex = True
      Else
        objCMS.Function_Update_TR_Forex = False
      End If

      If CLng(EnmFunctionAccessMode.AddRemoveTRFOREX And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.AddRemoveTRFOREX Then
        objCMS.Function_Add_Remove_TR_Forex = True
      Else
        objCMS.Function_Add_Remove_TR_Forex = False
      End If

      If CLng(EnmFunctionAccessMode.AddRemoveTRFOREXConfirmed And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.AddRemoveTRFOREXConfirmed Then
        objCMS.Function_Add_Remove_TR_Forex_Confirmed = True
      Else
        objCMS.Function_Add_Remove_TR_Forex_Confirmed = False
      End If

      If CLng(EnmFunctionAccessMode.UnlockTRFOREX And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.UnlockTRFOREX Then
        objCMS.Function_Unlock_TR_Forex = True
      Else
        objCMS.Function_Unlock_TR_Forex = False
      End If

      If CLng(EnmFunctionAccessMode.ConfirmTRFOREX And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.ConfirmTRFOREX Then
        objCMS.Function_Confirm_TR_Forex = True
      Else
        objCMS.Function_Confirm_TR_Forex = False
      End If

      If CLng(EnmFunctionAccessMode.ConfirmFX And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.ConfirmFX Then
        objCMS.Function_Confirm_FX = True
      Else
        objCMS.Function_Confirm_FX = False
      End If

      If CLng(EnmFunctionAccessMode.DeleteFOREX And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.DeleteFOREX Then
        objCMS.Function_Delete_Forex = True
      Else
        objCMS.Function_Delete_Forex = False
      End If

      If CLng(EnmFunctionAccessMode.CreateFOREXFX And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.CreateFOREXFX Then
        objCMS.Function_Create_Forex_FX = True
      Else
        objCMS.Function_Create_Forex_FX = False
      End If

      If CLng(EnmFunctionAccessMode.UpdateFX And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.UpdateFX Then
        objCMS.Function_Update_FX = True
      Else
        objCMS.Function_Update_FX = False
      End If

      If CLng(EnmFunctionAccessMode.DeleteFX And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.DeleteFX Then
        objCMS.Function_Delete_FX = True
      Else
        objCMS.Function_Delete_FX = False
      End If

      If CLng(EnmFunctionAccessMode.Admin And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.Admin Then
        objCMS.Function_Admin = True
      Else
        objCMS.Function_Admin = False
      End If

      If CLng(EnmFunctionAccessMode.LimitedAccessAdmin And objCMS.Function_Access_Mode) = EnmFunctionAccessMode.LimitedAccessAdmin Then
        objCMS.Function_Limited_Admin = True
      Else
        objCMS.Function_Limited_Admin = False
      End If
      Return objCMS

    Catch ex As Exception
      Return objCMS
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateUserGroup(ByVal rObjCMS As CMS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = Nothing
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim rdmClass As New Random()
    Dim strPassword As String = ""
    Dim lngMenuAccessMode As Long = 0
    Dim lngFormAccessMode As Long = 0
    Dim lngFunctionAccessMode As Long = 0
    Try

      objMessage = New MessageObject()

      ' Menu
      If rObjCMS.Menu_Master = True Then lngMenuAccessMode += EnmMenuAccessMode.Master
      If rObjCMS.Menu_Maintenance = True Then lngMenuAccessMode += EnmMenuAccessMode.Maintenance
      If rObjCMS.Menu_Tools Then lngMenuAccessMode += EnmMenuAccessMode.Tools
      If rObjCMS.Menu_Reports Then lngMenuAccessMode += EnmMenuAccessMode.Report
      If rObjCMS.Menu_Setup Then lngMenuAccessMode += EnmMenuAccessMode.Setup

      ' Form
      ' Master
      If rObjCMS.Form_Basis Then lngFormAccessMode += EnmFormAccessMode.Basis
      If rObjCMS.Form_Budget Then lngFormAccessMode += EnmFormAccessMode.Budget
      If rObjCMS.Form_Business_Partner Then lngFormAccessMode += EnmFormAccessMode.BusinessPartner
      If rObjCMS.Form_Contract_Terms Then lngFormAccessMode += EnmFormAccessMode.ContractTerms
      If rObjCMS.Form_Country Then lngFormAccessMode += EnmFormAccessMode.Country
      If rObjCMS.Form_Currency Then lngFormAccessMode += EnmFormAccessMode.Currency
      If rObjCMS.Form_Payment_Terms Then lngFormAccessMode += EnmFormAccessMode.PaymentTerms
      If rObjCMS.Form_Port Then lngFormAccessMode += EnmFormAccessMode.Port
      If rObjCMS.Form_Product Then lngFormAccessMode += EnmFormAccessMode.Product
      If rObjCMS.Form_Trade_Office Then lngFormAccessMode += EnmFormAccessMode.TradeOffice
      If rObjCMS.Form_Trader Then lngFormAccessMode += EnmFormAccessMode.Trader
      If rObjCMS.Form_Vessel Then lngFormAccessMode += EnmFormAccessMode.Vessel
      If rObjCMS.Form_Weight_Quality Then lngFormAccessMode += EnmFormAccessMode.WeightQuality
      If rObjCMS.Form_Exchange_Rate Then lngFormAccessMode += EnmFormAccessMode.ExchangeRate
      ' Maintenance
      If rObjCMS.Form_Trade_Report_Enquiry Then lngFormAccessMode += EnmFormAccessMode.TradeReportEnquiry
      If rObjCMS.Form_Trade_Report Then lngFormAccessMode += EnmFormAccessMode.TradeReport
      If rObjCMS.Form_Vessel_Register Then lngFormAccessMode += EnmFormAccessMode.VesselRegister
      If rObjCMS.Form_Forex Then lngFormAccessMode += EnmFormAccessMode.FOREX
      ' Tools
      If rObjCMS.Form_BL_Updating Then lngFormAccessMode += EnmFormAccessMode.BLUpdating
      If rObjCMS.Form_Declare_TCPC Then lngFormAccessMode += EnmFormAccessMode.DeclareTCPC
      ' Report
      If rObjCMS.Form_TR_Report Then lngFormAccessMode += EnmFormAccessMode.TRReport
      If rObjCMS.Form_TCPC_Report Then lngFormAccessMode += EnmFormAccessMode.TCPCReport
      If rObjCMS.Form_Shipment_Schedule_Report Then lngFormAccessMode += EnmFormAccessMode.ShipmentScheduleReport
      If rObjCMS.Form_Audit_Report Then lngFormAccessMode += EnmFormAccessMode.AuditReport
      If rObjCMS.Form_OSFOREX_Trade Then lngFormAccessMode += EnmFormAccessMode.OSFOREXTrade
      If rObjCMS.Form_Third_Party_Purchase_Report Then lngFormAccessMode += EnmFormAccessMode.ThirdPartyPurchaseReport
      If rObjCMS.Form_Trade_Concluded_ICOF_SG Then lngFormAccessMode += EnmFormAccessMode.TradeConcludedForICOFSG
      If rObjCMS.Form_Contract_Listing Then lngFormAccessMode += EnmFormAccessMode.ContractListing
      ' Setup
      If rObjCMS.Form_Default_Value_Setup Then lngFormAccessMode += EnmFormAccessMode.DefaultValueSetup
      If rObjCMS.Form_User_Group_Access_Rights Then lngFormAccessMode += EnmFormAccessMode.UserGroupAccessRights
      If rObjCMS.Form_Reset_User_Password Then lngFormAccessMode += EnmFormAccessMode.ResetUserPassword
      If rObjCMS.Form_User_Setup Then lngFormAccessMode += EnmFormAccessMode.UserSetup

      ' Function
      If rObjCMS.Function_Create_Update_TR Then lngFunctionAccessMode += EnmFunctionAccessMode.CreateUpdateTR
      If rObjCMS.Function_Confirm_TR Then lngFunctionAccessMode += EnmFunctionAccessMode.ConfirmTR
      If rObjCMS.Function_Copy_TR Then lngFunctionAccessMode += EnmFunctionAccessMode.CopyTR
      If rObjCMS.Function_Default_TR Then lngFunctionAccessMode += EnmFunctionAccessMode.DefaultTR
      If rObjCMS.Function_Delete_TR Then lngFunctionAccessMode += EnmFunctionAccessMode.DeleteTR
      If rObjCMS.Function_Split_TR Then lngFunctionAccessMode += EnmFunctionAccessMode.SplitTR
      If rObjCMS.Function_Access_TR_Only Then lngFunctionAccessMode += EnmFunctionAccessMode.AccessTROnly

      If rObjCMS.Function_Create_Update_TCPC Then lngFunctionAccessMode += EnmFunctionAccessMode.CreateUpdateTCPC
      If rObjCMS.Function_Copy_PC Then lngFunctionAccessMode += EnmFunctionAccessMode.CopyPC
      If rObjCMS.Function_Delete_TCPC Then lngFunctionAccessMode += EnmFunctionAccessMode.DeleteTCPC
      If rObjCMS.Function_Default_TCPC Then lngFunctionAccessMode += EnmFunctionAccessMode.DefaultTCPC
      If rObjCMS.Function_Split_TCPC Then lngFunctionAccessMode += EnmFunctionAccessMode.SplitTCPC
      If rObjCMS.Function_Link_Unlink_TR_TCPC Then lngFunctionAccessMode += EnmFunctionAccessMode.LinkUnlinkTRTCPC

      If rObjCMS.Function_Generate_Draft_TC Then lngFunctionAccessMode += EnmFunctionAccessMode.GenerateDraftTC
      If rObjCMS.Function_Link_Unlink_Draft_TC Then lngFunctionAccessMode += EnmFunctionAccessMode.LinkUnlinkDraftTC
      If rObjCMS.Function_Update_Golden_Rules_Price Then lngFunctionAccessMode += EnmFunctionAccessMode.UpdateGoldenRulesSupplierPrice
      If rObjCMS.Function_Match_Unmatched_Qty Then lngFunctionAccessMode += EnmFunctionAccessMode.MatchUnmatchedQty

      If rObjCMS.Function_TR_Audit Then lngFunctionAccessMode += EnmFunctionAccessMode.TRAudit
      If rObjCMS.Function_VR_Audit Then lngFunctionAccessMode += EnmFunctionAccessMode.VRAudit

      'FOREX
      If rObjCMS.Function_Update_TR_Forex Then lngFunctionAccessMode += EnmFunctionAccessMode.UpdateTRFOREX
      If rObjCMS.Function_Add_Remove_TR_Forex Then lngFunctionAccessMode += EnmFunctionAccessMode.AddRemoveTRFOREX
      If rObjCMS.Function_Add_Remove_TR_Forex_Confirmed Then lngFunctionAccessMode += EnmFunctionAccessMode.AddRemoveTRFOREXConfirmed
      If rObjCMS.Function_Unlock_TR_Forex Then lngFunctionAccessMode += EnmFunctionAccessMode.UnlockTRFOREX
      If rObjCMS.Function_Confirm_TR_Forex Then lngFunctionAccessMode += EnmFunctionAccessMode.ConfirmTRFOREX
      If rObjCMS.Function_Confirm_FX Then lngFunctionAccessMode += EnmFunctionAccessMode.ConfirmFX
      If rObjCMS.Function_Delete_Forex Then lngFunctionAccessMode += EnmFunctionAccessMode.DeleteFOREX
      If rObjCMS.Function_Create_Forex_FX Then lngFunctionAccessMode += EnmFunctionAccessMode.CreateFOREXFX
      If rObjCMS.Function_Update_FX Then lngFunctionAccessMode += EnmFunctionAccessMode.UpdateFX
      If rObjCMS.Function_Delete_FX Then lngFunctionAccessMode += EnmFunctionAccessMode.DeleteFX

      If rObjCMS.Function_Limited_Admin Then lngFunctionAccessMode += EnmFunctionAccessMode.LimitedAccessAdmin
      If rObjCMS.Function_Admin Then lngFunctionAccessMode += EnmFunctionAccessMode.Admin

      rObjCMS.Menu_Access_Mode = lngMenuAccessMode
      rObjCMS.Form_Access_Mode = lngFormAccessMode
      rObjCMS.Function_Access_Mode = lngFunctionAccessMode

      rObjCMS.Created_By = GeneralManager.GetCurrentUserID
      rObjCMS.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      rObjCMS.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjCMS.LastUpdated_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

      Call CMSDB.InsertUpdateUserGroup(rObjCMS, objMessage)

      '--- release lock
      If (rObjCMS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjCMS.Section_ID
        objLocking.Record_ID = rObjCMS.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

#End Region

End Class
