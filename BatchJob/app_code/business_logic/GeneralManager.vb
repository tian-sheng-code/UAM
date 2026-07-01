Imports System.Threading
Imports System.Globalization
Imports System.Data
Imports System.Net.Mail
Imports System.Collections.Generic
Imports System.Security
Imports System.Security.Cryptography
Imports System.Configuration


Public Class GeneralManager

#Region "Get Configuration"

  Private Shared ReadOnly Property PreConfiguration(ByVal rStrVar As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns pre-configured value.                                     ---
    '---  2. Some of the values are based on:                                              ---
    '---     a. User Level (different user may have different setting).                    ---
    '---     b. Application Level  (all users have settings).                              ---
    '---  3. Please take note that this may be modified in the future.                     ---
    '-----------------------------------------------------------------------------------------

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
          Return "200" '--- later change to 1200 seconds = 20 minutes
        Case "LOCK_EXTENSION_PERIOD_SECONDS"
          Return "150" '--- later change to 600 seconds = 10 minutes
        Case "LOCK_GRACE_SECONDS"
          Return "10" '--- later change to 600 seconds = 10 minutes
        Case "LOCK_WARNING_SECONDS"
          Return "190" '--- later change to 900 seconds = 15 minutes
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
          Return "zh-CN"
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
        Case "GROUP_ADMIN"
          Return "ADMINGROUP"
        Case "GROUP_ITEMPROVIDERIT"
          Return "ITEMPROVDRIT"
        Case "GROUP_ITEMPROVIDERHR"
          Return "ITEMPROVDRHR"
        Case "GROUP_ITEMPROVIDERCS"
          Return "ITEMPROVDRCS"
        Case "VERSION"
          Return "2.0"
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
        Case "APPROVAL_STATUS_INACTIVE"
          Return "I"
        Case "APPROVAL_STATUS_PENDING"
          Return "P"
        Case "APPROVAL_STATUS_APPROVED"
          Return "A"
        Case "APPROVAL_STATUS_REJECTED"
          Return "R"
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
        Case "ITEM_PHYSICAL"
          Return "P"
        Case "ITEM_NONPHYSICAL"
          Return "N"
        Case "REQUESTITEM_ACTION_REVOKE"
          Return "V"
        Case "REQUESTITEM_ACTION_REQUEST"
          Return "Q"
        Case "REQUESTITEM_STATUS_ACTIVE"
          Return "A"
        Case "REQUESTITEM_STATUS_FULFILLED"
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
        Case "HANDOVERITEM_STATUS_ACTIVE"
          Return "A"
        Case "HANDOVERITEM_STATUS_CLOSED"
          Return "C"
        Case "HANDOVERITEM_STATUS_INACTIVE"
          Return "I"
        Case "HANDOVERITEM_DETAIL_STATUS_DAMAGED"
          Return "D"
        Case "HANDOVERITEM_DETAIL_STATUS_LOST"
          Return "L"
        Case "HANDOVERITEM_DETAIL_STATUS_RETURNED"
          Return "R"
        Case "HANDOVERITEM_DETAIL_STATUS_ISSUED"
          Return "I"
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
        Case "ITEMPROVIDER"
          Return "ITEMPROVIDER"
        Case "TELP_EXT_STATUSAVAILABLE"
          Return "A"
        Case "TELP_EXT_STATUSISSUED"
          Return "I"
        Case "EXITCLEARANCEHANDLER_IMMSUP"
          Return "IMMSUP"
        Case "EXITCLEARANCEHANDLER_HR"
          Return "HRADMPR"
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
        Case "ITEM_CATEGORY_SHAREFOLDER"
          Return "ITSF"
        Case "ITEM_CATEGORY_BUSINESSAPP"
          Return "ITSTDBA"
        Case "TOP_MENU"
          Return "1000"
        Case "TEMPORARY_TABLE"
          Return "_Temp"
        Case "EDIT_USER_INFO"
          Return "FALSE"
          'Case "DEFAULT_USER_ID_TEMPLATE"
          '  Return "1" 'set 0: for blank, set 1: for Employee ID, set 2: for first 12 char before @ from email
        Case "CAPTION_CURRENT_VALUE"
          Return "Current Value: "
        Case "MANAGEMENT_DEPARTMENT"
          Return "MGM"
        Case "WAIT_FOR_ACTIVATION"
          Return "Approved With Effective Date"
        Case "FILTER_DATA"
          Return "0"
          'set 0: for no filter, set 1: for filter based Employee master
        Case "CURRENT_COMPANY_CODE"
          Return "C001"
        Case "EXIT_REMINDER_SUPERVISOR_ITEMPROVIDER"
          Return "2"
        Case "EXIT_REMINDER_EMPLOYEE"
          Return "1"
        Case "ITEMPROVIDER_IT"
          Return "ITHD"
        Case "ITEMPROVIDER_HR"
          Return "HRADM"
        Case "ITEMPROVIDER_CS"
          Return "CORSEC" 
        Case "ITEMPROVIDERREVIEW_STATUS_PENDING"
          Return "P"
        Case "ITEMPROVIDERREVIEW_STATUS_REVIEWED"
          Return "V"
        Case "ITEMPROVIDERREVIEW_STATUS_REJECT"
          Return "R"
        Case "SYSTEM"
          Return "SYSTEM"
        Case Else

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

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Date Time Readonly Format Config.                         ---
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("FILTER_DATA")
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
      strConnection = strConnection & "Trusted_Connection=False "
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
      'Return DeploymentManager.DeploymentConfiguration("DB_SERVER")
      Return GeneralManager.GetExeConfiguration("DB_SERVER")
    End Get

  End Property

  Public Shared ReadOnly Property GetDBDatabase() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Database.                                             ---
    '-----------------------------------------------------------------------------------------

    Get
      'Return DeploymentManager.DeploymentConfiguration("DB_DATABASE")
      Return GeneralManager.GetExeConfiguration("DB_DATABASE")
    End Get

  End Property

  Public Shared ReadOnly Property GetDBUserID() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB User ID.                                              ---
    '-----------------------------------------------------------------------------------------

    Get
      'Return DeploymentManager.DeploymentConfiguration("DB_USERID")
      Return GeneralManager.GetExeConfiguration("DB_USERID")
    End Get

  End Property

  Public Shared ReadOnly Property GetDBPassword() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Password.                                             ---
    '-----------------------------------------------------------------------------------------

    Get
      'Return PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD"))
      Return PasswordDecryption(GeneralManager.GetExeConfiguration("DB_PASSWORD"))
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
      'Return DeploymentManager.DeploymentConfiguration("SYSTEM_EMAIL")
      Return GeneralManager.GetExeConfiguration("SYSTEM_EMAIL")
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
      Return DeploymentManager.DeploymentConfiguration("COMPANY_GROUP")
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

  Public Shared ReadOnly Property GetStatusActive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Status Active                                              
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("STATUS_ACTIVE")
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

  Public Shared ReadOnly Property GetGroupITEMPROVIDER() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns HR Role                                             
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEMPROVIDER")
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

  Public Shared ReadOnly Property GetApprovalStatusInactive() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Approval Status Inactive                                           
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("APPROVAL_STATUS_INACTIVE")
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


  Public Shared ReadOnly Property GetHandoverItemDetailStatusIssued() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Returned Handover Item Detail                                       
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("HANDOVERITEM_DETAIL_STATUS_ISSUED")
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

  Public Shared ReadOnly Property GetItemCategoryShareFolder() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Category Mobile Phone                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CATEGORY_SHAREFOLDER")
    End Get

  End Property
  Public Shared ReadOnly Property GetItemCategoryBusinessApp() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Item Category Mobile Phone                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("ITEM_CATEGORY_BUSINESSAPP")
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

  Public Shared ReadOnly Property GetEditUserInfo() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns code for Edit User Info                                         
    '-----------------------------------------------------------------------------------------

    Get
      Return GeneralManager.PreConfiguration("EDIT_USER_INFO")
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


  Public Shared ReadOnly Property GetSystemPath() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Server.                                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("SYSTEM_PATH")
    End Get

  End Property

  Public Shared ReadOnly Property GetSMTPHost() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns DB Server.                                               ---
    '-----------------------------------------------------------------------------------------

    Get
      Return DeploymentManager.DeploymentConfiguration("SMTP_HOST")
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
      Return GeneralManager.PreConfiguration("CURRENT_COMPANY_CODE")
    End Get

  End Property

  Public Shared ReadOnly Property GetCurrentUserID() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Current Company Code.                                     ---
    '-----------------------------------------------------------------------------------------

    Get
      Return "ADMIN"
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

  Public Shared Sub CustomMessage(ByVal rStrContent As String, ByVal rStrType As String)

    '-----------------------------------------------------------------------------------------
    '---  1. This section assigns Popup Message session variables.                          ---
    '-----------------------------------------------------------------------------------------

    'HttpContext.Current.Session("gSessionLogin").PopupMessage_Content = rStrContent
    'HttpContext.Current.Session("gSessionLogin").PopupMessage_Type = rStrType

  End Sub

  Public Shared Sub SetCulture()

    '-----------------------------------------------------------------------------------------
    '---  1. This section assigns Culture / Language.                                       ---
    '-----------------------------------------------------------------------------------------

    Dim strCultureInfo As String = GetCultureCode
    Thread.CurrentThread.CurrentUICulture = New CultureInfo(strCultureInfo)
    Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-SG")

  End Sub

  Public Shared Function GetExeConfiguration(ByVal rStrKey As String) As String
    Dim strValue As String = ""
    Dim applicationName As String = Environment.GetCommandLineArgs()(0)
    Dim exePath As String = System.IO.Path.Combine(Environment.CurrentDirectory, applicationName)

    ' Get the configuration file. The file name has 
    ' this format appname.exe.config.    
    Try
      Dim config As System.Configuration.Configuration = ConfigurationManager.OpenExeConfiguration(exePath)
      strValue = config.AppSettings.Settings(rStrKey).Value

    Catch ex As Exception
      GeneralManager.CustomMessage("Error in reading configuration", "E")
    End Try

    Return strValue
  End Function


  Public Shared Sub SendEmail(ByVal rStrFrom As String, ByVal rStrRecepient As String, ByVal rStrBcc As String, ByVal rStrCC As String, ByVal rStrSubject As String, ByVal rStrBody As String)

    '-----------------------------------------------------------------------------------------
    '---  1. This section sends email using System.Net.Mail.                                ---
    '-----------------------------------------------------------------------------------------


    '--- Instantiate a new instance of MailMessage
    Dim mMailMessage As New MailMessage()

    '--- Set the sender address of the mail message
    mMailMessage.From = New MailAddress(rStrFrom)

    rStrRecepient = rStrRecepient

    '--- Set the recepient address of the mail message
    If rStrRecepient.Contains(";") Then
      Dim lstEmail As String() = rStrRecepient.Split(";")
      Dim i As Integer = 0
      For i = 0 To lstEmail.Length - 1
        If lstEmail(i) <> "" Then mMailMessage.To.Add(New MailAddress(lstEmail(i)))
      Next
    Else
      mMailMessage.To.Add(New MailAddress(rStrRecepient))
    End If


    '--- Check if the bcc value is nothing or an empty string
    If Not String.IsNullOrEmpty(rStrBcc) Then
      '--- Set the Bcc address of the mail message
      mMailMessage.Bcc.Add(New MailAddress(rStrBcc))
    End If

    '--- Check if the cc value is nothing or an empty value
    If Not String.IsNullOrEmpty(rStrCC) Then
      '--- Set the CC address of the mail message
      If rStrCC.Contains(";") Then
        Dim lstCCEmail As String() = rStrCC.Split(";")
        Dim i As Integer = 0
        For i = 0 To lstCCEmail.Length - 1
          If lstCCEmail(i) <> "" Then mMailMessage.CC.Add(New MailAddress(lstCCEmail(i)))
        Next
      Else
        mMailMessage.CC.Add(New MailAddress(rStrCC))
      End If
    End If


    '--- Set the subject of the mail message
    mMailMessage.Subject = "[" & GeneralManager.GetExeConfiguration("COMPANY_GROUP") & "] " & rStrSubject

    '--- Set the body of the mail message
    mMailMessage.Body = rStrBody

    '--- Set the format of the mail message body as HTML
    mMailMessage.IsBodyHtml = True

    '--- Set the priority of the mail message to normal
    mMailMessage.Priority = MailPriority.Normal

    Try
      '--- Instantiate a new instance of SmtpClient
      Dim mSmtpClient As New SmtpClient()
      mSmtpClient.Host = GetSMTPHost()
      mSmtpClient.Port = 25
      mSmtpClient.Timeout = 200000
      '--- Send the mail message
      mSmtpClient.Send(mMailMessage)
    Catch ex As Exception
      GeneralManager.CustomMessage("Error in Sending Email", "E")
      Throw
    End Try
  End Sub

  Public Shared Function SendEmailWithDeliveryReport(ByVal rStrFrom As String, ByVal rStrRecepient As String, ByVal rStrBcc As String, ByVal rStrCC As String, ByVal rStrSubject As String, ByVal rStrBody As String) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section sends email using System.Net.Mail.                                ---
    '-----------------------------------------------------------------------------------------


    Dim blnSuccess As Boolean = False

    '--- Instantiate a new instance of MailMessage
    Dim mMailMessage As New MailMessage()

    '--- Set the sender address of the mail message
    mMailMessage.From = New MailAddress(rStrFrom)

    '--- Set the recepient address of the mail message
    If rStrRecepient.Contains(";") Then
      Dim lstEmail As String() = rStrRecepient.Split(";")
      Dim i As Integer = 0
      For i = 0 To lstEmail.Length - 1
        If lstEmail(i) <> "" Then mMailMessage.To.Add(New MailAddress(lstEmail(i)))
      Next
    Else
      mMailMessage.To.Add(New MailAddress(rStrRecepient))
    End If


    '--- Check if the bcc value is nothing or an empty string
    If Not String.IsNullOrEmpty(rStrBcc) Then
      '--- Set the Bcc address of the mail message
      mMailMessage.Bcc.Add(New MailAddress(rStrBcc))
    End If

    '--- Check if the cc value is nothing or an empty value
    If Not String.IsNullOrEmpty(rStrCC) Then
      '--- Set the CC address of the mail message
      If rStrCC.Contains(";") Then
        Dim lstCCEmail As String() = rStrCC.Split(";")
        Dim i As Integer = 0
        For i = 0 To lstCCEmail.Length - 1
          If lstCCEmail(i) <> "" Then mMailMessage.CC.Add(New MailAddress(lstCCEmail(i)))
        Next
      Else
        mMailMessage.CC.Add(New MailAddress(rStrCC))
      End If
    End If


    '--- Set the subject of the mail message 
    mMailMessage.Subject = "[" & GeneralManager.GetExeConfiguration("COMPANY_GROUP") & "] " & rStrSubject
    '--- Set the body of the mail message
    mMailMessage.Body = rStrBody

    '--- Set the format of the mail message body as HTML
    mMailMessage.IsBodyHtml = True

    '--- Set the priority of the mail message to normal
    mMailMessage.Priority = MailPriority.Normal

    Try
      '--- Instantiate a new instance of SmtpClient
      Dim mSmtpClient As New SmtpClient()
      mSmtpClient.Host = GetSMTPHost()
      mSmtpClient.Port = 25
      '--- Send the mail message
      mSmtpClient.Send(mMailMessage)
      blnSuccess = True
    Catch ex As Exception
      GeneralManager.CustomMessage("Error in Sending Email", "E")
      Throw
    End Try

    Return blnSuccess
  End Function

  Public Shared Function GetNewPassword(ByVal rStrApp As String, ByRef rStrNewPassword As String) As String
    Dim strEncrytedPassword As String = ""

    Return strEncrytedPassword
  End Function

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
#End Region

End Class
