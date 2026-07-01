Imports System.Collections.Concurrent
Imports System.Configuration
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.IO
Imports System.IO.Compression
Imports System.Net
Imports System.Net.Mail
Imports System.Reflection
Imports System.Resources
Imports System.Security.Cryptography
Imports System.Text
Imports System.Threading
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Xml.Serialization
Imports CustomControl
Imports Newtonsoft.Json
Imports NPOI.SS.UserModel

Public Class GeneralManager

#Region "Get Configuration"

    'Public Shared intEmailCounter As Int32 = 1
    'Public Shared dtLastEmailSent As Date
    'Public Shared intDelayEmailinSecond As Int32 = 2
    Public Shared SiteName As String = ""

    'read config from Sys_Configuration
    Public Shared AllItems As Dictionary(Of String, String) = SysConfigurationDB.GetSysConfigurations(GetCurrentCompanyCode(), Nothing)


    Public Shared Function Items(ByVal rStrKey As String, Optional ByVal rStrDefault As String = "") As String
        'Dim AllItems As Dictionary(Of String, String) = DBCacheManager.GetCache(DBCacheManager.CacheType.SysConfig)
        'If AllItems.TryGetValue(rStrKey, "") Then
        '  Return AllItems.Item(rStrKey)
        'Else
        '  Return rStrDefault
        'End If
        If AllItems.ContainsKey(rStrKey) Then Return AllItems(rStrKey)
        Return rStrDefault
    End Function

    Public Shared Function SetConfig(ByVal rStrCode As String, ByVal rStrValue As String) As MessageObject
        Dim objMessage As New MessageObject()
        SysConfigurationDB.SetSysConfigurations(GetCurrentCompanyCode(), rStrCode, rStrValue, objMessage)
        If objMessage.MsgCode = "" Then AllItems(rStrCode) = rStrValue
        Return objMessage
    End Function

    'Private Shared ReadOnly Property PreConfiguration(ByVal rStrVar As String) As String

    '  '-----------------------------------------------------------------------------------------
    '  '---  1. This section returns pre-configured value.                                     ---
    '  '---  2. Some of the values are based on:                                              ---
    '  '---     a. User Level (different user may have different setting).                    ---
    '  '---     b. Application Level  (all users have settings).                              ---
    '  '---  3. Please take note that this may be modified in the future.                     ---
    '  '-----------------------------------------------------------------------------------------
    '  Get
    '    Dim strResult As String = ""
    '    strResult = Items(rStrVar, "")
    '    If strResult = "" Then strResult = DefaultValue(rStrVar)
    '    Return strResult
    '  End Get
    'End Property

    'Private Shared ReadOnly Property DefaultValue(ByVal rStrVar As String) As String

    '  Get
    '    Select Case rStrVar
    '      Case "MULTI_LANGUAGES"
    '        Return "Y"
    '      Case "UPPERCASE_CODE"
    '        Return "Y"
    '      Case "DATETIME_ENTRY_FORMAT"
    '        Return "dd-MMM-yyyy"
    '      Case "DATETIME_READONLY_FORMAT"
    '        Return "dd-MMM-yyyy - HH:mm"
    '      Case "DATETIME_FULL_FORMAT"
    '        Return "dd-MMM-yyyy HH:mm"
    '      Case "DATETIME_SAVE_FORMAT"
    '        Return "dd-MMM-yyyy HH:mm:ss.FFF"
    '      Case "TIME_ENTRY_FORMAT"
    '        Return "HH:mm"
    '      Case "NUMERIC_2DEC_ENTRY_FORMAT"
    '        Return "{0:#,###0.00}"
    '      Case "NUMERIC_4DEC_ENTRY_FORMAT"
    '        Return "{0:#,###0.0000}"
    '      Case "REGULAR_EXPRESSION_VALIDATOR_URL"
    '        Return "^[a-zA-Z0-9\-.]{1,255}$"
    '      Case "REGULAR_EXPRESSION_VALIDATOR_PASSWORD"
    '        Return "[a-zA-Z0-9]{6,12}" '--- from 6 to 12 characters in length, and can consists of uppercase, lowercase and numeric characters 
    '      Case "REGULAR_EXPRESSION_VALIDATOR_EMAIL"
    '        Return "\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
    '      Case "REGULAR_EXPRESSION_VALIDATOR_NUMBERS"
    '        Return "^\d+$"
    '      Case "LOCK_PERIOD_SECONDS"
    '        Return "1200" '--- later change to 1200 seconds = 20 minutes
    '      Case "LOCK_EXTENSION_PERIOD_SECONDS"
    '        Return "600" '--- later change to 600 seconds = 10 minutes
    '      Case "LOCK_GRACE_SECONDS"
    '        Return "600" '--- later change to 600 seconds = 10 minutes
    '      Case "LOCK_WARNING_SECONDS"
    '        Return "900" '--- later change to 900 seconds = 15 minutes
    '      Case "DROPDOWN_TIMESPAN_MINUTES"
    '        Return "10"
    '      Case "SQL_LOCKING_TIMEOUT_SECOND"
    '        Return "5"
    '      Case "SECURITY_ACCESSCONTROL_TIMESPAN_MINUTES"
    '        Return "10"
    '      Case "USER_BROWSE_STATUS_DEFAULT"
    '        Return "A"
    '      Case "COMPANY_BROWSE_STATUS_DEFAULT"
    '        Return "A"
    '      Case "MASTER_BROWSE_STATUS_DEFAULT"
    '        Return "A"
    '      Case "INVENTORY_BROWSE_STATUS_DEFAULT"
    '        Return "A"
    '      Case "ACCESSCONTROL_BROWSE_TYPE_DEFAULT"
    '        Return ""
    '      Case "ACCESSCONTROL_BROWSE_ACCESS_DEFAULT"
    '        Return ""
    '      Case "ACCESSCONTROL_ENTRY_TYPE_DEFAULT"
    '        Return ""
    '      Case "ACCESSCONTROL_ENTRY_STATUS_DEFAULT"
    '        Return "A"
    '      Case "AUTO_NUMBER_USERHEAD"
    '        Return "N"
    '      Case "AUTO_NUMBER_MENUHEAD"
    '        Return "Y"
    '      Case "AUTO_NUMBER_MASTERSYSTEM"
    '        Return "Y"
    '      Case "AUTO_NUMBER_INVENTORYHEAD"
    '        Return "Y"
    '      Case "CULTURE_CODE"
    '        Return "en-US"
    '      Case "PASSWORD_LENGTH"
    '        Return "6"
    '      Case "YES_CODE"
    '        Return "Y"
    '      Case "NO_CODE"
    '        Return "N"
    '      Case "STATUS_ACTIVE"
    '        Return "A"
    '      Case "STATUS_INACTIVE"
    '        Return "I"
    '      Case "STATUS_PENDING"
    '        Return "P"
    '      Case "STATUS_PENDING_HOD"
    '        Return "H"
    '      Case "STATUS_PENDING_CORP_SEC_APPROVAL"
    '        Return "S"
    '      Case "STATUS_ACTIVE_OR_PARTIAL"
    '        Return "AT"
    '      Case "SYSTEM"
    '        Return "SYSTEM"
    '      Case "GROUP_LIMITEDADMIN"
    '        Return "LIMITEDADMIN"
    '      Case "GROUP_ALLMODULES"
    '        Return "ALLMODULES"
    '      Case "GROUP_APPROVER"
    '        Return "APPROVER"
    '      Case "GROUP_HR"
    '        Return "HRGROUP"
    '      Case "GROUP_HRMANAGER"
    '        Return "HRMANAGER"
    '      Case "GROUP_REQUESTER"
    '        Return "REQUESTER"
    '      Case "GROUP_IT"
    '        Return "ITGROUP"
    '      Case "GROUP_ITEMPROVIDER"
    '        Return "ITEMPROVIDER"
    '      Case "GROUP_ADMIN"
    '        Return "ADMINGROUP"
    '      Case "GROUP_ITEMPROVIDERIT"
    '        Return "ITEMPROVDRIT"
    '      Case "GROUP_ITEMPROVIDERHR"
    '        Return "ITEMPROVDRHR"
    '      Case "GROUP_ITEMPROVIDERCS"
    '        Return "ITEMPROVDRCS"
    '      Case "GROUP_ITEMREVIEWERIT"
    '        Return "ITEMREVWRIT"
    '      Case "GROUP_ITEMREVIEWERHR"
    '        Return "ITEMREVWRHR"
    '      Case "GROUP_ITEMREVIEWERCS"
    '        Return "ITEMREVWRCS"
    '      Case "GROUP_TOPMANAGEMENT"
    '        Return "TOPMGMT"
    '      Case "GROUP_VIEWALLREQUEST"
    '        Return "VIEWALLREQ"
    '      Case "GROUP_REQUESTERCOMMON"
    '        Return "REQUESTERCMN"
    '      Case "GROUP_REQUESTERHR"
    '        Return "REQUESTERHR"
    '      Case "GROUP_REQUESTERCS"
    '        Return "REQUESTERCS"
    '      Case "VERSION"
    '        Return "2.1.0.0.2"
    '      Case "REQUEST_NEW"
    '        Return "N"
    '      Case "REQUEST_MODIFY"
    '        Return "M"
    '      Case "REQUEST_DELETE"
    '        Return "D"
    '      Case "REQUEST_DISABLE"
    '        Return "S"
    '      Case "REQUEST_MASS_DELETE"
    '        Return "E"
    '      Case "REQUEST_REACTIVATE"
    '        Return "R"
    '      Case "REQUEST_RESET_PASSWORD"
    '        Return "P"
    '      Case "REQUEST_STATUS_NEW"
    '        Return "N"
    '      Case "REQUEST_STATUS_PENDING_REVIEW"
    '        Return "D"
    '      Case "REQUEST_STATUS_PENDING_HOD"
    '        Return "P"
    '      Case "REQUEST_STATUS_PENDING_APPOWNER"
    '        Return "V"
    '      Case "REQUEST_STATUS_PENDING_TOPMGMT"
    '        Return "T"
    '      Case "REQUEST_STATUS_PENDING_EFFECTIVEDATE"
    '        Return "E"
    '      Case "REQUEST_STATUS_PENDING_HANDOVER"
    '        Return "H"
    '      Case "REQUEST_STATUS_REJECTED"
    '        Return "R"
    '      Case "REQUEST_STATUS_CANCELLED"
    '        Return "I"
    '      Case "APPROVAL_STATUS_INACTIVE"
    '        Return "I"
    '      Case "APPROVAL_STATUS_PENDING"
    '        Return "P"
    '      Case "APPROVAL_STATUS_PENDING_HOD"
    '        Return "H"
    '      Case "APPROVAL_STATUS_APPROVED"
    '        Return "A"
    '      Case "APPROVAL_STATUS_REJECTED"
    '        Return "R"
    '      Case "APPROVAL_STATUS_REVIEW"
    '        Return "V"
    '      Case "APPROVAL_STATUS_APPROVED_WITH_EFFECTIVE_DATE"
    '        Return "W"
    '      Case "CONDITION_NO_APPROVAL"
    '        Return "00"
    '      Case "CONDITION_ONE_LEVEL"
    '        Return "10"
    '      Case "CONDITION_TWO_LEVEL_AND"
    '        Return "20"
    '      Case "CONDITION_TWO_LEVEL_OR"
    '        Return "21"
    '      Case "HOD"
    '        Return "HOD"
    '      Case "SUP"
    '        Return "SUP"
    '      Case "TS"
    '        Return "TS"
    '      Case "ITEM_PHYSICAL"
    '        Return "P"
    '      Case "ITEM_NONPHYSICAL"
    '        Return "N"
    '      Case "ITEM_ELEAVE"
    '        Return "ELEAVE"
    '      Case "ITEM_RCS"
    '        Return "RCS"
    '      Case "ITEM_FILTER_COMMON"
    '        Return "COMMON"
    '      Case "ITEM_FILTER_HR"
    '        Return "HR"
    '      Case "ITEM_FILTER_CS"
    '        Return "CS"
    '      Case "REQUESTITEM_ACTION_REVOKE"
    '        Return "V"
    '      Case "REQUESTITEM_ACTION_REQUEST"
    '        Return "Q"
    '      Case "REQUESTITEM_STATUS_ACTIVE"
    '        Return "A"
    '      Case "REQUESTITEM_STATUS_FULFILLED", "REQUEST_STATUS_COMPLETED"
    '        Return "F"
    '      Case "REQUESTITEM_STATUS_INACTIVE"
    '        Return "I"
    '      Case "REQUESTITEM_STATUS_PENDING"
    '        Return "P"
    '      Case "REQUESTITEM_STATUS_REJECTED"
    '        Return "R"
    '      Case "REQUESTITEM_STATUS_DRAFT"
    '        Return "D"
    '      Case "REQUESTITEM_DETAIL_STATUS_ACTIVE"
    '        Return "A"
    '      Case "REQUESTITEM_DETAIL_STATUS_FULFILLED"
    '        Return "F"
    '      Case "REQUESTITEM_DETAIL_STATUS_PARTIAL"
    '        Return "T"
    '      Case "REQUESTITEM_BANKTOKEN_STATUS_NOCHANGE"
    '        Return "N"
    '      Case "REQUESTITEM_BANKTOKEN_STATUS_ADD"
    '        Return "A"
    '      Case "REQUESTITEM_BANKTOKEN_STATUS_UPDATE"
    '        Return "U"
    '      Case "REQUESTITEM_BANKTOKEN_STATUS_REVOKE"
    '        Return "R"
    '      Case "ITEMPROVIDERREVIEW_STATUS_PENDING"
    '        Return "P"
    '      Case "ITEMPROVIDERREVIEW_STATUS_REVIEWED"
    '        Return "V"
    '      Case "ITEMPROVIDERREVIEW_STATUS_REJECT"
    '        Return "R"
    '      Case "HANDOVERITEM_STATUS_ACTIVE"
    '        Return "A"
    '      Case "HANDOVERITEM_STATUS_CLOSED"
    '        Return "C"
    '      Case "HANDOVERITEM_STATUS_INACTIVE"
    '        Return "I"
    '      Case "HANDOVERITEM_STATUS_FULFILLED"
    '        Return "F"
    '      Case "HANDOVERITEM_DETAIL_STATUS_PROCESSING"
    '        Return "P"
    '      Case "HANDOVERITEM_DETAIL_STATUS_PENDING_COLLECTION"
    '        Return "C"
    '      Case "HANDOVERITEM_DETAIL_STATUS_ISSUED"
    '        Return "I"
    '      Case "HANDOVERITEM_DETAIL_STATUS_DAMAGED"
    '        Return "D"
    '      Case "HANDOVERITEM_DETAIL_STATUS_LOST"
    '        Return "L"
    '      Case "HANDOVERITEM_DETAIL_STATUS_RETURNED"
    '        Return "R"
    '      Case "HANDOVERITEM_DETAIL_STATUS_CANCEL"
    '        Return "X"
    '      Case "CONTROL_CHECKBOX"
    '        Return "CHK"
    '      Case "CONTROL_DROPDOWN"
    '        Return "DDL"
    '      Case "ITEMPROVIDER_IT"
    '        Return "ITHD"
    '      Case "ITEMPROVIDER_HR"
    '        Return "HRADM"
    '      Case "ITEMPROVIDER_CS"
    '        Return "CORSEC"
    '      Case "EXITCLEARANCEHANDLER_IMMSUP"
    '        Return "IMMSUP"
    '      Case "EXITCLEARANCEHANDLER_HR"
    '        Return "HRADMPR"
    '      Case "EXITCLEARANCEHANDLER_CORSEC"
    '        Return "CORSEC"
    '      Case "EXITCLEARANCEHANDLER_ITHD"
    '        Return "ITHD"
    '      Case "EXITCLEARANCEHANDLER_Admin"
    '        Return "ADM"
    '      Case "EXITCLEARANCE_STATUS_COMPLETED"
    '        Return "C"
    '      Case "ITEMCUSTOM_BANK"
    '        Return "BANK"
    '      Case "ITEMCUSTOM_COMPANY"
    '        Return "COMPANY"
    '      Case "ITEMCUSTOM_RIGHTS"
    '        Return "RIGHTS"
    '      Case "ITEM_CATEGORY_MOBILEPHONE"
    '        Return "MPHONE"
    '      Case "ITEM_CATEGORY_CABINETKEY"
    '        Return "CABKEY"
    '      Case "ITEM_CATEGORY_BANKTOKEN"
    '        Return "CSBNKTOK"
    '      Case "ITEM_BUSINESS_APPLICATION"
    '        Return "ITSTDBA"
    '      Case "ITEM_CATEGORY_SHAREFOLDER"
    '        Return "ITSF"
    '      Case "ITEM_MOBILEPHONE_STATUS_ISSUED"
    '        Return "I"
    '      Case "ITEM_MOBILEPHONE_STATUS_AVAILABLE"
    '        Return "A"
    '      Case "ITEM_MOBILEPLAN_STATUS_ISSUED"
    '        Return "I"
    '      Case "ITEM_MOBILEPLAN_STATUS_AVAILABLE"
    '        Return "A"
    '      Case "ITEM_BANKTOKEN_STATUS_ISSUED"
    '        Return "I"
    '      Case "ITEM_BANKTOKEN_STATUS_DAMAGED"
    '        Return "D"
    '      Case "ITEM_BANKTOKEN_STATUS_LOST"
    '        Return "L"
    '      Case "ITEM_BANKTOKEN_STATUS_RETURN"
    '        Return "R"
    '      Case "ITEM_BANKTOKEN_STATUS_AVAILABLE"
    '        Return "A"
    '      Case "ITEM_CORPORATECARD_STATUS_AVAILABLE"
    '        Return "A"
    '      Case "ITEM_CARPARK_STATUS_AVAILABLE"
    '        Return "A"
    '      Case "ITEM_CORPORATECARD_STATUS_RETURN"
    '        Return "R"
    '      Case "ITEM_CARPARK_STATUS_RETURN"
    '        Return "R"
    '      Case "ITEM_CARPARK_STATUS_DISPOSED"
    '        Return "X"
    '      Case "ITEM_MOBILEPHONE_STATUS_DISPOSED"
    '        Return "X"
    '      Case "ITEM_CORPORATECARD_STATUS_DISPOSED"
    '        Return "X"
    '      Case "ITEM_MOBILEPLAN_STATUS_TERMINATED"
    '        Return "T"
    '      Case "BANKTOKEN_ACCESS_ADMIN"
    '        Return "ADMN"
    '      Case "BANKTOKEN_ACCESS_APPROVER"
    '        Return "APPR"
    '      Case "BANKTOKEN_ACCESS_PREPARER"
    '        Return "PREP"
    '      Case "BANKTOKEN_ACCESS_VIEWER"
    '        Return "VIEW"
    '      Case "ITEM_MOBILEPHONE"
    '        Return "DEPTMPHONE"
    '      Case "ITEM_MOBILEPLAN"
    '        Return "DEPTMPLAN"
    '      Case "ITEM_CORPORATECARD"
    '        Return "CARD"
    '      Case "ITEM_CARPARK"
    '        Return "CARPARK"
    '      Case "ITEM_BANKTOKEN_PHYSICAL"
    '        Return "BTOKEN"
    '      Case "ITEM_BANKTOKEN_NONPHYSICAL"
    '        Return "BTOKENUPDATE"
    '      Case "TELP_EXT_STATUSISSUED"
    '        Return "I"
    '      Case "TELP_EXT_STATUSAVAILABLE"
    '        Return "A"
    '      Case "TOP_MENU"
    '        Return "1000"
    '      Case "TEMPORARY_TABLE"
    '        Return "_Temp"
    '      Case "EDIT_USER_INFO"
    '        Return "FALSE"
    '      Case "CAPTION_CURRENT_VALUE"
    '        Return "Current Value: "
    '      Case "MANAGEMENT_DEPARTMENT"
    '        Return "MGM"
    '      Case "WAIT_FOR_ACTIVATION"
    '        Return "Approved With Effective Date"
    '      Case "EXIT_REMINDER_SUPERVISOR_ITEMPROVIDER"
    '        Return "2"
    '      Case "EXIT_REMINDER_EMPLOYEE"
    '        Return "1"
    '      Case "SYSTEM_LOGIN_MODE_EMAIL"
    '        Return "EMAIL"
    '      Case "SYSTEM_LOGIN_MODE_LOCAL"
    '        Return "LOCAL"
    '      Case "ACCOUNT_ACTIVATION"
    '        Return "ACCAV"
    '      Case "ACCOUNT_ACTIVATION_REJECTED"
    '        Return "ACCAVRJ"
    '      Case "AUTO_CREATED"
    '        Return "AUCR"
    '      Case "CORP_SEC_APPROVE"
    '        Return "CSAV"
    '      Case "CORP_SEC_REJECT"
    '        Return "CSRJ"
    '      Case "HANDOVER_CANCELLED"
    '        Return "HACC"
    '      Case "HANDOVER_COMPLETED"
    '        Return "HACP"
    '      Case "HOD_APPROVE"
    '        Return "HODAP"
    '      Case "HOD_REJECT"
    '        Return "HODRJ"
    '      Case "HOD_TOPMGMT_APPROVE"
    '        Return "HODTMAP"
    '      Case "HOD_CS_APPROVE"
    '        Return "HODCSAP"
    '      Case "HOD_APPROVE_ACCOUNT_ACTIVATION"
    '        Return "HODAPACCAV"
    '      Case "ITEM_PROVIDER_HR_APPROVE"
    '        Return "IPHRAP"
    '      Case "ITEM_PROVIDER_HR_REJECT"
    '        Return "IPHRRJ"
    '      Case "ITEM_PROVIDER_IT_APPROVE"
    '        Return "IPITAP"
    '      Case "ITEM_PROVIDER_IT_REJECT"
    '        Return "IPITRJ"
    '      Case "ITEM_PROVIDER_CS_APPROVE"
    '        Return "IPCSAP"
    '      Case "ITEM_PROVIDER_CS_REJECT"
    '        Return "IPCSRJ"
    '      Case "ITEM_PROVIDER_REVIEW_DONE"
    '        Return "IPRVD"
    '      Case "REQUESTOR_CANCELLED"
    '        Return "RQCC"
    '      Case "REQUEST_COMPLETED"
    '        Return "RQCP"
    '      Case "REQUESTOR_SUBMIT"
    '        Return "RQSM"
    '      Case "REQUESTOR_SAVE"
    '        Return "RQSV"
    '      Case "TOPMGMT_APPROVE"
    '        Return "TMAP"
    '      Case "TOPMGMT_REJECT"
    '        Return "TMRJ"
    '      Case "EMPLOYEE_REVIEW"
    '        Return "N"
    '      Case "EMPLOYEE_STATUS_PENDING_REVIEW"
    '        Return "V"
    '      Case "EMPLOYEE_STATUS_REJECTED"
    '        Return "R"
    '      Case "EMPLOYEE_ACTION_INSERTED"
    '        Return "INST"
    '      Case "EMPLOYEE_ACTION_UPDATED"
    '        Return "UPDT"
    '      Case "EMPLOYEE_ACTION_APPROVED"
    '        Return "APPR"
    '      Case "EMPLOYEE_ACTION_REJECTED"
    '        Return "RJCT"
    '      Case "EMPLOYEE_ACTION_DELETEREJECTED"
    '        Return "DELT"
    '      Case Else
    '        GeneralManager.RedirectToErrorPage()
    '        Return ""
    '    End Select
    '  End Get
    'End Property


    Public Shared ReadOnly Property GetIsMultiLanguageStatusConfig() As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Multi Language Status Config.                             ---
        '---  2. A function will take default texts/labels when MULTI_LANGUAGES = "N"          ---
        '---     otherwise the function will take language from resources.                     ---
        '-----------------------------------------------------------------------------------------

        Get
            Return IIf(Items("MULTI_LANGUAGES", "Y") = "Y", True, False)
        End Get

    End Property

    Public Shared ReadOnly Property GetIsUpperCaseCodeConfig() As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Upper Case Code Config.                                   ---
        '---  2. A function will convert Code into uppercase when UPPERCASE_CODE = "Y"         ---
        '-----------------------------------------------------------------------------------------

        Get
            Return IIf(Items("UPPERCASE_CODE", "Y") = "Y", True, False)
        End Get
    End Property

    Public Shared ReadOnly Property GetCaptionCurrentValue() As String
        Get
            Return Items("CAPTION_CURRENT_VALUE", "Current Value: ")
        End Get
    End Property

    Public Shared ReadOnly Property GetManagementDepartment() As String
        Get
            Return Items("MANAGEMENT_DEPARTMENT", "MGM")
        End Get
    End Property

    Public Shared ReadOnly Property GetWaitForActivation() As String
        Get
            Return Items("WAIT_FOR_ACTIVATION", "Approved With Effective Date")
        End Get
    End Property

    Public Shared ReadOnly Property GetFilterData() As String
        Get
            Return Items("FILTER_DATA", "0")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeLocationMaster() As Boolean
        Get
            Return CBool(CInt(Items("EMPLOYEE_LOCATION_MASTER", "0")))
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeBankCountry() As String
        Get
            Return Items("EMPLOYEE_BANK_COUNTRY", "SG")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeBankAccountNo() As String
        Get
            Return Items("EMPLOYEE_BANK_ACCOUNT_NO", "N")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeBankAccountBankCode() As String
        Get
            Return Items("EMPLOYEE_BANK_ACCOUNT_BANK_CODE", "N")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeBankAccountBranchCode() As String
        Get
            Return Items("EMPLOYEE_BANK_ACCOUNT_BRANCH_CODE", "N")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeImportSetting() As String
        Get
            Return Items("EMPLOYEE_IMPORT_SETTING", "1")
        End Get
    End Property

    Public Shared ReadOnly Property GetUAMSiteName() As String
        Get
            Return Items("UAM_SITE_NAME", "UAM SG")
        End Get
    End Property

    Public Shared ReadOnly Property GetUAMWebServicesInstances() As String
        Get
            Return Items("UAM_WEBSERVICES_INSTANCES")
        End Get
    End Property

    Public Shared ReadOnly Property GetUAMWebServicesConsolidatedSystem() As String
        Get
            Return Items("UAM_WEBSERVICES_CONSOLIDATEDSYSTEM")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmailServer() As String
        Get
            Return Items("EMAIL_SERVER", "LDAP://ldap2.mmh-global.com")
        End Get
    End Property

    Public Shared ReadOnly Property GetTopMenuCode() As String
        Get
            Return Items("TOP_MENU", "1000")
        End Get
    End Property

    Public Shared ReadOnly Property GetDateTimeReadOnlyFormatConfig() As String
        Get
            Return Items("DATETIME_READONLY_FORMAT", "dd-MMM-yyyy - HH:mm")
        End Get
    End Property

    Public Shared ReadOnly Property GetDateTimeFullFormatConfig() As String
        Get
            Return Items("DATETIME_FULL_FORMAT", "dd-MMM-yyyy HH:mm")
        End Get
    End Property

    Public Shared ReadOnly Property GetDateTimeSaveFormatConfig() As String
        Get
            Return Items("DATETIME_SAVE_FORMAT", "dd-MMM-yyyy HH:mm:ss.FFF")
        End Get
    End Property

    Public Shared ReadOnly Property GetDateTimeEntryFormatConfig() As String
        Get
            Return Items("DATETIME_ENTRY_FORMAT", "dd-MMM-yyyy")
        End Get
    End Property

    Public Shared ReadOnly Property GetTimeEntryFormatConfig() As String
        Get
            Return Items("TIME_ENTRY_FORMAT", "HH:mm")
        End Get
    End Property

    Public Shared ReadOnly Property GetNumeric2DecEntryFormatConfig() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Numeric 2 Decimal Entry Format Config.                   ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("NUMERIC_2DEC_ENTRY_FORMAT", "{0:#,###0.00}")
        End Get

    End Property

    Public Shared ReadOnly Property GetNumeric4DecEntryFormatConfig() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Numeric 4 Decimal Entry Format Config.                   ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("NUMERIC_4DEC_ENTRY_FORMAT", "{0:#,###0.0000}")
        End Get

    End Property

    Public Shared Function GetFormattedDate(ByVal rStrDate As String) As DateTime
        If rStrDate = "" Then
            Return Nothing
        End If

        Dim dtmNewDate As New DateTime
        Dim objCultureInfo As New System.Globalization.CultureInfo(Thread.CurrentThread.CurrentCulture.ToString, True)

        DateTime.TryParseExact(rStrDate, GeneralManager.GetDateTimeEntryFormatConfig, objCultureInfo, System.Globalization.DateTimeStyles.None, dtmNewDate)
        Return dtmNewDate

    End Function

    Public Shared ReadOnly Property GetRegularExpressionValidatorURLConfig() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Regular Expression Validator URL Config.                  ---
        '---  2. A function to validate certain input.                                         ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REGULAR_EXPRESSION_VALIDATOR_URL", "^[a-zA-Z0-9\-.]{1,255}$")
        End Get

    End Property

    Public Shared ReadOnly Property GetRegularExpressionValidatorPasswordConfig() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Regular Expression Validator URL Config.                  ---
        '---  2. A function to validate certain input.                                         ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REGULAR_EXPRESSION_VALIDATOR_PASSWORD", "[a-zA-Z0-9]{6,12}") '--- from 6 to 12 characters in length, and can consists of uppercase, lowercase and numeric characters
        End Get

    End Property

    Public Shared ReadOnly Property GetRegularExpressionValidatorEmailConfig() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Regular Expression Validator URL Config.                  ---
        '---  2. A function to validate certain input.                                         ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REGULAR_EXPRESSION_VALIDATOR_EMAIL", "\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*")
        End Get

    End Property

    Public Shared ReadOnly Property GetRegularExpressionValidatorNumbersConfig() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Regular Expression Validator Numbers Config.             ---
        '---  2. A function to validate certain input.                                         ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REGULAR_EXPRESSION_VALIDATOR_NUMBERS", "^\d+$")
        End Get

    End Property

    Public Shared ReadOnly Property GetLockPeriodSecondConfig() As Long

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Lock Period Second Config.                                ---
        '---  2. A function will lock a record up to certain period of time                    ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Convert.ToInt64(Items("LOCK_PERIOD_SECONDS", "1200"))
        End Get

    End Property

    Public Shared ReadOnly Property GetLockExtensionPeriodSecondConfig() As Long

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Lock Extension Period Second Config.                      ---
        '---  2. A function will extend locked period.                                         ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Convert.ToInt64(Items("LOCK_EXTENSION_PERIOD_SECONDS", "600"))
        End Get

    End Property

    Public Shared ReadOnly Property GetLockGraceSecondConfig() As Long

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Lock Grace Second Config.                                 ---
        '---  2. A function will add more (grace) periods after locking to ensure record has   ---
        '---     been fully released.                                                          ---                    
        '-----------------------------------------------------------------------------------------

        Get
            Return Convert.ToInt64(Items("LOCK_GRACE_SECONDS", "600"))
        End Get

    End Property

    Public Shared ReadOnly Property GetLockWarningSecondConfig() As Long

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Lock Warning Second Config.                               ---
        '---  2. A function to popup warning after certain period of time.                     ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Convert.ToInt64(Items("LOCK_WARNING_SECONDS", "900"))
        End Get

    End Property

    Public Shared ReadOnly Property GetDropDownTimeSpanMinuteConfig() As Long

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Drop Down Timespan Minute Config.                         ---
        '---  2. Cache for dropdown.                                                           ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Convert.ToInt64(Items("DROPDOWN_TIMESPAN_MINUTES", "10"))
        End Get

    End Property

    Public Shared ReadOnly Property GetSecurityAccessControlTimeSpanMinuteConfig() As Long

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Security Access Control Timespan Minute Config.           ---
        '---  2. Cache for Security Access Control.                                            ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Convert.ToInt64(Items("SECURITY_ACCESSCONTROL_TIMESPAN_MINUTES", 10))
        End Get

    End Property

    Public Shared ReadOnly Property GetSQLLockingTimeoutSecondConfig() As Long

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns SQL Locking Timeout Second Config.                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Convert.ToInt64(Items("SQL_LOCKING_TIMEOUT_SECOND", "25"))
        End Get

    End Property

    Public Shared ReadOnly Property GetUserBrowseStatusDefault() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns User Browse Status Default Setting.                       ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("USER_BROWSE_STATUS_DEFAULT", "A")
        End Get

    End Property

    Public Shared ReadOnly Property GetCompanyBrowseStatusDefault() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Company Browse Status Default Setting.                    ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("COMPANY_BROWSE_STATUS_DEFAULT", "A")
        End Get

    End Property

    Public Shared ReadOnly Property GetMasterBrowseStatusDefault() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Master Browse Status Default Setting.                     ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("MASTER_BROWSE_STATUS_DEFAULT", "A")
        End Get

    End Property

    Public Shared ReadOnly Property GetAccessControlBrowseTypeDefault() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Access Control Browse Type Default Setting.              ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ACCESSCONTROL_BROWSE_TYPE_DEFAULT", "")
        End Get

    End Property

    Public Shared ReadOnly Property GetAccessControlBrowseAccessDefault() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Access Control Browse Access Default Setting.            ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ACCESSCONTROL_BROWSE_ACCESS_DEFAULT", "")
        End Get

    End Property

    Public Shared ReadOnly Property GetAccessControlEntryTypeDefault() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Access Control Entry Type Default Setting.               ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ACCESSCONTROL_ENTRY_TYPE_DEFAULT", "")
        End Get

    End Property

    Public Shared ReadOnly Property GetAccessControlEntryStatusDefault() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Access Control Entry Status Default Setting.             ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ACCESSCONTROL_ENTRY_STATUS_DEFAULT", "A")
        End Get

    End Property

    Public Shared ReadOnly Property GetIsAutoNumberUserHeadConfig() As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Auto Number User Config.                                  ---
        '-----------------------------------------------------------------------------------------

        Get
            Return IIf(Items("AUTO_NUMBER_USERHEAD", "N") = "Y", True, False)
        End Get

    End Property

    Public Shared ReadOnly Property GetIsAutoNumberMenuHeadConfig() As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Auto Number User Config.                                  ---

        '-----------------------------------------------------------------------------------------

        Get
            Return IIf(Items("AUTO_NUMBER_MENUHEAD", "Y") = "Y", True, False)
        End Get

    End Property

    Public Shared ReadOnly Property GetIsAutoNumberMasterSystemConfig() As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Auto Number User Config.                                  ---

        '-----------------------------------------------------------------------------------------

        Get
            Return IIf(Items("AUTO_NUMBER_MASTERSYSTEM", "Y") = "Y", True, False)
        End Get

    End Property

    Public Shared ReadOnly Property GetCultureCode() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Culture Code.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("CULTURE_CODE", "en-US")
            'Return ConfigurationManager.AppSettings("CULTURE_TEST") 'testing
        End Get

    End Property

    Public Shared ReadOnly Property GetPasswordLength() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Password Length.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("PASSWORD_LENGTH", "6")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequest_HouseKeeping() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Password Length.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("Request_HouseKeeping", "N")
        End Get

    End Property

    Public Shared ReadOnly Property SystemCrossCheck_DayofMonth() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Password Length.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("SystemCrossCheck_DayofMonth", "0")
        End Get

    End Property

    Public Shared ReadOnly Property Getscheduler_update_EAS_EmployeeStatus() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Password Length.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("scheduler_update_EAS_EmployeeStatus", "N")
        End Get

    End Property

    Public Shared ReadOnly Property EAS_EmployeeStatus() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Password Length.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("EAS_EmployeeStatus", "N")
        End Get

    End Property



    Public Shared ReadOnly Property GetRequest_HouseKeeping_Reminder() As Integer

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Password Length.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("Request_HouseKeeping_Reminder", "20")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequest_HouseKeeping_Days() As Integer

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Password Length.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("Request_HouseKeeping_Days", "30")
        End Get

    End Property

    Public Shared ReadOnly Property GetApplyEPS() As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns whether apply email approval.                            ---
        '-----------------------------------------------------------------------------------------

        Get
            Return CBool(CInt(Items("APPLY_EPS", "1")))
        End Get

    End Property

    Public Shared ReadOnly Property GetEPSApplicationID() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns EPS Application ID.                                      ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("EPS_APPLICATIONID", "UAM")
            'Return ConfigurationManager.AppSettings("EPS_APPLICATIONID") 'testing
        End Get

    End Property

    Public Shared ReadOnly Property GetEPSCutOffDays() As Integer

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns EPS CutOff days.                                         ---
        '-----------------------------------------------------------------------------------------

        Get
            Return CInt(Items("EPS_CUTOFFDAYS", "14"))
        End Get

    End Property


    Public Shared ReadOnly Property GetITOperationsEmail() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns whether apply email approval.                            ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("IT_OPERATIONS_EMAIL", "")
        End Get

    End Property


    Public Shared ReadOnly Property GetSystemLoginMode() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns system login mode.                                       ---
        '-----------------------------------------------------------------------------------------
        Get
            Return Items("SYSTEM_LOGIN_MODE", "AD").ToUpper()
        End Get

    End Property

    Public Shared ReadOnly Property GetSystemLoginModeEMAIL() As String
        Get
            Return Items("SYSTEM_LOGIN_MODE_EMAIL", "EMAIL")
        End Get

    End Property

    Public Shared ReadOnly Property GetSystemLoginModeLOCAL() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns LOCAL.                                                   ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("SYSTEM_LOGIN_MODE_LOCAL", "LOCAL")
        End Get

    End Property


    Public Shared ReadOnly Property GetRequestBankTokenActionRemove() As String
        Get
            Return Items("REQUEST_BANKTOKEN_REMOVE", "R").ToUpper()
        End Get

    End Property

    Public Shared ReadOnly Property GetOutstandingToProviderReportRecipients() As String
        Get
            Return Items("OUTSTANDING_REPORT_TOPROVIDER_RECIPIENTS", "").ToUpper()
        End Get

    End Property

    Public Shared ReadOnly Property GetOutstandingReportRecipients() As String
        Get
            Return Items("OUTSTANDING_REPORT_RECIPIENTS", "").ToUpper()
        End Get

    End Property
    Public Shared ReadOnly Property GetOutstandingExitClearanceReportRecipients() As String
        Get
            Return Items("OUTSTANDING_EXITCLEARANCE_REPORT_RECIPIENTS", "").ToUpper()
        End Get

    End Property

    Public Shared ReadOnly Property GetDepartmentUpdateEmailRecipients() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns whether apply email approval.                            ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("DEPARTMENT_UPDATE_EMAIL_RECIPIENTS", "")
        End Get

    End Property

    Public Shared ReadOnly Property GetIsolationLevelNormal() As System.Data.IsolationLevel

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns SQL Normal Isolation Level.                               ---
        '-----------------------------------------------------------------------------------------

        Get
            Return IsolationLevel.ReadCommitted
        End Get

    End Property

    Public Shared ReadOnly Property GetIsolationLevelLocked() As System.Data.IsolationLevel

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns SQL Locked Isolation Level.                               ---
        '-----------------------------------------------------------------------------------------

        Get
            Return IsolationLevel.RepeatableRead
        End Get

    End Property

    Public Shared ReadOnly Property GetConnectionString() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Connection String.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Dim strConnection As String = ""
            strConnection = strConnection & "Server   = " & GeneralManager.GetDBServer & ";"
            strConnection = strConnection & "Database = " & GeneralManager.GetDBDatabase & ";"
            strConnection = strConnection & "User ID  = " & GeneralManager.GetDBUserID & ";"
            strConnection = strConnection & "Password = " & GeneralManager.GetDBPassword & ";"
            strConnection = strConnection & "Trusted_Connection=false "
            Return strConnection
        End Get

    End Property

    Public Shared Function PasswordDecryption(ByRef rStrData As String) As String

        Dim bytResults As Byte()
        Dim UTF8 As New System.Text.UTF8Encoding()
        Dim HashProvider As New MD5CryptoServiceProvider()
        Dim TDESKey As Byte() = HashProvider.ComputeHash(UTF8.GetBytes("password"))
        Dim TDESAlgorithm As New TripleDESCryptoServiceProvider()

        TDESAlgorithm.Key = TDESKey
        TDESAlgorithm.Mode = CipherMode.ECB
        TDESAlgorithm.Padding = PaddingMode.PKCS7


        Try
            Dim bytDataToDecrypt As Byte() = Convert.FromBase64String(rStrData)
            Dim Decryptor As ICryptoTransform = TDESAlgorithm.CreateDecryptor()
            bytResults = Decryptor.TransformFinalBlock(bytDataToDecrypt, 0, bytDataToDecrypt.Length)
        Catch
            Throw
        Finally
            TDESAlgorithm.Clear()
            HashProvider.Clear()
        End Try

        Return UTF8.GetString(bytResults)

    End Function


    Public Shared Function GetMd5Hash(ByVal rStrInput As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section makes use of MD5 hashing algorithm to hash an input              ---
        '---     string and return the hash as a 32 character hexadecimal string               ---
        '---  2. MD5 is a one-way procedure, you can only encrypt it.                          ---
        '-----------------------------------------------------------------------------------------

        '--- Create a new instance of the MD5 object.
        Dim md5Hasher As MD5 = MD5.Create()

        '--- Convert the input string to a byte array and compute the hash.
        Dim data As Byte() = md5Hasher.ComputeHash(Encoding.[Default].GetBytes(rStrInput))

        '--- Create a new Stringbuilder to collect the bytes and create a string.
        Dim sBuilder As New StringBuilder()

        '--- Loop through each byte of the hashed data and format each one as a hexadecimal string.
        For i As Integer = 0 To data.Length - 1
            sBuilder.Append(data(i).ToString("x2"))
        Next

        '--- Return the hexadecimal string.
        Return sBuilder.ToString()

    End Function

    Public Shared Function VerifyMd5Hash(ByVal rStrInput As String, ByVal rStrHash As String) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section verifies a hash against a string                                 ---
        '-----------------------------------------------------------------------------------------

        '--- Hash the input.
        Dim strHashOfInput As String = GetMd5Hash(rStrInput)

        '--- Create a StringComparer and compare the hashes.
        Dim comparer As StringComparer = StringComparer.OrdinalIgnoreCase

        If 0 = comparer.Compare(strHashOfInput, rStrHash) Then
            Return True
        Else
            Return False
        End If

    End Function


    Public Shared ReadOnly Property GetServerConnectionString(ByVal rStrDBServer As String, ByVal rStrDBDatabase As String, ByVal rStrDBUserID As String, ByVal rStrDBPassword As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Connection String.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Dim strConnection As String = ""
            strConnection = strConnection & "Server   = " & rStrDBServer & ";"
            strConnection = strConnection & "Database = " & rStrDBDatabase & ";"
            strConnection = strConnection & "User ID  = " & rStrDBUserID & ";"
            strConnection = strConnection & "Password = " & rStrDBPassword & ";"
            strConnection = strConnection & "Trusted_Connection= " & "False" & ";"
            strConnection = strConnection & "Connect Timeout = " & GeneralManager.GetSQLLockingTimeoutSecondConfig.ToString() & ";"
            Return strConnection
        End Get








    End Property

    Public Shared ReadOnly Property GetDBServer() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns DB Server.                                               ---
        '-----------------------------------------------------------------------------------------

        Get
            Return DeploymentManager.DeploymentConfiguration("DB_SERVER", SiteName)
        End Get

    End Property

    Public Shared ReadOnly Property GetDBDatabase() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns DB Database.                                             ---
        '-----------------------------------------------------------------------------------------

        Get
            Return DeploymentManager.DeploymentConfiguration("DB_DATABASE", SiteName)
        End Get

    End Property

    Public Shared ReadOnly Property GetDBUserID() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns DB User ID.                                              ---
        '-----------------------------------------------------------------------------------------

        Get
            Return DeploymentManager.DeploymentConfiguration("DB_USERID", SiteName)
        End Get

    End Property

    Public Shared ReadOnly Property GetDBPassword() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns DB Password.                                             ---
        '-----------------------------------------------------------------------------------------

        Get
            Return PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", SiteName))
        End Get

    End Property

    Public Shared ReadOnly Property GetEmailAddress() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Email Address.                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("SYSTEM_EMAIL", "no_reply_app@icofgroup.com")
        End Get

    End Property

    Public Shared ReadOnly Property GetCorpPassApplication() As String
        Get
            Return Items("APPLICATION_CORPPASS", "CORPPASS")
        End Get
    End Property

    Public Shared ReadOnly Property GetApplicationTitle() As String
        Get
            Return Items("APPLICATION_TITLE", "User Access Management")
        End Get
    End Property

    Public Shared ReadOnly Property GetLoginBackgroundColor() As String
        Get
            Return Items("LOGIN_BGCOLOR", "#FAFA7A")
        End Get
    End Property

    Public Shared ReadOnly Property GetLoginCompanyCode() As String
        Get
            Return DeploymentManager.DeploymentConfiguration("LOGIN_COMPANYCODE")
        End Get
    End Property

    Public Shared ReadOnly Property GetReportLogo() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Report Logo.                                             ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REPORT_LOGO", "C001.png")
        End Get

    End Property


    Public Shared ReadOnly Property GetCompanyGroup() As String
        Get
            Return Items("COMPANY_GROUP", "UAM")
        End Get
    End Property


    Public Shared ReadOnly Property GetEmailPrefix() As String
        Get
            Return Items("PREFIX_EMAIL", "[UAM]")
        End Get
    End Property

    Public Shared ReadOnly Property GetYesCode() As String
        Get
            Return Items("YES_CODE", "Y")
        End Get
    End Property

    Public Shared ReadOnly Property GetNoCode() As String
        Get
            Return Items("NO_CODE", "N")
        End Get
    End Property

    Public Shared ReadOnly Property GetSystemDesc() As String
        Get
            Return Items("SYSTEM", "SYSTEM")
        End Get
    End Property

    Public Shared ReadOnly Property GetTrueBoolean() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Status Active                                              
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("TRUE_BOOLEAN", "1")
        End Get

    End Property


    Public Shared ReadOnly Property GetFalseBoolean() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Status Active                                              
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("FALSE_BOOLEAN", "0")
        End Get

    End Property

    Public Shared ReadOnly Property GetStatusActive() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Status Active                                              
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("STATUS_ACTIVE", "A")
        End Get

    End Property

    Public Shared ReadOnly Property GetStatusActiveOrPartial() As String
        Get
            Return Items("STATUS_ACTIVE_OR_PARTIAL", "AT")
        End Get
    End Property

    Public Shared ReadOnly Property GetStatusInactive() As String
        Get
            Return Items("STATUS_INACTIVE", "I")
        End Get
    End Property

    Public Shared ReadOnly Property GetStatusPending() As String
        Get
            Return Items("STATUS_PENDING", "P")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupLimitedAdmin() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Limited Admin Role                                             
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("GROUP_LIMITEDADMIN", "LIMITEDADMIN")
        End Get

    End Property

    Public Shared ReadOnly Property GetGroupItemProvider() As String
        Get
            Return Items("GROUP_ITEMPROVIDER", "ITEMPROVIDER")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupItemProviderIT() As String
        Get
            Return Items("GROUP_ITEMPROVIDERIT", "ITEMPROVDRIT")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupItemProviderHR() As String
        Get
            Return Items("GROUP_ITEMPROVIDERHR", "ITEMPROVDRHR")
        End Get

    End Property

    Public Shared ReadOnly Property GetGroupItemProviderCS() As String
        Get
            Return Items("GROUP_ITEMPROVIDERCS", "ITEMPROVDRCS")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupItemReviewerIT() As String
        Get
            Return Items("GROUP_ITEMREVIEWERIT", "ITEMREVWRIT")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupITADMIN() As String
        Get
            Return Items("GROUP_ITADMIN", "ITADMIN")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupItemReviewerHR() As String
        Get
            Return Items("GROUP_ITEMREVIEWERHR", "ITEMREVWRHR")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupItemReviewerCS() As String
        Get
            Return Items("GROUP_ITEMREVIEWERCS", "ITEMREVWRCS")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupBTNonePayroll() As String
        Get
            Return Items("GROUP_BTNonePayroll", "BTNPayroll")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupBTPayroll() As String
        Get
            Return Items("GROUP_BTPayroll", "BTPayroll")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupTopManagement() As String
        Get
            Return Items("GROUP_TOPMANAGEMENT", "TOPMGMT")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupViewAllRequest() As String
        Get
            Return Items("GROUP_VIEWALLREQUEST", "VIEWALLREQ")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupHR() As String
        Get
            Return Items("GROUP_HR", "HRGROUP")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupHRManager() As String
        Get
            Return Items("GROUP_HRMANAGER", "HRMANAGER")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupAllModules() As String
        Get
            Return Items("GROUP_ALLMODULES", "ALLMODULES")
        End Get
    End Property

    Public Shared ReadOnly Property GetSOPNotify() As String
        Get
            Return Items("GROUP_SOPNOTIFY", "SOPNOTIFY")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupApprover() As String
        Get
            Return Items("GROUP_APPROVER", "APPROVER")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupRequester() As String
        Get
            Return Items("GROUP_REQUESTER", "REQUESTER")
        End Get
    End Property


    Public Shared ReadOnly Property GetGroupRequesterCommon() As String
        Get
            Return Items("GROUP_REQUESTERCOMMON", "REQUESTERCMN")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupRequesterHR() As String
        Get
            Return Items("GROUP_REQUESTERHR", "REQUESTERHR")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupRequesterCS() As String
        Get
            Return Items("GROUP_REQUESTERCS", "REQUESTERCS")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupIT() As String
        Get
            Return Items("GROUP_IT", "ITGROUP")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupITNotify() As String
        Get
            Return Items("ITNotifyGrp", "ITNotifyGrp")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupAdminNotify() As String
        Get
            Return Items("AdmNotifyGrp", "AdmNotifyGrp")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupCSNotify() As String
        Get
            Return Items("CSNotifyGrp", "CSNotifyGrp")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupDelegate() As String
        Get
            Return Items("DELEGATOR", "DELEGATOR")
        End Get
    End Property

    Public Shared ReadOnly Property GetGroupADMIN() As String
        Get
            Return Items("GROUP_ADMIN", "ADMINGROUP")
        End Get
    End Property
    Public Shared ReadOnly Property GetGroupITHOD() As String
        Get
            Return Items("GROUP_ITHOD", "ITHOD")
        End Get
    End Property
    Public Shared ReadOnly Property GetExternalAppRoleUser() As String
        Get
            Return Items("EXTERNAL_APP_ROLE_USER", "USER")
        End Get
    End Property

    Public Shared ReadOnly Property GetGlobalEmployeeViewer() As String
        Get
            Return Items("GLOBALEMPLOYEEVIEWER", "GLOBALEMPLOYEEVIEWER")
        End Get
    End Property

    Public Shared ReadOnly Property GetVersion() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Version                                            
        '-----------------------------------------------------------------------------------------

        '-----Note------
        'v2.3.9.0.0 : DSS Agent
        'v2.3.10.0.0: CSP
        'v2.3.11.0.0: ICOF KL API
        'v2.3.12.0.0: Crew Payment System API

        Get
            Return "2.3.11.0.3"
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestNew() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request New                                            
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_NEW", "N")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestModify() As String
        Get
            Return Items("REQUEST_MODIFY", "M")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestReactivate() As String
        Get
            Return Items("REQUEST_REACTIVATE", "R")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestResetPassword() As String
        Get
            Return Items("REQUEST_RESET_PASSWORD", "P")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestITAdminCSItem() As String
        Get
            Return Items("REQUEST_ITADMINCS_ITEM", "Request IT/Admin/Corp. Sec. Item")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestBankToken() As String
        Get
            Return Items("REQUEST_BANKTOKEN", "B")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestDelete() As String
        Get
            Return Items("REQUEST_DELETE", "D")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestDisable() As String
        Get
            Return Items("REQUEST_DISABLE", "S")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestMassDelete() As String
        Get
            Return Items("REQUEST_MASS_DELETE", "E")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestStatusNew() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request Status New   -> N                                      
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_STATUS_NEW", "N")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestStatusPendingItemProviderReview() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request Status Pending Item Provider Review    -> D                                     
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_STATUS_PENDING_REVIEW", "D")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestStatusPendingHODApproval() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request Status Pending HOD Approval  -> P                             
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_STATUS_PENDING_HOD", "P")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestStatusPendingApplicationOwnerApproval() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request Status Pending Application Owner Approval  -> V                                        
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_STATUS_PENDING_APPOWNER", "V")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestStatusPendingAccountApproval() As String
        Get
            Return Items("REQUEST_STATUS_PENDING_ACCOUNT_APPROVAL", "C")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestStatusPendingTopManagementApproval() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request Status Pending Top Management Approval  -> T                                       
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_STATUS_PENDING_TOPMGMT", "T")
        End Get

    End Property


    Public Shared ReadOnly Property GetRequestStatusPendingEffectiveDate() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request Status Pending Effective Date  -> E                                   
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_STATUS_PENDING_EFFECTIVEDATE", "E")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestStatusPendingHandover() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request Status Pending Handover  -> H                                        
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_STATUS_PENDING_HANDOVER", "H")
        End Get

    End Property


    Public Shared ReadOnly Property GetRequestStatusPendingCorpSecApproval() As String
        Get
            Return Items("STATUS_PENDING_CORP_SEC_APPROVAL", "S")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestStatusCompleted() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request Status Pending Completed -> F                                          
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_STATUS_COMPLETED", "F")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestStatusRejected() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request Status Rejected -> R                                          
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_STATUS_REJECTED", "R")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestStatusCancelled() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns status Request Status Cancelled  -> I                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_STATUS_CANCELLED", "I")
        End Get

    End Property

    Public Shared ReadOnly Property GetApprovalStatusInactive() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Approval Status Inactive                                           
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("APPROVAL_STATUS_INACTIVE", "I")
        End Get

    End Property

    Public Shared ReadOnly Property GetApprovalStatusReview() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Approval Status Review                                            
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("APPROVAL_STATUS_REVIEW", "V")
        End Get

    End Property

    Public Shared ReadOnly Property GetApprovalStatusPending() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Approval Status Pending                                            
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("APPROVAL_STATUS_PENDING", "P")
        End Get

    End Property

    Public Shared ReadOnly Property GetApprovalStatusPendingHOD() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Approval Status Pending                                            
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("APPROVAL_STATUS_PENDING_HOD", "H")
        End Get

    End Property

    Public Shared ReadOnly Property GetApprovalStatusApproved() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Approval Status Approved                                           
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("APPROVAL_STATUS_APPROVED", "A")
        End Get

    End Property

    Public Shared ReadOnly Property GetApprovalStatusRejected() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Approval Status Rejected                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("APPROVAL_STATUS_REJECTED", "R")
        End Get

    End Property

    Public Shared ReadOnly Property GetApprovalStatusApprovedWithEffectiveDate() As String
        Get
            Return Items("APPROVAL_STATUS_APPROVED_WITH_EFFECTIVE_DATE", "W")
        End Get
    End Property

    Public Shared ReadOnly Property GetConditionNoApproval() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Code for no Approval                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("CONDITION_NO_APPROVAL", "00")
        End Get

    End Property
    Public Shared ReadOnly Property GetConditionOneLevel() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Approval one Level                                          
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("CONDITION_ONE_LEVEL", "10")
        End Get

    End Property
    Public Shared ReadOnly Property GetConditionTwoLevelOr() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Approval Two Level with Or condition                                      
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("CONDITION_TWO_LEVEL_OR", "21")
        End Get

    End Property

    Public Shared ReadOnly Property GetPositionHOD() As String
        Get
            Return Items("HOD", "HOD")
        End Get
    End Property

    Public Shared ReadOnly Property GetPositionSupervisor() As String
        Get
            Return Items("SUP", "SUP")
        End Get
    End Property

    Public Shared ReadOnly Property GetPositionNormalStaffNoAccess() As String
        Get
            Return Items("NormalStaffNoAccess", "NSN")
        End Get
    End Property

    Public Shared ReadOnly Property GetPositionRequester() As String
        Get
            Return Items("REQ", "REQ")
        End Get
    End Property

    Public Shared ReadOnly Property GetPositionTemporaryStaff() As String
        Get
            Return Items("TS", "TS")
        End Get
    End Property


    Public Shared ReadOnly Property GetConditionTwoLevelAnd() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Approval Two Level with And condition                                          
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("CONDITION_TWO_LEVEL_AND", "20")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemFormPhysical() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Physical Item                                        
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_PHYSICAL", "P")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemFormNonPhysical() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Non Physical Item                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_NONPHYSICAL", "N")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemELeave() As String
        Get
            Return Items("ITEM_ELEAVE", "ELEAVE")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemRCS() As String
        Get
            Return Items("ITEM_RCS", "RCS")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemFilterCommon() As String
        Get
            Return Items("ITEM_FILTER_COMMON", "COMMON")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemFilterHR() As String
        Get
            Return Items("ITEM_FILTER_HR", "HR")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemFilterCS() As String
        Get
            Return Items("ITEM_FILTER_CS", "CS")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemActionRevoke() As String
        Get
            Return Items("REQUESTITEM_ACTION_REVOKE", "V")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemActionRequest() As String
        Get
            Return Items("REQUESTITEM_ACTION_REQUEST", "Q")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemStatusActive() As String
        Get
            Return Items("REQUESTITEM_STATUS_ACTIVE", "A")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemStatusFulfilled() As String
        Get
            Return Items("REQUESTITEM_STATUS_FULFILLED", "F")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemStatusInactive() As String
        Get
            Return Items("REQUESTITEM_STATUS_INACTIVE", "I")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemStatusPending() As String
        Get
            Return Items("REQUESTITEM_STATUS_PENDING", "P")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemStatusRejected() As String
        Get
            Return Items("REQUESTITEM_STATUS_REJECTED", "R")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemStatusDraft() As String
        Get
            Return Items("REQUESTITEM_STATUS_DRAFT", "D")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemDetailStatusActive() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Active Request Item Detail                                          
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUESTITEM_DETAIL_STATUS_ACTIVE", "A")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestItemDetailStatusFulfilled() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Fulfilled Request Item Detail                                          
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUESTITEM_DETAIL_STATUS_FULFILLED", "F")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestItemDetailStatusPartial() As String
        Get
            Return Items("REQUESTITEM_DETAIL_STATUS_PARTIAL", "T")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemBankTokenStatusNoChange() As String
        Get
            Return Items("REQUESTITEM_BANKTOKEN_STATUS_NOCHANGE", "N")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemBankTokenStatusAdd() As String
        Get
            Return Items("REQUESTITEM_BANKTOKEN_STATUS_ADD", "A")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemBankTokenStatusUpdate() As String
        Get
            Return Items("REQUESTITEM_BANKTOKEN_STATUS_UPDATE", "U")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemBankTokenStatusRevoke() As String
        Get
            Return Items("REQUESTITEM_BANKTOKEN_STATUS_REVOKE", "R")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemProviderReviewStatusReviewed() As String
        Get
            Return Items("ITEMPROVIDERREVIEW_STATUS_REVIEWED", "V")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemProviderReviewStatusPending() As String
        Get
            Return Items("ITEMPROVIDERREVIEW_STATUS_PENDING", "P")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemProviderReviewStatusReject() As String
        Get
            Return Items("ITEMPROVIDERREVIEW_STATUS_REJECT", "R")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemDetailStatusCancel() As String
        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_CANCEL", "X")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemDetailStatusPurchasing() As String
        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_PURCHASING", "B")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemDetailStatusProcessing() As String
        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_PROCESSING", "P")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemDetailStatusPendingCollection() As String
        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_PENDING_COLLECTION", "C")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemDetailStatusIssued() As String
        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_ISSUED", "I")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemDetailStatusPendingPRReview() As String
        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_PENDING_PRREVIEW", "V")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemDetailStatusPendingPRApproval() As String
        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_PENDING_PRAPPROVAL", "W")
        End Get
    End Property
    Public Shared ReadOnly Property GetHandoverItemDetailStatusPendingCancel() As String
        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_PENDING_CANCEL", "U")
        End Get
    End Property
    Public Shared ReadOnly Property GetHandoverItemStatusActive() As String
        Get
            Return Items("HANDOVERITEM_STATUS_ACTIVE", "A")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemStatusClosed() As String
        Get
            Return Items("HANDOVERITEM_STATUS_CLOSED", "C")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemStatusFulfilled() As String
        Get
            Return Items("HANDOVERITEM_STATUS_FULFILLED", "F")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemStatusInactive() As String
        Get
            Return Items("HANDOVERITEM_STATUS_INACTIVE", "I")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemDetailStatusDamaged() As String
        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_DAMAGED", "D")
        End Get
    End Property

    Public Shared ReadOnly Property GetHandoverItemDetailStatusLost() As String
        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_LOST", "L")
        End Get

    End Property

    Public Shared ReadOnly Property GetHandoverItemDetailStatusReturned() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Returned Handover Item Detail                                       
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("HANDOVERITEM_DETAIL_STATUS_RETURNED", "R")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemControlCheckbox() As String
        Get
            Return Items("CONTROL_CHECKBOX", "CHK")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemControlDropdown() As String
        Get
            Return Items("CONTROL_DROPDOWN", "DDL")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemProviderITCode() As String
        Get
            Return Items("ITEMPROVIDER_IT", "ITHD")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemProviderHRCode() As String
        Get
            Return Items("ITEMPROVIDER_HR", "HRADM")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemProviderCorporateSecretaryCode() As String
        Get
            Return Items("ITEMPROVIDER_CS", "CORSEC")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemCustomBank() As String
        Get
            Return Items("ITEMCUSTOM_BANK", "BANK")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemCustomCompany() As String
        Get
            Return Items("ITEMCUSTOM_COMPANY", "COMPANY")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemCustomRights() As String
        Get
            Return Items("ITEMCUSTOM_RIGHTS", "RIGHTS")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemCategoryMobilePhone() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Category Mobile Phone                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_CATEGORY_MOBILEPHONE", "MPHONE")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemCategoryCabinetKey() As String
        Get
            Return Items("ITEM_CATEGORY_CABINETKEY", "CABKEY")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemCategoryBankToken() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Category Bank Token                                        
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_CATEGORY_BANKTOKEN", "CSBNKTOK")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemCategoryBusinessApplication() As String
        Get
            Return Items("ITEM_BUSINESS_APPLICATION", "ITSTDBA")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemCategoryShareFolder() As String
        Get
            Return Items("ITEM_CATEGORY_SHAREFOLDER", "ITSF")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemMobilePhoneStatusIssued() As String
        Get
            Return Items("ITEM_MOBILEPHONE_STATUS_ISSUED", "I")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemMobilePhoneStatusAvailable() As String
        Get
            Return Items("ITEM_MOBILEPHONE_STATUS_AVAILABLE", "A")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemMobilePhoneStatusPendingDisposed() As String
        Get
            Return Items("ITEM_MOBILEPHONE_STATUS_PENDINGDISPOSED", "T")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemMobilePhoneStatusDisposed() As String
        Get
            Return Items("ITEM_MOBILEPHONE_STATUS_DISPOSED", "X")
        End Get
    End Property


    Public Shared ReadOnly Property GetItemMobilePlanStatusTeminated() As String
        Get
            Return Items("ITEM_MOBILEPLAN_STATUS_TERMINATED", "T")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemMobilePlanStatusIssued() As String
        Get
            Return Items("ITEM_MOBILEPLAN_STATUS_ISSUED", "I")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemMobilePlanStatusAvailable() As String
        Get
            Return Items("ITEM_MOBILEPLAN_STATUS_AVAILABLE", "A")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemBankTokenStatusAvailable() As String
        Get
            Return Items("ITEM_BANKTOKEN_STATUS_AVAILABLE", "A")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemBankTokenStatusIssued() As String
        Get
            Return Items("ITEM_BANKTOKEN_STATUS_ISSUED", "I")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemBankTokenStatusDamaged() As String
        Get
            Return Items("ITEM_BANKTOKEN_STATUS_DAMAGED", "D")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemBankTokenStatusLost() As String
        Get
            Return Items("ITEM_BANKTOKEN_STATUS_LOST", "L")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemBankTokenStatusReturn() As String
        Get
            Return Items("ITEM_BANKTOKEN_STATUS_RETURN", "R")
        End Get
    End Property

    Public Shared ReadOnly Property GetBankTokenAccessAdministrator() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Bank Token Access                                        
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("BANKTOKEN_ACCESS_ADMIN", "ADMN")
        End Get

    End Property

    Public Shared ReadOnly Property GetBankTokenAccessApprover() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Bank Token Access                                        
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("BANKTOKEN_ACCESS_APPROVER", "APPR")
        End Get

    End Property

    Public Shared ReadOnly Property GetBankTokenAccessPreparer() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Bank Token Access                                        
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("BANKTOKEN_ACCESS_PREPARER", "PREP")
        End Get

    End Property

    Public Shared ReadOnly Property GetBankTokenAccessViewer() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Bank Token Access                                        
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("BANKTOKEN_ACCESS_VIEWER", "VIEW")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemCorporateCardStatusAvailable() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Corporate Card                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_CORPORATECARD_STATUS_AVAILABLE", "A")
        End Get
    End Property


    Public Shared ReadOnly Property GetItemCorporateCardStatusReturn() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Corporate Card                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_CORPORATECARD_STATUS_RETURN", "R")
        End Get
    End Property

    Public Shared ReadOnly Property GetLockerActionAssign() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Corporate Card                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("LOCKER_ACTION_ASSIGN", "A")
        End Get
    End Property

    Public Shared ReadOnly Property GetLockerActionUnassign() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Corporate Card                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("LOCKER_ACTION_UNASSIGN", "U")
        End Get
    End Property

    Public Shared ReadOnly Property GetLockerStatusAvailable() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Corporate Card                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("LOCKER_STATUS_AVAILABLE", "A")
        End Get
    End Property


    Public Shared ReadOnly Property GetLockerStatusIssued() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Corporate Card                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("LOCKER_STATUS_ISSUED", "I")
        End Get
    End Property

    Public Shared ReadOnly Property GetLockerStatusInactive() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Corporate Card                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("LOCKER_STATUS_INACTIVE", "X")
        End Get
    End Property

    Public Shared ReadOnly Property GetLockerModuleVisibility() As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns the visibility of Gateway_Access_Card                    ---
        '-----------------------------------------------------------------------------------------

        Get
            Return IIf(UCase(Items("LOCKER_MODULE", "N")) = "Y", True, False)
        End Get

    End Property

    Public Shared ReadOnly Property GetItemCorporateCardStatusDisposed() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Corporate Card                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_CORPORATECARD_STATUS_DISPOSED", "X")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemCarParkStatusDisposed() As String
        Get
            Return Items("ITEM_CARPARK_STATUS_DISPOSED", "X")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemCarParkStatusAvailable() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Cark Park                                    
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_CARPARK_STATUS_AVAILABLE", "A")
        End Get
    End Property


    Public Shared ReadOnly Property GetItemCarParkStatusReturn() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Cark Park                                    
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_CARPARK_STATUS_RETURN", "R")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemMobilePhone() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Mobile Phone                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_MOBILEPHONE", "DEPTMPHONE")
        End Get

    End Property


    Public Shared ReadOnly Property GetItemMobilePlan() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Mobile Plan                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_MOBILEPLAN", "DEPTMPLAN")
        End Get

    End Property



    Public Shared ReadOnly Property GetItemCorporateCard() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Corporate Card                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_CORPORATECARD", "CARD")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemCarPark() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Item Cark Park                                    
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_CARPARK", "CARPARK")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemBankTokenPhysical() As String
        Get
            Return Items("ITEM_BANKTOKEN_PHYSICAL", "BTOKEN")
        End Get
    End Property

    Public Shared ReadOnly Property GetItemBankTokenNonPhysical() As String
        Get
            Return Items("ITEM_BANKTOKEN_NONPHYSICAL", "BTOKENUPDATE")
        End Get
    End Property

    Public Shared ReadOnly Property GetTelephoneExtensionStatusAvailable() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Telp Ext                                 
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("TELP_EXT_STATUSAVAILABLE", "A")
        End Get
    End Property

    Public Shared ReadOnly Property GetTelephoneExtensionStatusIssued() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Telp Ext                                 
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("TELP_EXT_STATUSISSUED", "I")
        End Get
    End Property


    Public Shared ReadOnly Property GetTelephoneExtensionStatusDisposed() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Telp Ext                                 
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("TELP_EXT_STATUSDISPOSED", "D")
        End Get
    End Property

    Public Shared ReadOnly Property GetTemporaryTable() As String
        Get
            Return Items("TEMPORARY_TABLE", "_Temp")
        End Get
    End Property

    Public Shared ReadOnly Property GetEditUserInfo() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code for Edit User Info                                         
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("EDIT_USER_INFO", "False")
        End Get

    End Property

    Public Shared ReadOnly Property GetADMandatory() As String
        Get
            Return Items("AD_MANDATORY", "1")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearanceEmailForwardingCode() As String
        Get
            Return Items("EMAIL_FORWARDING_CODE", "EMAIL_FORWARDING")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearanceEmailForwardingDesc() As String
        Get
            Return Items("EMAIL_FORWARDING_DESC", "Email To be forwarded To")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearanceEmailForwardingITCode() As String
        Get
            Return Items("EMAIL_FORWARDING_IT_CODE", "EMAIL_FORWARDING_IT")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearanceEmailForwardingITDesc() As String
        Get
            Return Items("EMAIL_FORWARDING_IT_DESC", "Employee email address has been forwarded To")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearanceKeepEmailInDistributionListCode() As String
        Get
            Return Items("KEEP_EMAIL_DISTRIBUTION_LIST_CODE", "KEEP_EMAIL_DISTRIBUTION_LIST")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearanceKeepEmailInDistributionListDesc() As String
        Get
            Return Items("KEEP_EMAIL_DISTRIBUTION_LIST_DESC", "Keep the email In Distribution List")
        End Get
    End Property



    Public Shared ReadOnly Property GetExitClearanceClearStatus() As String
        Get
            Return Items("EXIT_CLEARANCE_CLEAR", "CLEAR")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearancePendingStatus() As String
        Get
            Return Items("EXIT_CLEARANCE_PENDING", "PENDING")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearanceStatusCompleted() As String
        Get
            Return Items("EXITCLEARANCE_STATUS_COMPLETED", "C")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearanceHandlerCORSEC() As String

        Get
            Return Items("EXITCLEARANCEHANDLER_CORSEC", "CORSEC")
        End Get

    End Property

    Public Shared ReadOnly Property GetExitClearanceHandlerCORSEC_Payroll() As String

        Get
            Return Items("EXITCLEARANCEHANDLER_CORSEC_Payroll", "CORSECP")
        End Get

    End Property
    Public Shared ReadOnly Property GetExitClearanceHandlerITHD() As String

        Get
            Return Items("EXITCLEARANCEHANDLER_ITHD", "ITHD")
        End Get

    End Property

    Public Shared ReadOnly Property GetExitClearanceHandlerHR() As String
        Get
            Return Items("EXITCLEARANCEHANDLER_HR", "HRADMPR")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearanceHandlerSupervisor() As String
        Get
            Return Items("EXITCLEARANCEHANDLER_IMMSUP", "IMMSUP")
        End Get
    End Property

    Public Shared ReadOnly Property GetExitClearanceHandlerAdmin() As String
        Get
            Return Items("EXITCLEARANCEHANDLER_Admin", "ADM")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestItemRemark() As String
        Get
            Return Items("REQUEST_ITEM_REMARK", "Please contact Sandra If you'd like to request for car park")
        End Get
    End Property

    Public Shared ReadOnly Property GetPurchaseRequestFormFormat() As String
        Get
            Return Items("PURCHASEREQUEST_FORM_FORMAT", "SG")
        End Get
    End Property

    Public Shared ReadOnly Property GetPurchaseRequestAutoPreview() As String
        Get
            Return Items("PURCHASEREQUEST_AUTO_PREVIEW", "Y")
        End Get
    End Property

    Public Shared ReadOnly Property GetPDFNotFoundRemark() As String
        Get
            Return Items("PDF_NOT_FOUND_REMARK", "Files not found")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmailBcc() As String
        Get
            Return Items("EMAIL_BCC", "leonjc.lim@icofgroup.com;eiei.khine@icofgroup.com")
        End Get
    End Property

    Public Shared ReadOnly Property GetUAMAppPath() As String
        Get
            Return Items("GetUAMAppPath", "\\192.168.71.18\UserAccessManagement2\")
            'Return "\\gww-sg-fs-01\IT\IT-SW\Fransisca\UAM_EXCEL\"
        End Get
    End Property

    Public Shared ReadOnly Property GetUAMExcelPath() As String
        Get
            Return Items("UAMEXCELPATH", "\\gww-sg-fs-01\Everyone\IT\Fransisca\UAM_EXCEL\")
            'Return "\\gww-sg-fs-01\IT\IT-SW\Fransisca\UAM_EXCEL\"
        End Get
    End Property

    Public Shared ReadOnly Property GetUAMPDFResult() As String
        Get
            'Return Items("UAMPDFRESULT", "\reports\EmployeeInfo\")
            Return "\\192.168.42.42\Everyone\IT SW\Indri\UAM\"
            'Return "\\gww-sg-fs-01\IT\IT-SW\Fransisca\UAM_EXCEL\"
        End Get
    End Property

    Public Shared ReadOnly Property GetSendEmail() As String
        Get
            Return Items("SEND_EMAIL", "Y")
        End Get
    End Property

    Public Shared ReadOnly Property GetTechnicalSupportEmail() As String
        Get
            Return Items("TechnicalSupportEmail", "leonjc.lim@icofgroup.com;eiei.khine@icofgroup.com").Trim
        End Get
    End Property

    Public Shared ReadOnly Property GetTechnicalSupportEmail_Secondary() As String
        Get
            Return Items("TechnicalSupportEmail_Secondary", "leonjc.lim@icofgroup.com;eiei.khine@icofgroup.com").Trim
        End Get
    End Property

    Public Shared ReadOnly Property GetTechnicalSupportEmail_Backup() As String
        Get
            Return Items("TechnicalSupportEmail_Backup", "leonjc.lim@icofgroup.com;eiei.khine@icofgroup.com").Trim
        End Get
    End Property

    Public Shared ReadOnly Property GetE1_Api_Token_URL() As String
        Get
            Return Items("E1_Api_Token_URL", "https://Oauth.musimmas.com/token").Trim
        End Get
    End Property

    Public Shared ReadOnly Property GetE1_UserID() As String
        Get
            Return Items("E1_UserID", "UAM").Trim
        End Get
    End Property

    Public Shared ReadOnly Property GetE1_Api_Client_Id() As String
        Get
            Return Items("E1_Api_Client_Id", "UAM").Trim
        End Get
    End Property

    Public Shared ReadOnly Property GetE1_Api_Client_Secret() As String
        Get
            Return Items("E1_Api_Client_Secret", "pzW;=YxSzu^+!TZ").Trim
        End Get
    End Property

    Public Shared ReadOnly Property GetEAS_EmployeeStatus_API_URL() As String
        Get
            Return Items("EAS_EmployeeStatus_API_URL", "https://e1uat.musimmas.com/EASWeb_Api/api/UserEmail/IsEmployeeTerminated").Trim
        End Get
    End Property

    Public Shared ReadOnly Property GetADCheckDuplicateSetting() As String
        Get
            Return Items("CheckDuplicateADSetting", "1")
        End Get
    End Property

    Public Shared ReadOnly Property GetCheckValidEmailSetting() As String
        Get
            Return Items("CheckValidEmailSetting", "0")
        End Get
    End Property

    Public Shared ReadOnly Property GetAdminMandatory() As String
        Get
            Return Items("EMPLOYEE_ADMIN_MANDATORY", "0")
        End Get
    End Property

    Public Shared ReadOnly Property GetITMandatory() As String
        Get
            Return Items("EMPLOYEE_IT_MANDATORY", "1")
        End Get
    End Property

    Public Shared ReadOnly Property AllowEditMasterBankTokenGroupDetail() As String
        Get
            Return Items("ALLOW_EDIT_MASTERBANKTOKENGROUP_DETAIL", "1")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestCategoryBankToken() As String
        Get
            Return Items("REQUEST_CATEGORY_BANKTOKEN", "B")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestLostStatusPending() As String
        Get
            Return Items("REQUEST_LOST_PENDING", "P")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestLostStatusCancel() As String
        Get
            Return Items("REQUEST_LOST_CANCELLED", "C")
        End Get
    End Property

    Public Shared ReadOnly Property GetRequestLostStatusAcknowledge() As String
        Get
            Return Items("REQUEST_LOST_ACKNOWLEDGED", "A")
        End Get
    End Property

    Public Shared ReadOnly Property GetUserStatusActive() As String
        Get
            Return Items("USER_STATUS_ACTIVE", "Active")
        End Get
    End Property

    Public Shared ReadOnly Property GetUserStatusInactive() As String
        Get
            Return Items("USER_STATUS_INACTIVE", "Inactive")
        End Get
    End Property

    Public Shared ReadOnly Property GetENLanguage() As String
        Get
            Return Items("EN_Language", "en-US")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeader() As String
        Get
            Return Items("EmployeeExcelHeader", "Employee ID|Personal Name|Hire Date|Cessation Date|Department|Position|Supervisor|HOD|UAM Access|UAM Instance|Beneficiary Name|")
        End Get
    End Property

    Public Shared ReadOnly Property GetUAMInstanceUAM_Both() As String
        Get
            Return Items("GetUAMInstanceBoth", "Both").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetUAMInstanceUAM_MMH() As String
        Get
            Return Items("GetUAMInstanceUAM_MMH", "UAM").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetUAMInstanceUAM_Others() As String
        Get
            Return Items("GetUAMInstanceUAM_Others", "UAM - Others").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetUAMInstanceUAM_NA() As String
        Get
            Return Items("GetUAMInstanceUAM_NA", "NA").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetOfficialLastDate_Default() As String
        Get
            Return Items("GetOfficialLastDate_Default", "30-Dec-1899")
        End Get
    End Property

    Public Shared ReadOnly Property GetTransTypeRequest() As String
        Get
            Return Items("TRANSTYPE_REQUEST", "R")
        End Get
    End Property

    Public Shared ReadOnly Property GetTransTypeHandover() As String
        Get
            Return Items("TRANSTYPE_HANDOVER", "H")
        End Get
    End Property

    Public Shared ReadOnly Property GetTransTypeEmployee() As String
        Get
            Return Items("TRANSTYPE_EMPLOYEE", "E")
        End Get
    End Property
    Public Shared ReadOnly Property GetTransTypeLocker() As String
        Get
            Return Items("TRANSTYPE_EMPLOYEE", "K")
        End Get
    End Property

    Public Shared ReadOnly Property GetTransTypeExit() As String
        Get
            Return Items("TRANSTYPE_EXIT", "X")
        End Get
    End Property

    Public Shared ReadOnly Property GetTransTypeExitForwardEmail() As String
        Get
            Return Items("TRANSTYPE_EXIT_FORWARD", "F")
        End Get
    End Property

    Public Shared ReadOnly Property GetTransTypeDelegation() As String
        Get
            Return Items("TRANSTYPE_DELEGATION", "D")
        End Get
    End Property

    Public Shared ReadOnly Property GetTransTypeLostItem() As String
        Get
            Return Items("TRANSTYPE_LOSTITEM", "L")
        End Get
    End Property


    Public Shared ReadOnly Property GetTransTypeCompany() As String
        Get
            Return Items("TRANSTYPE_COMPANY", "C")
        End Get
    End Property


    Public Shared ReadOnly Property GetTransTypeReminder() As String
        Get
            Return Items("TRANSTYPE_REMINDER", "M")
        End Get
    End Property

    Public Shared ReadOnly Property GetTransTypeResetUserPassword() As String
        Get
            Return Items("TRANSTYPE_RESETPASS", "P")
        End Get

    End Property

    Public Shared ReadOnly Property GetTransTypeOutstandingList() As String
        Get
            Return Items("TRANSTYPE_OUTSTANDING_LIST", "O")
        End Get
    End Property


    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_EmployeeID() As String
        Get
            Return Items("EmployeeExcelHeaderMap_EmployeeID", "Employee ID").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_EmployeeName() As String
        Get
            Return Items("EmployeeExcelHeaderMap_EmployeeName", "Personal Name").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_Bank1BeneficiaryName() As String
        Get
            Return Items("EmployeeExcelHeaderMap_Bank1BeneficiaryName", "Bank 1 Beneficiary Name").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_BankAccountName() As String
        Get
            Return Items("EmployeeExcelHeaderMap_BankAccountName", "Beneficiary Name").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_HireDate() As String
        Get
            Return Items("EmployeeExcelHeaderMap_HireDate", "Hire Date").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_DeptDesc() As String
        Get
            Return Items("EmployeeExcelHeaderMap_DeptDesc", "Department").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_UAMAccess() As String
        Get
            Return Items("EmployeeExcelHeaderMap_UAMAccess", "UAM Access").ToUpper
        End Get
    End Property


    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_PositionType() As String
        Get
            Return Items("EmployeeExcelHeaderMap_PositionType", "Position Type").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_PositionDesc() As String
        Get
            Return Items("EmployeeExcelHeaderMap_PositionDesc", "Position").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_Supervisor() As String
        Get
            Return Items("EmployeeExcelHeaderMap_Supervisor", "Supervisor").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_HOD() As String
        Get
            Return Items("EmployeeExcelHeaderMap_HOD", "HOD").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_LastDate() As String
        Get
            Return Items("EmployeeExcelHeaderMap_LastDate", "Cessation Date").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_UAMInstance() As String
        Get
            Return Items("EmployeeExcelHeaderMap_UAMInstance", "UAM Instance").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetDisposalSource_MasterScreen() As String
        Get
            Return Items("DisposalSource_MasterScreen", "M").ToUpper
        End Get
    End Property

    Public Shared ReadOnly Property GetDisposalSource_HandoverScreen() As String
        Get
            Return Items("DisposalSource_HandoverScreen", "H").ToUpper
        End Get
    End Property

#End Region

#Region "Public Methods"

    Public Shared ReadOnly Property CheckBrowser(ByVal rObjBrowser As Object) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Browser Type regardless version.                          ---
        '---  2. Either Internet Explorer (IE) or others (defined as FireFox - FF)             ---
        '-----------------------------------------------------------------------------------------

        Get
            If (InStr(rObjBrowser.Type, "IE") > 0) Then
                Return "IE"
            Else
                Return "FF"
            End If
        End Get

    End Property

    Public Shared ReadOnly Property GetCurrentCompanyCode() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns Current Company Code.                                     ---
        '-----------------------------------------------------------------------------------------

        Get

            If HttpContext.Current Is Nothing Then Return GetLoginCompanyCode()

            Try
                If (HttpContext.Current.Session IsNot Nothing) Then
                    If HttpContext.Current.Session("gSessionLogin") IsNot Nothing Then
                        Return HttpContext.Current.Session("gSessionLogin").Company_Code
                    Else
                        Return GetLoginCompanyCode()
                    End If
                Else
                    Return GetLoginCompanyCode()
                End If


            Catch ex As Exception
                Return GetLoginCompanyCode()
            End Try

        End Get

    End Property

    Public Shared ReadOnly Property GetCurrentUserID() As String
        Get
            If HttpContext.Current Is Nothing OrElse HttpContext.Current.Session Is Nothing Then
                Return "Admin"
            End If

            Try
                If HttpContext.Current.Session("gSessionLogin") IsNot Nothing Then
                    Return HttpContext.Current.Session("gSessionLogin").User_ID
                Else
                    Return "Admin"
                End If
            Catch ex As Exception
                Return "Admin"
            End Try
        End Get
    End Property


    Public Shared ReadOnly Property GetEmailNoForSupervisor() As String
        Get
            Return Items("EXIT_REMINDER_SUPERVISOR_ITEMPROVIDER", "2")
        End Get
    End Property

    Public Shared ReadOnly Property GetITSMClientEnable() As String
        Get
            Return Items("GetITSMClientEnable", "N")
        End Get
    End Property

    Public Shared ReadOnly Property GetAppMonProfilerEnable() As String
        Get
            Return Items("GetAppMonProfilerEnable", "Y")
        End Get
    End Property

    Public Shared ReadOnly Property GetITSMClientId() As String
        Get
            Return Items("ITSMClientId", "UAM")
        End Get
    End Property

    Public Shared ReadOnly Property GetITSMClientSecret() As String
        Get
            Return Items("ITSMClientSecret", "Azw~uH}qcqQ?|dE")
        End Get
    End Property

    Public Shared ReadOnly Property GetITSMEndpointUrl() As String
        Get
            Return Items("ITSMEndpointUrl", "https://e1sit.musimmas.com/ITSMWeb_Api/")
        End Get
    End Property

    Public Shared ReadOnly Property GetOAuthResourceUrl() As String
        Get
            Return Items("OAuthResourceUrl", "https://oauthjwtdev.musimmas.com/jwttoken")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmailNoForEmployee() As String
        Get
            Return Items("EXIT_REMINDER_EMPLOYEE", "1")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmailNoForHOD() As String
        Get
            Return Items("EXIT_REMINDER_HOD", "3")
        End Get
    End Property

    Public Shared ReadOnly Property GetAccountActivation() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Account Activation.                              ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ACCOUNT_ACTIVATION", "ACCAV")
        End Get

    End Property

    Public Shared ReadOnly Property GetAccountActivationRejected() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Account Activation Reject.                       ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ACCOUNT_ACTIVATION_REJECTED", "ACCAVRJ")
        End Get

    End Property

    Public Shared ReadOnly Property GetAutoCreated() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Auto Created.                                    ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("AUTO_CREATED", "AUCR")
        End Get

    End Property

    Public Shared ReadOnly Property GetCorpSecApprove() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Corp.Sec Approve.                                ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("CORP_SEC_APPROVE", "CSAV")
        End Get

    End Property

    Public Shared ReadOnly Property GetCorpSecReject() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Corp.Sec Reject.                                 ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("CORP_SEC_REJECT", "CSRJ")
        End Get

    End Property

    Public Shared ReadOnly Property GetHandoverCancelled() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Handover Cancelled.                              ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("HANDOVER_CANCELLED", "HACC")
        End Get

    End Property

    Public Shared ReadOnly Property GetHandoverCompleted() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Handover Cancelled.                              ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("HANDOVER_COMPLETED", "HACP")
        End Get

    End Property

    Public Shared ReadOnly Property GetHODApprove() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of HOD Approve.                                     ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("HOD_APPROVE", "HODAP")
        End Get

    End Property

    Public Shared ReadOnly Property GetHODReject() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of HOD Reject.                                      ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("HOD_REJECT", "HODRJ")
        End Get

    End Property

    Public Shared ReadOnly Property GetAccountApprovalReject() As String
        Get
            Return Items("ACCOUNTAPPROVAL_REJECT", "AARJ")
        End Get
    End Property

    Public Shared ReadOnly Property GetAccountApprovalApprove() As String
        Get
            Return Items("ACCOUNTAPPROVAL_APPROVE", "AAAP")
        End Get
    End Property

    Public Shared ReadOnly Property GetHODApproveAccountApproval() As String
        Get
            Return Items("HOD_ACCOUNTAPPROVAL_APPROVE", "HODAPAAAP")
        End Get
    End Property

    Public Shared ReadOnly Property GetHODApproveAccountApprovalAccountActivation() As String
        Get
            Return Items("HOD_ACCOUNTAPPROVAL_ACCOUNTACTIVATION_APPROVE", "HODAAAPAC")
        End Get
    End Property

    Public Shared ReadOnly Property GetAccountApprovalApproveAccountActivation() As String
        Get
            Return Items("ACCOUNTAPPROVAL_ACCOUNTACTIVATION_APPROVE", "AAAPACCAV")
        End Get
    End Property

    Public Shared ReadOnly Property GetHODTopManagementApprove() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of HOD & Top Management Approve.                    ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("HOD_TOPMGMT_APPROVE", "HODTMAP")
        End Get

    End Property

    Public Shared ReadOnly Property GetHODCorpSecApprove() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of HOD & Corp. Sec. Approve.                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("HOD_CS_APPROVE", "HODCSAP")
        End Get

    End Property

    Public Shared ReadOnly Property GetHODApproveAccountActivation() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of HOD Approve & Account Activation.                ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("HOD_APPROVE_ACCOUNT_ACTIVATION", "HODAPACCAV")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemProviderHRApprove() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Item Provider (HR) Approve.                      ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_PROVIDER_HR_APPROVE", "IPHRAP")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemProviderHRReject() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Item Provider (HR) Reject.                      ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_PROVIDER_HR_REJECT", "IPHRRJ")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemProviderITApprove() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Item Provider (IT) Approve.                      ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_PROVIDER_IT_APPROVE", "IPITAP")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemProviderITReject() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Item Provider (IT) Reject.                      ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_PROVIDER_IT_REJECT", "IPITRJ")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemProviderCSApprove() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Item Provider (CS) Approve.                      ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_PROVIDER_CS_APPROVE", "IPCSAP")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemProviderCSReject() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Item Provider (CS) Reject.                      ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_PROVIDER_CS_REJECT", "IPCSRJ")
        End Get

    End Property

    Public Shared ReadOnly Property GetItemProviderReviewDone() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Item Provider Review Done.                       ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ITEM_PROVIDER_REVIEW_DONE", "IPRVD")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestorCancelled() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Request Cancelled.                               ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUESTOR_CANCELLED", "RQCC")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestCompleted() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Request Completed.                               ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUEST_COMPLETED", "RQCP")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestorSubmit() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Requestor Submit.                                ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUESTOR_SUBMIT", "RQSM")
        End Get

    End Property

    Public Shared ReadOnly Property GetRequestorSave() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Requestor Save.                                ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REQUESTOR_SAVE", "RQSV")
        End Get

    End Property

    Public Shared ReadOnly Property GetTopManagementApprove() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Top Management Approve.                          ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("TOPMGMT_APPROVE", "TMAP")
        End Get

    End Property

    Public Shared ReadOnly Property GetTopManagementReject() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of Top Management Reject.                           ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("TOPMGMT_REJECT", "TMRJ")
        End Get

    End Property
    Public Shared ReadOnly Property GetApprovalActionRequestSubmitted() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of request submitted.                               ---
        '-----------------------------------------------------------------------------------------
        Get
            Return Items("APPROVALACTION_REQUESTOR_SUBMITTED", "REQSUB")
        End Get

    End Property
    Public Shared ReadOnly Property GetApprovalActionITReviewerApproved() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of ITReviewer Appoved.                              ---
        '-----------------------------------------------------------------------------------------
        Get
            Return Items("APPROVALACTION_ITREVIEWER_APPROVED", "RVWAPP")
        End Get

    End Property
    Public Shared ReadOnly Property GetApprovalActionITReviewerRejected() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of ITReviewer Rejected.                             ---
        '-----------------------------------------------------------------------------------------
        Get
            Return Items("APPROVALACTION_ITREVIEWER_REJECTED", "RVWREJ")
        End Get

    End Property
    Public Shared ReadOnly Property GetApprovalActionITHODApproved() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of ITHOD Appoved.                              ---
        '-----------------------------------------------------------------------------------------
        Get
            Return Items("APPROVALACTION_ITHOD_APPROVED", "ITHAPP")
        End Get

    End Property
    Public Shared ReadOnly Property GetApprovalActionITHODRejected() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of ITHOD Rejected.                             ---
        '-----------------------------------------------------------------------------------------
        Get
            Return Items("APPROVALACTION_ITHOD_REJECTED", "ITHREJ")
        End Get

    End Property
    Public Shared ReadOnly Property GetBuildingAccessCardVisibility() As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns the visibility of Gateway_Access_Card                    ---
        '-----------------------------------------------------------------------------------------

        Get
            Return IIf(UCase(Items("BUILDING_ACCESS_CARD_DATA", "Y")) = "Y", True, False)
        End Get

    End Property

    Public Shared ReadOnly Property GetBuildingAccessCardLabel() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns the building name                                        ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("BUILDING_ACCESS_CARD_VALUE", "Gateway")
        End Get

    End Property
    Public Shared ReadOnly Property GetBuildingAccessCardCode() As String

        '------------------------------------------------------------------------------------------
        '---  1. This section returns the building access card codefor exit clearance checklist.---
        '------------------------------------------------------------------------------------------

        Get
            Return Items("BUILDING_ACCESS_CARD", "BUILDING_ACCESS_CARD")
        End Get

    End Property
    Public Shared ReadOnly Property GetEmployeeCardVisibility() As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns the visibility of Employee_Card                          ---
        '-----------------------------------------------------------------------------------------

        Get
            Return IIf(UCase(Items("EMPLOYEE_CARD_DATA", "Y")) = "Y", True, False)
        End Get

    End Property

    Public Shared ReadOnly Property GetEmployeeCardLabel() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns the Employee Card Name                                   ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("EMPLOYEE_CARD_VALUE", "Employee Card")
        End Get

    End Property
    Public Shared ReadOnly Property GetEmployeeCardCode() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns the Employee Card Code for exit clearance checklist.     ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("EMPLOYEE_CARD", "EMPLOYEE_CARD")
        End Get

    End Property
    Public Shared ReadOnly Property GetEmployeeReview() As String
        Get
            Return Items("EMPLOYEE_REVIEW", "N")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeStatusPendingReview() As String
        Get
            Return Items("EMPLOYEE_STATUS_PENDING_REVIEW", "V")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeStatusRejected() As String
        Get
            Return Items("EMPLOYEE_STATUS_REJECTED", "R")
        End Get
    End Property


    Public Shared ReadOnly Property GetEmployeeStatusLongTermLeave() As String
        Get
            Return Items("EMPLOYEE_STATUS_LONGTERMLEAVE", "L")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeActionInserted() As String
        Get
            Return Items("EMPLOYEE_ACTION_INSERTED", "INST")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeActionUpdated() As String
        Get
            Return Items("EMPLOYEE_ACTION_UPDATED", "UPDT")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeActionApproved() As String
        Get
            Return Items("EMPLOYEE_ACTION_APPROVED", "APPR")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeActionRejected() As String
        Get
            Return Items("EMPLOYEE_ACTION_REJECTED", "RJCT")
        End Get
    End Property

    Public Shared ReadOnly Property GetEmployeeActionDeleteRejected() As String
        Get
            Return Items("EMPLOYEE_ACTION_DELETEREJECTED", "DELT")
        End Get
    End Property

    Public Shared ReadOnly Property GetReminderDays() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns reminder days                                            ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("REMINDER_DAYS", "0")
        End Get

    End Property

    Public Shared ReadOnly Property GetCCAppOwnerInEmailNewAccountSetting() As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns code of HOD Approve.                                     ---
        '-----------------------------------------------------------------------------------------

        Get
            Return IIf(Items("CC_AppOwner_EmailNewAccount", "0") = "0", False, True)
        End Get

    End Property

    Public Shared ReadOnly Property GetAccessCardCaption() As String
        Get
            Return Items("CAPTION_ACCESS_CARD", "Building Access Card")
        End Get
    End Property

    Public Shared ReadOnly Property SendReminderOutstandingLastExecuted() As Date
        Get
            Return CDate(Items("SEND_REMINDER_OUTSTANDING_LAST_EXECUTED", "1-1-1900"))
        End Get
    End Property

    Public Shared ReadOnly Property SendReminderOutstandingToProviderLastExecuted() As Date
        Get
            Return CDate(Items("SEND_REMINDER_OUTSTANDING_TOPROVIDER_LAST_EXECUTED", "1-1-1900"))
        End Get
    End Property

    Public Shared ReadOnly Property SendReminderOutstandingPeriod() As Integer
        Get
            Return Val(Items("SEND_REMINDER_OUTSTANDING_PERIOD", "7"))
        End Get
    End Property

    Public Shared ReadOnly Property SendReminderOutstandingDays() As Integer
        Get
            Return Val(Items("SEND_REMINDER_OUTSTANDING_DAYS", "7"))
        End Get
    End Property

    Public Shared ReadOnly Property GetDaysBeforeExit() As Integer
        Get
            Return Val(Items("DaysBeforeExit", "3"))
        End Get
    End Property

    Public Shared ReadOnly Property GetDaysBeforeTransfer() As Integer
        Get
            Return Val(Items("DaysBeforeTransfer", "0"))
        End Get
    End Property

    Public Shared ReadOnly Property AttachmentMaxFileSize() As Long
        Get
            Return Items("AttachmentMaxFileSize", "1048576")
        End Get
    End Property

    Public Shared ReadOnly Property AttachmentFileExtension() As String
        Get
            Return Items("AttachmentFileExtension", "gif,png,jpg,jpeg,bmp,xls,pdf,doc,txt,xlsx,docx,zip")
        End Get
    End Property

    Public Shared ReadOnly Property ExitClearanceReminderPeriod() As Integer
        Get
            Return Val(Items("EXITCLEARANCE_REMINDER_PERIOD", 3))
        End Get
    End Property

    Public Shared ReadOnly Property getSubscriptionCategoryCode() As String
        Get
            Return "SUBSC"
        End Get
    End Property


    Public Shared ReadOnly Property getSubscriptionAPIStatusPending() As String
        Get
            Return "P"
        End Get
    End Property

    Public Shared ReadOnly Property getSubscriptionAPIStatusFailSubscription() As String
        Get
            Return "FS"
        End Get
    End Property

    Public Shared ReadOnly Property getSubscriptionAPIStatusFailUnsubscribe() As String
        Get
            Return "FU"
        End Get
    End Property

    Public Shared ReadOnly Property getSubscriptionAPIStatusSuccessSubscription() As String
        Get
            Return "SS"
        End Get
    End Property
    Public Shared ReadOnly Property getSubscriptionAPIStatusSuccessUnsubscribe() As String
        Get
            Return "SU"
        End Get
    End Property

    Public Shared ReadOnly Property GetUse2FA() As String
        Get
            Return Items("2FA", "N").ToUpper()
        End Get

    End Property

    Public Shared ReadOnly Property GetAuth2FAServer() As String
        Get
            Return Items("Auth2FAServer", "svip.coe.local")
        End Get

    End Property
    Public Shared ReadOnly Property getAppMonAccessLogEndPoint() As String
        Get
            Return Items("AppMonAccessLogEndPoint", "https://e1.musimmas.com/AppMonWeb_Api/api/{0}/PostLog")
        End Get

    End Property

    Public Shared ReadOnly Property getAppMonSecretKey() As String
        Get
            Return Items("AppMonSecretKey", "XIXCFv5ubdSA7QzciQ3BKupqW/us2Nn2wx6ulMNoK84dTjIB0vuMaVPEdpiYLIk8Vidz1kGjZCGdUqoISyiDBRv+lDI1a4gtdqlz+wcGMmpOZKlC2J7k23mYZ8aOkuuY")
        End Get

    End Property


    Public Shared ReadOnly Property GetAuth2FAKey() As String
        Get
            Return Items("Auth2FAKey", "qiLQ+OFwjBT0O3vSe6NKeA==")
        End Get

    End Property

    Public Shared ReadOnly Property GetAuth2FAServerPort() As String
        Get
            Return Items("Auth2FAServerPort", "1816")
        End Get

    End Property

    Public Shared ReadOnly Property GetAuth2FAGracePeriod() As String
        Get
            Return Items("2FAGracePeriod", "01/01/2020")
        End Get

    End Property

    Public Shared ReadOnly Property GetAPI_TokenDelim() As String
        Get
            Return Items("API_TokenDelim", ":")
        End Get

    End Property

    Public Shared ReadOnly Property GetAPI_TokenUserName() As String
        Get
            Return Items("API_TokenUserName", "UAM")
        End Get

    End Property

    Public Shared ReadOnly Property GetAPI_TokenUserPassword() As String
        Get
            Return Items("API_TokenUserPassword", "PASSWORD")
        End Get

    End Property

    Public Shared ReadOnly Property GetAPI_Incoming_Dt_Format() As String
        Get
            Return Items("API_Incoming_Dt_Format", "dd/MM/yyyy")
        End Get

    End Property

    Public Shared ReadOnly Property GetCheckValidADSetting() As String
        Get
            Return Items("CheckValidADSetting", "0")
        End Get

    End Property

    Public Shared ReadOnly Property getExternalApp_NoneUAMEmployee() As String
        Get
            Return Items("ExternalApp_NoneUAMEmployee", "MSD0002|MSD0005|MSD0006|MSD0008|MSD0009|MSD0011|MSD0039|MSD0040|MSD0041|MSD0038")
        End Get

    End Property

    Public Shared ReadOnly Property getExternalApp_NoneUAMEmployee_EmailRecipient() As String
        Get
            Return Items("ExternalApp_NoneUAMEmployee_EmailRecipient", "leonjc.lim@icofgroup.com;eiei.khine@icofgroup.com")
        End Get

    End Property

    Public Shared ReadOnly Property getExternalApp_NoneUAMEmployee_EmailSender() As String
        Get
            Return Items("ExternalApp_NoneUAMEmployee_EmailSender", "No-reply@icofgroup.com")
        End Get

    End Property

    Public Shared ReadOnly Property ReportingTo_Secondary() As String
        Get
            Return Items("ReportingTo_Secondary", "N")
        End Get

    End Property

    Public Shared ReadOnly Property getHROneAPIConfig() As String
        Get
            'Return Items("HROneAPIConfig", "{
            '    ""HROneEndPoint"": ""https://hronemanagedapi.hrone.cloud/production/api/external/employees"",
            '    ""HROneDomainCode"": ""sioilsdotcom"",
            '    ""HROneAPIKey"": ""<HROne API key>"",
            '    ""HROneOcpApimTrace"": ""true"",
            '    ""HROneOcpApimSubscriptionKey"": ""<HROne subscription key>""
            '}")

            Return Items("HROneAPIConfig", "{
                ""HROneEndPoint"": ""https://openapi.hrone.cloud/api/external/employees"",
                ""HROneDomainCode"": ""sioilsdotcom"",
                ""HROneAPIKey"": ""<HROne API key>""
            }")
        End Get
    End Property

    Public Shared ReadOnly Property getSMTPConfig() As String
        Get
            Return Items("SMTPConfig", "{
              ""Host"": ""email-smtp.ap-southeast-1.amazonaws.com"",
              ""Port"": 587,
              ""UseAuth"": true,
              ""Username"": ""<SMTP username>"",
              ""Password"": ""<SMTP password>"",
              ""UseSSL"": true,
              ""MailSender"": ""no-reply@icofgroup.com"",
              ""MailSubjectPrefix"": """"
            }")
        End Get
    End Property

    Public Shared ReadOnly Property getHROne_API_LAST_EXECUTED() As String
        Get
            Return Items("HROne_API_LAST_EXECUTED", Date.Now.AddDays(-1).ToString("dd-MMM-yyyy HH:mm:ss"))
        End Get

    End Property

    Public Shared ReadOnly Property enable_HROne_API() As String
        Get
            Return Items("enable_HROne_API", "N")
        End Get

    End Property

    Public Shared ReadOnly Property enable_SystemCrossCheck() As String
        Get
            Return Items("enable_SystemCrossCheck", "N")
        End Get

    End Property

    Public Shared ReadOnly Property GetOAuthApiConfig() As String
        Get
            Return Items("OAuthApiConfig", "")

            'Return Items("OAuthApiConfig", "{
            '    ""OAuthUrl"": ""https://oauthdev.musimmas.com/"",
            '    ""ClientId"": ""UAM"",
            '    ""ClientSecret"": ""Azw~uH}qcqQ?|dE"",
            '    ""ClientHostName"": ""UAM"",
            '    ""DSSAgentUrl"": ""https://apdb650ihasit01.icofgroup.coe.local/DSS_Agent/api/Agent/Execution""
            '}")

            '    Return Items("OAuthApiConfig", "{
            '    ""OAuthUrl"": ""https://oauth-prod.mmh-global.com/"",
            '    ""ClientId"": ""UAM"",
            '    ""ClientSecret"": ""pzW;=YxSzu^+!TZ"",
            '    ""ClientHostName"": ""UAM"",
            '    ""DSSAgentUrl"": ""https://dssagent.musimmas.com/api/Agent/Execution""
            '}")
        End Get
    End Property

#Region "Procurement System"
    Public Shared ReadOnly Property GetDraftPRStatus() As String
        Get
            Return Items("DRAFT_PR", "REQ_REVIEW")
        End Get
    End Property
    Public Shared ReadOnly Property GetCancelledProcessedPRStatus() As String
        Get
            Return Items("CANCELLED_PROCESSED_PR", "REQ_CXL")
        End Get
    End Property
    Public Shared ReadOnly Property GetCancelledNonProcessedPRStatus() As String
        Get
            Return Items("CANCELLED_NONPROCESSED_PR", "REQ_DRAFTREQ_CXL")
        End Get
    End Property
    Public Shared Function GetProcCustomerID(ByVal rStrEmpID As String) As String
        Dim strID As String = ""
        If Not String.IsNullOrEmpty(rStrEmpID) Then
            Dim objEmp As Employee = EmployeeManager.GetEmployee(rStrEmpID, Nothing)
            If objEmp IsNot Nothing Then
                Dim objOrg As OrgStruct = OrgStructManager.GetOrgStruct(objEmp.OrgStruct_Code, Nothing)
                strID = objOrg.ProcCust_Code
            End If
        End If
        Return strID
    End Function
#End Region

#Region "Assets Management System"
    Public Shared ReadOnly Property HasLinkWithAMS() As Boolean
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns whether the current instance use AMS.                    ---
        '-----------------------------------------------------------------------------------------

        Get
            Return CBool(CInt(Items("LINK_WITH_AMS", "0")))
        End Get

    End Property

    Public Shared ReadOnly Property GetAMSApplicationCode() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns whether the current instance use AMS.                    ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("AMS_APP_CODE", "UAM")
        End Get

    End Property

    Public Shared ReadOnly Property GetAMSCategoryAccessCard() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns whether the current instance use AMS.                    ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("AMS_CATEGORY_ACCESSCARD", "ACC")
        End Get

    End Property

    Public Shared ReadOnly Property GetServerHost() As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section returns whether the current instance use AMS.                    ---
        '-----------------------------------------------------------------------------------------

        Get
            Return Items("ServerHost", "webapp1.mmh-global.com")
        End Get

    End Property
#End Region

    Public Shared Sub CustomMessage(ByVal rStrContent As String, ByVal rStrType As String)

        '-----------------------------------------------------------------------------------------
        '---  1. This section assigns Popup Message session variables.                          ---
        '-----------------------------------------------------------------------------------------
        If HttpContext.Current Is Nothing Then Exit Sub
        HttpContext.Current.Session("gSessionLogin").PopupMessage_Content = rStrContent
        HttpContext.Current.Session("gSessionLogin").PopupMessage_Type = rStrType

    End Sub

    Public Shared Sub SetCulture()

        '-----------------------------------------------------------------------------------------
        '---  1. This section assigns Culture / Language.                                       ---
        '-----------------------------------------------------------------------------------------
        Dim strCultureInfo As String = GetCultureCode
        If HttpContext.Current Is Nothing Then Exit Sub

        If HttpContext.Current.Session("gSessionLogin") IsNot Nothing Then
            strCultureInfo = HttpContext.Current.Session("gSessionLogin").Culture_Code
        End If
        Thread.CurrentThread.CurrentUICulture = New CultureInfo(strCultureInfo)
        Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(GetENLanguage)
    End Sub



    Public Shared Function GetUserCulture() As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section return user selected Culture / Language.                         ---
        '-----------------------------------------------------------------------------------------
        Dim strCultureInfo As String = GetCultureCode
        If HttpContext.Current Is Nothing Then Return strCultureInfo
        If HttpContext.Current.Session IsNot Nothing Then
            If HttpContext.Current.Session("gSessionLogin") IsNot Nothing Then
                strCultureInfo = HttpContext.Current.Session("gSessionLogin").Culture_Code
            End If
        End If

        Return strCultureInfo
    End Function

    Public Shared Sub AddBlankDropDownAll(ByRef rLstDropDownList As DropDownList, ByVal rStrCode As String)
        Dim objTemp As ListItem = New ListItem(Resources.Caption.DropdownAllRecords, "")
        rLstDropDownList.Items.Insert(0, objTemp)
        rLstDropDownList.Items.FindByValue(rStrCode).Selected = True
    End Sub

    Public Shared Sub AddBlankDropDown(ByRef rLstDropDownList As DropDownList, ByVal rStrCode As String)
        Dim objTemp As ListItem = New ListItem("---", "")
        rLstDropDownList.Items.Insert(0, objTemp)
        rLstDropDownList.Items.FindByValue(rStrCode).Selected = True
    End Sub

    Public Shared Sub AddOptionDropDown(ByRef rLstDropDownList As DropDownList, ByVal rStrCode As String, ByVal rStrText As String, ByVal rStrValue As String)
        Dim objTemp As ListItem = New ListItem(rStrText, rStrValue)
        rLstDropDownList.Items.Insert(0, objTemp)
        rLstDropDownList.Items.FindByValue(rStrCode).Selected = True
    End Sub

    Public Shared Sub RedirectToErrorPage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section redirects to error page for all unknown errors.                   ---
        '-----------------------------------------------------------------------------------------

        'HttpContext.Current.Response.Redirect("InformationErrorPage.aspx")

        Dim ctx = HttpContext.Current
        ctx.Response.Redirect("InformationErrorPage.aspx", False)   ' Don't abort the thread
        ctx.ApplicationInstance.CompleteRequest()
    End Sub

    Public Shared Sub RedirectToLoginPage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section redirects to login page.                                          ---
        '-----------------------------------------------------------------------------------------

        HttpContext.Current.Response.Redirect("~/Login.aspx")

    End Sub

    Public Shared Function SendEmail(ByVal rStrFrom As String, ByVal rStrRecepient As String, ByVal rStrBcc As String,
                                ByVal rStrCC As String, ByVal rStrSubject As String, ByVal rStrBody As String, ByVal rStrTransType As String,
                                ByVal rStrTransSysNo As String, Optional rStrEmailPrefix As String = "") As MessageObject

        Dim objMessage As New MessageObject
        Try
            ''--- Instantiate a new instance of SmtpClient
            'Dim mSmtpClient As New SmtpClient()

            ''--- Send the mail message
            'mSmtpClient.Send(mMailMessage)

            Dim objArrEmail(10) As Object
            objArrEmail(0) = rStrFrom
            objArrEmail(1) = rStrRecepient
            objArrEmail(2) = rStrBcc & ";" & GetEmailBcc()
            objArrEmail(3) = rStrCC
            objArrEmail(4) = GetEmailPrefix & rStrEmailPrefix & rStrSubject
            objArrEmail(5) = rStrBody
            objArrEmail(6) = IIf(objArrEmail(4).ToString().Contains("REMINDER"), GeneralManager.GetTransTypeReminder, rStrTransType)
            objArrEmail(7) = rStrTransSysNo

            If (HttpContext.Current IsNot Nothing AndAlso HttpContext.Current.Request.ServerVariables("SERVER_NAME") = "localhost") Then
                objMessage = SendActualEmail(objArrEmail)
            Else
                Dim obj As New Threading.Thread(AddressOf SendActualEmail)
                obj.IsBackground = True
                obj.Name = "Sending_Email"
                obj.Start(objArrEmail)
            End If

        Catch ex As Exception
            objMessage.MsgCode = "SendingEmail"
            objMessage.MsgType = "E"
            GeneralManager.CustomMessage("Error in Sending Email", "E")
            Throw
        End Try

        Return objMessage
    End Function

    Public Shared Function SendEmailWithAttachment(ByVal rStrFrom As String,
                                              ByVal rStrRecepient As String,
                                              ByVal rStrBcc As String,
                                              ByVal rStrCC As String,
                                              ByVal rStrSubject As String,
                                              ByVal rStrBody As String,
                                              ByVal rByFileContent As Byte(),
                                              ByVal rStrFileName As String,
                                              ByVal rStrContentType As String,
                                              ByVal rStrTransType As String,
                                              ByVal rStrTransSysNo As String,
                                              Optional ByVal rStrEmailPrefix As String = "") As MessageObject

        Dim objMessage As New MessageObject

        Try
            ''--- Instantiate a new instance of SmtpClient
            'Dim mSmtpClient As New SmtpClient()

            ''--- Send the mail message
            'mSmtpClient.Send(mMailMessage)

            Dim objArrEmail(10) As Object
            objArrEmail(0) = rStrFrom
            objArrEmail(1) = rStrRecepient
            objArrEmail(2) = rStrBcc & ";" & GetEmailBcc()
            objArrEmail(3) = rStrCC
            objArrEmail(4) = GetEmailPrefix & rStrEmailPrefix & rStrSubject
            objArrEmail(5) = rStrBody
            objArrEmail(6) = IIf(objArrEmail(4).ToString().Contains("REMINDER"), GeneralManager.GetTransTypeReminder, rStrTransType)
            objArrEmail(7) = rStrTransSysNo
            objArrEmail(8) = rByFileContent
            objArrEmail(9) = rStrFileName
            objArrEmail(10) = rStrContentType


            If (HttpContext.Current IsNot Nothing AndAlso HttpContext.Current.Request.ServerVariables("SERVER_NAME") = "localhost") Then
                objMessage = SendActualEmail(objArrEmail)
            Else
                Dim obj As New Threading.Thread(AddressOf SendActualEmail)
                obj.IsBackground = True
                obj.Name = "Sending_Email"
                obj.Start(objArrEmail)
            End If

        Catch ex As Exception
            objMessage.MsgCode = "SendingEmail"
            objMessage.MsgType = "E"
            GeneralManager.CustomMessage("Error in Sending Email", "E")
            Throw
        End Try

        Return objMessage
    End Function

    Public Shared Function SendEmailFromHistory(ByVal rStrFrom As String, ByVal rStrSysNo As String, ByVal rObjEmailHistory As Email, Optional ByVal rStrEmailPrefix As String = "") As MessageObject
        'ByVal rStrRecepient As String, _
        'ByVal rStrBcc As String, _
        'ByVal rStrCC As String, _
        'ByVal rStrSubject As String, _
        'ByVal rStrBody As String, _
        'ByVal rByFileContent As Byte(), _
        'ByVal rStrFileName As String, _
        'ByVal rStrContentType As String, _
        'ByVal rStrTransType As String, _
        'ByVal rStrTransSysNo As String, _


        Dim objMessage As New MessageObject

        Try
            ''--- Instantiate a new instance of SmtpClient
            'Dim mSmtpClient As New SmtpClient()

            ''--- Send the mail message
            'mSmtpClient.Send(mMailMessage)

            Dim objArrEmail(10) As Object
            objArrEmail(0) = rStrFrom
            objArrEmail(1) = rObjEmailHistory.Email_Recipient
            objArrEmail(2) = GetEmailBcc()
            objArrEmail(3) = rObjEmailHistory.Email_CC
            Dim strSubject As String = ""

            If rObjEmailHistory.Email_Subject.Contains("REMINDER") Then
                objArrEmail(4) = rObjEmailHistory.Email_Subject
            Else
                strSubject = rObjEmailHistory.Email_Subject.Insert(0, rStrEmailPrefix) 'insert reminder text
                If strSubject.Contains("[UAM") Then
                    objArrEmail(4) = strSubject
                Else
                    objArrEmail(4) = GetEmailPrefix & strSubject
                End If
            End If

            objArrEmail(5) = rObjEmailHistory.Email_Message
            objArrEmail(6) = GeneralManager.GetTransTypeReminder
            objArrEmail(7) = rObjEmailHistory.Trans_SysNo

            If Not String.IsNullOrEmpty(rObjEmailHistory.Email_Attachment) Then
                Dim objApprovalForm As Approval = Nothing
                objApprovalForm = ApprovalManager.GetRequestForm(rStrSysNo, objMessage, rObjEmailHistory.Email_Attachment)
                objArrEmail(8) = objApprovalForm.File_Content
                objArrEmail(9) = objApprovalForm.File_Name
                objArrEmail(10) = objApprovalForm.Content_Type
            End If

            If (HttpContext.Current IsNot Nothing AndAlso HttpContext.Current.Request.ServerVariables("SERVER_NAME") = "localhost") Then
                objMessage = SendActualEmail(objArrEmail)
            Else
                Dim obj As New Threading.Thread(AddressOf SendActualEmail)
                obj.IsBackground = True
                obj.Name = "Sending_Email"
                obj.Start(objArrEmail)
            End If

        Catch ex As Exception
            objMessage.MsgCode = "SendingEmail"
            objMessage.MsgType = "E"
            GeneralManager.CustomMessage("Error in Sending Email", "E")
            Throw
        End Try

        Return objMessage
    End Function


    Public Shared Function ReSendEmailFromHistory(ByVal rStrFrom As String, ByVal rStrSysNo As String, ByVal rObjEmailHistory As Email, ByVal getNewAttachment As Boolean, Optional ByVal rStrEmailPrefix As String = "") As MessageObject
        'ByVal rStrRecepient As String, _
        'ByVal rStrBcc As String, _
        'ByVal rStrCC As String, _
        'ByVal rStrSubject As String, _
        'ByVal rStrBody As String, _
        'ByVal rByFileContent As Byte(), _
        'ByVal rStrFileName As String, _
        'ByVal rStrContentType As String, _
        'ByVal rStrTransType As String, _
        'ByVal rStrTransSysNo As String, _


        Dim objMessage As New MessageObject

        Try
            ''--- Instantiate a new instance of SmtpClient
            'Dim mSmtpClient As New SmtpClient()

            ''--- Send the mail message
            'mSmtpClient.Send(mMailMessage)

            Dim objArrEmail(10) As Object
            objArrEmail(0) = rStrFrom
            objArrEmail(1) = rObjEmailHistory.Email_Recipient

            objArrEmail(2) = GetEmailBcc()
            objArrEmail(3) = rObjEmailHistory.Email_CC
            objArrEmail(4) = rObjEmailHistory.Email_Subject
            objArrEmail(5) = rObjEmailHistory.Email_Message
            objArrEmail(6) = GeneralManager.GetTransTypeReminder
            objArrEmail(7) = rObjEmailHistory.Trans_SysNo


            If Not String.IsNullOrEmpty(rObjEmailHistory.Email_Attachment) Then
                Dim objApprovalForm As Approval = Nothing
                objApprovalForm = ApprovalManager.GetRequestForm(rObjEmailHistory.Trans_SysNo, objMessage)
                objArrEmail(8) = objApprovalForm.File_Content
                objArrEmail(9) = objApprovalForm.File_Name
                objArrEmail(10) = objApprovalForm.Content_Type

            End If

            objMessage = ReSendActualEmail(objArrEmail, rStrSysNo)

        Catch ex As Exception
            objMessage.MsgCode = "SendingEmail"
            objMessage.MsgType = "E"
            GeneralManager.CustomMessage("Error in Sending Email", "E")
            'Throw
        End Try

        Return objMessage
    End Function

    Public Shared Function ReSendActualEmail(ByVal rObjArrEmail As Object, ByVal rStrSysNo As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section sends email using System.Net.Mail.                                ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As MessageObject = New MessageObject

        Dim emailSender As New smtp()
        Using objMailMessage As New MailMessage()
            Try
                emailSender.Send(objMailMessage, rObjArrEmail)
                EmailDB.UpdateEmailLog(rStrSysNo, objMailMessage, rObjArrEmail, objMessage)
            Catch ex As Exception
                Log("ReSendActualEmail:" + objMessage.ReturnKey + ex.ToString())
            End Try

        End Using

        Return objMessage
    End Function

    Public Shared Function SendActualEmail(ByVal rObjArrEmail As Object) As MessageObject

        Dim objMessage As MessageObject = New MessageObject

        If GeneralManager.GetSendEmail <> GeneralManager.GetNoCode Then

            Dim emailSender As New smtp()
            Using objMailMessage As New MailMessage()
                Try
                    emailSender.Send(objMailMessage, rObjArrEmail)
                    EmailDB.InsertEmailLog(rObjArrEmail, objMailMessage, objMessage, True)
                Catch ex As Exception
                    Log("SendActualEmail:" + objMessage.ReturnKey + ex.ToString())
                End Try

            End Using


        End If

        Return objMessage
    End Function

    Public Shared Sub sentEmail_direct(address As String, subject As String, body As String, Optional attachment As Byte() = Nothing, Optional filename As String = "", Optional mediatype As String = "")
        Try
            Dim rObjArrEmail(10) As Object
            rObjArrEmail(0) = GeneralManager.GetEmailAddress

            rObjArrEmail(1) = address
            rObjArrEmail(2) = ""
            rObjArrEmail(3) = ""
            If Not (subject.Contains("(" + GeneralManager.GetUAMSiteName + ")")) Then
                rObjArrEmail(4) = "(" + GeneralManager.GetUAMSiteName + ")"
            End If
            rObjArrEmail(4) += subject
            rObjArrEmail(5) = body

            If Not String.IsNullOrEmpty(mediatype) Then
                rObjArrEmail(8) = attachment
                rObjArrEmail(9) = filename
                rObjArrEmail(10) = mediatype
            End If

            Dim objMessage As MessageObject = New MessageObject

            If (HttpContext.Current IsNot Nothing AndAlso HttpContext.Current.Request.ServerVariables("SERVER_NAME") = "localhost") Then
                'GeneralManager.SendEmail_API(rObjArrEmail, objMessage)

                Dim emailSender As New smtp()
                Using objMailMessage As New MailMessage()
                    Try
                        emailSender.Send(objMailMessage, rObjArrEmail)
                    Catch ex As Exception

                    End Try
                End Using
            Else
                Dim emailSender As New smtp()
                Using objMailMessage As New MailMessage()
                    Try
                        emailSender.Send(objMailMessage, rObjArrEmail)
                    Catch ex As Exception

                    End Try
                End Using
            End If


        Catch ex As Exception

        End Try
    End Sub

    Public Shared Sub SendApi(ByVal obj As Object, ByVal url As String)
        Try
            Dim postdata = JsonConvert.SerializeObject(obj)


            System.Net.ServicePointManager.ServerCertificateValidationCallback = Function(senderX, certificate, chain, sslPolicyErrors)
                                                                                     Return True
                                                                                 End Function

            Dim plainTextBytes = System.Text.Encoding.UTF8.GetBytes(GeneralManager.GetAPI_TokenUserName & GeneralManager.GetAPI_TokenDelim & GeneralManager.GetAPI_TokenUserPassword)
            Dim auth = System.Convert.ToBase64String(plainTextBytes)

            Dim origRequest As HttpWebRequest = DirectCast(HttpWebRequest.Create(url), HttpWebRequest)
            origRequest.Headers.Add("Authorization", "Basic " + auth)
            origRequest.ContentType = "application/json"
            origRequest.AllowAutoRedirect = False
            origRequest.Method = "POST"


            Dim byteArray = Encoding.UTF8.GetBytes(postdata)
            origRequest.ContentLength = byteArray.Length

            Using requestStream = origRequest.GetRequestStream(),
              bufferedStream = New BufferedStream(requestStream),
              binaryWriter = New BinaryWriter(bufferedStream)
                binaryWriter.Write(byteArray)
            End Using

            Dim origResponse = DirectCast(origRequest.GetResponse(), HttpWebResponse)
            Dim Stream As Stream = origResponse.GetResponseStream()
            Dim sr As New StreamReader(Stream, Encoding.GetEncoding("utf-8"))
            Dim str As String = sr.ReadToEnd()
            Dim rtn = JsonConvert.DeserializeObject(Of List(Of Response))(str)

            If (rtn(0).Code <> "0") Then
                Throw New ArgumentNullException(rtn(0).Message)
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Shared Sub PreservedInsertedData(ByRef rObjForm As CustomFormView, ByRef rObjE As System.Web.UI.WebControls.FormViewInsertedEventArgs)

        If (rObjE.ExceptionHandled <> True) Then '--- Check For Error
            rObjE.ExceptionHandled = True
            rObjE.KeepInInsertMode = True
            rObjForm.RequiresDataBinding = False
        Else
            rObjForm.RequiresDataBinding = True
        End If

    End Sub

    Public Shared Sub PreservedUpdatedData(ByRef rObjForm As CustomFormView, ByRef rObjE As System.Web.UI.WebControls.FormViewUpdatedEventArgs)

        If (rObjE.ExceptionHandled <> True) Then '--- Check For Error
            rObjE.ExceptionHandled = True
            rObjE.KeepInEditMode = True
            rObjForm.RequiresDataBinding = False
        Else
            rObjForm.RequiresDataBinding = True
        End If

    End Sub

    Public Shared Function GetNewPassword(ByVal rStrApp As String, ByRef rStrNewPassword As String) As String
        Dim strEncrytedPassword As String = ""

        Return strEncrytedPassword
    End Function

    Public Shared Function CheckDateValidation(ByVal rStrDateFrom As String, ByVal rStrDateTo As String) As Boolean

        If rStrDateFrom <> "" And rStrDateTo <> "" And IsDate(rStrDateFrom) And IsDate(rStrDateTo) Then
            If DateTime.Compare(rStrDateTo, rStrDateFrom) < 0 Then
                CheckDateValidation = False
            Else
                CheckDateValidation = True
            End If
        Else
            CheckDateValidation = True
        End If

    End Function

    Public Shared Sub LogError(ByVal rStrMessage As String)
        'Dim strLog As String = "Application"
        'Dim strMachine As String = "."

        'Dim objEvtLog As New EventLog(strLog, strMachine)
        'objEvtLog.WriteEntry(rStrMessage, EventLogEntryType.Error)

    End Sub

    Public Shared Sub Log(ByVal rStrMessage As String)
        Static lockThis As New Object
        SyncLock lockThis
            Try
                Dim strFileName As String = Items("LOG_PATH") & "log_" & DateTime.Now.ToString("yyyyMMdd") & ".txt"
                Using objWriter As StreamWriter = New StreamWriter(strFileName, True)
                    objWriter.WriteLine(Now.ToString("HH:mm:ss ") & rStrMessage)
                End Using
            Catch ex As Exception

            End Try
        End SyncLock
    End Sub

    Public Shared Sub Log(ByVal ex As Exception)
        Dim strMessage As String = ""
        While ex IsNot Nothing
            strMessage &= ex.Message & vbNewLine & ex.StackTrace
            ex = ex.InnerException
        End While
        Log("*** ERROR: " & strMessage)
    End Sub

    Public Shared Function XMLSerialize(ByVal rObj As Object) As String
        Try
            Using objString As StringWriter = New StringWriter()
                Dim x As New XmlSerializer(rObj.GetType)
                x.Serialize(objString, rObj)
                Return objString.ToString()
            End Using
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Public Shared Function XMLDeserialize(Of T)(ByVal rStrXML As String) As T
        Try
            Using objString As StringReader = New StringReader(rStrXML)
                Dim x As New XmlSerializer(GetType(T))
                Return CType(x.Deserialize(objString), T)
            End Using
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Shared Function GetAbsoluteUrl(ByVal rStrPage As String, Optional ByVal rStrNavigateUrl As String = "") As String

        Dim rtn = ""

        If HttpContext.Current Is Nothing Then
            If rStrNavigateUrl = "" Then
                rtn = DeploymentManager.DeploymentConfiguration("URL") & rStrPage.Replace("~/", "")
            Else
                rtn = rStrNavigateUrl & rStrPage
            End If
        ElseIf VirtualPathUtility.IsAbsolute(rStrPage) Then
            rtn =
              HttpContext.Current.Request.Url.Scheme & "://" _
              & HttpContext.Current.Request.Url.Authority _
              & HttpContext.Current.Request.ApplicationPath _
              & rStrPage

        Else
            rtn =
              HttpContext.Current.Request.Url.Scheme & "://" _
              & HttpContext.Current.Request.Url.Authority _
              & VirtualPathUtility.ToAbsolute(rStrPage)

        End If

        If (rtn.Contains("sgdc2-icof-web1/")) Then
            rtn = rtn.Replace("sgdc2-icof-web1/", "sgdc2-icof-web1.mmh-global.com/")
        End If

        If (rtn.Contains("sgdc2-icof-web1.icof.com.sg/")) Then
            rtn = rtn.Replace("sgdc2-icof-web1.icof.com.sg/", "sgdc2-icof-web1.mmh-global.com/")
        End If

        Return rtn

    End Function



    Public Shared Function CompareObjects_General(beforeObj As Object, afterObj As Object) As List(Of ObjectCompare)
        Dim ls_ObjectCompare As New List(Of ObjectCompare)()

        ' Get the properties of the object type
        Dim props As PropertyInfo() = beforeObj.GetType().GetProperties()

        For Each prop In props
            ' Skip nested properties (classes that are not strings)
            If prop.PropertyType.IsClass AndAlso prop.PropertyType IsNot GetType(String) Then
                Continue For
            End If

            ' Skip lists or arrays
            If GetType(IEnumerable).IsAssignableFrom(prop.PropertyType) AndAlso prop.PropertyType IsNot GetType(String) Then
                Continue For
            End If

            Dim beforeValue = prop.GetValue(beforeObj)
            Dim afterValue = prop.GetValue(afterObj)

            ' Convert null values to String.Empty for comparison
            beforeValue = If(beforeValue Is Nothing, String.Empty, beforeValue)
            afterValue = If(afterValue Is Nothing, String.Empty, afterValue)

            ' Perform the comparison and check if values differ
            If (afterValue.ToString().ToLower().Trim() <> beforeValue.ToString().ToLower().Trim()) Then
                Dim objectCompare As New ObjectCompare()
                objectCompare.ObjProperty = prop.Name
                objectCompare.FromValue = beforeValue.ToString()
                objectCompare.ToValue = afterValue.ToString()

                ls_ObjectCompare.Add(objectCompare)
            End If
        Next

        Return ls_ObjectCompare
    End Function



    Public Shared Function CompareObject(ByRef rObj1 As Object, ByRef rObj2 As Object, ByVal ParamArray rStrFields As String()) As List(Of String)

        Dim lstResult As List(Of String) = New List(Of String)()
        Dim objType As Type = rObj1.GetType()

        For Each strField In rStrFields
            Dim objProp As PropertyInfo = objType.GetProperty(strField)

            If objProp Is Nothing Then
                Throw New Exception("CompareObject - field is not found: " & strField)
            End If
            Dim strValue1 As String = CStr(objProp.GetValue(rObj1, Nothing))
            Dim strValue2 As String = CStr(objProp.GetValue(rObj2, Nothing))

            If String.IsNullOrEmpty(strValue1) Then
                strValue1 = ""
            End If
            If String.IsNullOrEmpty(strValue2) Then
                strValue2 = ""
            End If

            If IsDate(strValue1) Then strValue1 = CDate(strValue1).ToString(GetDateTimeEntryFormatConfig)
            If IsDate(strValue2) Then strValue2 = CDate(strValue2).ToString(GetDateTimeEntryFormatConfig)

            If Not String.Equals(strValue1.Trim, strValue2.Trim, StringComparison.OrdinalIgnoreCase) Then
                lstResult.Add(strField) 'value is diffrerent -> add to list
            End If
        Next

        Return lstResult

    End Function

    Public Shared Function CompareObjectWithValue(ByRef rObj1 As Object, ByRef rObj2 As Object, ByVal ParamArray rStrFields As String()) As List(Of String)

        Dim lstResult As List(Of String) = New List(Of String)()
        Dim objType As Type = rObj1.GetType()

        For Each strField In rStrFields

            Dim objProp As PropertyInfo = objType.GetProperty(strField)

            If objProp Is Nothing Then
                Throw New Exception("CompareObject - field is not found: " & strField)
            End If
            Dim strValue1 As String = CStr(objProp.GetValue(rObj1, Nothing))
            Dim strValue2 As String = CStr(objProp.GetValue(rObj2, Nothing))

            If IsDate(strValue1) Then strValue1 = CDate(strValue1).ToString(GetDateTimeEntryFormatConfig)
            If IsDate(strValue2) Then strValue2 = CDate(strValue2).ToString(GetDateTimeEntryFormatConfig)

            If Not String.Equals(strValue1.Trim, strValue2.Trim, StringComparison.OrdinalIgnoreCase) Then
                lstResult.Add(GetGlobalResourceObject("Caption", strField.Replace("_", "")) & ";" &
                              IIf(strValue1 = "", Resources.Message.EmployeeImport_empty, strValue1) & ";" &
                              IIf(strValue2 = "", Resources.Message.EmployeeImport_empty, strValue2))
            End If
        Next
        Return lstResult
    End Function

    Public Shared Sub SetViewMode(ByVal rObjParent As Control)
        SetVisible(rObjParent, True, "mode", "view", True)
    End Sub

    Public Shared Sub SetEditMode(ByVal rObjParent As Control)
        SetVisible(rObjParent, True, "mode", "edit", True)
    End Sub

    Public Shared Sub SetVisible(ByVal rObjParent As Control, ByVal rBlnVisible As Boolean, ByVal rStrAttribute As String, ByVal rStrValue As String, Optional ByVal rBlnHideOthers As Boolean = False)
        Dim lstControl As List(Of Control) = New List(Of Control)()
        lstControl.Add(rObjParent)

        While lstControl.Count > 0
            Dim objControl As Control = lstControl(0)
            lstControl.RemoveAt(0)

            For Each childControl In objControl.Controls
                lstControl.Add(childControl)
            Next

            If TypeOf objControl Is WebControl Or TypeOf objControl Is UserControl Then
                Dim strCtrlAttr As String = ""
                If TypeOf objControl Is WebControl Then strCtrlAttr = CType(objControl, WebControl).Attributes(rStrAttribute)
                If TypeOf objControl Is UserControl Then strCtrlAttr = CType(objControl, UserControl).Attributes(rStrAttribute)

                If Not String.IsNullOrEmpty(strCtrlAttr) Then
                    If strCtrlAttr = rStrValue Then
                        objControl.Visible = rBlnVisible
                    ElseIf rBlnHideOthers Then
                        objControl.Visible = False
                    End If
                End If
            End If
        End While

    End Sub

    Public Shared Function GetWebServiceClient(rObjMessage As MessageObject) As List(Of String)
        Dim lstWebServiceClient As List(Of String) = New List(Of String)
        lstWebServiceClient = SysConfigurationDB.GetWebServiceClient(rObjMessage)
        Return lstWebServiceClient
    End Function

    Public Shared Function GetSafeEncodedString(ByVal rStr As String) As String
        Dim arr As String() = rStr.Split(" ")

        Dim str As StringBuilder = New StringBuilder()
        For Each s As String In arr
            'cut string to pieces
            If s.Length > 30 Then
                Dim s2 As String = s
                While s2.Length > 30
                    If s2.Contains(vbCr) Then
                        Dim idx As Integer = s2.IndexOf(vbCr)
                        str.Append(s2.Substring(0, idx + 1))
                        s2 = s2.Substring(idx + 1)
                    Else
                        str.Append(s2.Substring(0, 30)).Append(Chr(14))
                        s2 = s2.Substring(30)
                    End If
                End While
                If s2.Length > 0 Then str.Append(s2).Append(Chr(14))
            Else
                str.Append(s).Append(" ")
            End If
        Next
        Return HttpUtility.HtmlEncode(str.ToString().Trim()).Replace(vbCrLf, "<BR>").Replace(vbCr, "<BR>").Replace(vbLf, "<BR>").Replace(Chr(14), "&shy;")
    End Function

    Public Shared Function GetSQL(ByVal rSqlCmd As SqlCommand) As String
        Dim str As StringBuilder = New StringBuilder()

        For Each objParam As SqlParameter In rSqlCmd.Parameters
            str.AppendLine("declare " & objParam.ParameterName & " as nvarchar(max)")
            If objParam.Value IsNot DBNull.Value Then
                str.AppendLine("select " & objParam.ParameterName & " = N'" & objParam.Value.ToString().Replace("'", "''") & "'")
            End If
        Next
        str.AppendLine()
        str.Append(rSqlCmd.CommandText)

        Return str.ToString()
    End Function

    Public Shared Function GenerateHtmlTableFromDataTable(ByVal dt As DataTable) As String
        Dim sb As New StringBuilder()
        sb.Append("<html><table border=""1"" cellpadding=""2"" cellspacing=""0"" bordercolor=""#000000"">")

        sb.Append("<tr>")
        For Each column As DataColumn In dt.Columns
            sb.AppendFormat("<td bordercolor=""#000000"">{0}</td>", column.ColumnName)
        Next
        sb.Append("</tr>")

        For Each row As DataRow In dt.Rows
            sb.Append("<tr>")
            For Each column As DataColumn In dt.Columns
                sb.AppendFormat("<td bordercolor=""#000000"">{0}</td>", row(column))
            Next
            sb.Append("</tr>")
        Next

        sb.Append("</table></html>")
        Return sb.ToString()
    End Function


    Public Shared Function GetGlobalResourceObject(ByVal classKey As String, ByVal resourceKey As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns resource based on culture code in SYS_Configuration                                         
        '-----------------------------------------------------------------------------------------

        Return GetGlobalResourceObject(classKey, resourceKey, GetCultureCode)

    End Function

    Private Shared _resMan As ConcurrentDictionary(Of String, ResourceManager) = New ConcurrentDictionary(Of String, ResourceManager)()
    Public Shared Function GetGlobalResourceObject(ByVal classKey As String, ByVal resourceKey As String, ByVal cultureCode As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns resource based on parameters                                         
        '-----------------------------------------------------------------------------------------
        Dim getStringKey As String = ""
        Dim strValue As String = ""
        If Not String.IsNullOrEmpty(resourceKey) Then
            Dim systemCulture As CultureInfo = New CultureInfo(cultureCode)
            getStringKey = resourceKey.ToCharArray().Where(Function(k) Not Char.IsDigit(k)).ToArray()  'remove number from key
            'strValue = HttpContext.GetGlobalResourceObject(classKey, getStringKey, systemCulture)
            If Not _resMan.ContainsKey(classKey) Then _resMan(classKey) = New ResourceManager(classKey, GetType(Resources.Message).Assembly)
            Dim res As ResourceManager = _resMan(classKey)
            strValue = res.GetString(getStringKey, systemCulture)
        End If
        If strValue IsNot Nothing Then
            Return strValue
        Else
            'GeneralManager.Log(getStringKey)
            Return resourceKey
        End If
        'Return IIf(strValue IsNot Nothing, strValue, resourceKey)
    End Function

    Public Shared Function GetLocalizedItemInfo(ByVal rStrItemInfo As String, ByVal rStrCultureInfo As String) As String
        'replace item info with localized language
        Dim strItemInfoOT As String = rStrItemInfo.Replace("Token Number", GeneralManager.GetGlobalResourceObject("Caption", "BankTokenSerialNo", rStrCultureInfo)) _
        .Replace("Company Group", GeneralManager.GetGlobalResourceObject("Caption", "CompanyGroup", rStrCultureInfo)) _
        .Replace("Code", GeneralManager.GetGlobalResourceObject("Caption", "Code", rStrCultureInfo)) _
        .Replace("Brand", GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneBrand", rStrCultureInfo)) _
        .Replace("Model", GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneModel", rStrCultureInfo)) _
        .Replace("Company", GeneralManager.GetGlobalResourceObject("Caption", "Company", rStrCultureInfo)) _
        .Replace("Provider", GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePlanProvider", rStrCultureInfo)) _
        .Replace("IMEI#", GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneIMEINumber", rStrCultureInfo)) _
        .Replace("Serial No", GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhoneSerialNumber", rStrCultureInfo)) _
        .Replace("PIN#", GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePhonePINNumber", rStrCultureInfo)) _
        .Replace("Bank", GeneralManager.GetGlobalResourceObject("Caption", "Bank", rStrCultureInfo)) _
        .Replace("Cardholder Name", GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCardholderName", rStrCultureInfo)) _
        .Replace("Card Type", GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCardType", rStrCultureInfo)) _
        .Replace("Card No", GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCardNo", rStrCultureInfo)) _
        .Replace("Expiry Date", GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardExpiryDate", rStrCultureInfo)) _
        .Replace("Account No", GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePlanAccountNo", rStrCultureInfo)) _
        .Replace("Phone No", GeneralManager.GetGlobalResourceObject("Caption", "ItemMobilePlanPhoneNo", rStrCultureInfo))
        Return strItemInfoOT
    End Function

    Public Shared Function ConvertObjectToJSON(ByVal rlst As Object) As String
        Return JsonConvert.SerializeObject(rlst)
    End Function

    Public Shared Function ConvertJSONToDictionary(ByVal rstr As String) As Dictionary(Of String, String)
        Return JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(rstr)
    End Function

    Public Shared Sub ServerConn_RetryAttempt(ByVal attempt As Integer)
        SysConfigurationDB.ServerConn_RetryAttempt(attempt)
    End Sub

    Public Shared Sub UpdateRcsEmployeeDetails(ByVal empid As String)

        Try
            Dim emp_obj = EmployeeManager.GetEmployee(empid, Nothing)

            Dim lstRCSSystemCode As List(Of String) = New List(Of String)
            Dim j As Integer = 0
            Dim intRCSDepartment As Integer = 0

            lstRCSSystemCode = SystemAccessManager.GetDefaultSystemByType(emp_obj.OrgStruct_Code, "RCSUserBrowse.aspx", Nothing)
            If lstRCSSystemCode.Count > 0 Then
                For j = 0 To lstRCSSystemCode.Count - 1
                    Dim strRCSSystemCode = lstRCSSystemCode.Item(j)

                    'get RCS DepartmentID
                    intRCSDepartment = RCSManager.UpdateRCSDepartment(strRCSSystemCode, emp_obj.Department_Code)

                    Dim objRCS As RCS = New RCS

                    Dim intRCSUserID As Integer = 0
                    intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, empid, Nothing)
                    If intRCSUserID <> 0 Then
                        'update temp table
                        objRCS = RCSManager.GetUser(strRCSSystemCode, GeneralManager.GetTemporaryTable, intRCSUserID, Nothing)
                        If objRCS.User_ID <> "0" Then
                            objRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
                            objRCS.User_Name = emp_obj.Employee_Name
                            objRCS.Full_Name = emp_obj.Bank_Account_Name
                            objRCS.Bank_Account_No = emp_obj.Bank_Account_No
                            objRCS.Bank_Code = emp_obj.Bank_Account_BankCode
                            objRCS.Branch_Code = emp_obj.Bank_Account_BranchCode
                            objRCS.Employee_Group = emp_obj.Employee_Group
                            objRCS.Department_ID = intRCSDepartment
                            RCSManager.InsertUpdateUserOnly(objRCS, GeneralManager.GetConnectionString)
                        End If

                        'update live table
                        objRCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, Nothing, GeneralManager.GetConnectionString)
                        If objRCS.User_ID <> "0" Then
                            objRCS.Source_Table_Type = ""
                            objRCS.Full_Name = emp_obj.Bank_Account_Name
                            objRCS.Bank_Account_No = emp_obj.Bank_Account_No
                            objRCS.Bank_Code = emp_obj.Bank_Account_BankCode
                            objRCS.Branch_Code = emp_obj.Bank_Account_BranchCode
                            objRCS.Employee_Group = emp_obj.Employee_Group
                            objRCS.Department_ID = intRCSDepartment
                            RCSManager.InsertUpdateUserOnly(objRCS, GeneralManager.GetConnectionString)
                        End If


                    End If
                Next
            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Public Shared Sub UpdateTravelEmployeeDetails(ByVal empid As String)

        Try

            Dim emp_obj = EmployeeManager.GetEmployee(empid, Nothing)
            Dim objMessage As MessageObject = New MessageObject
            Dim strTravelSystemCode As String = ""

            Dim lstTravelSystemCode As List(Of String) = New List(Of String)
            Dim j As Integer = 0
            lstTravelSystemCode = SystemAccessManager.GetDefaultSystemByType(emp_obj.OrgStruct_Code, "HDPUserBrowse.aspx", objMessage)

            For j = 0 To lstTravelSystemCode.Count - 1
                strTravelSystemCode = lstTravelSystemCode.Item(j)

                If Not HDPManager.CheckEmpGroupColumnExists(strTravelSystemCode, objMessage) Then Continue For

                Dim objTravel As HDP = New HDP

                Dim intTravelUserID As Integer = HDPManager.GetUserIDByEmployeeID(strTravelSystemCode, empid, objMessage)

                If intTravelUserID <> 0 Then
                    'update temp table
                    objTravel = HDPManager.GetUser(strTravelSystemCode, GeneralManager.GetTemporaryTable, intTravelUserID, objMessage)
                    If objTravel.User_ID <> "0" Then
                        objTravel.Source_Table_Type = GeneralManager.GetTemporaryTable
                        objTravel.Employee_Group = emp_obj.Employee_Group
                        HDPManager.InsertUpdateUserOnly(objTravel, GeneralManager.GetConnectionString)
                    End If

                    'update live table
                    objTravel = HDPManager.GetUser(strTravelSystemCode, "", intTravelUserID, objMessage, GeneralManager.GetConnectionString)
                    If objTravel.User_ID <> "0" Then
                        objTravel.Source_Table_Type = ""
                        objTravel.Employee_Group = emp_obj.Employee_Group
                        HDPManager.InsertUpdateUserOnly(objTravel, GeneralManager.GetConnectionString)
                    End If
                End If
            Next
        Catch ex As Exception
            Throw ex
        End Try

    End Sub
    Public Shared Function SyncAppUser(ByVal objSystemAccess As SystemAccess) As List(Of String)


        Dim ls_rtn As New List(Of String)

        Try

            If objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
                ls_rtn.Add("Not Support for External System")
                Return ls_rtn
            End If

            If SystemAccessManager.TestDatabaseConnection(objSystemAccess) <> "OK" Then
                ls_rtn.Add("TestDatabaseConnection Fail")
                Return ls_rtn
            End If

            Dim lstEmployee As List(Of Employee) = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", Nothing, "")
            Dim lstEmpID As List(Of String) = (From x In lstEmployee Select x.Employee_ID).ToList()


            BaseUserManager.ClearApplicationUser(objSystemAccess.System_Code)

            If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
                Dim lstIFUNDUser As List(Of IFUND) = IFUNDManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                For Each Item In lstIFUNDUser
                    Dim objIFUNDUser As IFUND = IFUNDManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objIFUNDUser) Then Continue For
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objIFUNDUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objIFUNDUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
                Dim lstACMSUser As List(Of ACMS) = ACMSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", Nothing, "")
                For Each Item In lstACMSUser
                    Dim objACMSUser As ACMS = ACMSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objACMSUser) Then Continue For
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objACMSUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objACMSUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
                Dim lstCFSUser As List(Of CFS) = CFSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                For Each Item In lstCFSUser
                    Dim objCFSUser As CFS = CFSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objCFSUser) Then Continue For
                    objCFSUser.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objCFSUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objCFSUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
                Dim lstCLSUser As List(Of CLS) = CLSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                For Each Item In lstCLSUser
                    Dim objCLSUser As CLS = CLSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objCLSUser) Then Continue For
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objCLSUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objCLSUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
                Dim lstCMSUser As List(Of CMS) = CMSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", Nothing, "")
                For Each Item In lstCMSUser
                    Dim objCMSUser As CMS = CMSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objCMSUser) Then Continue For
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objCMSUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objCMSUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------
            ElseIf objSystemAccess.Navigate_Url.Contains("CorpPassUserBrowse.aspx") Then
                Dim lstCorpPassUser As List(Of CorpPass) = CorpPassManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                For Each Item In lstCorpPassUser
                    Dim objCorpPassUser As CorpPass = CorpPassManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objCorpPassUser) Then Continue For
                    objCorpPassUser.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objCorpPassUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objCorpPassUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------
            ElseIf objSystemAccess.Navigate_Url.Contains("SharePointUserBrowse.aspx") Then
                Dim lstSharePointUser As List(Of SharePoint) = SharePointManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                For Each Item In lstSharePointUser
                    Dim objSharePointUser As SharePoint = SharePointManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objSharePointUser) Then Continue For
                    objSharePointUser.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objSharePointUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objSharePointUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
                Dim lstFPSUser As List(Of FPS) = FPSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", Nothing, "")
                For Each Item In lstFPSUser
                    Dim objFPSUser As FPS = FPSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objFPSUser) Then Continue For
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objFPSUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objFPSUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
                Dim lstICPUser As List(Of ICP) = ICPManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                For Each Item In lstICPUser
                    Dim objICPUser As ICP = ICPManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objICPUser) Then Continue For
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objICPUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objICPUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
                Dim lstRMIUser As List(Of RMI) = RMIManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", Nothing, "")
                For Each Item In lstRMIUser
                    Dim objRMIUser As RMI = RMIManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objRMIUser) Then Continue For
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objRMIUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objRMIUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
                Dim lstRCSUser As List(Of RCS) = RCSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", "", "", Nothing, "")
                For Each Item In lstRCSUser
                    Dim objRCSUser As RCS = RCSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objRCSUser) Then Continue For
                    If objRCSUser.Employee_ID.Trim.ToLower <> "administrator" Then
                        Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objRCSUser)
                        ls_rtn.Add(objSystemAccess.System_Description & ": " & objRCSUser.User_Login_ID & " " & objMessage.MsgCode)
                    End If
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
                Dim lstHDPUser As List(Of HDP) = HDPManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", Nothing, "")
                For Each Item In lstHDPUser
                    Dim objHDPUser As HDP = HDPManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objHDPUser) Then Continue For
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objHDPUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objHDPUser.User_Login_ID & " " & objMessage.MsgCode)
                Next

                lstHDPUser = HDPManager.GetTechnicians(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", "", Nothing, "")
                For Each Item In lstHDPUser
                    Dim objHDPUser As HDP = HDPManager.GetTechnician(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objHDPUser) Then Continue For
                    objHDPUser.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objHDPUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objHDPUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
                Dim lstICTSUser As List(Of ICTS) = ICTSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")

                For Each Item In lstICTSUser
                    Dim objICTSUser As ICTS = ICTSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)

                    If Not lstEmpID.Contains(objICTSUser.Employee_ID) Then Continue For

                    Dim strEmpUAMSiteName As String = GetEmployeeUAMInstanceName(objICTSUser.Employee_ID)
                    Dim blnMatchUAMSiteName As Boolean = (strEmpUAMSiteName = GeneralManager.GetUAMSiteName())

                    If objICTSUser.UserType_Code = "REP" Or objICTSUser.UserType_Code = "RSV" Then
                        'for reporter/supervisor, must have insured entity
                        If objICTSUser.InsuredEntityList.Count <= 0 Then Continue For

                        'for reporter/supervisor not in the correct UAM site, must check if insured entity assigned only exist in this instance
                        If Not blnMatchUAMSiteName Then
                            Dim blnOK As Boolean = False
                            For Each objIns In objICTSUser.InsuredEntityList
                                Dim arr = objIns.UAM_Site_Name.Split(",")
                                If Not arr.Contains(strEmpUAMSiteName) Then
                                    blnOK = True
                                    Exit For
                                End If
                            Next

                            If Not blnOK Then Continue For 'do not save the user to this uam instance
                        End If

                    ElseIf Not blnMatchUAMSiteName Then
                        'for non reporter/supervisor, must match UAM site name
                        Continue For
                    End If

                    objICTSUser.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objICTSUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objICTSUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("NCTSUserBrowse.aspx") Then
                Dim lstNCTSUser As List(Of NCTS) = NCTSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                For Each Item In lstNCTSUser
                    Dim objNCTSUser As NCTS = NCTSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objNCTSUser) Then Continue For
                    objNCTSUser.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objNCTSUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objNCTSUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------


            ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Then
                Dim lstStandardUser As List(Of StandardUser) = StandardUserManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                For Each Item In lstStandardUser
                    Dim objStandardUser As StandardUser = StandardUserManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not objSystemAccess.System_Description.Contains("UAM") Then If Not IsEmployeeAccountForUAMInstance(lstEmpID, objStandardUser) Then Continue For
                    objStandardUser.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objStandardUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objStandardUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Then
                Dim lstStandard2User As List(Of Standard2) = Standard2Manager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                For Each Item In lstStandard2User
                    Dim objStandard2User As Standard2 = Standard2Manager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objStandard2User) Then Continue For
                    objStandard2User.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objStandard2User)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objStandard2User.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("EPSUserBrowse.aspx") Then
                Dim lstEPSUser As List(Of EPS) = EPSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                For Each Item In lstEPSUser
                    Dim objEPSUser As EPS = EPSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objEPSUser) Then Continue For
                    objEPSUser.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objEPSUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objEPSUser.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("Standard3UserBrowse.aspx") Then
                Dim lstStandard3User As List(Of Standard3) = Standard3Manager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                For Each Item In lstStandard3User
                    Dim objStandard3User As Standard3 = Standard3Manager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objStandard3User) Then Continue For
                    objStandard3User.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objStandard3User)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & objStandard3User.User_Login_ID & " " & objMessage.MsgCode)
                Next
                '---------------------------------------------------------------------------------------------------------------------------------------------

            ElseIf objSystemAccess.Navigate_Url.Contains("UMUserBrowse.aspx") Then
                Dim lstUMUser As List(Of UM) = UMManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                For Each Item In lstUMUser
                    Dim objUMUser As UM = UMManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, objUMUser) Then Continue For
                    objUMUser.Data = "1"
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objUMUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & Item.User_Login_ID & " " & objMessage.MsgCode)
                Next


            ElseIf objSystemAccess.Navigate_Url.Contains("E1sysUserBrowse.aspx") Then
                Dim lstEMSUser As List(Of EMS) = EMSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                For Each Item In lstEMSUser
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, Item) Then Continue For
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(Item)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & Item.User_Login_ID & " " & objMessage.MsgCode)
                Next

            ElseIf objSystemAccess.Navigate_Url.Contains("eIRUserBrowse.aspx") Then
                Dim lstEirUser As List(Of eIR) = eIRManager.GetUserList(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                For Each eirUser In lstEirUser
                    If Not IsEmployeeAccountForUAMInstance(lstEmpID, eirUser) Then Continue For
                    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(eirUser)
                    ls_rtn.Add(objSystemAccess.System_Description & ": " & eirUser.User_Login_ID & " " & objMessage.MsgCode)
                Next

            End If

        Catch ex As Exception
            ls_rtn.Add(ex.Message)
            Return ls_rtn
        End Try

        Return ls_rtn
    End Function

    Public Shared Function IsEmployeeAccountForUAMInstance(lstEmpID As List(Of String), rObjUser As BaseUser) As Boolean

        If (rObjUser.Approval_Form = "EMS_APPROVALFORM") Then
            If Not lstEmpID.Contains(rObjUser.User_ID) Then Return False
            If Not IsEmployeeMatchUAMInstance(rObjUser.User_ID) Then Return False
        Else
            If Not lstEmpID.Contains(rObjUser.Employee_ID) Then Return False
            If Not IsEmployeeMatchUAMInstance(rObjUser.Employee_ID) Then Return False
        End If

        Return True
    End Function

    Public Shared Function IsEmployeeAccountMatchUser(lstEmpID As List(Of String), rObjUser As BaseUser) As Boolean

        If Not (rObjUser.Employee_ID Is Nothing) Then
            If (rObjUser.Approval_Form = "EMS_APPROVALFORM") Then
                If Not lstEmpID.Contains(rObjUser.User_ID) Then Return False
            Else
                If Not lstEmpID.Contains(rObjUser.Employee_ID) Then Return False
            End If
        End If


        Return True
    End Function

    Public Shared Function IsEmployeeMatchUAMInstance(rStrEmpID As String) As Boolean
        Dim strEmpUAMSiteName As String = GetEmployeeUAMInstanceName(rStrEmpID)
        Return strEmpUAMSiteName = GetUAMSiteName()
    End Function

    Public Shared Function GetEmployeeUAMInstanceName(rStrEmpID As String) As String
        Static lstUAMSiteMap As Dictionary(Of String, String) = Nothing

        'get mapping of UAM Site
        If lstUAMSiteMap Is Nothing Then
            lstUAMSiteMap = New Dictionary(Of String, String)()
            Dim strUAMSiteMap = GeneralManager.Items("UAM_SITE_MAP") 'UAM SG=ICOF-,MMH-,MXM-,ISC-,IS-|UAM Malaysia=ICOF,MM,MMOF|UAM Vietnam=IVN-|UAM Europe=CAMP-,CAMP-T,IGER-,IMBI-,MCB-,MCS-,MIB-,MIB-T,MSCH-,MSCH-T

            Dim arrUAMSiteMap = strUAMSiteMap.Split("|")
            For Each strItem In arrUAMSiteMap
                Dim arr1 = strItem.Split("=")
                Dim arr2 = arr1(1).Split(",")
                For Each x In arr2
                    lstUAMSiteMap(x) = arr1(0)
                Next
            Next
        End If

        'strip numbers from employee to get the initial
        Dim strEmpInitial As String = rStrEmpID.Replace("0", "").Replace("1", "").Replace("2", "").Replace("3", "").Replace("4", "").Replace("5", "").Replace("6", "").Replace("7", "").Replace("8", "").Replace("9", "")

        'get employee UAM site name
        Dim strEmpUAMSiteName As String = GeneralManager.GetUAMSiteName()
        If lstUAMSiteMap.ContainsKey(strEmpInitial) Then strEmpUAMSiteName = lstUAMSiteMap(strEmpInitial)

        Return strEmpUAMSiteName
    End Function
    Public Shared Sub RunExternalAppCrossCheck(cancellationToken As CancellationToken)

        cancellationToken.ThrowIfCancellationRequested()
        ExternalApp_CrossCheck(cancellationToken)

    End Sub

    Public Shared Sub ExternalApp_CrossCheck(cancellationToken As CancellationToken)

        Dim ls_objAppUser As New List(Of External)
        Dim ls_objUAMUser As New List(Of External)
        Dim ls_diff As New List(Of External)
        Dim objMessage As MessageObject = New MessageObject()



        Dim lstEmployee As List(Of Employee) = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", objMessage, "")
        Dim lstEmpID As List(Of String) = (From x In lstEmployee Select x.Employee_ID).ToList()

        Dim lstSystemAccess As List(Of SystemAccess) = SystemAccessManager.GetServers("", "", "", GeneralManager.GetStatusActive, objMessage, "")

        For Each objSystemAccess In lstSystemAccess

            cancellationToken.ThrowIfCancellationRequested()

            If SystemAccessManager.TestDatabaseConnection(objSystemAccess) <> "OK" Then
                Continue For
            End If

            Dim ls_objUser_UAM = ExternalManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "A", objMessage, "", True)
            If (ls_objUser_UAM.Count > 0) Then
                ls_objUAMUser.AddRange(ls_objUser_UAM)
            End If

            Try
                If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
                    Dim lstIFUNDUser As List(Of IFUND) = IFUNDManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")

                    For Each Item In lstIFUNDUser
                        Dim objIFUNDUser As IFUND = IFUNDManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objIFUNDUser) Then Continue For
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objIFUNDUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)

                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
                    Dim lstACMSUser As List(Of ACMS) = ACMSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", Nothing, "")
                    For Each Item In lstACMSUser
                        Dim objACMSUser As ACMS = ACMSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objACMSUser) Then Continue For
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objACMSUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
                    Dim lstCFSUser As List(Of CFS) = CFSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                    For Each Item In lstCFSUser
                        Dim objCFSUser As CFS = CFSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objCFSUser) Then Continue For
                        objCFSUser.Data = "1"
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objCFSUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
                    Dim lstCLSUser As List(Of CLS) = CLSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                    For Each Item In lstCLSUser
                        Dim objCLSUser As CLS = CLSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objCLSUser) Then Continue For
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objCLSUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
                    Dim lstCMSUser As List(Of CMS) = CMSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", Nothing, "")
                    For Each Item In lstCMSUser
                        Dim objCMSUser As CMS = CMSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objCMSUser) Then Continue For
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objCMSUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------
                ElseIf objSystemAccess.Navigate_Url.Contains("CorpPassUserBrowse.aspx") Then
                    Dim lstCorpPassUser As List(Of CorpPass) = CorpPassManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                    For Each Item In lstCorpPassUser
                        Dim objCorpPassUser As CorpPass = CorpPassManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objCorpPassUser) Then Continue For
                        objCorpPassUser.Data = "1"
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objCorpPassUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------
                ElseIf objSystemAccess.Navigate_Url.Contains("SharePointUserBrowse.aspx") Then
                    Dim lstSharePointUser As List(Of SharePoint) = SharePointManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                    For Each Item In lstSharePointUser
                        Dim objSharePointUser As SharePoint = SharePointManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objSharePointUser) Then Continue For
                        objSharePointUser.Data = "1"
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objSharePointUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
                    Dim lstFPSUser As List(Of FPS) = FPSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", Nothing, "")
                    For Each Item In lstFPSUser
                        Dim objFPSUser As FPS = FPSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objFPSUser) Then Continue For
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objFPSUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
                    Dim lstICPUser As List(Of ICP) = ICPManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                    For Each Item In lstICPUser
                        Dim objICPUser As ICP = ICPManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objICPUser) Then Continue For
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objICPUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
                    Dim lstRMIUser As List(Of RMI) = RMIManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", Nothing, "")
                    For Each Item In lstRMIUser
                        Dim objRMIUser As RMI = RMIManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objRMIUser) Then Continue For
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objRMIUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
                    Dim lstRCSUser As List(Of RCS) = RCSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", "", "", Nothing, "")
                    For Each Item In lstRCSUser
                        Dim objRCSUser As RCS = RCSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objRCSUser) Then Continue For
                        If objRCSUser.Employee_ID.Trim.ToLower <> "administrator" Then
                            Dim objAppUser As External = BaseUserManager.GetApplicationUser(objRCSUser)

                            If Not objAppUser.Status_User = "A" Then Continue For
                            ls_objAppUser.Add(objAppUser)
                        End If
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
                    Dim lstHDPUser As List(Of HDP) = HDPManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", Nothing, "")
                    For Each Item In lstHDPUser
                        Dim objHDPUser As HDP = HDPManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objHDPUser) Then Continue For
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objHDPUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next

                    'lstHDPUser = HDPManager.GetTechnicians(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", "", Nothing, "")
                    'For Each Item In lstHDPUser
                    '    Dim objHDPUser As HDP = HDPManager.GetTechnician(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                    '    If Not IsEmployeeAccountMatchUser(lstEmpID, objHDPUser) Then Continue For
                    '    objHDPUser.Data = "1"
                    '    Dim objMessage = BaseUserManager.InsertUpdateApplicationUser(objHDPUser)
                    '    ls_rtn.Add(objSystemAccess.System_Description & ": " & objHDPUser.User_Login_ID & " " & objMessage.MsgCode)
                    'Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
                    Dim lstICTSUser As List(Of ICTS) = ICTSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")

                    For Each Item In lstICTSUser
                        Dim objICTSUser As ICTS = ICTSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)

                        If Not lstEmpID.Contains(objICTSUser.Employee_ID) Then Continue For

                        Dim strEmpUAMSiteName As String = GetEmployeeUAMInstanceName(objICTSUser.Employee_ID)
                        Dim blnMatchUAMSiteName As Boolean = (strEmpUAMSiteName = GeneralManager.GetUAMSiteName())

                        If objICTSUser.UserType_Code = "REP" Or objICTSUser.UserType_Code = "RSV" Then
                            'for reporter/supervisor, must have insured entity
                            If objICTSUser.InsuredEntityList.Count <= 0 Then Continue For

                            'for reporter/supervisor not in the correct UAM site, must check if insured entity assigned only exist in this instance
                            If Not blnMatchUAMSiteName Then
                                Dim blnOK As Boolean = False
                                For Each objIns In objICTSUser.InsuredEntityList
                                    Dim arr = objIns.UAM_Site_Name.Split(",")
                                    If Not arr.Contains(strEmpUAMSiteName) Then
                                        blnOK = True
                                        Exit For
                                    End If
                                Next

                                If Not blnOK Then Continue For 'do not save the user to this uam instance
                            End If

                        ElseIf Not blnMatchUAMSiteName Then
                            'for non reporter/supervisor, must match UAM site name
                            Continue For
                        End If

                        objICTSUser.Data = "1"
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objICTSUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("NCTSUserBrowse.aspx") Then
                    Dim lstNCTSUser As List(Of NCTS) = NCTSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                    For Each Item In lstNCTSUser
                        Dim objNCTSUser As NCTS = NCTSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objNCTSUser) Then Continue For
                        objNCTSUser.Data = "1"
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objNCTSUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------


                ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Then
                    Dim lstStandardUser As List(Of StandardUser) = StandardUserManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                    For Each Item In lstStandardUser
                        Dim objStandardUser As StandardUser = StandardUserManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not objSystemAccess.System_Description.Contains("UAM") Then If Not IsEmployeeAccountMatchUser(lstEmpID, objStandardUser) Then Continue For
                        objStandardUser.Data = "1"
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objStandardUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Then
                    Dim lstStandard2User As List(Of Standard2) = Standard2Manager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                    For Each Item In lstStandard2User
                        Dim objStandard2User As Standard2 = Standard2Manager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objStandard2User) Then Continue For
                        objStandard2User.Data = "1"
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objStandard2User)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("EPSUserBrowse.aspx") Then
                    Dim lstEPSUser As List(Of EPS) = EPSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                    For Each Item In lstEPSUser
                        Dim objEPSUser As EPS = EPSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objEPSUser) Then Continue For
                        objEPSUser.Data = "1"
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objEPSUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("Standard3UserBrowse.aspx") Then
                    Dim lstStandard3User As List(Of Standard3) = Standard3Manager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                    For Each Item In lstStandard3User
                        Dim objStandard3User As Standard3 = Standard3Manager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objStandard3User) Then Continue For
                        objStandard3User.Data = "1"
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objStandard3User)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next
                    '---------------------------------------------------------------------------------------------------------------------------------------------

                ElseIf objSystemAccess.Navigate_Url.Contains("UMUserBrowse.aspx") Then
                    Dim lstUMUser As List(Of UM) = UMManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "")
                    For Each Item In lstUMUser
                        Dim objUMUser As UM = UMManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, Nothing)
                        If Not IsEmployeeAccountMatchUser(lstEmpID, objUMUser) Then Continue For
                        objUMUser.Data = "1"
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(objUMUser)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next


                ElseIf objSystemAccess.Navigate_Url.Contains("E1sysUserBrowse.aspx") Then
                    Dim lstEMSUser As List(Of EMS) = EMSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                    For Each Item In lstEMSUser
                        If Not IsEmployeeAccountMatchUser(lstEmpID, Item) Then Continue For
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(Item)

                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next

                ElseIf objSystemAccess.Navigate_Url.Contains("eIRUserBrowse.aspx") Then
                    Dim lstEirUser As List(Of eIR) = eIRManager.GetUserList(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "")
                    For Each eirUser In lstEirUser
                        If Not IsEmployeeAccountMatchUser(lstEmpID, eirUser) Then Continue For
                        Dim objAppUser As External = BaseUserManager.GetApplicationUser(eirUser)
                        If Not objAppUser.Status_User = "A" Then Continue For
                        ls_objAppUser.Add(objAppUser)
                    Next

                End If
            Catch ex As Exception
                GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] ExternalApp_CrossCheck : [" + objSystemAccess.System_Code + "]" + ex.ToString())
            End Try
        Next

        ls_diff = GetDifferences(ls_objAppUser, ls_objUAMUser)


        Dim dataTable As New DataTable()

        Dim propInfoEmpId = GetType(External).GetProperty("Employee_ID")
        Dim propInfoEmpName = GetType(External).GetProperty("System_Code")
        Dim propInfoRemark = GetType(External).GetProperty("Remark")

        dataTable.Columns.Add(propInfoEmpId.Name, propInfoEmpId.PropertyType)
        dataTable.Columns.Add(propInfoEmpName.Name, propInfoEmpName.PropertyType)
        dataTable.Columns.Add(propInfoRemark.Name, propInfoRemark.PropertyType)

        For Each user In ls_diff
            Dim newRow As DataRow = dataTable.NewRow()
            newRow(propInfoEmpId.Name) = propInfoEmpId.GetValue(user)
            newRow(propInfoEmpName.Name) = propInfoEmpName.GetValue(user)
            newRow(propInfoRemark.Name) = propInfoRemark.GetValue(user)
            dataTable.Rows.Add(newRow)
        Next

        Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
        ExcelOutputManager.CreateWorksheetFromDataTable(wb, "List", dataTable)

        If wb IsNot Nothing Then

            Dim strFileName = "SystemUserCompareList_" + GeneralManager.SiteName + "_" + Date.Now.ToString("ddMMyyyy_HHmmss") & ".xls"
            Dim strFilePath As String = Path.GetTempPath() & strFileName
            If File.Exists(strFilePath) Then File.Delete(strFilePath)

            Using objStream As FileStream = New FileStream(strFilePath, FileMode.CreateNew)
                wb.Write(objStream)
            End Using

            Dim strSubject As String = "System User Compare List " + Date.Now.ToString("ddMMyyyy_HHmmss")
            Dim strMessage As String = ""

            Dim strRecipients As String = GeneralManager.GetTechnicalSupportEmail_Backup

            If strRecipients <> "" Then

                GeneralManager.sentEmail_direct(strRecipients, strSubject, "", File.ReadAllBytes(strFilePath), strFileName, "application/vnd.ms-excel")

                'GeneralManager.SendEmailWithAttachment(GeneralManager.GetEmailAddress, strRecipients, "", "",
                '                   strSubject, strMessage, File.ReadAllBytes(strFilePath),
                '                   strFileName, "application/vnd.ms-excel", "IT_EmployeeList", "", "")

            End If

            Try
                If File.Exists(strFilePath) Then File.Delete(strFilePath)
            Catch ex As Exception
                GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Temp File delete : [" + strFilePath + "]" + ex.ToString())
            End Try

        End If


    End Sub


    Private Shared Sub ProcessSourceSystemUsers(ByVal Item As Object, ByVal objSystemAccess As SystemAccess, ByRef ls_User As List(Of SystemUser), ByVal ls_EmpStatus As List(Of SystemUser))


        Try

            Dim objAppUser As External = BaseUserManager.GetApplicationUser(Item)

            If (objAppUser Is Nothing) Then
                Dim ex As New Exception("Error in BaseUserManager.GetApplicationUser")
                Throw ex
            End If

            If (objAppUser.Status_User.Trim() = "A") Then
                objAppUser.Status_User = "Active"
            ElseIf (objAppUser.Status_User.Trim() = "I") Then
                objAppUser.Status_User = "Inactive"
            Else
                objAppUser.Status_User = "Inactive"
            End If

            objAppUser.Employee_ID = objAppUser.Employee_ID.Trim()

            Dim user = ls_User.FirstOrDefault(Function(x) x.EmpID = objAppUser.Employee_ID.Trim() And x.UserID = objAppUser.User_ID.Trim() And x.Conn_DatabaseName = objSystemAccess.Conn_DatabaseName And x.Status = "Not Found")
            If user Is Nothing Then
                user = ls_User.FirstOrDefault(Function(x) x.EmpID = objAppUser.Employee_ID.Trim() And x.Conn_DatabaseName = objSystemAccess.Conn_DatabaseName And x.Status = "Not Found")
            End If

            If user Is Nothing Then
                user = ls_User.FirstOrDefault(Function(x) x.UserID = objAppUser.User_Login_ID.Trim() And x.Conn_DatabaseName = objSystemAccess.Conn_DatabaseName And x.Status = "Not Found")
            End If

            If user IsNot Nothing Then

                user.Status = objAppUser.Status_User
                If (user.Status = user.StatusInUAM) Then
                    If Not (user.Remark = "Employee Inactive") Then
                        user.Remark = ""
                    End If
                Else
                    If (user.Remark = "Employee Inactive") Then
                        user.Remark = user.Remark + "; User status unmatched between UAM and source system"
                    Else
                        user.Remark = "User status unmatched between UAM and source system"
                    End If

                End If
            Else
                Dim UAMEmployee = ls_EmpStatus.FirstOrDefault(Function(x) (x.EmpID = objAppUser.Employee_ID.Trim() OrElse x.UserID = objAppUser.User_Login_ID.Trim()) And x.Conn_DatabaseName = objSystemAccess.Conn_DatabaseName)

                If UAMEmployee IsNot Nothing Then
                    If (objAppUser.Status_User = "A") Then

                        Dim u As New SystemUser
                        u.SystemDescription = objSystemAccess.System_Description
                        u.Conn_DatabaseName = objSystemAccess.Conn_DatabaseName
                        u.UserID = objAppUser.User_Login_ID
                        u.EmpID = objAppUser.Employee_ID
                        u.Email = objAppUser.Email
                        u.Status = objAppUser.Status_User
                        u.Remark = "User Account not found in UAM"
                        u.LastModifiedDate = IIf(String.IsNullOrEmpty(objAppUser.LastUpdated_Date), Nothing, objAppUser.LastUpdated_Date)

                        ls_User.Add(u)
                    End If
                End If


            End If
        Catch ex As Exception

            Dim user_ex = ls_User.FirstOrDefault(Function(x) (x.EmpID = Item.Employee_ID.Trim() OrElse x.UserID = Item.User_Login_ID.Trim() OrElse x.Email = Item.Email.Trim()) And x.Conn_DatabaseName = objSystemAccess.Conn_DatabaseName)

            If user_ex IsNot Nothing Then
                user_ex.Remark = $"User retrieval error at source system: {ex.Message}"
            End If

        End Try

    End Sub

    Public Shared Sub System_CrossCheck(cancellationToken As CancellationToken, ByVal isEmail As Boolean, ByVal EmailAddress As String)

        Try


            Dim strInstance_UAT = "UAM_UAT"
            Dim strConn_UAT = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstance_UAT), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstance_UAT), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstance_UAT), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstance_UAT)))


            If (isEmail) Then

                Dim dt_excel = EmployeeDB.GetApplicationUserAccess_CrossCheck(strConn_UAT, Nothing)
                If (dt_excel IsNot Nothing) Then
                    GeneralManager.GenerateExcel_byDt(dt_excel, "ApplicationUserAccess_CrossCheck", EmailAddress)
                End If
            Else

                Dim ls_User = EmployeeDB.GetSystemUser_AllInstance(GeneralManager.GetConnectionString, Nothing)
                ls_User = ls_User.OrderBy(Function(ls) ls.SystemDescription).ToList()

                Dim ls_EmpStatus = getFullUAMEmployeeList()

                For Each user In ls_User
                    Dim matchingStatus = ls_EmpStatus.FirstOrDefault(Function(emp) emp.EmpID = user.EmpID)

                    If matchingStatus IsNot Nothing Then
                        user.EmpStatus = matchingStatus.EmpStatus
                        user.OfficialLast_Date = matchingStatus.OfficialLast_Date
                        user.UAM_Instance_List = matchingStatus.UAM_Instance_List
                        user.UAM_Instance_Main = matchingStatus.UAM_Instance_Main

                        If (user.EmpStatus = "I" And user.StatusInUAM = "A") Then
                            user.Remark = "Employee Inactive"
                        End If
                    End If
                Next

                Dim ls_System = EmployeeDB.GetSystem_AllInstance(GeneralManager.GetConnectionString, Nothing)

                For Each objSystemAccess In ls_System

                    If cancellationToken <> CancellationToken.None Then
                        If cancellationToken.IsCancellationRequested Then
                            cancellationToken.ThrowIfCancellationRequested()
                        End If
                    End If

                    Dim u As New SystemUser
                    u.SystemDescription = objSystemAccess.System_Description
                    u.Conn_DatabaseName = objSystemAccess.Conn_DatabaseName

                    'If Not objSystemAccess.System_Description.Contains("RPC GERMANY") Then
                    '    Continue For
                    'End If

                    If SystemAccessManager.TestDatabaseConnection(objSystemAccess) <> "OK" Then

                        Dim ls_user_DBFail = ls_User.Where(Function(user) user.Conn_DatabaseName = objSystemAccess.Conn_DatabaseName).ToList()
                        For Each u In ls_user_DBFail
                            u.Remark = "Fail to establish connection to source system"
                        Next

                    End If

                    If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then

                        Try

                            Dim lsSourceSystemUser = IFUNDDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try

                    ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then

                        Try

                            Dim lsSourceSystemUser = ACMSDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try


                    ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = CFSDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser

                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = CLSDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = CMSDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try

                    ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = FPSDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = ICPDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = RMIDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = RCSDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", "", "", Nothing, "", objSystemAccess)

                            lsSourceSystemUser = lsSourceSystemUser.GroupBy(Function(usr) usr.Employee_ID).Select(Function(g) g.OrderBy(Function(usr) usr.Status).FirstOrDefault()).ToList()

                            For Each Item In lsSourceSystemUser

                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = HDPDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = ICTSDB.GetUsers_AllSite(objSystemAccess.System_Code, "", GeneralManager.GetCurrentCompanyCode, "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("NCTSUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = NCTSDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = StandardUserDB.GetUsers(objSystemAccess.System_Code, "", GeneralManager.GetCurrentCompanyCode, "", "", "", Nothing, "", objSystemAccess)
                            For Each Item In lsSourceSystemUser
                                'If (Item.Employee_ID = "MM189") Then
                                '    Dim x = 1
                                'End If
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = Standard2DB.GetUsers(objSystemAccess.System_Code, "", Standard2DB.GetCurrentCompanyCode("", Nothing, objSystemAccess), "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("EPSUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = EPSDB.GetUsers(objSystemAccess.System_Code, "", GeneralManager.GetCurrentCompanyCode, "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("Standard3UserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = Standard3DB.GetUsers(objSystemAccess.System_Code, "", GeneralManager.GetCurrentCompanyCode, "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("UMUserBrowse.aspx") Then
                        Try

                            Dim lsSourceSystemUser = UMDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try
                    ElseIf objSystemAccess.Navigate_Url.Contains("E1sysUserBrowse.aspx") Then

                        Try

                            Dim lsSourceSystemUser = EMSDB.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try

                    ElseIf objSystemAccess.Navigate_Url.Contains("eIRUserBrowse.aspx") Then

                        Try

                            Dim lsSourceSystemUser = eIRDB.GetUserList(objSystemAccess.System_Code, "", "", "", "", "", "", Nothing, "", objSystemAccess)

                            For Each Item In lsSourceSystemUser
                                ProcessSourceSystemUsers(Item, objSystemAccess, ls_User, ls_EmpStatus)
                            Next

                        Catch ex As Exception

                            u.Remark = $"{ex.Message}"
                            ls_User.Add(u)

                            Continue For

                        End Try

                    End If

                Next


                'db storage


                Dim dt = GeneralManager.CreateDataTable(ls_User)

                If (dt IsNot Nothing) Then
                    If Not dt.Columns.Contains("LastUpdatedDate") Then
                        dt.Columns.Add("LastUpdatedDate", GetType(DateTime))
                    End If

                    For Each row As DataRow In dt.Rows
                        row("LastUpdatedDate") = DateTime.Now
                    Next

                    UserDB.Bulk_Insert(strConn_UAT, dt, "ApplicationUserAccess_CrossCheck")

                End If


            End If



        Catch ex As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] System_CrossCheck Error" + ex.ToString())
        End Try

    End Sub

    Public Shared Function getFullUAMEmployeeList() As List(Of SystemUser)

        Dim ls_EmpStatus As New List(Of SystemUser)

        Try

            ls_EmpStatus = EmployeeDB.GetEmpStatus_AllInstance(GeneralManager.GetConnectionString, Nothing)

        Catch ex As Exception
            GeneralManager.LogError("getFullUAMEmployeeList" + ex.ToString())
        End Try

        Return ls_EmpStatus

    End Function

    Public Shared Function CreateDataTable(Of T)(items As IEnumerable(Of T), Optional ls_col As List(Of datatableColumn) = Nothing) As DataTable

        Dim dataTable As New DataTable()

        Try
            Dim properties = GetType(T).GetProperties()

            Dim colNames As HashSet(Of String) = Nothing
            If ls_col IsNot Nothing Then
                colNames = New HashSet(Of String)(ls_col.Select(Function(col) col.propName.ToUpper()))
            End If

            For Each prop In properties
                If ls_col IsNot Nothing Then
                    If colNames.Contains(prop.Name.ToUpper()) Then
                        dataTable.Columns.Add(prop.Name, If(Nullable.GetUnderlyingType(prop.PropertyType), prop.PropertyType))
                    End If
                Else
                    dataTable.Columns.Add(prop.Name, If(Nullable.GetUnderlyingType(prop.PropertyType), prop.PropertyType))
                End If
            Next


            For Each item In items
                Dim newRow As DataRow = dataTable.NewRow()

                For Each prop In properties
                    Dim col_Name = prop.Name


                    If ls_col IsNot Nothing Then
                        col_Name = (From col In ls_col
                                    Where col.propName.Equals(prop.Name.Trim(), StringComparison.OrdinalIgnoreCase)
                                    Select col.colName).FirstOrDefault()


                        If col_Name Is Nothing Then
                            Continue For
                        End If
                    End If

                    Dim value = prop.GetValue(item)

                    If value IsNot Nothing Then
                        If TypeOf value Is Date Then
                            If CType(value, Date) > Date.MinValue Then
                                newRow(col_Name) = value
                            Else
                                newRow(col_Name) = DBNull.Value
                            End If
                        ElseIf Nullable.GetUnderlyingType(prop.PropertyType) Is GetType(Integer) AndAlso CType(value, Integer?) IsNot Nothing Then
                            newRow(col_Name) = value
                        Else
                            newRow(col_Name) = value
                        End If
                    Else
                        newRow(col_Name) = DBNull.Value
                    End If

                Next

                dataTable.Rows.Add(newRow)
            Next
        Catch ex As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] CreateDataTable" + ex.ToString())
        End Try

        Return dataTable

    End Function

    Public Shared Sub GenerateExcel_byDt(dt As DataTable, subject As String, strRecipients As String)

        Try

            Dim wb As IWorkbook = ExcelOutputManager.CreateWorkbook(ExcelDocumentFormat.Xls)
            ExcelOutputManager.CreateWorksheetFromDataTable(wb, "List", dt)

            If wb IsNot Nothing Then

                Dim strFileName = subject + "_" + GeneralManager.SiteName + "_" + Date.Now.ToString("ddMMyyyy_HHmmss") & ".xls"
                Dim strFilePath As String = Path.GetTempPath() & strFileName
                If File.Exists(strFilePath) Then File.Delete(strFilePath)

                Using objStream As FileStream = New FileStream(strFilePath, FileMode.CreateNew)
                    wb.Write(objStream)
                End Using

                Dim strSubject As String = subject + " " + Date.Now.ToString("ddMMyyyy_HHmmss")
                Dim strMessage As String = ""

                If Not (strRecipients.Contains(GeneralManager.GetTechnicalSupportEmail_Secondary())) Then
                    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary(), strSubject, "", File.ReadAllBytes(strFilePath), strFileName, "application/vnd.ms-excel")
                End If

                If strRecipients <> "" Then

                    GeneralManager.sentEmail_direct(strRecipients, strSubject, "", File.ReadAllBytes(strFilePath), strFileName, "application/vnd.ms-excel")

                End If

                Try
                    If File.Exists(strFilePath) Then File.Delete(strFilePath)
                Catch ex As Exception
                    GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] GenerateExcel_byDt Temp File delete : [" + strFilePath + "]" + ex.ToString())
                End Try

            End If
        Catch ex As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] GenerateExcel_byDt" + ex.ToString())
        End Try

    End Sub



    Public Shared Function GetDifferences(objSource As List(Of External), objUAM As List(Of External)) As List(Of External)
        Dim differences As New List(Of External)

        Dim comparer As New ExternalComparer()

        Dim addedItems = objUAM.Except(objSource, comparer)
        For Each addedItem In addedItems
            addedItem.Remark = "User not found in Source"
            differences.Add(addedItem)
        Next

        Dim removedItems = objSource.Except(objUAM, comparer)
        For Each removedItem In removedItems
            removedItem.Remark = "User not found in UAM"
            differences.Add(removedItem)
        Next

        Dim commonItems = objSource.Intersect(objUAM, comparer)
        For Each commonItem In commonItems

            Dim objSource_roles = objSource.Where(Function(user) user.Employee_ID = commonItem.Employee_ID).Select(Function(user) user.Roles).FirstOrDefault()
            Dim objUAM_roles = objUAM.Where(Function(user) user.Employee_ID = commonItem.Employee_ID).Select(Function(user) user.Roles).FirstOrDefault()

            Dim comparer_role As New ExternalRoleComparer()

            Dim r_UAMNotFound = objSource_roles.Except(objUAM_roles, New ExternalRoleComparer()).ToList()
            Dim r_SourceNotFound = objUAM_roles.Except(objSource_roles, New ExternalRoleComparer()).ToList()

            ' Combine the results
            Dim differentRoles As New List(Of External.Role)
            differentRoles.AddRange(r_UAMNotFound)
            differentRoles.AddRange(r_SourceNotFound)

            For Each differentRole In differentRoles
                commonItem.Remark = $"Roles not in UAM: [{String.Join(", ", r_UAMNotFound.Select(Function(r) r.Role_Code))}] Roles not in Source: [{String.Join(", ", r_SourceNotFound.Select(Function(r) r.Role_Code))}]"
                differences.Add(commonItem)
                Exit For
            Next

        Next

        Return differences
    End Function

    Public Shared Function CheckSQLTableExists(ByVal rStrTableName As String, ByRef rObjMessage As MessageObject) As Boolean


        Dim objUser As Standard3 = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckSQLTableExists = False


        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

                SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @table_name

             </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@table_name", rStrTableName)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckSQLTableExists = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            rObjMessage.MsgCode = "CheckSQLTableExists"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return CheckSQLTableExists

    End Function

    Public Shared Function CheckColumnExists(ByVal conn As String, ByVal rStrTableName As String, ByVal rStrColumnName As String) As Boolean
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckColumnExists = False

        conSQL = New SqlConnection(conn)
        conSQL.Open()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            strSQL = "SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = @TABLE_NAME AND COLUMN_NAME = @COLUMN_NAME"


            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@TABLE_NAME", rStrTableName)
            sqlCmd.Parameters.AddWithValue("@COLUMN_NAME", rStrColumnName)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)


            If sqlReader.Read() Then
                CheckColumnExists = True
            End If

            sqlReader.Close()

        Catch ex As Exception
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try
    End Function



    Public Shared Sub code_test()


        'GetEmpProfileHistory()

        '        Dim employeeUpdates As New List(Of (Company As String, EmployeeID As String, NewTitle As String, Group As Integer)) From {
        '    ("ISC", "ISC-39", "Senior Logistics & Shipping Executive", 5),
        '    ("ICOF", "ICOF-517", "Executive, Trade Operations", 5),
        '    ("ICOF", "ICOF-127", "Assistant Manager, Trade Operations", 4),
        '    ("ICOF", "ICOF-335", "Assistant Manager, Corporate Secretarial", 4),
        '    ("ICOF", "ICOF-314", "Senior Corporate Secretarial Executive", 5),
        '    ("MMH", "MMH-307", "Senior Manager, Product Process Development", 3),
        '    ("MMH", "MMH-349", "Senior Food Technologist", 5),
        '    ("MMH", "MMH-364", "Senior Food Technologist", 5),
        '    ("MMH", "MMH-146", "Assistant Manager, Marketing and Corporate Communications", 4),
        '    ("MMH", "MMH-122", "Senior HR Executive", 5),
        '    ("MMH", "MMH-131", "Assistant HR Manager", 4)
        '}

        '        For Each emp In employeeUpdates
        '            ' Get the existing employee
        '            Dim objexistingEmployee = EmployeeManager.GetEmployee(emp.EmployeeID, Nothing)
        '            Dim objupdatedEmployee = EmployeeManager.GetEmployee(emp.EmployeeID, Nothing)

        '            If objexistingEmployee Is Nothing Then
        '                Continue For
        '            End If

        '            ' Clone and update

        '            objupdatedEmployee.Designation = emp.NewTitle
        '            objupdatedEmployee.Employee_Group = emp.Group
        '            objupdatedEmployee.Email_Notify = "N"
        '            objupdatedEmployee.Action = "UPDATE"

        '            ' Save changes
        '            EmployeeManager.InsertUpdateEmployeeWrapper(objupdatedEmployee, objexistingEmployee)

        '            Dim objRCS As RCS = New RCS

        '            Dim strRCSSystemCode = ""

        '            If (emp.EmployeeID.Contains("ISC")) Then
        '                strRCSSystemCode = "MS0027"
        '            Else
        '                strRCSSystemCode = "MS0029"
        '            End If




        '            Dim intRCSUserID As Integer = 0
        '            intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, emp.EmployeeID, Nothing)
        '            'intRCSUserID = RCSManager.GetUserIDByADAccount(strRCSSystemCode, objEmployee.AD_Account, objMessage)
        '            If intRCSUserID <> 0 Then
        '                objRCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, Nothing, GeneralManager.GetConnectionString)
        '                If objRCS.User_ID <> "0" Then
        '                    objRCS.Source_Table_Type = ""
        '                    objRCS.User_Name = objRCS.User_Name
        '                    objRCS.Full_Name = objRCS.Full_Name
        '                    objRCS.Bank_Account_No = objRCS.Bank_Account_No
        '                    objRCS.Bank_Code = objRCS.Bank_Code
        '                    objRCS.Branch_Code = objRCS.Branch_Code
        '                    objRCS.Employee_Group = emp.Group
        '                    objRCS.Department_ID = objRCS.Department_ID
        '                    RCSManager.InsertUpdateUserOnly(objRCS, GeneralManager.GetConnectionString)
        '                End If
        '            End If


        '            Dim objTravel As HDP = New HDP

        '            Dim intTravelUserID As Integer = HDPManager.GetUserIDByEmployeeID("MS0060", emp.EmployeeID, Nothing)

        '            If intTravelUserID <> 0 Then

        '                objTravel = HDPManager.GetUser("MS0060", "", intTravelUserID, Nothing, GeneralManager.GetConnectionString)
        '                If objTravel.User_ID <> "0" Then
        '                    objTravel.Source_Table_Type = ""
        '                    objTravel.Employee_Group = emp.Group
        '                    HDPManager.InsertUpdateUserOnly(objTravel, GeneralManager.GetConnectionString)
        '                End If

        '            End If


        '        Next



        'Try
        '    Dim rstrNow = Format(DateTime.Now, GeneralManager.GetDateTimeSaveFormatConfig)

        '    EmployeeTransferHistoryManager.ExecuteTransferDepartment(GeneralManager.GetDaysBeforeTransfer(), rstrNow)
        'Catch ex As Exception
        '    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary(), "[" + GeneralManager.GetUAMSiteName + "] ExecuteTransferDepartment", ex.ToString())
        'End Try

        'SystemAccessManager.GetSystemAccessS("ICOF-467", Nothing, "")

        'ReportManager.SaveItemApprovalForm("REQ-000365")
        'Dim strUAMWebServicesInstances As String = GeneralManager.GetUAMWebServicesInstances '"USERACCESSMANAGEMENT2,USERACCESSMANAGEMENT"
        'Dim lstUAMWebServicesInstances As String() = strUAMWebServicesInstances.Split(",")
        'If lstUAMWebServicesInstances.Count > 0 Then

        '    Dim dt As New DataTable("MyTable")
        '    dt.Columns.Add("Site")
        '    dt.Columns.Add("Request Date")
        '    dt.Columns.Add("EmpID")
        '    dt.Columns.Add("EMPName")
        '    dt.Columns.Add("RequestID")
        '    dt.Columns.Add("System")
        '    dt.Columns.Add("Item")
        '    dt.Columns.Add("Status")

        '    For Each strInstance In lstUAMWebServicesInstances

        '        Dim strConn = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstance), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstance), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstance), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstance)))

        '        Try

        '            Dim dsResult = ApprovalDB.GetApprovals2(strConn, "C001", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, 0, objMessage, "")
        '            For Each ds In dsResult
        '                Dim dr As DataRow = dt.NewRow
        '                dr("Site") = strInstance
        '                dr("Request Date") = ds.Creation_Date
        '                dr("EmpID") = ds.Emp_ID
        '                dr("EMPName") = ds.Emp_Name
        '                dr("RequestID") = ds.Request_ID
        '                dr("System") = ds.System_Description
        '                dr("Item") = ds.Item
        '                dr("Status") = ds.Status_Desc

        '                dt.Rows.Add(dr)
        '            Next

        '        Catch ex As Exception
        '            Dim x = strConn
        '        End Try


        '    Next
        'End If


        'ReportManager.SaveItemApprovalForm("REQ-000116")

        'EmailManager.SendEmailOutstandingToProvider(objMessage, Date.Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig))

        'If txtDate.Text = "" Then
        '    txtDate.Text = Date.Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        'End If
        'txtTransferDate_OnTextChanged(Nothing, Nothing)
        'EmailManager.Scheduler(objMessage, txtDate.Text)


        'ApprovalManager.TransferEffectiveUser(True, Nothing, "", "MS0060")


        'PRManager.UpdateRePurchasePR("8524", "730703")
        'PRManager.UpdateRePurchasePR("11241", "778540")
        'PRManager.UpdateRePurchasePR("11041", "778538")
        'PRManager.UpdateRePurchasePR("11039", "778538")


        'Dim x = PRManager.GetItems("", "", "", "", Nothing, "")


        'Dim rStrRemark As String = ""
        'Dim blnRequesterTopMgmt As Boolean = False
        'Dim rObjRequest As SystemAccess = SystemAccessManager.GetRequest("MYREQ-2021-008", objMessage)
        'Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("Item", rObjRequest.Request_ID, objMessage)

        'Dim rStrRequestStatus As String = rObjRequest.Request_Status
        'If rStrRequestStatus = GeneralManager.GetRequestStatusPendingHODApproval Then
        '    SystemAccessManager.SendEmailToHOD(rObjRequest, objApproval, rStrRemark, objMessage)
        '    'SendEmailRequesterApprovedRequest(rObjRequest, objApproval, rStrRemark, blnRequesterTopMgmt, objMessage)
        'ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingAccountApproval Then
        '    SystemAccessManager.SendEmailToSecondApprover(rObjRequest, objApproval, rStrRemark, objMessage)
        '    SystemAccessManager.SendEmailRequesterApprovedRequest(rObjRequest, objApproval, rStrRemark, blnRequesterTopMgmt, objMessage)
        'ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
        '    SystemAccessManager.SendEmailToApplicationOwner(rObjRequest, objApproval, rStrRemark, objMessage)


        'End If


        'Dim emailManager As New EmailManager
        'EmailManager.ReSendEmailbySysNo("000008867", True, objMessage)



        'Dim x = EMSDB.FnInvokeAPI("{.projectId = 74,.power = 9999}", "UAM")

        'Dim requestManager As OutstandingRequestManager = New OutstandingRequestManager(OutstandingListType.REQUEST_TOPROVIDER)
        'requestManager.AutoSizeColumn = False
        'requestManager.SendPendingRequestList()

        'Dim lstExitClearance = ExitClearanceDB.GetExitClearances(GeneralManager.GetCurrentCompanyCode, "MM213", "", "", "", "", "", GeneralManager.GetStatusActive, "", "", "", objMessage)

        'Dim strEmailRecepient = ""
        'Dim objEmployee As Employee = EmployeeManager.GetEmployee(lstExitClearance(0).Employee_ID, objMessage)

        'strEmailRecepient = EmployeeManager.getExitClearanceReceipientList(strEmailRecepient, objEmployee, objMessage)
        'EMSDB.GetE1DelegateEligibleProjects("ICOF-501", objMessage)

        'EMSDB.AssignDelegationRole("ICOF-477", "N", objMessage)

        'Dim x = WebServiceManager.GetAllEmployeeData("81", "", "", "", "")

        'Dim dsResult = ExportDataManager.GetOutstandingRequestReport(7, Nothing)

        'Dim obj As New MessageObject
        'EmailDB.UpdateEmailLog("15/000001549", obj)
        'Dim x = EmployeeManager.GetEmployee("ICOF109", obj)
        'EmployeeManager.Import_Employee_UAMIT(x, obj)

        'Dim rObjApproval = ApprovalManager.GetOutstandingApproval("", "MR23/000277", Nothing)
        'ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(rObjApproval, rObjSystemRequest, Nothing)

        'Dim ls = EmployeeManager.GetEmployees("", "", "", "OS0003", "TOPS", "", "", "", "", "", Nothing, "")
        'For Each e In ls
        '    Try
        '        UpdateRcsEmployeeDetails(e.Employee_ID)
        '    Catch ex As Exception
        '        Dim a = ex.Message
        '    End Try

        'Next
        'Dim x = ""



        'If (GeneralManager.GetUAMSiteName = "UAM SG") Then
        'SystemDeactivateManager.DeactivateEmployeeSystemAccount_NoneUAM()
        'End If

        'Throw New Exception("UAM test error")

        'GeneralManager.ExternalApp_CrossCheck()

        'Dim x = 1
        'Dim content = "{""StaffId"":""IUS-001"",""ProjectCode"":""E1-CRM"",""AccessValue"":[{""RoleId"":""217d6516-45d0-49e4-9085-1e637d4a4aaa"",""RoleCode"":""SalesMgmt"",""RoleName"":""ngAuthApp~E1-CRM~SalesMgmt"",""SortId"":0,""BuDept"":[],""E1BuDept"":[],""AuthorisationCodeIndividualRoles"":[],""AuthoriserCodeIndividualRoles"":[]},{""RoleId"":null,""RoleCode"":""SampleRequestor"",""RoleName"":""ngAuthApp~E1-CRM~SampleRequestor"",""SortId"":null,""BuDept"":[],""E1BuDept"":[],""AuthorisationCodeIndividualRoles"":[],""AuthoriserCodeIndividualRoles"":[]}]}"
        'Dim cc = JsonConvert.DeserializeObject(Of EmployeeAccess)(content.ToString())
        'EMSDB.UpdateEmployeeAccess("MS0008", cc, "", Nothing)



        'Dim objMessage As MessageObject = New MessageObject
        'Dim objHandoverItem As HandoverItem = HandoverItemManager.GetHandoverItem("HO-001398", objMessage)
        'objHandoverItem.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails("HO-001398", "", objMessage, "")
        'For Each objItem As HandoverItem In objHandoverItem.HandoverItem_Detail
        '    'check 
        '    Dim strCurrentItemStatus As String = objItem.ItemDetail_Status
        '    objItem.Proc_NewPR = True
        '    objItem.Proc_RequiredApproval = False
        'Next
        'PRManager.InsertNewPR(objHandoverItem, objMessage)
        'Call HandoverItemDB.InsertUpdateHandoverItem(objHandoverItem, objMessage)
        'Dim x = 1
        'PRManager.UpdateRePurchasePR("5321", "117627")


        'Dim objEmployee = EmployeeManager.GetEmployee("MMH-384", Nothing)
        'SystemAccessManager.grantDefaultSys(True, objEmployee)


        'Dim objMessage As New MessageObject
        'Dim objReminder As ReminderManager = New ReminderManager()
        'Dim strError As String = ""

        'objReminder.SendReminderEmail(objMessage)

        'If (EMSManager.GetE1DelegateEligibleProjects("ICOF-516", Nothing)).Count > 0 Then
        '    Dim x = 1
        'End If
        'System_CrossCheck(CancellationToken.None)
        'EmailManager.Send_AgeingRpt_HandoverItem()
        'SystemDeactivateManager.DeactivateEmployeeSystemAccount_NoneUAM()
        'EmployeeTransferHistoryManager.ExecuteTransferDepartment(0, Date.Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig))


        'Dim rObjHandoverItem = HandoverItemManager.GetHandoverItem("HO-003799", Nothing)
        'rObjHandoverItem.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails("HO-003799", "", Nothing, "")
        'If Not rObjHandoverItem.ContainsApprovalItem Then
        '    HandoverItemManager.SendEmailInsertUpdateHandoverItem(rObjHandoverItem, Nothing)
        'End If

        'Dim strInstance = "UAM_UAT"
        'Dim strConn_UAT = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstance), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstance), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstance), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstance)))

        'Dim columnMappings As New List(Of ExcelColMapping) From {
        '    New ExcelColMapping("DisplayName", New List(Of String) From {"Display Name"}, "nvarchar"),
        '    New ExcelColMapping("CommonName", New List(Of String) From {"Common Name"}, "nvarchar"),
        '    New ExcelColMapping("Email", New List(Of String) From {"Email Address"}, "nvarchar"),
        '    New ExcelColMapping("Company", New List(Of String) From {"Company"}, "nvarchar"),
        '    New ExcelColMapping("Notes", New List(Of String) From {"Notes"}, "nvarchar"),
        '    New ExcelColMapping("IshiddenAddresslists", New List(Of String) From {"Is hidden"}, "nvarchar"),
        '    New ExcelColMapping("Forwardto", New List(Of String) From {"Forward to"}, "nvarchar"),
        '    New ExcelColMapping("SAMAccountName", New List(Of String) From {"SAM Account Name"}, "nvarchar"),
        '    New ExcelColMapping("UserLogonCount", New List(Of String) From {"User Logon Count"}, "int"),
        '    New ExcelColMapping("Description", New List(Of String) From {"Description"}, "nvarchar"),
        '    New ExcelColMapping("DomainName", New List(Of String) From {"Domain Name"}, "nvarchar"),
        '    New ExcelColMapping("ct", New List(Of String) From {"`"}, "int"),
        '    New ExcelColMapping("PasswordSet_FrmDays", New List(Of String) From {"Days since"}, "int"),
        '    New ExcelColMapping("Created", New List(Of String) From {"When Created"}, "datetime"),
        '    New ExcelColMapping("LastLogon", New List(Of String) From {"Last Logon"}, "datetime"),
        '    New ExcelColMapping("PassWordExpireIn", New List(Of String) From {"Password expires"}, "nvarchar"),
        '    New ExcelColMapping("PasswordLastSet", New List(Of String) From {"Password Last Set"}, "datetime"),
        '    New ExcelColMapping("DistinguishedName", New List(Of String) From {"Distinguished Name"}, "nvarchar")
        '}

        'ExcelInputManager.BulkInsertExcelData("C:\ADMPReport20241114.xls", 0, strConn_UAT, columnMappings)
        'ExcelInputManager.BulkInsertExcelData("C:\ADMPReport20241114.xls", 1, strConn_UAT, columnMappings)
        'ExcelInputManager.BulkInsertExcelData("C:\ADMPReport20241114.xls", 2, strConn_UAT, columnMappings)
        'ExcelInputManager.BulkInsertExcelData("C:\ADMPReport20241114.xls", 3, strConn_UAT, columnMappings)
        'ExcelInputManager.BulkInsertExcelData("C:\ADMPReport20241114.xls", 4, strConn_UAT, columnMappings)
        'ExcelInputManager.BulkInsertExcelData("C:\ADMPReport20241114.xls", 5, strConn_UAT, columnMappings)
        'ExcelInputManager.BulkInsertExcelData("C:\ADMPReport20241114.xls", 6, strConn_UAT, columnMappings)

        'Dim ls_EmpStatus = GeneralManager.getFullUAMEmployeeList()


        'Dim lsdatatableColumn As New List(Of datatableColumn) From {
        '        New datatableColumn("EmpID", "EmpID"),
        '        New datatableColumn("Email", "Email"),
        '        New datatableColumn("AD_Acct", "AD_Acct"),
        '        New datatableColumn("EmpStatus", "EmpStatus"),
        '        New datatableColumn("Remark", "Remark"),
        '        New datatableColumn("LastModifiedDate", "LastModifiedDate"),
        '        New datatableColumn("OfficialLast_Date", "OfficialLast_Date"),
        '        New datatableColumn("UAM_Instance_Main", "UAM_Instance_Main"),
        '        New datatableColumn("UAM_Instance_List", "UAM_Instance_List"),
        '         New datatableColumn("EmpName", "EmpName"),
        '         New datatableColumn("Designation", "Designation")
        '    }

        'Dim dt = GeneralManager.CreateDataTable(ls_EmpStatus, lsdatatableColumn)

        'If (dt IsNot Nothing) Then

        '    Dim strInstance = "UAM_UAT"
        '    Dim strConn_UAT = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstance), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstance), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstance), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstance)))


        'UserDB.Bulk_Insert(strConn_UAT, dt, "EmployeeFullInstance")

        'End If

        'Dim lstSystem As List(Of SystemDeactivate) = SystemDeactivateManager.GetSystemDeactivates("", "", "", GeneralManager.GetStatusActive, Nothing, "")
        'Dim text = ""
        'Dim ls_ExternalApp_NoneUAMEmployee As List(Of String) = GeneralManager.getExternalApp_NoneUAMEmployee.Split("|").ToList()

        'If (ls_ExternalApp_NoneUAMEmployee.Count > 0) Then
        '    lstSystem = lstSystem.Where(Function(x) ls_ExternalApp_NoneUAMEmployee.Contains(x.System_Code)).ToList()
        'End If

        'Dim ls As New List(Of BaseUser)

        'Dim strInstance = "UAM_UAT"
        'Dim strConn_UAT = GeneralManager.GetServerConnectionString(DeploymentManager.DeploymentConfiguration("DB_SERVER", strInstance), DeploymentManager.DeploymentConfiguration("DB_DATABASE", strInstance), DeploymentManager.DeploymentConfiguration("DB_USERID", strInstance), GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", strInstance)))


        'For Each s In lstSystem
        '    Dim rtn As List(Of BaseUser) = SystemDeactivateDB.GetEmployeeSystemList(s, Nothing)
        '    Dim dt = GeneralManager.CreateDataTable(rtn)


        '    Using connection As New SqlConnection(strConn_UAT)
        '        Try
        '            connection.Open()
        '            Using bulkCopy As New SqlBulkCopy(connection)
        '                bulkCopy.DestinationTableName = "Temp_UserList" ' Replace with your target table name

        '                bulkCopy.ColumnMappings.Add("Employee_ID", "Employee_ID")
        '                bulkCopy.ColumnMappings.Add("User_ID", "User_ID")
        '                bulkCopy.ColumnMappings.Add("User_Name", "User_Name")
        '                bulkCopy.ColumnMappings.Add("Email", "Email")
        '                bulkCopy.ColumnMappings.Add("Status", "Status")
        '                bulkCopy.ColumnMappings.Add("System_Description", "System_Description")

        '                bulkCopy.WriteToServer(dt)
        '            End Using
        '        Catch ex As Exception
        '            Console.WriteLine("Error: " & ex.Message)
        '        End Try
        '    End Using

        'Next

        'Dim objReminder As New ReminderManager()
        'objReminder.SendReminderEmail(Nothing)



    End Sub


#Region "DSS Agent"
    Public Class Config

        Public Shared ReadOnly aesKey As String =
        ConfigurationManager.AppSettings("Encryption:AESKey")

        Public Shared ReadOnly aesIV As String =
        ConfigurationManager.AppSettings("Encryption:AESIV")

    End Class

    Public Shared Function Encrypt(plainText As String) As String
        Dim _key As String = Config.aesKey
        Dim _iv As String = Config.aesIV

        Using aes As Aes = Aes.Create()
            aes.Key = Convert.FromBase64String(_key)
            aes.IV = Convert.FromBase64String(_iv)
            aes.Mode = CipherMode.CBC
            aes.Padding = PaddingMode.PKCS7

            Using encryptor = aes.CreateEncryptor()
                Dim plainBytes() As Byte = Encoding.UTF8.GetBytes(plainText)
                Dim encryptedBytes() As Byte =
                encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length)

                Return Convert.ToBase64String(encryptedBytes)
            End Using
        End Using
    End Function

    Public Shared Function DecompressJson(compressed As Byte()) As String
        If compressed Is Nothing OrElse compressed.Length < 2 Then
            Throw New InvalidDataException("Empty or invalid data.")
        End If

        ' Check GZip magic header
        If compressed(0) <> &H1F OrElse compressed(1) <> &H8B Then
            Throw New InvalidDataException("Data is not GZip compressed.")
        End If

        Using input As New MemoryStream(compressed)
            Using gzip As New GZipStream(input, CompressionMode.Decompress)
                Using reader As New StreamReader(gzip, Encoding.UTF8)
                    Return reader.ReadToEnd()
                End Using
            End Using
        End Using
    End Function
#End Region

#End Region

End Class
