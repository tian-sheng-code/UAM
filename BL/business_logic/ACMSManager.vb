Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography

Public Class ACMSManager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Enumerators"
  Public Enum EnmMenuAccessMode As Integer
    Master = 1
    Maintenance = 2
    Tools = 4
    Report = 8
    Setup = 16
  End Enum

  Public Enum EnmFormAccessMode As Integer
    ' Master
    Basis = 1
    BusinessPartner = 2
    ContractTerms = 4
    Country = 8
    Currency = 16
    PaymentTerms = 32
    Port = 64
    Product = 128
    TradeOffice = 256
    Vessel = 512
    WeightQuality = 1024
    ' Maintenance
    ContractEnquiry = 2048
    Contract = 4096
    ' Tools
    BLUpdating = 8192
    ConfirmSCPC = 16384
    ExportFPS = 32768
    ' Report
    ContractReport = 65536
    ContractListing = 131072
    ' Setup
    DefaultValueSetup = 262144
    ResetUserPassword = 524288
    UserGroupAccessRights = 1048576
    UserSetup = 2097152

    ' 15 Jul 2011 - Additional Master
    Packing = 4194304
    ProductGroup = 8388608
    ProductGroupPacking = 16777216

    ' 1 Aug 2011 - Additional Master
    ContainerSize = 33554432
    UnitOfMeasurement = 67108864
    ProductGroupUOM = 134217728
  End Enum

  Public Enum EnmFunctionAccessMode As Integer
    ' Contract
    CreateUpdateContract = 1
    CopyContract = 2
    DefaultContract = 4
    DeleteContract = 8
    SplitContract = 16
    LinkUnlinkContract = 32
    GenerateDraftContract = 64
    UpdateGoldenRulesSupplierPrice = 128
    MatchUnmatchedQty = 256
    ContractAudit = 512

    ' Limited Access Admin - Added on 14 Jun 2012
    LimitedAccessAdmin = 1024
    ' Admin - Added on 14 Jun 2012
    Admin = 2048
  End Enum
#End Region

#Region "Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrDepartment As String, ByVal rStrUserGroup As String, ByVal rStrDeleted As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ACMS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstACMS As List(Of ACMS) = New List(Of ACMS)

    Try

      rObjMessage = New MessageObject()
      lstACMS = ACMSDB.GetUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrDepartment, rStrUserGroup, rStrDeleted, rObjMessage, rStrSort)
      Return lstACMS

    Catch ex As Exception
      Return lstACMS
      Throw
    End Try

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As ACMS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objACMS As ACMS = Nothing
    Dim objACMSGroup As ACMS = Nothing

    Try

      rObjMessage = New MessageObject()
      objACMS = ACMSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      If objACMS.User_Group_ID <> "" Then
        objACMSGroup = ACMSManager.GetUserGroup(rStrSystemCode, objACMS.User_Group_ID, rObjMessage)

        objACMS.Menu_Master = objACMSGroup.Menu_Master
        objACMS.Menu_Maintenance = objACMSGroup.Menu_Maintenance
        objACMS.Menu_Tools = objACMSGroup.Menu_Tools
        objACMS.Menu_Reports = objACMSGroup.Menu_Reports
        objACMS.Menu_Setup = objACMSGroup.Menu_Setup
        objACMS.Form_Basis = objACMSGroup.Form_Basis
        objACMS.Form_Container_Size = objACMSGroup.Form_Container_Size
        objACMS.Form_Contract_Terms = objACMSGroup.Form_Contract_Terms
        objACMS.Form_Country = objACMSGroup.Form_Country
        objACMS.Form_Currency = objACMSGroup.Form_Currency
        objACMS.Form_Packing = objACMSGroup.Form_Packing
        objACMS.Form_Payment_Terms = objACMSGroup.Form_Payment_Terms
        objACMS.Form_Port = objACMSGroup.Form_Port
        objACMS.Form_Product = objACMSGroup.Form_Product
        objACMS.Form_Product_Group = objACMSGroup.Form_Product_Group
        objACMS.Form_Product_Group_Packing = objACMSGroup.Form_Product_Group_Packing
        objACMS.Form_Product_Group_UOM = objACMSGroup.Form_Product_Group_UOM
        objACMS.Form_Trade_Office = objACMSGroup.Form_Trade_Office
        objACMS.Form_Unit_of_Measurement = objACMSGroup.Form_Unit_of_Measurement
        objACMS.Form_Vessel = objACMSGroup.Form_Vessel
        objACMS.Form_Weight_Quality = objACMSGroup.Form_Weight_Quality
        objACMS.Form_Contract_Enquiry = objACMSGroup.Form_Contract_Enquiry
        objACMS.Form_Contract = objACMSGroup.Form_Contract
        objACMS.Form_Bl_Updating = objACMSGroup.Form_Bl_Updating
        objACMS.Form_Confirm_SCPC = objACMSGroup.Form_Confirm_SCPC
        objACMS.Form_Export_FPS = objACMSGroup.Form_Export_FPS
        objACMS.Form_Contract_Report = objACMSGroup.Form_Contract_Report
        objACMS.Form_Contract_Listing = objACMSGroup.Form_Contract_Listing
        objACMS.Form_Default_Value_Setup = objACMSGroup.Form_Default_Value_Setup
        objACMS.Form_User_Group_Access_Rights = objACMSGroup.Form_User_Group_Access_Rights
        objACMS.Form_Reset_User_Password = objACMSGroup.Form_Reset_User_Password
        objACMS.Form_User_Setup = objACMSGroup.Form_User_Setup
        ' End of Form

        ' Function
        objACMS.Function_Create_Update_Contract = objACMSGroup.Function_Create_Update_Contract
        objACMS.Function_Copy_Contract = objACMSGroup.Function_Copy_Contract
        objACMS.Function_Default_Contract = objACMSGroup.Function_Default_Contract
        objACMS.Function_Delete_Contract = objACMSGroup.Function_Delete_Contract
        objACMS.Function_Split_Contract = objACMSGroup.Function_Split_Contract
        objACMS.Function_Generate_Draft_Contract = objACMSGroup.Function_Generate_Draft_Contract
        objACMS.Function_Link_Unlink_Contract = objACMSGroup.Function_Link_Unlink_Contract
        objACMS.Function_Update_Golden_Rules_Price = objACMSGroup.Function_Update_Golden_Rules_Price
        objACMS.Function_Match_Unmatched_Qty = objACMSGroup.Function_Match_Unmatched_Qty
        objACMS.Function_Contract_Audit = objACMSGroup.Function_Contract_Audit
        ' User Setup Function
        objACMS.Function_Admin = objACMSGroup.Function_Admin
        objACMS.Function_Limited_Admin = objACMSGroup.Function_Limited_Admin

        objACMS.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      End If
      Return objACMS

    Catch ex As Exception
      Return objACMS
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
      ACMSDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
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

  Public Shared Function InsertUpdateUser(ByVal rObjACMS As ACMS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objACMSLive As ACMS = Nothing
    Dim objACMSTemp As ACMS = Nothing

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
      rObjACMS.Created_By = GeneralManager.GetCurrentUserID
      rObjACMS.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjACMS.LastUpdated_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjACMS.System_Code, objMessage)

      '--- create new password
      If rObjACMS.Action = "INSERT" Then
        strPassword = GetNewPassword(GeneralManager.GetPasswordLength)
        rObjACMS.Password = EncryptPassword(strPassword)
      ElseIf rObjACMS.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjACMS.Action = "UPDATE"
      End If
      ' Insert/Update to Temp Table
      If rObjACMS.Action = "INSERT" Then
        'INSERT with approval
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable
        objACMSTemp = GetUser(rObjACMS.System_Code, GeneralManager.GetTemporaryTable, rObjACMS.User_ID, objMessage)
        objACMSLive = GetUser(rObjACMS.System_Code, "", rObjACMS.User_ID, objMessage)
        If objACMSLive IsNot Nothing Then
          If objACMSLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objACMSTemp IsNot Nothing Then
          If objACMSTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE
        If rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjACMS.Action = "UPDATE"
          rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objACMSTemp = GetUser(rObjACMS.System_Code, GeneralManager.GetTemporaryTable, rObjACMS.User_ID, objMessage)
          If objACMSTemp.User_ID <> "" Then
            'User is already on TEMP TABLE
            rObjACMS.Action = "UPDATE"
            rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjACMS.Action = "INSERT"
            objACMSLive = GetUser(rObjACMS.System_Code, "", rObjACMS.User_ID, objMessage)
            If objACMSLive IsNot Nothing Then
              rObjACMS.Password = objACMSLive.Password
              rObjACMS.Created_By = objACMSLive.Created_By
              rObjACMS.Creation_Date = objACMSLive.Creation_Date
            End If
            rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
        End If
      End If
      Call ACMSDB.InsertUpdateUser(rObjACMS, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      If objACMSTemp IsNot Nothing Then
        objSystemAccess.Previous_Status = objACMSTemp.Approval_Status
      End If
      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjACMS.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjACMS.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If


      Dim strRequestID As String = ""

      objSystemAccess.User_ID = rObjACMS.User_ID
      If rObjACMS.Action = "INSERT" And rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjACMS.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjACMS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjACMS.Effective_Date & " " & rObjACMS.Effective_Time)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjACMS.Request_Remarks
        'If objSystemAccess.ApprovalCondition_Code <> GeneralManager.GetConditionNoApproval Then
        '  objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        'ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjACMS.Action = "INSERT" Then
        '  Dim objHistory As SystemAccess = New SystemAccess
        '  objHistory.Company_Code = rObjACMS.Company_Code
        '  objHistory.System_Code = rObjACMS.System_Code
        '  objHistory.User_ID_Value = rObjACMS.User_ID
        '  If strApprovalRequest = GeneralManager.GetRequestNew Then
        '    objHistory.Request_Type = GeneralManager.GetRequestNew
        '  ElseIf blnReactivateUser = True Then
        '    objHistory.Request_Type = GeneralManager.GetRequestReactivate
        '  Else
        '    objHistory.Request_Type = GeneralManager.GetRequestModify
        '  End If
        '  objHistory.Request_ID = strRequestID
        '  objHistory.Status_Value = rObjACMS.Deleted.ToString

        '  objMessage = SystemAccessManager.InsertHistory(objHistory, rObjACMS.Effective_Date, rObjACMS.Effective_Time)
        'ElseIf objRequest.Status = GeneralManager.GetRequestStatusRejected Then
        '  objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew

        'End If
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjACMS.Action = "UPDATE" And rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjACMS.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjACMS.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjACMS.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjACMS.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjACMS.Effective_Date & " " & rObjACMS.Effective_Time
        objSystemAccess.Request_Remarks = rObjACMS.Request_Remarks

        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If


      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjACMS.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjACMS.Company_Code
        objHistory.System_Code = rObjACMS.System_Code
        objHistory.User_ID_Value = rObjACMS.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjACMS.Deleted.ToString

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjACMS.Effective_Date, rObjACMS.Effective_Time)
      End If


      '--- release lock
      If (rObjACMS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjACMS.Section_ID
        objLocking.Record_ID = rObjACMS.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateEffectiveDate(ByVal rObjACMS As ACMS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------
    Dim objMessage As MessageObject = Nothing

    Return objMessage
  End Function

  Public Shared Function SubmitUser(ByVal rObjACMS As ACMS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objACMSTemp As ACMS = Nothing
    Dim objACMSLive As ACMS = Nothing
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
      rObjACMS.Created_By = GeneralManager.GetCurrentUserID
      rObjACMS.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjACMS.System_Code, objMessage)
      If rObjACMS.Action = "INSERT" Then
        strPassword = GetNewPassword(GeneralManager.GetPasswordLength)
        rObjACMS.Password = EncryptPassword(strPassword)
      End If
      If rObjACMS.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If
      'UPDATE with approval
      If rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE with approval, from TEMP screen
        rObjACMS.Action = "UPDATE"
        rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE with Approval, from Actual screen
        objACMSTemp = GetUser(rObjACMS.System_Code, GeneralManager.GetTemporaryTable, rObjACMS.User_ID, objMessage)
        If objACMSTemp.User_ID <> "" Then
          'User is already on TEMP TABLE
          rObjACMS.Action = "UPDATE"
          rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjACMS.Action = "INSERT"
          objACMSLive = GetUser(rObjACMS.System_Code, "", rObjACMS.User_ID, objMessage)
          If objACMSLive IsNot Nothing Then
            rObjACMS.Password = objACMSLive.Password
            rObjACMS.Created_By = objACMSLive.Created_By
            rObjACMS.Creation_Date = objACMSLive.Creation_Date
          End If
          rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable
        End If
      End If

      Call ACMSDB.InsertUpdateUser(rObjACMS, objMessage)

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjACMS.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjACMS.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjACMS.User_ID
      objSystemAccess.Employee_ID = rObjACMS.Employee_ID

      If objMessage.MsgCode = "" Then
        If rObjACMS IsNot Nothing Then
          objSystemAccess.Previous_Status = rObjACMS.Approval_Status
        End If

        If rObjACMS.Action = "INSERT" And rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjACMS.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjACMS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjACMS.Effective_Date & " " & rObjACMS.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjACMS.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjACMS.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjACMS.Action = "UPDATE" And rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjACMS.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjACMS.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              rObjACMS.Request_ID = objLastRequest.Request_ID
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
            End If
          End If

          objSystemAccess.Request_ID = rObjACMS.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjACMS.Effective_Date & " " & rObjACMS.Effective_Time
          objSystemAccess.Request_Remarks = rObjACMS.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        End If

        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferACMSUsers(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjACMS)
      End If

      '--- release lock
      'If (rObjACMS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjACMS.Section_ID
      objLocking.Record_ID = rObjACMS.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      ' End If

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
    Dim objACMS As ACMS = Nothing
    Dim strPassword As String = ""

    Try

      rObjMessage = New MessageObject()
      objACMS = ACMSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

      '--- create new password
      strPassword = GetNewPassword(intPasswordLength)
      objACMS.Password = EncryptPassword(strPassword)

      '--- Update User password
      objACMS.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call ACMSDB.UpdateUserPassword(objACMS, rObjMessage, rBlnSendEmail)

      If rBlnSendEmail = True Then

        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objACMS.System_Code
        objHistory.User_ID_Value = objACMS.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objACMS.Deleted

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objACMS.Email
        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubjectApp")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessageApp")


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objACMS.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objACMS.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objACMS.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)


                GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objACMS.System_Description & "(" & objACMS.User_ID & ")")
                '--- end of Email password to user

            End If
      Return strPassword

    Catch ex As Exception
      Return strPassword
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjACMS As ACMS, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objACMSTemp As ACMS = Nothing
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

      objACMSTemp = GetUser(rObjACMS.System_Code, "", rObjACMS.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjACMS.System_Code, objMessage)
      rObjACMS.Created_By = GeneralManager.GetCurrentUserID
      rObjACMS.LastUpdated_By = GeneralManager.GetCurrentUserID
      If objACMSTemp IsNot Nothing Then
        rObjACMS.Password = objACMSTemp.Password
        rObjACMS.Created_By = objACMSTemp.Created_By
        rObjACMS.Creation_Date = objACMSTemp.Creation_Date
      End If

      Call ACMSDB.DeleteUser(rObjACMS, rMassDisabled, objMessage)
      If rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'ApprovalManager.DeleteApproval(rObjACMS.System_Code, rObjACMS.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjACMS.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then
          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjACMS.Company_Code
          objHistory.System_Code = rObjACMS.System_Code
          objHistory.User_ID_Value = rObjACMS.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjACMS.Deleted.ToString

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjACMS.Effective_Date, rObjACMS.Effective_Time)
        End If
        objSystemAccess.User_ID = rObjACMS.User_ID
        objSystemAccess.Employee_ID = rObjACMS.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjACMS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjACMS.Effective_Date & " " & rObjACMS.Effective_Time)
        objSystemAccess.Request_Remarks = rObjACMS.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If

      '--- release lock
      'If (rObjACMS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjACMS.Section_ID
      objLocking.Record_ID = rObjACMS.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      ' End If

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjACMS As ACMS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjACMS.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjACMS.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjACMS.Deleted = False
      'rObjACMS.Action = "UPDATE"
      rObjACMS.Action = GeneralManager.GetRequestReactivate
      objMessage = ACMSManager.InsertUpdateUser(rObjACMS)
      'Call ACMSDB.ReactivateUser(rObjACMS, objMessage)

      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjACMS.Company_Code
      'objHistory.System_Code = rObjACMS.System_Code
      'objHistory.User_ID_Value = rObjACMS.User_ID
      'objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Status_Value = rObjACMS.Deleted.ToString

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

    dtsThis = ACMSDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function TransferUser(ByVal rObjACMS As ACMS) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As ACMS
    Try
      'Transfer ACMS User
      rObjACMS.Action = "UPDATE"
      objUser = ACMSManager.GetUser(rObjACMS.System_Code, "", rObjACMS.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjACMS.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjACMS.Action = "INSERT"
        End If
      End If
      rObjACMS.Source_Table_Type = ""
      ACMSDB.InsertUpdateUser(rObjACMS, objMessage)
      rObjACMS.Source_Table_Type = GeneralManager.GetTemporaryTable
      ACMSDB.DeleteUser(rObjACMS, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjACMS.System_Code, rObjACMS.User_ID)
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

  Public Shared Function GetUserGroupList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = ACMSDB.GetUserGroupList(rStrSystemCode, EnmFunctionAccessMode.LimitedAccessAdmin, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetUserGroups(ByVal rStrSystemCode As String, ByVal rStrUserGroupID As String, ByVal rStrUserGroupName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ACMS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstACMS As List(Of ACMS) = New List(Of ACMS)

    Try

      rObjMessage = New MessageObject()
      lstACMS = ACMSDB.GetUserGroups(rStrSystemCode, rStrUserGroupID, rStrUserGroupName, rObjMessage, rStrSort)
      Return lstACMS

    Catch ex As Exception
      Return lstACMS
      Throw
    End Try

  End Function

  Public Shared Function GetAdminUserGroups(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of ACMS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstACMS As List(Of ACMS) = New List(Of ACMS)

    Try

      rObjMessage = New MessageObject()
      lstACMS = ACMSDB.GetUserGroupsByAccess(rStrSystemCode, EnmFunctionAccessMode.Admin, rObjMessage)
      Return lstACMS

    Catch ex As Exception
      Return lstACMS
      Throw
    End Try

  End Function

  Public Shared Function GetLimitedAdminUserGroups(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As List(Of ACMS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstACMS As List(Of ACMS) = New List(Of ACMS)

    Try

      rObjMessage = New MessageObject()
      lstACMS = ACMSDB.GetUserGroupsByAccess(rStrSystemCode, EnmFunctionAccessMode.LimitedAccessAdmin, rObjMessage)
      Return lstACMS

    Catch ex As Exception
      Return lstACMS
      Throw
    End Try

  End Function

  Public Shared Function GetUserGroup(ByVal rStrSystemCode As String, ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject) As ACMS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objACMS As ACMS = Nothing

    Try

      rObjMessage = New MessageObject()
      objACMS = ACMSDB.GetUserGroup(rStrSystemCode, rStrUserGroupID, rObjMessage)

      If CInt(EnmMenuAccessMode.Master And objACMS.Menu_Access_Mode) = EnmMenuAccessMode.Master Then
        objACMS.Menu_Master = True
      Else
        objACMS.Menu_Master = False
      End If
      If CInt(EnmMenuAccessMode.Maintenance And objACMS.Menu_Access_Mode) = EnmMenuAccessMode.Maintenance Then
        objACMS.Menu_Maintenance = True
      Else
        objACMS.Menu_Maintenance = False
      End If

      If CInt(EnmMenuAccessMode.Tools And objACMS.Menu_Access_Mode) = EnmMenuAccessMode.Tools Then
        objACMS.Menu_Tools = True
      Else
        objACMS.Menu_Tools = False
      End If

      If CInt(EnmMenuAccessMode.Report And objACMS.Menu_Access_Mode) = EnmMenuAccessMode.Report Then
        objACMS.Menu_Reports = True
      Else
        objACMS.Menu_Reports = False
      End If

      If CInt(EnmMenuAccessMode.Setup And objACMS.Menu_Access_Mode) = EnmMenuAccessMode.Setup Then
        objACMS.Menu_Setup = True
      Else
        objACMS.Menu_Setup = False
      End If

      If CInt(EnmFormAccessMode.Basis And objACMS.Form_Access_Mode) = EnmFormAccessMode.Basis Then
        objACMS.Form_Basis = True
      Else
        objACMS.Form_Basis = False
      End If

      If CInt(EnmFormAccessMode.ContainerSize And objACMS.Form_Access_Mode) = EnmFormAccessMode.ContainerSize Then
        objACMS.Form_Container_Size = True
      Else
        objACMS.Form_Container_Size = False
      End If

      If CInt(EnmFormAccessMode.ContractTerms And objACMS.Form_Access_Mode) = EnmFormAccessMode.ContractTerms Then
        objACMS.Form_Contract_Terms = True
      Else
        objACMS.Form_Contract_Terms = False
      End If

      If CInt(EnmFormAccessMode.Country And objACMS.Form_Access_Mode) = EnmFormAccessMode.Country Then
        objACMS.Form_Country = True
      Else
        objACMS.Form_Country = False
      End If

      If CInt(EnmFormAccessMode.Currency And objACMS.Form_Access_Mode) = EnmFormAccessMode.Currency Then
        objACMS.Form_Currency = True
      Else
        objACMS.Form_Currency = False
      End If

      If CInt(EnmFormAccessMode.Packing And objACMS.Form_Access_Mode) = EnmFormAccessMode.Packing Then
        objACMS.Form_Packing = True
      Else
        objACMS.Form_Packing = False
      End If

      If CInt(EnmFormAccessMode.PaymentTerms And objACMS.Form_Access_Mode) = EnmFormAccessMode.PaymentTerms Then
        objACMS.Form_Payment_Terms = True
      Else
        objACMS.Form_Payment_Terms = False
      End If

      If CInt(EnmFormAccessMode.Port And objACMS.Form_Access_Mode) = EnmFormAccessMode.Port Then
        objACMS.Form_Port = True
      Else
        objACMS.Form_Port = False
      End If

      If CInt(EnmFormAccessMode.Product And objACMS.Form_Access_Mode) = EnmFormAccessMode.Product Then
        objACMS.Form_Product = True
      Else
        objACMS.Form_Product = False
      End If

      If CInt(EnmFormAccessMode.ProductGroup And objACMS.Form_Access_Mode) = EnmFormAccessMode.ProductGroup Then
        objACMS.Form_Product_Group = True
      Else
        objACMS.Form_Product_Group = False
      End If

      If CInt(EnmFormAccessMode.ProductGroupPacking And objACMS.Form_Access_Mode) = EnmFormAccessMode.ProductGroupPacking Then
        objACMS.Form_Product_Group_Packing = True
      Else
        objACMS.Form_Product_Group_Packing = False
      End If

      If CInt(EnmFormAccessMode.ProductGroupUOM And objACMS.Form_Access_Mode) = EnmFormAccessMode.ProductGroupUOM Then
        objACMS.Form_Product_Group_UOM = True
      Else
        objACMS.Form_Product_Group_UOM = False
      End If

      If CInt(EnmFormAccessMode.TradeOffice And objACMS.Form_Access_Mode) = EnmFormAccessMode.TradeOffice Then
        objACMS.Form_Trade_Office = True
      Else
        objACMS.Form_Trade_Office = False
      End If

      If CInt(EnmFormAccessMode.UnitOfMeasurement And objACMS.Form_Access_Mode) = EnmFormAccessMode.UnitOfMeasurement Then
        objACMS.Form_Unit_of_Measurement = True
      Else
        objACMS.Form_Unit_of_Measurement = False
      End If

      If CInt(EnmFormAccessMode.Vessel And objACMS.Form_Access_Mode) = EnmFormAccessMode.Vessel Then
        objACMS.Form_Vessel = True
      Else
        objACMS.Form_Vessel = False
      End If

      If CInt(EnmFormAccessMode.WeightQuality And objACMS.Form_Access_Mode) = EnmFormAccessMode.WeightQuality Then
        objACMS.Form_Weight_Quality = True
      Else
        objACMS.Form_Weight_Quality = False
      End If

      If CInt(EnmFormAccessMode.ContractEnquiry And objACMS.Form_Access_Mode) = EnmFormAccessMode.ContractEnquiry Then
        objACMS.Form_Contract_Enquiry = True
      Else
        objACMS.Form_Contract_Enquiry = False
      End If

      If CInt(EnmFormAccessMode.Contract And objACMS.Form_Access_Mode) = EnmFormAccessMode.Contract Then
        objACMS.Form_Contract = True
      Else
        objACMS.Form_Contract = False
      End If

      If CInt(EnmFormAccessMode.BLUpdating And objACMS.Form_Access_Mode) = EnmFormAccessMode.BLUpdating Then
        objACMS.Form_Bl_Updating = True
      Else
        objACMS.Form_Bl_Updating = False
      End If

      If CInt(EnmFormAccessMode.ConfirmSCPC And objACMS.Form_Access_Mode) = EnmFormAccessMode.ConfirmSCPC Then
        objACMS.Form_Confirm_SCPC = True
      Else
        objACMS.Form_Confirm_SCPC = False
      End If

      If CInt(EnmFormAccessMode.ExportFPS And objACMS.Form_Access_Mode) = EnmFormAccessMode.ExportFPS Then
        objACMS.Form_Export_FPS = True
      Else
        objACMS.Form_Export_FPS = False
      End If

      If CInt(EnmFormAccessMode.ContractReport And objACMS.Form_Access_Mode) = EnmFormAccessMode.ContractReport Then
        objACMS.Form_Contract_Report = True
      Else
        objACMS.Form_Contract_Report = False
      End If

      If CInt(EnmFormAccessMode.ContractListing And objACMS.Form_Access_Mode) = EnmFormAccessMode.ContractListing Then
        objACMS.Form_Contract_Listing = True
      Else
        objACMS.Form_Contract_Listing = False
      End If

      If CInt(EnmFormAccessMode.DefaultValueSetup And objACMS.Form_Access_Mode) = EnmFormAccessMode.DefaultValueSetup Then
        objACMS.Form_Default_Value_Setup = True
      Else
        objACMS.Form_Default_Value_Setup = False
      End If

      If CInt(EnmFormAccessMode.UserGroupAccessRights And objACMS.Form_Access_Mode) = EnmFormAccessMode.UserGroupAccessRights Then
        objACMS.Form_User_Group_Access_Rights = True
      Else
        objACMS.Form_User_Group_Access_Rights = False
      End If

      If CInt(EnmFormAccessMode.ResetUserPassword And objACMS.Form_Access_Mode) = EnmFormAccessMode.ResetUserPassword Then
        objACMS.Form_Reset_User_Password = True
      Else
        objACMS.Form_Reset_User_Password = False
      End If

      If CInt(EnmFormAccessMode.UserSetup And objACMS.Form_Access_Mode) = EnmFormAccessMode.UserSetup Then
        objACMS.Form_User_Setup = True
      Else
        objACMS.Form_User_Setup = False
      End If

      ' End of Form

      ' Function
      If CInt(EnmFunctionAccessMode.CreateUpdateContract And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.CreateUpdateContract Then
        objACMS.Function_Create_Update_Contract = True
      Else
        objACMS.Function_Create_Update_Contract = False
      End If

      If CInt(EnmFunctionAccessMode.CopyContract And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.CopyContract Then
        objACMS.Function_Copy_Contract = True
      Else
        objACMS.Function_Copy_Contract = False
      End If

      If CInt(EnmFunctionAccessMode.DefaultContract And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.DefaultContract Then
        objACMS.Function_Default_Contract = True
      Else
        objACMS.Function_Default_Contract = False
      End If

      If CInt(EnmFunctionAccessMode.DeleteContract And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.DeleteContract Then
        objACMS.Function_Delete_Contract = True
      Else
        objACMS.Function_Delete_Contract = False
      End If

      If CInt(EnmFunctionAccessMode.SplitContract And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.SplitContract Then
        objACMS.Function_Split_Contract = True
      Else
        objACMS.Function_Split_Contract = False
      End If

      If CInt(EnmFunctionAccessMode.GenerateDraftContract And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.GenerateDraftContract Then
        objACMS.Function_Generate_Draft_Contract = True
      Else
        objACMS.Function_Generate_Draft_Contract = False
      End If

      If CInt(EnmFunctionAccessMode.LinkUnlinkContract And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.LinkUnlinkContract Then
        objACMS.Function_Link_Unlink_Contract = True
      Else
        objACMS.Function_Link_Unlink_Contract = False
      End If

      If CInt(EnmFunctionAccessMode.UpdateGoldenRulesSupplierPrice And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.UpdateGoldenRulesSupplierPrice Then
        objACMS.Function_Update_Golden_Rules_Price = True
      Else
        objACMS.Function_Update_Golden_Rules_Price = False
      End If

      If CInt(EnmFunctionAccessMode.MatchUnmatchedQty And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.MatchUnmatchedQty Then
        objACMS.Function_Match_Unmatched_Qty = True
      Else
        objACMS.Function_Match_Unmatched_Qty = False
      End If

      If CInt(EnmFunctionAccessMode.ContractAudit And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.ContractAudit Then
        objACMS.Function_Contract_Audit = True
      Else
        objACMS.Function_Contract_Audit = False
      End If

      ' User Setup Function
      If CInt(EnmFunctionAccessMode.Admin And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.Admin Then
        objACMS.Function_Admin = True
      Else
        objACMS.Function_Admin = False
      End If

      If CInt(EnmFunctionAccessMode.LimitedAccessAdmin And objACMS.Function_Access_Mode) = EnmFunctionAccessMode.LimitedAccessAdmin Then
        objACMS.Function_Limited_Admin = True
      Else
        objACMS.Function_Limited_Admin = False
      End If
      Return objACMS

    Catch ex As Exception
      Return objACMS
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateUserGroup(ByVal rObjACMS As ACMS) As MessageObject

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
    Dim intMenuAccessMode As Integer = 0
    Dim intFormAccessMode As Integer = 0
    Dim intFunctionAccessMode As Integer = 0
    Try

      objMessage = New MessageObject()

      ' Menu
      If rObjACMS.Menu_Master = True Then intMenuAccessMode += EnmMenuAccessMode.Master
      If rObjACMS.Menu_Maintenance = True Then intMenuAccessMode += EnmMenuAccessMode.Maintenance
      If rObjACMS.Menu_Tools Then intMenuAccessMode += EnmMenuAccessMode.Tools
      If rObjACMS.Menu_Reports Then intMenuAccessMode += EnmMenuAccessMode.Report
      If rObjACMS.Menu_Setup Then intMenuAccessMode += EnmMenuAccessMode.Setup

      ' Form
      ' Master
      If rObjACMS.Form_Basis = True Then intFormAccessMode += EnmFormAccessMode.Basis
      If rObjACMS.Form_Business_Partner = True Then intFormAccessMode += EnmFormAccessMode.BusinessPartner
      If rObjACMS.Form_Container_Size = True Then intFormAccessMode += EnmFormAccessMode.ContainerSize
      If rObjACMS.Form_Contract_Terms = True Then intFormAccessMode += EnmFormAccessMode.ContractTerms
      If rObjACMS.Form_Country = True Then intFormAccessMode += EnmFormAccessMode.Country
      If rObjACMS.Form_Currency = True Then intFormAccessMode += EnmFormAccessMode.Currency
      If rObjACMS.Form_Packing = True Then intFormAccessMode += EnmFormAccessMode.Packing
      If rObjACMS.Form_Payment_Terms = True Then intFormAccessMode += EnmFormAccessMode.PaymentTerms
      If rObjACMS.Form_Port = True Then intFormAccessMode += EnmFormAccessMode.Port
      If rObjACMS.Form_Product = True Then intFormAccessMode += EnmFormAccessMode.Product
      If rObjACMS.Form_Product_Group = True Then intFormAccessMode += EnmFormAccessMode.ProductGroup
      If rObjACMS.Form_Product_Group_Packing = True Then intFormAccessMode += EnmFormAccessMode.ProductGroupPacking
      If rObjACMS.Form_Product_Group_UOM = True Then intFormAccessMode += EnmFormAccessMode.ProductGroupUOM
      If rObjACMS.Form_Trade_Office = True Then intFormAccessMode += EnmFormAccessMode.TradeOffice
      If rObjACMS.Form_Unit_of_Measurement = True Then intFormAccessMode += EnmFormAccessMode.UnitOfMeasurement
      If rObjACMS.Form_Vessel = True Then intFormAccessMode += EnmFormAccessMode.Vessel
      If rObjACMS.Form_Weight_Quality = True Then intFormAccessMode += EnmFormAccessMode.WeightQuality
      ' Maintenance
      If rObjACMS.Form_Contract_Enquiry = True Then intFormAccessMode += EnmFormAccessMode.ContractEnquiry
      If rObjACMS.Form_Contract = True Then intFormAccessMode += EnmFormAccessMode.Contract
      ' Tools
      If rObjACMS.Form_Bl_Updating = True Then intFormAccessMode += EnmFormAccessMode.BLUpdating
      If rObjACMS.Form_Confirm_SCPC = True Then intFormAccessMode += EnmFormAccessMode.ConfirmSCPC
      If rObjACMS.Form_Export_FPS = True Then intFormAccessMode += EnmFormAccessMode.ExportFPS
      ' Report
      If rObjACMS.Form_Contract_Report = True Then intFormAccessMode += EnmFormAccessMode.ContractReport
      If rObjACMS.Form_Contract_Listing = True Then intFormAccessMode += EnmFormAccessMode.ContractListing
      ' Setup
      If rObjACMS.Form_Default_Value_Setup = True Then intFormAccessMode += EnmFormAccessMode.DefaultValueSetup
      If rObjACMS.Form_User_Group_Access_Rights = True Then intFormAccessMode += EnmFormAccessMode.UserGroupAccessRights
      If rObjACMS.Form_Reset_User_Password = True Then intFormAccessMode += EnmFormAccessMode.ResetUserPassword
      If rObjACMS.Form_User_Setup = True Then intFormAccessMode += EnmFormAccessMode.UserSetup

      ' Function
      If rObjACMS.Function_Create_Update_Contract = True Then intFunctionAccessMode += EnmFunctionAccessMode.CreateUpdateContract
      If rObjACMS.Function_Copy_Contract = True Then intFunctionAccessMode += EnmFunctionAccessMode.CopyContract
      If rObjACMS.Function_Default_Contract = True Then intFunctionAccessMode += EnmFunctionAccessMode.DefaultContract
      If rObjACMS.Function_Delete_Contract = True Then intFunctionAccessMode += EnmFunctionAccessMode.DeleteContract
      If rObjACMS.Function_Split_Contract = True Then intFunctionAccessMode += EnmFunctionAccessMode.SplitContract

      If rObjACMS.Function_Generate_Draft_Contract = True Then intFunctionAccessMode += EnmFunctionAccessMode.GenerateDraftContract
      If rObjACMS.Function_Link_Unlink_Contract = True Then intFunctionAccessMode += EnmFunctionAccessMode.LinkUnlinkContract
      If rObjACMS.Function_Update_Golden_Rules_Price = True Then intFunctionAccessMode += EnmFunctionAccessMode.UpdateGoldenRulesSupplierPrice
      If rObjACMS.Function_Match_Unmatched_Qty = True Then intFunctionAccessMode += EnmFunctionAccessMode.MatchUnmatchedQty

      If rObjACMS.Function_Contract_Audit = True Then intFunctionAccessMode += EnmFunctionAccessMode.ContractAudit
      'User Setup
      If rObjACMS.Function_Limited_Admin Then intFunctionAccessMode += EnmFunctionAccessMode.LimitedAccessAdmin
      If rObjACMS.Function_Admin Then intFunctionAccessMode += EnmFunctionAccessMode.Admin

      rObjACMS.Menu_Access_Mode = intMenuAccessMode
      rObjACMS.Form_Access_Mode = intFormAccessMode
      rObjACMS.Function_Access_Mode = intFunctionAccessMode

      rObjACMS.Created_By = GeneralManager.GetCurrentUserID
      rObjACMS.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      rObjACMS.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjACMS.LastUpdated_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

      Call ACMSDB.InsertUpdateUserGroup(rObjACMS, objMessage)

      '--- release lock
      If (rObjACMS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjACMS.Section_ID
        objLocking.Record_ID = rObjACMS.User_ID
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

