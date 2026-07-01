Imports System.Threading
Imports System.Globalization
Imports System.Data
Imports System.Net.Mail
Imports CustomControl
Imports System.Collections.Generic
Imports System.Security
Imports System.Security.Cryptography
Imports System.Diagnostics
Imports System.Data.SqlTypes
Imports System.IO
Imports System.Xml.Serialization
Imports System.Reflection
Imports System.Linq
Imports System.Configuration
Imports System.Web
Imports System.Web.UI.WebControls
Imports System.Web.UI
Imports System.Text

Public Class GeneralManager

#Region "Get Configuration"


  'read config from Sys_Configuration
  Public Shared AllItems As Dictionary(Of String, String) = SysConfigurationDB.GetSysConfigurations(GetCurrentCompanyCode(), Nothing)

  Public Shared LogPath As String = ConfigurationManager.AppSettings("LOG_PATH")

  Public Shared Function Items(ByVal rStrKey As String, Optional ByVal rStrDefault As String = "") As String
    If AllItems.ContainsKey(rStrKey) Then Return AllItems(rStrKey)
    Return rStrDefault
  End Function

  Private Shared ReadOnly Property PreConfiguration(ByVal rStrVar As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns pre-configured value.                                     ---
    '---  2. Some of the values are based on:                                              ---
    '---     a. User Level (different user may have different setting).                    ---
    '---     b. Application Level  (all users have settings).                              ---
    '---  3. Please take note that this may be modified in the future.                     ---
    '-----------------------------------------------------------------------------------------
    Get
      Dim strResult As String = ""
      strResult = Items(rStrVar, "")
      If strResult = "" Then strResult = DefaultValue(rStrVar)
      Return strResult
    End Get
  End Property

  Private Shared ReadOnly Property DefaultValue(ByVal rStrVar As String) As String

    Get
      Select Case rStrVar
        Case "MULTI_LANGUAGES"
          Return "Y"
        Case "UPPERCASE_CODE"
          Return "Y"
        Case "DATETIME_ENTRY_FORMAT"
          Return "dd-MMM-yyyy"
        Case "DATETIME_READONLY_FORMAT"
          Return "dd-MMM-yyyy - HH:mm"
        Case "DATETIME_FULL_FORMAT"
          Return "dd-MMM-yyyy HH:mm"
        Case "DATETIME_SAVE_FORMAT"
          Return "dd-MMM-yyyy HH:mm:ss.FFF"
        Case "TIME_ENTRY_FORMAT"
          Return "HH:mm"
        Case "NUMERIC_2DEC_ENTRY_FORMAT"
          Return "{0:#,###0.00}"
        Case "NUMERIC_4DEC_ENTRY_FORMAT"
          Return "{0:#,###0.0000}"
        Case "REGULAR_EXPRESSION_VALIDATOR_URL"
          Return "^[a-zA-Z0-9\-.]{1,255}$"
        Case "REGULAR_EXPRESSION_VALIDATOR_PASSWORD"
          Return "[a-zA-Z0-9]{6,12}" '--- from 6 to 12 characters in length, and can consists of uppercase, lowercase and numeric characters 
        Case "REGULAR_EXPRESSION_VALIDATOR_EMAIL"
          Return "\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
        Case "REGULAR_EXPRESSION_VALIDATOR_NUMBERS"
          Return "^\d+$"
        Case "LOCK_PERIOD_SECONDS"
          Return "1200" '--- later change to 1200 seconds = 20 minutes
        Case "LOCK_EXTENSION_PERIOD_SECONDS"
          Return "600" '--- later change to 600 seconds = 10 minutes
        Case "LOCK_GRACE_SECONDS"
          Return "600" '--- later change to 600 seconds = 10 minutes
        Case "LOCK_WARNING_SECONDS"
          Return "900" '--- later change to 900 seconds = 15 minutes
        Case "DROPDOWN_TIMESPAN_MINUTES"
          Return "10"
        Case "SQL_LOCKING_TIMEOUT_SECOND"
          Return "5"
        Case "SECURITY_ACCESSCONTROL_TIMESPAN_MINUTES"
          Return "10"
        Case "USER_BROWSE_STATUS_DEFAULT"
          Return "A"
        Case "COMPANY_BROWSE_STATUS_DEFAULT"
          Return "A"
        Case "MASTER_BROWSE_STATUS_DEFAULT"
          Return "A"
        Case "INVENTORY_BROWSE_STATUS_DEFAULT"
          Return "A"
        Case "ACCESSCONTROL_BROWSE_TYPE_DEFAULT"
          Return ""
        Case "ACCESSCONTROL_BROWSE_ACCESS_DEFAULT"
          Return ""
        Case "ACCESSCONTROL_ENTRY_TYPE_DEFAULT"
          Return ""
        Case "ACCESSCONTROL_ENTRY_STATUS_DEFAULT"
          Return "A"
        Case "AUTO_NUMBER_USERHEAD"
          Return "N"
        Case "AUTO_NUMBER_MENUHEAD"
          Return "Y"
        Case "AUTO_NUMBER_MASTERSYSTEM"
          Return "Y"
        Case "AUTO_NUMBER_INVENTORYHEAD"
          Return "Y"
        Case "CULTURE_CODE"
          Return "en-US"
        Case "PASSWORD_LENGTH"
          Return "6"
        Case "YES_CODE"
          Return "Y"
        Case "NO_CODE"
          Return "N"
        Case "STATUS_ACTIVE"
          Return "A"
        Case "STATUS_INACTIVE"
          Return "I"
        Case "STATUS_PENDING"
          Return "P"
        Case "STATUS_PENDING_HOD"
          Return "H"
        Case "STATUS_PENDING_CORP_SEC_APPROVAL"
          Return "S"
        Case "STATUS_ACTIVE_OR_PARTIAL"
          Return "AT"
        Case "SYSTEM"
          Return "SYSTEM"
        Case "GROUP_LIMITEDADMIN"
          Return "LIMITEDADMIN"
        Case "GROUP_ALLMODULES"
          Return "ALLMODULES"
        Case "GROUP_APPROVER"
          Return "APPROVER"
        Case "GROUP_HR"
          Return "HRGROUP"
        Case "GROUP_REQUESTER"
          Return "REQUESTER"
        Case "GROUP_IT"
          Return "ITGROUP"
        Case "GROUP_ITEMPROVIDER"
          Return "ITEMPROVIDER"
        Case "GROUP_ADMIN"
          Return "ADMINGROUP"
        Case "GROUP_ITEMPROVIDERIT"
          Return "ITEMPROVDRIT"
        Case "GROUP_ITEMPROVIDERHR"
          Return "ITEMPROVDRHR"
        Case "GROUP_ITEMPROVIDERCS"
          Return "ITEMPROVDRCS"
        Case "GROUP_ITEMREVIEWERIT"
          Return "ITEMREVWRIT"
        Case "GROUP_ITEMREVIEWERHR"
          Return "ITEMREVWRHR"
        Case "GROUP_ITEMREVIEWERCS"
          Return "ITEMREVWRCS"
        Case "GROUP_TOPMANAGEMENT"
          Return "TOPMGMT"
        Case "GROUP_VIEWALLREQUEST"
          Return "VIEWALLREQ"
        Case "GROUP_REQUESTERCOMMON"
          Return "REQUESTERCMN"
        Case "GROUP_REQUESTERHR"
          Return "REQUESTERHR"
        Case "GROUP_REQUESTERCS"
          Return "REQUESTERCS"
        Case "VERSION"
          Return "2.1.0.0.1"
        Case "REQUEST_NEW"
          Return "N"
        Case "REQUEST_MODIFY"
          Return "M"
        Case "REQUEST_DELETE"
          Return "D"
        Case "REQUEST_DISABLE"
          Return "S"
        Case "REQUEST_MASS_DELETE"
          Return "E"
        Case "REQUEST_REACTIVATE"
          Return "R"
        Case "REQUEST_RESET_PASSWORD"
          Return "P"
        Case "REQUEST_STATUS_NEW"
          Return "N"
        Case "REQUEST_STATUS_PENDING_REVIEW"
          Return "D"
        Case "REQUEST_STATUS_PENDING_HOD"
          Return "P"
        Case "REQUEST_STATUS_PENDING_APPOWNER"
          Return "V"
        Case "REQUEST_STATUS_PENDING_TOPMGMT"
          Return "T"
        Case "REQUEST_STATUS_PENDING_EFFECTIVEDATE"
          Return "E"
        Case "REQUEST_STATUS_PENDING_HANDOVER"
          Return "H"
        Case "REQUEST_STATUS_REJECTED"
          Return "R"
        Case "REQUEST_STATUS_CANCELLED"
          Return "I"
        Case "APPROVAL_STATUS_INACTIVE"
          Return "I"
        Case "APPROVAL_STATUS_PENDING"
          Return "P"
        Case "APPROVAL_STATUS_PENDING_HOD"
          Return "H"
        Case "APPROVAL_STATUS_APPROVED"
          Return "A"
        Case "APPROVAL_STATUS_REJECTED"
          Return "R"
        Case "APPROVAL_STATUS_REVIEW"
          Return "V"
        Case "APPROVAL_STATUS_APPROVED_WITH_EFFECTIVE_DATE"
          Return "W"
        Case "CONDITION_NO_APPROVAL"
          Return "00"
        Case "CONDITION_ONE_LEVEL"
          Return "10"
        Case "CONDITION_TWO_LEVEL_AND"
          Return "20"
        Case "CONDITION_TWO_LEVEL_OR"
          Return "21"
        Case "HOD"
          Return "HOD"
        Case "SUP"
          Return "SUP"
        Case "ITEM_PHYSICAL"
          Return "P"
        Case "ITEM_NONPHYSICAL"
          Return "N"
        Case "ITEM_ELEAVE"
          Return "ELEAVE"
        Case "ITEM_RCS"
          Return "RCS"
        Case "ITEM_FILTER_COMMON"
          Return "COMMON"
        Case "ITEM_FILTER_HR"
          Return "HR"
        Case "ITEM_FILTER_CS"
          Return "CS"
        Case "REQUESTITEM_ACTION_REVOKE"
          Return "V"
        Case "REQUESTITEM_ACTION_REQUEST"
          Return "Q"
        Case "REQUESTITEM_STATUS_ACTIVE"
          Return "A"
        Case "REQUESTITEM_STATUS_FULFILLED", "REQUEST_STATUS_COMPLETED"
          Return "F"
        Case "REQUESTITEM_STATUS_INACTIVE"
          Return "I"
        Case "REQUESTITEM_STATUS_PENDING"
          Return "P"
        Case "REQUESTITEM_STATUS_REJECTED"
          Return "R"
        Case "REQUESTITEM_STATUS_DRAFT"
          Return "D"
        Case "REQUESTITEM_DETAIL_STATUS_ACTIVE"
          Return "A"
        Case "REQUESTITEM_DETAIL_STATUS_FULFILLED"
          Return "F"
        Case "REQUESTITEM_DETAIL_STATUS_PARTIAL"
          Return "T"
        Case "REQUESTITEM_BANKTOKEN_STATUS_NOCHANGE"
          Return "N"
        Case "REQUESTITEM_BANKTOKEN_STATUS_ADD"
          Return "A"
        Case "REQUESTITEM_BANKTOKEN_STATUS_UPDATE"
          Return "U"
        Case "REQUESTITEM_BANKTOKEN_STATUS_REVOKE"
          Return "R"
        Case "ITEMPROVIDERREVIEW_STATUS_PENDING"
          Return "P"
        Case "ITEMPROVIDERREVIEW_STATUS_REVIEWED"
          Return "V"
        Case "ITEMPROVIDERREVIEW_STATUS_REJECT"
          Return "R"
        Case "HANDOVERITEM_STATUS_ACTIVE"
          Return "A"
        Case "HANDOVERITEM_STATUS_CLOSED"
          Return "C"
        Case "HANDOVERITEM_STATUS_INACTIVE"
          Return "I"
        Case "HANDOVERITEM_STATUS_FULFILLED"
          Return "F"
        Case "HANDOVERITEM_DETAIL_STATUS_PROCESSING"
          Return "P"
        Case "HANDOVERITEM_DETAIL_STATUS_PENDING_COLLECTION"
          Return "C"
        Case "HANDOVERITEM_DETAIL_STATUS_ISSUED"
          Return "I"
        Case "HANDOVERITEM_DETAIL_STATUS_DAMAGED"
          Return "D"
        Case "HANDOVERITEM_DETAIL_STATUS_LOST"
          Return "L"
        Case "HANDOVERITEM_DETAIL_STATUS_RETURNED"
          Return "R"
        Case "HANDOVERITEM_DETAIL_STATUS_CANCEL"
          Return "X"
        Case "CONTROL_CHECKBOX"
          Return "CHK"
        Case "CONTROL_DROPDOWN"
          Return "DDL"
        Case "ITEMPROVIDER_IT"
          Return "ITHD"
        Case "ITEMPROVIDER_HR"
          Return "HRADM"
        Case "ITEMPROVIDER_CS"
          Return "CORSEC"
        Case "EXITCLEARANCEHANDLER_IMMSUP"
          Return "IMMSUP"
        Case "EXITCLEARANCEHANDLER_HR"
          Return "HRADMPR"
        Case "EXITCLEARANCEHANDLER_CORSEC"
          Return "CORSEC"
        Case "EXITCLEARANCEHANDLER_ITHD"
          Return "ITHD"
        Case "EXITCLEARANCEHANDLER_Admin"
          Return "ADM"
        Case "EXITCLEARANCE_STATUS_COMPLETED"
          Return "C"
        Case "ITEMCUSTOM_BANK"
          Return "BANK"
        Case "ITEMCUSTOM_COMPANY"
          Return "COMPANY"
        Case "ITEMCUSTOM_RIGHTS"
          Return "RIGHTS"
        Case "ITEM_CATEGORY_MOBILEPHONE"
          Return "MPHONE"
        Case "ITEM_CATEGORY_CABINETKEY"
          Return "CABKEY"
        Case "ITEM_CATEGORY_BANKTOKEN"
          Return "CSBNKTOK"
        Case "ITEM_BUSINESS_APPLICATION"
          Return "ITSTDBA"
        Case "ITEM_CATEGORY_SHAREFOLDER"
          Return "ITSF"
        Case "ITEM_MOBILEPHONE_STATUS_ISSUED"
          Return "I"
        Case "ITEM_MOBILEPHONE_STATUS_AVAILABLE"
          Return "A"
        Case "ITEM_MOBILEPLAN_STATUS_ISSUED"
          Return "I"
        Case "ITEM_MOBILEPLAN_STATUS_AVAILABLE"
          Return "A"
        Case "ITEM_BANKTOKEN_STATUS_ISSUED"
          Return "I"
        Case "ITEM_BANKTOKEN_STATUS_DAMAGED"
          Return "D"
        Case "ITEM_BANKTOKEN_STATUS_LOST"
          Return "L"
        Case "ITEM_BANKTOKEN_STATUS_RETURN"
          Return "R"
        Case "ITEM_BANKTOKEN_STATUS_AVAILABLE"
          Return "A"
        Case "ITEM_CORPORATECARD_STATUS_AVAILABLE"
          Return "A"
        Case "ITEM_CARPARK_STATUS_AVAILABLE"
          Return "A"
        Case "ITEM_CORPORATECARD_STATUS_RETURN"
          Return "R"
        Case "ITEM_CARPARK_STATUS_RETURN"
          Return "R"
        Case "ITEM_CARPARK_STATUS_DISPOSED"
          Return "X"
        Case "ITEM_MOBILEPHONE_STATUS_DISPOSED"
          Return "X"
        Case "ITEM_CORPORATECARD_STATUS_DISPOSED"
          Return "X"
        Case "ITEM_MOBILEPLAN_STATUS_TERMINATED"
          Return "T"
        Case "BANKTOKEN_ACCESS_ADMIN"
          Return "ADMN"
        Case "BANKTOKEN_ACCESS_APPROVER"
          Return "APPR"
        Case "BANKTOKEN_ACCESS_PREPARER"
          Return "PREP"
        Case "BANKTOKEN_ACCESS_VIEWER"
          Return "VIEW"
        Case "ITEM_MOBILEPHONE"
          Return "DEPTMPHONE"
        Case "ITEM_MOBILEPLAN"
          Return "DEPTMPLAN"
        Case "ITEM_CORPORATECARD"
          Return "CARD"
        Case "ITEM_CARPARK"
          Return "CARPARK"
        Case "ITEM_BANKTOKEN_PHYSICAL"
          Return "BTOKEN"
        Case "ITEM_BANKTOKEN_NONPHYSICAL"
          Return "BTOKENUPDATE"
        Case "TELP_EXT_STATUSISSUED"
          Return "I"
        Case "TELP_EXT_STATUSAVAILABLE"
          Return "A"
        Case "TOP_MENU"
          Return "1000"
        Case "TEMPORARY_TABLE"
          Return "_Temp"
        Case "EDIT_USER_INFO"
          Return "FALSE"
        Case "CAPTION_CURRENT_VALUE"
          Return "Current Value: "
        Case "MANAGEMENT_DEPARTMENT"
          Return "MGM"
        Case "WAIT_FOR_ACTIVATION"
          Return "Approved With Effective Date"
        Case "EXIT_REMINDER_SUPERVISOR_ITEMPROVIDER"
          Return "2"
        Case "EXIT_REMINDER_EMPLOYEE"
          Return "1"
        Case "SYSTEM_LOGIN_MODE_EMAIL"
          Return "EMAIL"
        Case "SYSTEM_LOGIN_MODE_LOCAL"
          Return "LOCAL"
        Case "ACCOUNT_ACTIVATION"
          Return "ACCAV"
        Case "ACCOUNT_ACTIVATION_REJECTED"
          Return "ACCAVRJ"
        Case "AUTO_CREATED"
          Return "AUCR"
        Case "CORP_SEC_APPROVE"
          Return "CSAV"
        Case "CORP_SEC_REJECT"
          Return "CSRJ"
        Case "HANDOVER_CANCELLED"
          Return "HACC"
        Case "HANDOVER_COMPLETED"
          Return "HACP"
        Case "HOD_APPROVE"
          Return "HODAP"
        Case "HOD_REJECT"
          Return "HODRJ"
        Case "HOD_TOPMGMT_APPROVE"
          Return "HODTMAP"
        Case "HOD_CS_APPROVE"
          Return "HODCSAP"
        Case "HOD_APPROVE_ACCOUNT_ACTIVATION"
          Return "HODAPACCAV"
        Case "ITEM_PROVIDER_HR_APPROVE"
          Return "IPHRAP"
        Case "ITEM_PROVIDER_HR_REJECT"
          Return "IPHRRJ"
        Case "ITEM_PROVIDER_IT_APPROVE"
          Return "IPITAP"
        Case "ITEM_PROVIDER_IT_REJECT"
          Return "IPITRJ"
        Case "ITEM_PROVIDER_CS_APPROVE"
          Return "IPCSAP"
        Case "ITEM_PROVIDER_CS_REJECT"
          Return "IPCSRJ"
        Case "ITEM_PROVIDER_REVIEW_DONE"
          Return "IPRVD"
        Case "REQUESTOR_CANCELLED"
          Return "RQCC"
        Case "REQUEST_COMPLETED"
          Return "RQCP"
        Case "REQUESTOR_SUBMIT"
          Return "RQSM"
        Case "REQUESTOR_SAVE"
          Return "RQSV"
        Case "TOPMGMT_APPROVE"
          Return "TMAP"
        Case "TOPMGMT_REJECT"
          Return "TMRJ"
        Case Else
          GeneralManager.RedirectToErrorPage()
          Return ""
      End Select
    End Get
  End Property


  Public Shared ReadOnly Property GetIsMultiLanguageStatusConfig() As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Multi Language Status Config.                             ---
    '---  2. A function will take default texts/labels when MULTI_LANGUAGES = "N"          ---
    '---     otherwise the function will take language from resources.                     ---
    '-----------------------------------------------------------------------------------------

    Get
      Return IIf(GeneralManager.PreConfiguration("MULTI_LANGUAGES") = "Y", True, False)
    End Get

  End Property

  Public Shared ReadOnly Property GetIsUpperCaseCodeConfig() As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Upper Case Code Config.                                   ---
    '---  2. A function will convert Code into uppercase when UPPERCASE_CODE = "Y"         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return IIf(GeneralManager.PreConfiguration("UPPERCASE_CODE") = "Y", True, False)
    End Get

  End Property

  Public Shared ReadOnly Property GetCaptionCurrentValue() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Date Time Readonly Format Config.                         ---
    '----------------------------------------------------------------------------------------- 

    Get
      Return GeneralManager.PreConfiguration("CAPTION_CURRENT_VALUE")
    End Get

  End Property

  Public Shared ReadOnly Property GetManagementDepartment() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Date Time Readonly Format Config.                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("MANAGEMENT_DEPARTMENT")
    End Get

  End Property

  Public Shared ReadOnly Property GetWaitForActivation() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Date Time Readonly Format Config.                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("WAIT_FOR_ACTIVATION")
    End Get

  End Property

  Public Shared ReadOnly Property GetFilterData() As String
    Get
      Return Items("FILTER_DATA", "0")
    End Get

  End Property


  Public Shared ReadOnly Property GetEmployeeImportSetting() As String
    Get
      Return Items("EMPLOYEE_IMPORT_SETTING", "1")
    End Get

  End Property

  Public Shared ReadOnly Property GetTopMenuCode() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Date Time Readonly Format Config.                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("TOP_MENU")
    End Get

  End Property

  Public Shared ReadOnly Property GetDateTimeReadOnlyFormatConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Date Time Readonly Format Config.                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("DATETIME_READONLY_FORMAT")
    End Get

  End Property

  Public Shared ReadOnly Property GetDateTimeFullFormatConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Date Time Readonly Format Config.                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("DATETIME_FULL_FORMAT")
    End Get

  End Property

  Public Shared ReadOnly Property GetDateTimeSaveFormatConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Date Time Readonly Format Config.                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("DATETIME_SAVE_FORMAT")
    End Get

  End Property

  Public Shared ReadOnly Property GetDateTimeEntryFormatConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Date Time Entry Format Config.                            ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("DATETIME_ENTRY_FORMAT")
    End Get

  End Property

  Public Shared ReadOnly Property GetTimeEntryFormatConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Date Time Entry Format Config.                            ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("TIME_ENTRY_FORMAT")
    End Get

  End Property

  Public Shared ReadOnly Property GetNumeric2DecEntryFormatConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Numeric 2 Decimal Entry Format Config.                   ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("NUMERIC_2DEC_ENTRY_FORMAT")
    End Get

  End Property

  Public Shared ReadOnly Property GetNumeric4DecEntryFormatConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Numeric 4 Decimal Entry Format Config.                   ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("NUMERIC_4DEC_ENTRY_FORMAT")
    End Get

  End Property

  Public Shared Function GetFormattedDate(ByVal rStrDate As String) As DateTime
    If rStrDate = "" Then
      Return Nothing
    End If

    Dim dtmNewDate As New DateTime
    Dim objCultureInfo As New System.Globalization.CultureInfo(Thread.CurrentThread.CurrentCulture.ToString, True)

    DateTime.TryParseExact(rStrDate, GeneralManager.GetDateTimeEntryFormatConfig, objCultureInfo, Globalization.DateTimeStyles.None, dtmNewDate)
    Return dtmNewDate

  End Function

  Public Shared ReadOnly Property GetRegularExpressionValidatorURLConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Regular Expression Validator URL Config.                  ---
    '---  2. A function to validate certain input.                                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REGULAR_EXPRESSION_VALIDATOR_URL")
    End Get

  End Property

  Public Shared ReadOnly Property GetRegularExpressionValidatorPasswordConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Regular Expression Validator URL Config.                  ---
    '---  2. A function to validate certain input.                                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REGULAR_EXPRESSION_VALIDATOR_PASSWORD")
    End Get

  End Property

  Public Shared ReadOnly Property GetRegularExpressionValidatorEmailConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Regular Expression Validator URL Config.                  ---
    '---  2. A function to validate certain input.                                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REGULAR_EXPRESSION_VALIDATOR_EMAIL")
    End Get

  End Property

  Public Shared ReadOnly Property GetRegularExpressionValidatorNumbersConfig() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Regular Expression Validator Numbers Config.             ---
    '---  2. A function to validate certain input.                                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REGULAR_EXPRESSION_VALIDATOR_NUMBERS")
    End Get

  End Property

  Public Shared ReadOnly Property GetLockPeriodSecondConfig() As Long

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Lock Period Second Config.                                ---
    '---  2. A function will lock a record up to certain period of time                    ---
    '-----------------------------------------------------------------------------------------

    Get
      Return Convert.ToInt64(GeneralManager.PreConfiguration("LOCK_PERIOD_SECONDS"))
    End Get

  End Property

  Public Shared ReadOnly Property GetLockExtensionPeriodSecondConfig() As Long

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Lock Extension Period Second Config.                      ---
    '---  2. A function will extend locked period.                                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return Convert.ToInt64(GeneralManager.PreConfiguration("LOCK_EXTENSION_PERIOD_SECONDS"))
    End Get

  End Property

  Public Shared ReadOnly Property GetLockGraceSecondConfig() As Long

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Lock Grace Second Config.                                 ---
    '---  2. A function will add more (grace) periods after locking to ensure record has   ---
    '---     been fully released.                                                          ---                    
    '-----------------------------------------------------------------------------------------

    Get
      Return Convert.ToInt64(GeneralManager.PreConfiguration("LOCK_GRACE_SECONDS"))
    End Get

  End Property

  Public Shared ReadOnly Property GetLockWarningSecondConfig() As Long

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Lock Warning Second Config.                               ---
    '---  2. A function to popup warning after certain period of time.                     ---
    '-----------------------------------------------------------------------------------------

    Get
      Return Convert.ToInt64(GeneralManager.PreConfiguration("LOCK_WARNING_SECONDS"))
    End Get

  End Property

  Public Shared ReadOnly Property GetDropDownTimeSpanMinuteConfig() As Long

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Drop Down Timespan Minute Config.                         ---
    '---  2. Cache for dropdown.                                                           ---
    '-----------------------------------------------------------------------------------------

    Get
      Return Convert.ToInt64(GeneralManager.PreConfiguration("DROPDOWN_TIMESPAN_MINUTES"))
    End Get

  End Property

  Public Shared ReadOnly Property GetSecurityAccessControlTimeSpanMinuteConfig() As Long

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Security Access Control Timespan Minute Config.           ---
    '---  2. Cache for Security Access Control.                                            ---
    '-----------------------------------------------------------------------------------------

    Get
      Return Convert.ToInt64(GeneralManager.PreConfiguration("SECURITY_ACCESSCONTROL_TIMESPAN_MINUTES"))
    End Get

  End Property

  Public Shared ReadOnly Property GetSQLLockingTimeoutSecondConfig() As Long

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns SQL Locking Timeout Second Config.                        ---
    '-----------------------------------------------------------------------------------------

    Get
      Return Convert.ToInt64(GeneralManager.PreConfiguration("SQL_LOCKING_TIMEOUT_SECOND"))
    End Get

  End Property

  Public Shared ReadOnly Property GetUserBrowseStatusDefault() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns User Browse Status Default Setting.                       ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("USER_BROWSE_STATUS_DEFAULT")
    End Get

  End Property

  Public Shared ReadOnly Property GetCompanyBrowseStatusDefault() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Company Browse Status Default Setting.                    ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("COMPANY_BROWSE_STATUS_DEFAULT")
    End Get

  End Property

  Public Shared ReadOnly Property GetMasterBrowseStatusDefault() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Master Browse Status Default Setting.                     ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("MASTER_BROWSE_STATUS_DEFAULT")
    End Get

  End Property

  Public Shared ReadOnly Property GetAccessControlBrowseTypeDefault() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Access Control Browse Type Default Setting.              ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ACCESSCONTROL_BROWSE_TYPE_DEFAULT")
    End Get

  End Property

  Public Shared ReadOnly Property GetAccessControlBrowseAccessDefault() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Access Control Browse Access Default Setting.            ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ACCESSCONTROL_BROWSE_ACCESS_DEFAULT")
    End Get

  End Property

  Public Shared ReadOnly Property GetAccessControlEntryTypeDefault() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Access Control Entry Type Default Setting.               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ACCESSCONTROL_ENTRY_TYPE_DEFAULT")
    End Get

  End Property

  Public Shared ReadOnly Property GetAccessControlEntryStatusDefault() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Access Control Entry Status Default Setting.             ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ACCESSCONTROL_ENTRY_STATUS_DEFAULT")
    End Get

  End Property

  Public Shared ReadOnly Property GetIsAutoNumberUserHeadConfig() As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Auto Number User Config.                                  ---
    '-----------------------------------------------------------------------------------------

    Get
      Return IIf(GeneralManager.PreConfiguration("AUTO_NUMBER_USERHEAD") = "Y", True, False)
    End Get

  End Property

  Public Shared ReadOnly Property GetIsAutoNumberMenuHeadConfig() As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Auto Number User Config.                                  ---

    '-----------------------------------------------------------------------------------------

    Get
      Return IIf(GeneralManager.PreConfiguration("AUTO_NUMBER_MENUHEAD") = "Y", True, False)
    End Get

  End Property

  Public Shared ReadOnly Property GetIsAutoNumberMasterSystemConfig() As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Auto Number User Config.                                  ---

    '-----------------------------------------------------------------------------------------

    Get
      Return IIf(GeneralManager.PreConfiguration("AUTO_NUMBER_MASTERSYSTEM") = "Y", True, False)
    End Get

  End Property

  Public Shared ReadOnly Property GetCultureCode() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Culture Code.                                        ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("CULTURE_CODE")
      'Return ConfigurationManager.AppSettings("CULTURE_TEST") 'testing
    End Get

  End Property

  Public Shared ReadOnly Property GetPasswordLength() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Password Length.                                        ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("PASSWORD_LENGTH")
    End Get

  End Property

  Public Shared ReadOnly Property GetApplyEPS() As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns whether apply email approval.                            ---
    '-----------------------------------------------------------------------------------------

    Get
      Return CBool(CInt(Items("APPLY_EPS", "0")))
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

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns AD.                                                      ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("SYSTEM_LOGIN_MODE_EMAIL")
    End Get

  End Property

  Public Shared ReadOnly Property GetSystemLoginModeLOCAL() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns LOCAL.                                                   ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("SYSTEM_LOGIN_MODE_LOCAL")
    End Get

  End Property


  Public Shared ReadOnly Property GetRequestBankTokenActionRemove() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns system login mode.                                       ---
    '-----------------------------------------------------------------------------------------
    Get
      Return Items("REQUEST_BANKTOKEN_REMOVE", "R").ToUpper()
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
    Dim bytDataToDecrypt As Byte() = Convert.FromBase64String(rStrData)

    Try
      Dim Decryptor As ICryptoTransform = TDESAlgorithm.CreateDecryptor()
      bytResults = Decryptor.TransformFinalBlock(bytDataToDecrypt, 0, bytDataToDecrypt.Length)
    Finally
      TDESAlgorithm.Clear()
      HashProvider.Clear()
    End Try
    Return UTF8.GetString(bytResults)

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
      strConnection = strConnection & "Trusted_Connection=False; Connect Timeout=5  "
      Return strConnection
    End Get

  End Property

  Public Shared ReadOnly Property GetDBServer() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Server.                                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("DB_SERVER")
    End Get

  End Property

  Public Shared ReadOnly Property GetDBDatabase() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Database.                                             ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("DB_DATABASE")
    End Get

  End Property

  Public Shared ReadOnly Property GetDBUserID() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB User ID.                                              ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("DB_USERID")
    End Get

  End Property

  Public Shared ReadOnly Property GetDBPassword() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Password.                                             ---
    '-----------------------------------------------------------------------------------------

    Get
      Return PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD"))
    End Get

  End Property

  Public Shared ReadOnly Property GetDBCRUserID() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB CR User ID.                                           ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("DBCR_USERID")
    End Get

  End Property

  Public Shared ReadOnly Property GetDBCRPassword() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB CR Password.                                          ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("DBCR_PASSWORD")
    End Get

  End Property

  Public Shared ReadOnly Property GetEmailAddress() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Email Address.                                        ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("SYSTEM_EMAIL")
    End Get

  End Property

  Public Shared ReadOnly Property GetLoginLogo() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Login Logo.                                              ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("LOGIN_LOGO")
    End Get

  End Property

  Public Shared ReadOnly Property GetLoginCompanyName() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Login Company Name.                                      ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("LOGIN_COMPANYNAME")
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
      Return DeploymentManager.DeploymentConfiguration("REPORT_LOGO")
    End Get

  End Property


  Public Shared ReadOnly Property GetCompanyGroup() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB CR Password.                                          ---
    '-----------------------------------------------------------------------------------------

    Get
      Return Items("COMPANY_GROUP", "UAM")
    End Get

  End Property


  Public Shared ReadOnly Property GetEmailPrefix() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB CR Password.                                          ---
    '-----------------------------------------------------------------------------------------

    Get
      Return Items("PREFIX_EMAIL", "[UAM]")
    End Get

  End Property

  Public Shared ReadOnly Property GetYesCode() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Status Active                                              
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("YES_CODE")
    End Get

  End Property

  Public Shared ReadOnly Property GetNoCode() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Status Active                                              
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("NO_CODE")
    End Get

  End Property

  Public Shared ReadOnly Property GetSystemDesc() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Status Active                                              
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("SYSTEM")
    End Get

  End Property

  Public Shared ReadOnly Property GetStatusActive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Status Active                                              
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("STATUS_ACTIVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetStatusActiveOrPartial() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Status Active                                              
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("STATUS_ACTIVE_OR_PARTIAL")
    End Get

  End Property

  Public Shared ReadOnly Property GetStatusInactive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Status Active                                              
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("STATUS_INACTIVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetStatusPending() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Status Active                                              
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("STATUS_PENDING")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupLimitedAdmin() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Limited Admin Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_LIMITEDADMIN")
    End Get

  End Property
  Public Shared ReadOnly Property GetGroupItemProvider() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Limited Admin Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_ITEMPROVIDER")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupItemProviderIT() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Limited Admin Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_ITEMPROVIDERIT")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupItemProviderHR() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Limited Admin Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_ITEMPROVIDERHR")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupItemProviderCS() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Limited Admin Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_ITEMPROVIDERCS")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupItemReviewerIT() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Limited Admin Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_ITEMREVIEWERIT")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupItemReviewerHR() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Limited Admin Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_ITEMREVIEWERHR")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupItemReviewerCS() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Limited Admin Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_ITEMREVIEWERCS")
    End Get

  End Property


  Public Shared ReadOnly Property GetGroupTopManagement() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Limited Admin Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_TOPMANAGEMENT")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupViewAllRequest() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Limited Admin Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_VIEWALLREQUEST")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupHR() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns HR Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_HR")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupAllModules() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns All Modules Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_ALLMODULES")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupApprover() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns All Modules Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_APPROVER")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupRequester() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns All Modules Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_REQUESTER")
    End Get

  End Property


  Public Shared ReadOnly Property GetGroupRequesterCommon() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns All Modules Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_REQUESTERCOMMON")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupRequesterHR() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns All Modules Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_REQUESTERHR")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupRequesterCS() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns All Modules Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_REQUESTERCS")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupIT() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns HR Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_IT")
    End Get

  End Property

  Public Shared ReadOnly Property GetGroupADMIN() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns HR Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("GROUP_ADMIN")
    End Get

  End Property

  Public Shared ReadOnly Property GetVersion() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Version                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("VERSION")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestNew() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request New                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_NEW")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestModify() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Modify                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_MODIFY")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestReactivate() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Modify                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_REACTIVATE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestResetPassword() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Modify                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_RESET_PASSWORD")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestITAdminCSItem() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Modify                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_ITADMINCS_ITEM")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestBankToken() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Modify                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_BANKTOKEN")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestDelete() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Delete                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_DELETE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestDisable() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Disable                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_DISABLE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestMassDelete() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Disable                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_MASS_DELETE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestStatusNew() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status New   -> N                                      
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_STATUS_NEW")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestStatusPendingItemProviderReview() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status Pending Item Provider Review    -> D                                     
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_STATUS_PENDING_REVIEW")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestStatusPendingHODApproval() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status Pending HOD Approval  -> P                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_STATUS_PENDING_HOD")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestStatusPendingApplicationOwnerApproval() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status Pending Application Owner Approval  -> V                                        
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_STATUS_PENDING_APPOWNER")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestStatusPendingTopManagementApproval() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status Pending Top Management Approval  -> T                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_STATUS_PENDING_TOPMGMT")
    End Get

  End Property


  Public Shared ReadOnly Property GetRequestStatusPendingEffectiveDate() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status Pending Effective Date  -> E                                   
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_STATUS_PENDING_EFFECTIVEDATE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestStatusPendingHandover() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status Pending Handover  -> H                                        
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_STATUS_PENDING_HANDOVER")
    End Get

  End Property


  Public Shared ReadOnly Property GetRequestStatusPendingCorpSecApproval() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status Pending Handover  -> H                                        
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("STATUS_PENDING_CORP_SEC_APPROVAL")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestStatusCompleted() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status Pending Completed -> C                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_STATUS_COMPLETED")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestStatusRejected() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status Rejected -> R                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_STATUS_REJECTED")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestStatusCancelled() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns status Request Status Cancelled  -> I                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_STATUS_CANCELLED")
    End Get

  End Property

  Public Shared ReadOnly Property GetApprovalStatusInactive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Approval Status Inactive                                           
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("APPROVAL_STATUS_INACTIVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetApprovalStatusReview() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Approval Status Review                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("APPROVAL_STATUS_REVIEW")
    End Get

  End Property

  Public Shared ReadOnly Property GetApprovalStatusPending() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Approval Status Pending                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("APPROVAL_STATUS_PENDING")
    End Get

  End Property

  Public Shared ReadOnly Property GetApprovalStatusPendingHOD() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Approval Status Pending                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("APPROVAL_STATUS_PENDING_HOD")
    End Get

  End Property

  Public Shared ReadOnly Property GetApprovalStatusApproved() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Approval Status Approved                                           
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("APPROVAL_STATUS_APPROVED")
    End Get

  End Property

  Public Shared ReadOnly Property GetApprovalStatusRejected() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Approval Status Rejected                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("APPROVAL_STATUS_REJECTED")
    End Get

  End Property

  Public Shared ReadOnly Property GetApprovalStatusApprovedWithEffectiveDate() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Approval Status Rejected                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("APPROVAL_STATUS_APPROVED_WITH_EFFECTIVE_DATE")
    End Get

  End Property

  Public Shared ReadOnly Property GetConditionNoApproval() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Code for no Approval                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("CONDITION_NO_APPROVAL")
    End Get

  End Property
  Public Shared ReadOnly Property GetConditionOneLevel() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Approval one Level                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("CONDITION_ONE_LEVEL")
    End Get

  End Property
  Public Shared ReadOnly Property GetConditionTwoLevelOr() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Approval Two Level with Or condition                                      
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("CONDITION_TWO_LEVEL_OR")
    End Get

  End Property
  Public Shared ReadOnly Property GetPositionHOD() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Approval Two Level with Or condition                                      
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HOD")
    End Get

  End Property


  Public Shared ReadOnly Property GetPositionSupervisor() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Approval Two Level with Or condition                                      
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("SUP")
    End Get

  End Property


  Public Shared ReadOnly Property GetPositionTemporaryStaff() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Approval Two Level with Or condition                                      
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("TS")
    End Get

  End Property


  Public Shared ReadOnly Property GetConditionTwoLevelAnd() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Approval Two Level with And condition                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("CONDITION_TWO_LEVEL_AND")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemFormPhysical() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Physical Item                                        
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_PHYSICAL")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemFormNonPhysical() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_NONPHYSICAL")
    End Get

  End Property


  Public Shared ReadOnly Property GetItemELeave() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_ELEAVE")
    End Get

  End Property


  Public Shared ReadOnly Property GetItemRCS() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_RCS")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemFilterCommon() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_FILTER_COMMON")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemFilterHR() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_FILTER_HR")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemFilterCS() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_FILTER_CS")
    End Get

  End Property


  Public Shared ReadOnly Property GetRequestItemActionRevoke() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_ACTION_REVOKE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemActionRequest() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_ACTION_REQUEST")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemStatusActive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_STATUS_ACTIVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemStatusFulfilled() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_STATUS_FULFILLED")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemStatusInactive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_STATUS_INACTIVE")
    End Get

  End Property


  Public Shared ReadOnly Property GetRequestItemStatusPending() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_STATUS_PENDING")
    End Get

  End Property


  Public Shared ReadOnly Property GetRequestItemStatusRejected() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_STATUS_REJECTED")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemStatusDraft() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_STATUS_DRAFT")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemDetailStatusActive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Active Request Item Detail                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_DETAIL_STATUS_ACTIVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemDetailStatusFulfilled() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Fulfilled Request Item Detail                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_DETAIL_STATUS_FULFILLED")
    End Get

  End Property
  Public Shared ReadOnly Property GetRequestItemDetailStatusPartial() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Fulfilled Request Item Detail                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_DETAIL_STATUS_PARTIAL")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemBankTokenStatusNoChange() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Fulfilled Request Item Detail                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_BANKTOKEN_STATUS_NOCHANGE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemBankTokenStatusAdd() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Fulfilled Request Item Detail                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_BANKTOKEN_STATUS_ADD")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemBankTokenStatusUpdate() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Fulfilled Request Item Detail                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_BANKTOKEN_STATUS_UPDATE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemBankTokenStatusRevoke() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Fulfilled Request Item Detail                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTITEM_BANKTOKEN_STATUS_REVOKE")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderReviewStatusReviewed() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Reviewed Item Provider Review                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEMPROVIDERREVIEW_STATUS_REVIEWED")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderReviewStatusPending() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Pending Item Provider Review                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEMPROVIDERREVIEW_STATUS_PENDING")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderReviewStatusReject() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Rejected Item Provider Review                                            
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEMPROVIDERREVIEW_STATUS_REJECT")
    End Get

  End Property


  Public Shared ReadOnly Property GetHandoverItemDetailStatusCancel() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Active Handover Item                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_DETAIL_STATUS_CANCEL")
    End Get

  End Property

  Public Shared ReadOnly Property GetHandoverItemDetailStatusProcessing() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Active Handover Item                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_DETAIL_STATUS_PROCESSING")
    End Get

  End Property


  Public Shared ReadOnly Property GetHandoverItemDetailStatusPendingCollection() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Active Handover Item                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_DETAIL_STATUS_PENDING_COLLECTION")
    End Get

  End Property

  Public Shared ReadOnly Property GetHandoverItemDetailStatusIssued() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Active Handover Item                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_DETAIL_STATUS_ISSUED")
    End Get

  End Property
  Public Shared ReadOnly Property GetHandoverItemStatusActive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Active Handover Item                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_STATUS_ACTIVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetHandoverItemStatusClosed() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Closed Handover Item                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_STATUS_CLOSED")
    End Get

  End Property
  Public Shared ReadOnly Property GetHandoverItemStatusFulfilled() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Closed Handover Item                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_STATUS_FULFILLED")
    End Get

  End Property

  Public Shared ReadOnly Property GetHandoverItemStatusInactive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Inactive Handover Item                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_STATUS_INACTIVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetHandoverItemDetailStatusDamaged() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Damaged Handover Item Detail                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_DETAIL_STATUS_DAMAGED")
    End Get

  End Property

  Public Shared ReadOnly Property GetHandoverItemDetailStatusLost() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Lost Handover Item Detail                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_DETAIL_STATUS_LOST")
    End Get

  End Property

  Public Shared ReadOnly Property GetHandoverItemDetailStatusReturned() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Returned Handover Item Detail                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_DETAIL_STATUS_RETURNED")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemControlCheckbox() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("CONTROL_CHECKBOX")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemControlDropdown() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("CONTROL_DROPDOWN")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderITCode() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEMPROVIDER_IT")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderHRCode() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEMPROVIDER_HR")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderCorporateSecretaryCode() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEMPROVIDER_CS")
    End Get

  End Property


  Public Shared ReadOnly Property GetItemCustomBank() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEMCUSTOM_BANK")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemCustomCompany() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEMCUSTOM_COMPANY")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemCustomRights() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEMCUSTOM_RIGHTS")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemCategoryMobilePhone() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Category Mobile Phone                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CATEGORY_MOBILEPHONE")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemCategoryCabinetKey() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Category Corporate Card                                        
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CATEGORY_CABINETKEY")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemCategoryBankToken() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Category Bank Token                                        
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CATEGORY_BANKTOKEN")
    End Get

  End Property
  Public Shared ReadOnly Property GetItemCategoryBusinessApplication() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Category Mobile Phone                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_BUSINESS_APPLICATION")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemCategoryShareFolder() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Category Mobile Phone                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CATEGORY_SHAREFOLDER")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemMobilePhoneStatusIssued() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Phone                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_MOBILEPHONE_STATUS_ISSUED")
    End Get

  End Property


  Public Shared ReadOnly Property GetItemMobilePhoneStatusAvailable() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Phone                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_MOBILEPHONE_STATUS_AVAILABLE")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemMobilePhoneStatusDisposed() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Phone                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_MOBILEPHONE_STATUS_DISPOSED")
    End Get

  End Property


  Public Shared ReadOnly Property GetItemMobilePlanStatusTeminated() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Phone                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_MOBILEPLAN_STATUS_TERMINATED")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemMobilePlanStatusIssued() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Plan                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_MOBILEPLAN_STATUS_ISSUED")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemMobilePlanStatusAvailable() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Plan                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_MOBILEPLAN_STATUS_AVAILABLE")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemBankTokenStatusAvailable() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Plan                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_BANKTOKEN_STATUS_AVAILABLE")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemBankTokenStatusIssued() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Plan                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_BANKTOKEN_STATUS_ISSUED")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemBankTokenStatusDamaged() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Plan                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_BANKTOKEN_STATUS_DAMAGED")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemBankTokenStatusLost() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Plan                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_BANKTOKEN_STATUS_LOST")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemBankTokenStatusReturn() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Plan                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_BANKTOKEN_STATUS_RETURN")
    End Get

  End Property

  Public Shared ReadOnly Property GetBankTokenAccessAdministrator() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Bank Token Access                                        
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("BANKTOKEN_ACCESS_ADMIN")
    End Get

  End Property

  Public Shared ReadOnly Property GetBankTokenAccessApprover() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Bank Token Access                                        
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("BANKTOKEN_ACCESS_APPROVER")
    End Get

  End Property

  Public Shared ReadOnly Property GetBankTokenAccessPreparer() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Bank Token Access                                        
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("BANKTOKEN_ACCESS_PREPARER")
    End Get

  End Property

  Public Shared ReadOnly Property GetBankTokenAccessViewer() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Bank Token Access                                        
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("BANKTOKEN_ACCESS_VIEWER")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemCorporateCardStatusAvailable() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Corporate Card                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CORPORATECARD_STATUS_AVAILABLE")
    End Get
  End Property


  Public Shared ReadOnly Property GetItemCorporateCardStatusReturn() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Corporate Card                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CORPORATECARD_STATUS_RETURN")
    End Get
  End Property

  Public Shared ReadOnly Property GetItemCorporateCardStatusDisposed() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Corporate Card                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CORPORATECARD_STATUS_DISPOSED")
    End Get
  End Property

  Public Shared ReadOnly Property GetItemCarParkStatusDisposed() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Corporate Card                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CARPARK_STATUS_DISPOSED")
    End Get
  End Property

  Public Shared ReadOnly Property GetItemCarParkStatusAvailable() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Cark Park                                    
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CARPARK_STATUS_AVAILABLE")
    End Get
  End Property


  Public Shared ReadOnly Property GetItemCarParkStatusReturn() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Cark Park                                    
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CARPARK_STATUS_RETURN")
    End Get
  End Property

  Public Shared ReadOnly Property GetItemMobilePhone() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Phone                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_MOBILEPHONE")
    End Get

  End Property

  'Public Shared ReadOnly Property GetItemBankToken() As String

  '  '-----------------------------------------------------------------------------------------
  '  '---  1. This section returns code for Item Mobile Phone                                         
  '  '-----------------------------------------------------------------------------------------

  '  Get
  '    Return GeneralManager.PreConfiguration("ITEM_BANKTOKEN")
  '  End Get

  'End Property


  Public Shared ReadOnly Property GetItemMobilePlan() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Mobile Plan                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_MOBILEPLAN")
    End Get

  End Property



  Public Shared ReadOnly Property GetItemCorporateCard() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Corporate Card                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CORPORATECARD")
    End Get
  End Property



  Public Shared ReadOnly Property GetItemCarPark() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Cark Park                                    
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CARPARK")
    End Get
  End Property


  Public Shared ReadOnly Property GetItemBankTokenPhysical() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Cark Park                                    
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_BANKTOKEN_PHYSICAL")
    End Get
  End Property


  Public Shared ReadOnly Property GetItemBankTokenNonPhysical() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Cark Park                                    
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_BANKTOKEN_NONPHYSICAL")
    End Get
  End Property



  Public Shared ReadOnly Property GetTelephoneExtensionStatusAvailable() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Telp Ext                                 
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("TELP_EXT_STATUSAVAILABLE")
    End Get
  End Property

  Public Shared ReadOnly Property GetTelephoneExtensionStatusIssued() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Telp Ext                                 
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("TELP_EXT_STATUSISSUED")
    End Get
  End Property

  Public Shared ReadOnly Property GetTemporaryTable() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Approval Two Level with And condition                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("TEMPORARY_TABLE")
    End Get

  End Property




  Public Shared ReadOnly Property GetTemporaryEmployeeCode() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Approval Two Level with And condition                                          
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("TEMP_EMPLOYEE")
    End Get

  End Property

  Public Shared ReadOnly Property GetEditUserInfo() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Edit User Info                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("EDIT_USER_INFO")
    End Get

  End Property


  Public Shared ReadOnly Property GetADMandatory() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Server.                                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return Items("AD_MANDATORY", "1")
    End Get

  End Property

  Public Shared ReadOnly Property GetADServer() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Server.                                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("AD_SERVER")
    End Get

  End Property


  Public Shared ReadOnly Property GetADUser() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Server.                                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("AD_USER")
    End Get

  End Property

  Public Shared ReadOnly Property GetADPassword() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Server.                                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return PasswordDecryption(DeploymentManager.DeploymentConfiguration("AD_PASSWORD"))
    End Get

  End Property

  Public Shared ReadOnly Property GetADServer2() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Server.                                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("AD_SERVER2")
    End Get

  End Property


  Public Shared ReadOnly Property GetADUser2() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Server.                                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("AD_USER2")
    End Get

  End Property

  Public Shared ReadOnly Property GetADPassword2() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Server.                                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return PasswordDecryption(DeploymentManager.DeploymentConfiguration("AD_PASSWORD2"))
    End Get

  End Property

  '--- added by caroline - 26 Dec 2013
  Public Shared ReadOnly Property GetExitClearanceClearStatus() As String
    Get
      Return "CLEAR"
    End Get
  End Property
  Public Shared ReadOnly Property GetExitClearancePendingStatus() As String
    Get
      Return "PENDING"
    End Get
  End Property

  Public Shared ReadOnly Property GetExitClearanceStatusCompleted() As String

    Get
      Return GeneralManager.PreConfiguration("EXITCLEARANCE_STATUS_COMPLETED")
    End Get

  End Property

  Public Shared ReadOnly Property GetExitClearanceHandlerCORSEC() As String

    Get
      Return GeneralManager.PreConfiguration("EXITCLEARANCEHANDLER_CORSEC")
    End Get

  End Property
  Public Shared ReadOnly Property GetExitClearanceHandlerITHD() As String

    Get
      Return GeneralManager.PreConfiguration("EXITCLEARANCEHANDLER_ITHD")
    End Get

  End Property
  Public Shared ReadOnly Property GetExitClearanceHandlerHR() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("EXITCLEARANCEHANDLER_HR")
    End Get

  End Property

  Public Shared ReadOnly Property GetExitClearanceHandlerSupervisor() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("EXITCLEARANCEHANDLER_IMMSUP")
    End Get

  End Property


  Public Shared ReadOnly Property GetExitClearanceHandlerAdmin() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("EXITCLEARANCEHANDLER_Admin")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestItemRemark() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.Items("REQUEST_ITEM_REMARK", "Please contact Sandra if you'd like to request for car park")
    End Get

  End Property

  Public Shared ReadOnly Property GetPDFNotFoundRemark() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.Items("PDF_NOT_FOUND_REMARK", "Files not found")
    End Get

  End Property

  Public Shared ReadOnly Property GetEmailBcc() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.Items("EMAIL_BCC", "")
    End Get

  End Property

  Public Shared ReadOnly Property GetUAMExcelPath() As String



    Get
      Return GeneralManager.Items("UAMEXCELPATH", "\\gww-sg-fs-01\Everyone\IT\Fransisca\UAM_EXCEL\")
      'Return "\\gww-sg-fs-01\IT\IT-SW\Fransisca\UAM_EXCEL\"

    End Get

  End Property

  Public Shared ReadOnly Property GetTechnicalSupportEmail() As String
    Get
      Return GeneralManager.Items("TechnicalSupportEmail", "indri.halim@icofgroup.com;fransisca.t@icofgroup.com")

    End Get

  End Property


  Public Shared ReadOnly Property GetADCheckDuplicateSetting() As String
    Get
      Return GeneralManager.Items("CheckDuplicateADSetting", "1")

    End Get

  End Property

  Public Shared ReadOnly Property GetAdminMandatory() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.Items("EMPLOYEE_ADMIN_MANDATORY", "0")
    End Get
  End Property

  Public Shared ReadOnly Property GetITMandatory() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.Items("EMPLOYEE_IT_MANDATORY", "1")
    End Get
  End Property

  Public Shared ReadOnly Property AllowEditMasterBankTokenGroupDetail() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.Items("ALLOW_EDIT_MASTERBANKTOKENGROUP_DETAIL", "1")
    End Get
  End Property

  Public Shared ReadOnly Property GetRequestCategoryBankToken() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.Items("REQUEST_CATEGORY_BANKTOKEN", "B")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestLostStatusPending() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.Items("REQUEST_LOST_PENDING", "P")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestLostStatusCancel() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.Items("REQUEST_LOST_CANCELLED", "C")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestLostStatusAcknowledge() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Non Physical Item                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.Items("REQUEST_LOST_ACKNOWLEDGED", "A")
    End Get

  End Property

  Public Shared ReadOnly Property GetUserStatusActive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Active                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("USER_STATUS_ACTIVE", "Active")
    End Get

  End Property

  Public Shared ReadOnly Property GetUserStatusInactive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("USER_STATUS_INACTIVE", "Inactive")
    End Get

  End Property

  Public Shared ReadOnly Property GetENLanguage() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EN_Language", "en-US")
    End Get

  End Property


  Public Shared ReadOnly Property GetEmployeeExcelHeader() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeader", "Employee ID|Personal Name|Hire Date|Cessation Date|Department|Position|Supervisor|HOD|UAM Access Type|UAM Instance|Bank Account Name|")
    End Get

  End Property



  Public Shared ReadOnly Property GetUAMInstanceUAM_Both() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("GetUAMInstanceBoth", "Both").ToUpper
    End Get

  End Property



  Public Shared ReadOnly Property GetUAMInstanceUAM_MMH() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("GetUAMInstanceUAM_MMH", "UAM").ToUpper
    End Get

  End Property



  Public Shared ReadOnly Property GetUAMInstanceUAM_Others() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("GetUAMInstanceUAM_Others", "UAM Others").ToUpper
    End Get

  End Property



  Public Shared ReadOnly Property GetUAMInstanceUAM_NA() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("GetUAMInstanceUAM_NA", "NA").ToUpper
    End Get

  End Property


  Public Shared ReadOnly Property GetOfficialLastDate_Default() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("GetOfficialLastDate_Default", "30-Dec-1899")
    End Get

  End Property


  Public Shared ReadOnly Property GetTransTypeRequest() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("TRANSTYPE_REQUEST", "R")
    End Get

  End Property


  Public Shared ReadOnly Property GetTransTypeHandover() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("TRANSTYPE_HANDOVER", "H")
    End Get

  End Property

  Public Shared ReadOnly Property GetTransTypeEmployee() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("TRANSTYPE_EMPLOYEE", "E")
    End Get

  End Property

  Public Shared ReadOnly Property GetTransTypeExit() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("TRANSTYPE_EXIT", "X")
    End Get

  End Property


  Public Shared ReadOnly Property GetTransTypeDelegation() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("TRANSTYPE_DELEGATION", "D")
    End Get

  End Property



  Public Shared ReadOnly Property GetTransTypeLostItem() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("TRANSTYPE_LOSTITEM", "L")
    End Get

  End Property


  Public Shared ReadOnly Property GetTransTypeResetUserPassword() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("TRANSTYPE_RESETPASS", "P")
    End Get

  End Property

   
  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_EmployeeID() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_EmployeeID", "Employee ID").ToUpper
    End Get

  End Property

  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_EmployeeName() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_EmployeeName", "Personal Name").ToUpper
    End Get
  End Property


  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_Bank1BeneficiaryName() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_Bank1BeneficiaryName", "Bank 1 Beneficiary Name").ToUpper
    End Get
  End Property

  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_BankAccountName() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_BankAccountName", "Bank Account Name").ToUpper
    End Get
  End Property

  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_HireDate() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_HireDate", "Hire Date").ToUpper
    End Get
  End Property

  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_DeptDesc() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_DeptDesc", "Department").ToUpper
    End Get
  End Property

  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_UAMAccess() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_UAMAccess", "UAM Access Type").ToUpper
    End Get
  End Property

  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_PositionDesc() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_PositionDesc", "Position").ToUpper
    End Get
  End Property

  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_Supervisor() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_Supervisor", "Supervisor").ToUpper
    End Get
  End Property

  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_HOD() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_HOD", "HOD").ToUpper
    End Get
  End Property

  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_LastDate() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_LastDate", "Cessation Date").ToUpper
    End Get
  End Property


  Public Shared ReadOnly Property GetEmployeeExcelHeaderMap_UAMInstance() As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section returns value of Inactive                                          
    '-----------------------------------------------------------------------------------------
    Get
      Return GeneralManager.Items("EmployeeExcelHeaderMap_UAMInstance", "UAM Instance").ToUpper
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
      Try
        Return HttpContext.Current.Session("gSessionLogin").Company_Code
      Catch ex As Exception
        Return DeploymentManager.DeploymentConfiguration("LOGIN_COMPANYCODE")
      End Try
    End Get

  End Property

  Public Shared ReadOnly Property GetCurrentUserID() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Current User ID.                                          ---
    '-----------------------------------------------------------------------------------------

    Get
      If HttpContext.Current.Session("gSessionLogin") IsNot Nothing Then
        Return HttpContext.Current.Session("gSessionLogin").User_ID
      Else
        Return String.Empty
      End If
    End Get

  End Property

  Public Shared ReadOnly Property GetEmailNoForSupervisor() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Current Company Code.                                     ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("EXIT_REMINDER_SUPERVISOR_ITEMPROVIDER")
    End Get

  End Property

  Public Shared ReadOnly Property GetEmailNoForEmployee() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Current Company Code.                                     ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("EXIT_REMINDER_EMPLOYEE")
    End Get

  End Property

  Public Shared ReadOnly Property GetAccountActivation() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Account Activation.                              ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ACCOUNT_ACTIVATION")
    End Get

  End Property

  Public Shared ReadOnly Property GetAccountActivationRejected() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Account Activation Reject.                       ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ACCOUNT_ACTIVATION_REJECTED")
    End Get

  End Property

  Public Shared ReadOnly Property GetAutoCreated() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Auto Created.                                    ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("AUTO_CREATED")
    End Get

  End Property

  Public Shared ReadOnly Property GetCorpSecApprove() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Corp.Sec Approve.                                ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("CORP_SEC_APPROVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetCorpSecReject() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Corp.Sec Reject.                                 ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("CORP_SEC_REJECT")
    End Get

  End Property

  Public Shared ReadOnly Property GetHandoverCancelled() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Handover Cancelled.                              ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVER_CANCELLED")
    End Get

  End Property

  Public Shared ReadOnly Property GetHandoverCompleted() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Handover Cancelled.                              ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVER_COMPLETED")
    End Get

  End Property

  Public Shared ReadOnly Property GetHODApprove() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of HOD Approve.                                     ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HOD_APPROVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetHODReject() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of HOD Reject.                                      ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HOD_REJECT")
    End Get

  End Property

  Public Shared ReadOnly Property GetHODTopManagementApprove() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of HOD & Top Management Approve.                    ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HOD_TOPMGMT_APPROVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetHODCorpSecApprove() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of HOD & Corp. Sec. Approve.                        ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HOD_CS_APPROVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetHODApproveAccountActivation() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of HOD Approve & Account Activation.                ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HOD_APPROVE_ACCOUNT_ACTIVATION")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderHRApprove() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Item Provider (HR) Approve.                      ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_PROVIDER_HR_APPROVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderHRReject() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Item Provider (HR) Reject.                      ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_PROVIDER_HR_REJECT")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderITApprove() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Item Provider (IT) Approve.                      ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_PROVIDER_IT_APPROVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderITReject() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Item Provider (IT) Reject.                      ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_PROVIDER_IT_REJECT")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderCSApprove() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Item Provider (CS) Approve.                      ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_PROVIDER_CS_APPROVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderCSReject() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Item Provider (CS) Reject.                      ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_PROVIDER_CS_REJECT")
    End Get

  End Property

  Public Shared ReadOnly Property GetItemProviderReviewDone() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Item Provider Review Done.                       ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_PROVIDER_REVIEW_DONE")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestorCancelled() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Request Cancelled.                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTOR_CANCELLED")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestCompleted() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Request Completed.                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUEST_COMPLETED")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestorSubmit() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Requestor Submit.                                ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTOR_SUBMIT")
    End Get

  End Property

  Public Shared ReadOnly Property GetRequestorSave() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Requestor Save.                                ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("REQUESTOR_SAVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetTopManagementApprove() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Top Management Approve.                          ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("TOPMGMT_APPROVE")
    End Get

  End Property

  Public Shared ReadOnly Property GetTopManagementReject() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code of Top Management Reject.                          ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("TOPMGMT_REJECT")
    End Get

  End Property

  Public Shared Sub CustomMessage(ByVal rStrContent As String, ByVal rStrType As String)

    '-----------------------------------------------------------------------------------------
    '---  1. This section assigns Popup Message session variables.                          ---
    '-----------------------------------------------------------------------------------------

    HttpContext.Current.Session("gSessionLogin").PopupMessage_Content = rStrContent
    HttpContext.Current.Session("gSessionLogin").PopupMessage_Type = rStrType

  End Sub

  Public Shared Sub SetCulture()

    '-----------------------------------------------------------------------------------------
    '---  1. This section assigns Culture / Language.                                       ---
    '-----------------------------------------------------------------------------------------
    Dim strCultureInfo As String = GetCultureCode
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

    HttpContext.Current.Response.Redirect("InformationErrorPage.aspx")

  End Sub

  Public Shared Sub RedirectToLoginPage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section redirects to login page.                                          ---
    '-----------------------------------------------------------------------------------------

    HttpContext.Current.Response.Redirect("Login.aspx")

  End Sub

  Public Shared Sub SendEmail(ByVal rStrFrom As String, ByVal rStrRecepient As String, ByVal rStrBcc As String, ByVal rStrCC As String, ByVal rStrSubject As String, ByVal rStrBody As String, ByVal rStrTransType As String, _
                                            ByVal rStrTransSysNo As String)

    Try
      ''--- Instantiate a new instance of SmtpClient
      'Dim mSmtpClient As New SmtpClient()

      ''--- Send the mail message
      'mSmtpClient.Send(mMailMessage)

      Dim objArrEmail(10) As Object
      objArrEmail(0) = rStrFrom
      objArrEmail(1) = rStrRecepient
      objArrEmail(2) = rStrBcc & GetEmailBcc()
      objArrEmail(3) = rStrCC
      objArrEmail(4) = GetEmailPrefix & rStrSubject
      objArrEmail(5) = rStrBody
      objArrEmail(6) = rStrTransType
      objArrEmail(7) = rStrTransSysNo

      If (HttpContext.Current.Request.ServerVariables("SERVER_NAME") = "localhost") Then
        Call SendActualEmail(objArrEmail)
      Else
        Dim obj As New Threading.Thread(AddressOf SendActualEmail)
        obj.IsBackground = True
        obj.Name = "Sending_Email"
        obj.Start(objArrEmail)
      End If

    Catch ex As Exception
      GeneralManager.CustomMessage("Error in Sending Email", "E")
      Throw
    End Try
  End Sub

  Public Shared Sub SendEmailWithAttachment(ByVal rStrFrom As String, _
                                            ByVal rStrRecepient As String, _
                                            ByVal rStrBcc As String, _
                                            ByVal rStrCC As String, _
                                            ByVal rStrSubject As String, _
                                            ByVal rStrBody As String, _
                                            ByVal rByFileContent As Byte(), _
                                            ByVal rStrFileName As String, _
                                            ByVal rStrContentType As String, _
                                            ByVal rStrTransType As String, _
                                            ByVal rStrTransSysNo As String)

    Try
      ''--- Instantiate a new instance of SmtpClient
      'Dim mSmtpClient As New SmtpClient()

      ''--- Send the mail message
      'mSmtpClient.Send(mMailMessage)

      Dim objArrEmail(10) As Object
      objArrEmail(0) = rStrFrom
      objArrEmail(1) = rStrRecepient
      objArrEmail(2) = rStrBcc & GetEmailBcc()
      objArrEmail(3) = rStrCC
      objArrEmail(4) = GetEmailPrefix & rStrSubject
      objArrEmail(5) = rStrBody
      objArrEmail(6) = rStrTransType
      objArrEmail(7) = rStrTransSysNo
      objArrEmail(8) = rByFileContent
      objArrEmail(9) = rStrFileName
      objArrEmail(10) = rStrContentType

      If (HttpContext.Current.Request.ServerVariables("SERVER_NAME") = "localhost") Then
        Call SendActualEmail(objArrEmail)
      Else
        Dim obj As New Threading.Thread(AddressOf SendActualEmail)
        obj.IsBackground = True
        obj.Name = "Sending_Email"
        obj.Start(objArrEmail)
      End If

    Catch ex As Exception
      GeneralManager.CustomMessage("Error in Sending Email", "E")
      Throw
    End Try
  End Sub

  Public Shared Sub SendActualEmail(ByVal rObjArrEmail As Object)

    '-----------------------------------------------------------------------------------------
    '---  1. This section sends email using System.Net.Mail.                                ---
    '-----------------------------------------------------------------------------------------
    Dim objMessage As MessageObject = New MessageObject
    Dim objMailMessage As New MailMessage()
    objMailMessage.From = New MailAddress(rObjArrEmail(0))
    Dim lstCheckEmail As List(Of String) = New List(Of String)()

    Dim strRecepient As String = rObjArrEmail(1)
    Dim lstEmail As String() = strRecepient.Split(";")
    Dim i As Integer = 0
    For i = 0 To lstEmail.Length - 1
      If lstEmail(i) <> "" AndAlso Not lstCheckEmail.Contains(lstEmail(i)) Then
        objMailMessage.To.Add(New MailAddress(lstEmail(i)))
        lstCheckEmail.Add(lstEmail(i))
      End If
    Next

    'If Not String.IsNullOrEmpty(rObjArrEmail(2)) Then
    '  objMailMessage.Bcc.Add(New MailAddress(rObjArrEmail(2)))
    'End If



    If Not String.IsNullOrEmpty(rObjArrEmail(3)) Then
      Dim strCC As String = rObjArrEmail(3)
      Dim lstCCEmail As String() = strCC.Split(";")
      For i = 0 To lstCCEmail.Length - 1
        If lstCCEmail(i) <> "" AndAlso Not lstCheckEmail.Contains(lstCCEmail(i)) Then
          objMailMessage.CC.Add(New MailAddress(lstCCEmail(i)))
          lstCheckEmail.Add(lstCCEmail(i))
        End If
      Next
    End If

    If Not String.IsNullOrEmpty(rObjArrEmail(2)) Then
      Dim strBCC As String = rObjArrEmail(2)
      Dim lstBCCEmail As String() = strBCC.Split(";")
      For i = 0 To lstBCCEmail.Length - 1
        If lstBCCEmail(i) <> "" AndAlso Not lstCheckEmail.Contains(lstBCCEmail(i)) Then
          objMailMessage.Bcc.Add(New MailAddress(lstBCCEmail(i)))
          lstCheckEmail.Add(lstBCCEmail(i))
        End If
      Next
    End If

    objMailMessage.Subject = rObjArrEmail(4)
    objMailMessage.Body = rObjArrEmail(5)
    objMailMessage.IsBodyHtml = True
    objMailMessage.Priority = MailPriority.Normal
    If rObjArrEmail(10) <> "" Then
      objMailMessage.Attachments.Add(New Attachment(New System.IO.MemoryStream(CType(rObjArrEmail(8), Byte())), rObjArrEmail(9), rObjArrEmail(10)))
    End If



    'objMailMessage.Attachments.Add()

    Try
      EmailDB.InsertEmailLog(rObjArrEmail, objMailMessage, objMessage)
      Dim objSmtpClient As New SmtpClient()
      objSmtpClient.Timeout = 200000 '--default is 100 seconds
      objSmtpClient.Send(objMailMessage)
      '--- Dispose after sending
      objMailMessage.Dispose()
      EmailDB.UpdateEmailLog(objMessage.ReturnKey, objMessage)
    Catch ex As Exception
      GeneralManager.CustomMessage("Error in Sending Email", "E")
      'Throw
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
    LogPath = HttpContext.Current.Server.MapPath("logs") 'log saved in app path
    Static lockThis As New Object
    SyncLock lockThis
      Try
        Dim strFileName As String = LogPath & "\log_" & DateTime.Now.ToString("yyyyMMdd") & ".txt"
        Using objWriter As StreamWriter = New StreamWriter(strFileName, True)
          objWriter.WriteLine(rStrMessage)
        End Using
      Catch ex As Exception

      End Try
    End SyncLock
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

  Public Shared Function GetAbsoluteUrl(ByVal rStrPage As String) As String
    If HttpContext.Current Is Nothing Then
      Return rStrPage

    ElseIf VirtualPathUtility.IsAbsolute(rStrPage) Then
      Return _
        HttpContext.Current.Request.Url.Scheme & "://" _
        & HttpContext.Current.Request.Url.Authority _
        & HttpContext.Current.Request.ApplicationPath _
        & rStrPage

    Else
      Return _
        HttpContext.Current.Request.Url.Scheme & "://" _
        & HttpContext.Current.Request.Url.Authority _
        & VirtualPathUtility.ToAbsolute(rStrPage)

    End If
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

      If IsDate(strValue1) Then strValue1 = CDate(strValue1).ToString(GetDateTimeEntryFormatConfig)
      If IsDate(strValue2) Then strValue2 = CDate(strValue2).ToString(GetDateTimeEntryFormatConfig)

      If Not String.Equals(strValue1, strValue2, StringComparison.OrdinalIgnoreCase) Then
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

      If Not String.Equals(strValue1, strValue2, StringComparison.OrdinalIgnoreCase) Then
        lstResult.Add(GetGlobalResourceObject("Caption", strField.Replace("_", "")) & ";" & _
                      IIf(strValue1 = "", Resources.Message.EmployeeImport_empty, strValue1) & ";" & _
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

  Public Shared Function GetGlobalResourceObject(ByVal classKey As String, ByVal resourceKey As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns resource based on culture code in SYS_Configuration                                         
    '-----------------------------------------------------------------------------------------

    Return GetGlobalResourceObject(classKey, resourceKey, GetCultureCode)

  End Function

  Public Shared Function GetGlobalResourceObject(ByVal classKey As String, ByVal resourceKey As String, ByVal cultureCode As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns resource based on parameters                                         
    '-----------------------------------------------------------------------------------------
    Dim getStringKey As String = ""
    Dim strValue As String = ""
    If Not String.IsNullOrEmpty(resourceKey) Then
      Dim systemCulture As CultureInfo = New CultureInfo(cultureCode)
      getStringKey = resourceKey.ToCharArray().Where(Function(k) Not Char.IsDigit(k)).ToArray()  'remove number from key
      strValue = HttpContext.GetGlobalResourceObject(classKey, getStringKey, systemCulture)
    End If
    If strValue IsNot Nothing Then
      Return strValue
    Else
      GeneralManager.Log(getStringKey)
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
#End Region

End Class
