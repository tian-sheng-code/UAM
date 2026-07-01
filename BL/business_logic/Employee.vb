Imports Microsoft.VisualBasic
Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations
<Serializable()> Public Class Employee

#Region "Constructors"

  Public Sub New()
  End Sub

  Public Sub New(ByVal rStrEmployeeID As String)
    Me._employee_id = rStrEmployeeID
  End Sub
   

  Public Sub New(ByVal objEmployeeTransferHistory As EmployeeTransferHistory)
    Me._department_desc = objEmployeeTransferHistory.Department_Desc
    Me._positiontype_desc = objEmployeeTransferHistory.PositionType_Desc
    Me._designation = objEmployeeTransferHistory.Designation
    Me._ext_number = objEmployeeTransferHistory.Ext_Number
    Me._did_number = objEmployeeTransferHistory.DID_Number
        Me._reportingto_name = objEmployeeTransferHistory.ReportingTo_Name
        Me._reportingtoSec_name = objEmployeeTransferHistory.ReportingToSec_Name
        Me._hod_name = objEmployeeTransferHistory.HOD_Name
    Me._location = objEmployeeTransferHistory.Location 
  End Sub
#End Region

#Region "Private Variables (standard)"

  Private _company_code As String = String.Empty
    Private _employee_id As String

    Private _employee_name As String = String.Empty
  Private _alias_name As String = String.Empty
  Private _bank_account_name As String = String.Empty
  Private _bank_account_no As String = String.Empty
  Private _bank_account_bankcode As String = String.Empty
  Private _bank_account_branchcode As String = String.Empty
  Private _bank_account_achbankcode As String = String.Empty
  Private _bank_account_achbranchcode As String = String.Empty
  Private _bank_account_bankshortname As String = String.Empty
  Private _bank_account_bankname As String = String.Empty
  Private _bank_account_branchname As String = String.Empty
    Private _bank_account_swiftcode As String = String.Empty
    Private _BankAccount_Status As String = String.Empty
    Private _BankAccount_Status_Desc As String = String.Empty
    Private _Email_Notify As String = String.Empty

    Private _pseudo_id As String = String.Empty
  Private _orgstruct_code As String = String.Empty
  Private _orgstruct_short_name As String = String.Empty
  Private _orgstruct_desc As String = String.Empty
  Private _department_code As String = String.Empty
  Private _department_desc As String = String.Empty

  Private _positiontype_code As String = String.Empty
  Private _positiontype_desc As String = String.Empty
  Private _designation As String = String.Empty
  Private _reportingto_id As String = String.Empty
  Private _reportingto_name As String = String.Empty
    Private _reportingto_email As String = String.Empty
    Private _reportingtoSec_id As String = String.Empty
    Private _reportingtoSec_name As String = String.Empty
    Private _reportingtoSec_email As String = String.Empty
    Private _hod_id As String = String.Empty
  Private _hod_name As String = String.Empty
  Private _hod_email As String = String.Empty
  Private _emp_group As String = String.Empty
  Private _ext_number As String = String.Empty
  Private _did_number As String = String.Empty
  Private _phone_number As String = String.Empty
  Private _location As String = String.Empty
  Private _ad_account As String = String.Empty
  Private _remarks As String = String.Empty
  Private _location_code As String = String.Empty
  Private _location_desc As String = String.Empty

  Private _status As String = String.Empty
  Private _it_status As String = String.Empty
  Private _admin_status As String = String.Empty
  Private _joined_date As String = String.Empty
  Private _officiallast_date As String = String.Empty
  Private _physicallast_date As String = String.Empty
  Private _commencement_date As String = String.Empty
  Private _physicallast_reminder As String = String.Empty
  Private _enable_resignation_email As String = String.Empty
  Private _building_card As String = String.Empty
  Private _buildingcard_handoverdate As String = String.Empty
  Private _buildingcard_assetid As String = String.Empty
  Private _employee_card As String = String.Empty
  Private _employeecard_handoverdate As String = String.Empty
  Private _employeecard_assetid As String = String.Empty
  Private _required_email As String = String.Empty


  Private _exitclearance_reminder_date As String = String.Empty

  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _status_desc As String = String.Empty

  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty

  Private _transferhistory As EmployeeTransferHistory = Nothing
#End Region

#Region "Private Variables (Email)"

  Private _email As String = String.Empty
  Private _primary As String = String.Empty

#End Region

#Region "Private Variables (Delegation)"

  Private _unikey As Long = 0
  Private _requester_id As String = String.Empty
  Private _requester_name As String = String.Empty
  Private _requester_email As String = String.Empty
  Private _delegatee_id As String = String.Empty
  Private _delegatee_name As String = String.Empty
  Private _delegate_period_from As String = String.Empty
  Private _delegate_period_to As String = String.Empty

#End Region

#Region "Private Variables (Action)"

  Private _action_date As String = String.Empty
  Private _action_by As String = String.Empty
  Private _action_code As String = String.Empty
  Private _action_desc As String = String.Empty
  Private _action_remarks As String = String.Empty

#End Region

#Region "Private Variables (Import)"

  Private _uam_instance As String = String.Empty
  Private _reportingto_name_excel As String = String.Empty
  Private _hod_name_excel As String = String.Empty
#End Region

#Region "Private Variables (supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
  Private _email_count As Long = 0
#End Region

#Region "Private Variables (Linked tables)"
    Private _employee_bank As List(Of Employee_Bank) = New List(Of Employee_Bank)()
    Private _employee_emaillist As List(Of EmployeeEmails) = New List(Of EmployeeEmails)()

#End Region



#Region "Public Properties (standard)"

    Public Property Company_Code() As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

  Public Property Employee_ID() As String
    Get
      Return _employee_id
    End Get
    Set(ByVal rStrValue As String)
      _employee_id = rStrValue
    End Set
  End Property

  Public Property Employee_Name() As String
    Get
      Return _employee_name
    End Get
    Set(ByVal rStrValue As String)
      _employee_name = rStrValue
    End Set
  End Property

  Public ReadOnly Property EmployeeNameAndID() As String
    Get
      Return _employee_name & " / " & _employee_id
    End Get
  End Property

  Public Property Alias_Name() As String
    Get
      Return _alias_name
    End Get
    Set(ByVal rStrValue As String)
      _alias_name = rStrValue
    End Set
  End Property

  Public Property Bank_Account_Name() As String
    Get
      Return _bank_account_name
    End Get
    Set(ByVal rStrValue As String)
      _bank_account_name = rStrValue
    End Set
  End Property

  Public Property Bank_Account_No() As String
    Get
      Return _bank_account_no
    End Get
    Set(ByVal rStrValue As String)
      _bank_account_no = rStrValue
    End Set
  End Property

  Public Property Bank_Account_BranchCode() As String
    Get
      Return _bank_account_branchcode
    End Get
    Set(ByVal rStrValue As String)
      _bank_account_branchcode = rStrValue
    End Set
  End Property


  Public Property Bank_Account_BankCode() As String
    Get
      Return _bank_account_bankcode
    End Get
    Set(ByVal rStrValue As String)
      _bank_account_bankcode = rStrValue
    End Set
  End Property

  Public Property Bank_Account_ACHBankCode() As String
    Get
      Return _bank_account_achbankcode
    End Get
    Set(ByVal rStrValue As String)
      _bank_account_achbankcode = rStrValue
    End Set
  End Property

  Public Property Bank_Account_ACHBranchCode() As String
    Get
      Return _bank_account_achbranchcode
    End Get
    Set(ByVal rStrValue As String)
      _bank_account_achbranchcode = rStrValue
    End Set
  End Property

  Public Property Bank_Account_BankShortName() As String
    Get
      Return _bank_account_bankshortname
    End Get
    Set(ByVal rStrValue As String)
      _bank_account_bankshortname = rStrValue
    End Set
  End Property


  Public Property Bank_Account_BankName() As String
    Get
      Return _bank_account_bankname
    End Get
    Set(ByVal rStrValue As String)
      _bank_account_bankname = rStrValue
    End Set
  End Property

  Public Property Bank_Account_BranchName() As String
    Get
      Return _bank_account_branchname
    End Get
    Set(ByVal rStrValue As String)
      _bank_account_branchname = rStrValue
    End Set
  End Property

    Public Property Bank_Account_SwiftCode() As String
        Get
            Return _bank_account_swiftcode
        End Get
        Set(ByVal rStrValue As String)
            _bank_account_swiftcode = rStrValue
        End Set
    End Property

    Public Property BankAccount_Status() As String
        Get
            Return _BankAccount_Status
        End Get
        Set(ByVal rStrValue As String)
            _BankAccount_Status = rStrValue
        End Set
    End Property

    Public Property BankAccount_Status_Desc() As String
        Get
            Return _BankAccount_Status_Desc
        End Get
        Set(ByVal rStrValue As String)
            _BankAccount_Status_Desc = rStrValue
        End Set
    End Property

    Public Property Email_Notify() As String
        Get
            Return _Email_Notify
        End Get
        Set(ByVal rStrValue As String)
            _Email_Notify = rStrValue
        End Set
    End Property






    Public Property Pseudo_ID() As String
    Get
      Return _pseudo_id
    End Get
    Set(ByVal rStrValue As String)
      _pseudo_id = rStrValue
    End Set
  End Property

  Public Property OrgStruct_Code() As String
    Get
      Return _orgstruct_code
    End Get
    Set(ByVal rStrValue As String)
      _orgstruct_code = rStrValue
    End Set
  End Property

  Public Property OrgStruct_Short_Name() As String
    Get
      Return _orgstruct_short_name
    End Get
    Set(ByVal rStrValue As String)
      _orgstruct_short_name = rStrValue
    End Set
  End Property

  Public Property OrgStruct_Description() As String
    Get
      Return _orgstruct_desc
    End Get
    Set(ByVal rStrValue As String)
      _orgstruct_desc = rStrValue
    End Set
  End Property

  Public Property Department_Code() As String
    Get
      Return _department_code
    End Get
    Set(ByVal rStrValue As String)
      _department_code = rStrValue
    End Set
  End Property

  Public Property Department_Desc() As String
    Get
      Return _department_desc
    End Get
    Set(ByVal rStrValue As String)
      _department_desc = rStrValue
    End Set
  End Property

  Public Property PositionType_Code() As String
    Get
      Return _positiontype_code
    End Get
    Set(ByVal rStrValue As String)
      _positiontype_code = rStrValue
    End Set
  End Property

  Public Property PositionType_Desc() As String
    Get
      Return _positiontype_desc
    End Get
    Set(ByVal rStrValue As String)
      _positiontype_desc = rStrValue
    End Set
  End Property

  Public Property Joined_Date() As String
    Get
      Return _joined_date
    End Get
    Set(ByVal rStrValue As String)
      _joined_date = rStrValue
    End Set
  End Property

  Public Property OfficialLast_Date() As String
    Get
      Return _officiallast_date
    End Get
    Set(ByVal rStrValue As String)
      _officiallast_date = rStrValue
    End Set
  End Property

  Public Property PhysicalLast_Date() As String
    Get
      Return _physicallast_date
    End Get
    Set(ByVal rStrValue As String)
      _physicallast_date = rStrValue
    End Set
  End Property

  Public Property Commencement_Date() As String
    Get
      Return _commencement_date
    End Get
    Set(ByVal rStrValue As String)
      _commencement_date = rStrValue
    End Set
  End Property

  Public Property PhysicalLast_Reminder() As String
    Get
      Return _physicallast_reminder
    End Get
    Set(ByVal rStrValue As String)
      _physicallast_reminder = rStrValue
    End Set
  End Property

  Public Property ExitClearance_ReminderDate() As String
    Get
      Return _exitclearance_reminder_date
    End Get
    Set(ByVal rStrValue As String)
      _exitclearance_reminder_date = rStrValue
    End Set
  End Property

  Public Property Enable_Resignation_Email() As String
    Get
      Return _enable_resignation_email
    End Get
    Set(ByVal rStrValue As String)
      _enable_resignation_email = rStrValue
    End Set
  End Property

  Public Property Designation() As String
    Get
      Return _designation
    End Get
    Set(ByVal rStrValue As String)
      _designation = rStrValue
    End Set
  End Property

  Public Property ReportingTo_ID() As String
    Get
      Return _reportingto_id
    End Get
    Set(ByVal rStrValue As String)
      _reportingto_id = rStrValue
    End Set
  End Property

  Public Property ReportingTo_Name() As String
    Get
      Return _reportingto_name
    End Get
    Set(ByVal rStrValue As String)
      _reportingto_name = rStrValue
    End Set
  End Property
    Public Property ReportingTo_Email() As String
        Get
            Return _reportingto_email
        End Get
        Set(ByVal rStrValue As String)
            _reportingto_email = rStrValue
        End Set
    End Property

    Public Property ReportingToSec_ID() As String
        Get
            Return _reportingtoSec_id
        End Get
        Set(ByVal rStrValue As String)
            _reportingtoSec_id = rStrValue
        End Set
    End Property

    Public Property ReportingToSec_Name() As String
        Get
            Return _reportingtoSec_name
        End Get
        Set(ByVal rStrValue As String)
            _reportingtoSec_name = rStrValue
        End Set
    End Property
    Public Property ReportingToSec_Email() As String
        Get
            Return _reportingtoSec_email
        End Get
        Set(ByVal rStrValue As String)
            _reportingtoSec_email = rStrValue
        End Set
    End Property

    Public Property HOD_ID() As String
    Get
      Return _hod_id
    End Get
    Set(ByVal rStrValue As String)
      _hod_id = rStrValue
    End Set
  End Property

  Public Property HOD_Name() As String
    Get
      Return _hod_name
    End Get
    Set(ByVal rStrValue As String)
      _hod_name = rStrValue
    End Set
  End Property
  Public Property HOD_Email() As String
    Get
      Return _hod_email
    End Get
    Set(ByVal rStrValue As String)
      _hod_email = rStrValue
    End Set
  End Property

  Public Property Employee_Group() As String
    Get
      Return _emp_group
    End Get
    Set(ByVal rStrValue As String)
      _emp_group = rStrValue
    End Set
  End Property

  Public Property Ext_Number() As String
    Get
      Return _ext_number
    End Get
    Set(ByVal rStrValue As String)
      _ext_number = rStrValue
    End Set
  End Property


  Public Property DID_Number() As String
    Get
      Return _did_number
    End Get
    Set(ByVal rStrValue As String)
      _did_number = rStrValue
    End Set
  End Property


  Public Property Phone_Number() As String
    Get
      Return _phone_number
    End Get
    Set(ByVal rStrValue As String)
      _phone_number = rStrValue
    End Set
  End Property

  Public Property Location() As String
    Get
      Return _location
    End Get
    Set(ByVal rStrValue As String)
      _location = rStrValue
    End Set
  End Property

  Public Property AD_Account() As String
    Get
      Return _ad_account
    End Get
    Set(ByVal rStrValue As String)
      _ad_account = rStrValue
    End Set
  End Property

  Public Property Remarks() As String
    Get
      Return _remarks
    End Get
    Set(ByVal rStrValue As String)
      _remarks = rStrValue
    End Set
  End Property

  Public Property Location_Code() As String
    Get
      Return _location_code
    End Get
    Set(ByVal rStrValue As String)
      _location_code = rStrValue
    End Set
  End Property

  Public Property Location_Desc() As String
    Get
      Return _location_desc
    End Get
    Set(ByVal rStrValue As String)
      _location_desc = rStrValue
    End Set
  End Property

  Public Property Status() As String
    Get
      Return _status
    End Get
    Set(ByVal rStrValue As String)
      _status = rStrValue
    End Set
  End Property

  Public Property StatusAdmin() As String
    Get
      Return _admin_status
    End Get
    Set(ByVal rStrValue As String)
      _admin_status = rStrValue
    End Set
  End Property

  Public Property StatusIT() As String
    Get
      Return _it_status
    End Get
    Set(ByVal rStrValue As String)
      _it_status = rStrValue
    End Set
  End Property

  Public Property Building_Card() As String
    Get
      Return _building_card
    End Get
    Set(ByVal rStrValue As String)
      _building_card = rStrValue
    End Set
  End Property

  Public Property BuildingCard_HandoverDate() As String
    Get
      Return _buildingcard_handoverdate
    End Get
    Set(ByVal rStrValue As String)
      _buildingcard_handoverdate = rStrValue
    End Set
  End Property
  Public Property BuildingCard_AssetID() As String
    Get
      Return _buildingcard_assetid
    End Get
    Set(ByVal rStrValue As String)
      _buildingcard_assetid = rStrValue
    End Set
  End Property
  Public Property Employee_Card() As String
    Get
      Return _employee_card
    End Get
    Set(ByVal rStrValue As String)
      _employee_card = rStrValue
    End Set
  End Property

  Public Property EmployeeCard_HandoverDate() As String
    Get
      Return _employeecard_handoverdate
    End Get
    Set(ByVal rStrValue As String)
      _employeecard_handoverdate = rStrValue
    End Set
  End Property
  Public Property EmployeeCard_AssetID() As String
    Get
      Return _employeecard_assetid
    End Get
    Set(ByVal rStrValue As String)
      _employeecard_assetid = rStrValue
    End Set
  End Property

  Public Property Required_Email() As String
    Get
      Return _required_email
    End Get
    Set(ByVal rStrValue As String)
      _required_email = rStrValue
    End Set
  End Property
  Public Property Created_By() As String
    Get
      Return _created_by
    End Get
    Set(ByVal rStrValue As String)
      _created_by = rStrValue
    End Set
  End Property

  Public Property Creation_Date() As String
    Get
      Return _creation_date
    End Get
    Set(ByVal rStrValue As String)
      _creation_date = rStrValue
    End Set
  End Property

  Public Property LastUpdated_By() As String
    Get
      Return _lastupdated_by
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by = rStrValue
    End Set
  End Property

  Public Property LastUpdated_Date() As String
    Get
      Return _lastupdated_date
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_date = rStrValue
    End Set
  End Property

  Public Property Status_Desc() As String
    Get
      Return _status_desc
    End Get
    Set(ByVal rStrValue As String)
      _status_desc = rStrValue
    End Set
  End Property

  Public Property Created_By_Name() As String
    Get
      Return _created_by_name
    End Get
    Set(ByVal rStrValue As String)
      _created_by_name = rStrValue
    End Set
  End Property

  Public Property LastUpdated_By_Name() As String
    Get
      Return _lastupdated_by_name
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by_name = rStrValue
    End Set
  End Property

  Public Property TransferHistory() As EmployeeTransferHistory
    Get
      Return _transferhistory
    End Get
    Set(ByVal rEmployeeTransferHistory As EmployeeTransferHistory)
      _transferhistory = rEmployeeTransferHistory
    End Set
  End Property
#End Region

#Region "Public Properties (Email)"
  Public Property Email() As String
    Get
      Return _email
    End Get
    Set(ByVal rStrValue As String)
      _email = rStrValue
    End Set
  End Property

  Public Property Primary() As String
    Get
      Return _primary
    End Get
    Set(ByVal rStrValue As String)
      _primary = rStrValue
    End Set
  End Property
#End Region

#Region "Public Properties (Delegation)"

  Public Property Unikey() As Long
    Get
      Return _unikey
    End Get
    Set(ByVal rLngValue As Long)
      _unikey = rLngValue
    End Set
  End Property

  Public Property Requester_ID() As String
    Get
      Return _requester_id
    End Get
    Set(ByVal rStrValue As String)
      _requester_id = rStrValue
    End Set
  End Property

  Public Property Requester_Name() As String
    Get
      Return _requester_name
    End Get
    Set(ByVal rStrValue As String)
      _requester_name = rStrValue
    End Set
  End Property
  Public Property Delegatee_ID() As String
    Get
      Return _delegatee_id
    End Get
    Set(ByVal rStrValue As String)
      _delegatee_id = rStrValue
    End Set
  End Property

  Public Property Delegatee_Name() As String
    Get
      Return _delegatee_name
    End Get
    Set(ByVal rStrValue As String)
      _delegatee_name = rStrValue
    End Set
  End Property

  Public Property Delegate_Period_From() As String
    Get
      Return _delegate_period_from
    End Get
    Set(ByVal rStrValue As String)
      _delegate_period_from = rStrValue
    End Set
  End Property

  Public Property Delegate_Period_To() As String
    Get
      Return _delegate_period_to
    End Get
    Set(ByVal rStrValue As String)
      _delegate_period_to = rStrValue
    End Set
  End Property

#End Region

#Region "Public Properties (Action)"
  Public Property Action_Date() As String
    Get
      Return _action_date
    End Get
    Set(ByVal rStrValue As String)
      _action_date = rStrValue
    End Set
  End Property

  Public Property Action_By() As String
    Get
      Return _action_by
    End Get
    Set(ByVal rStrValue As String)
      _action_by = rStrValue
    End Set
  End Property

  Public Property Action_Code() As String
    Get
      Return _action_code
    End Get
    Set(ByVal rStrValue As String)
      _action_code = rStrValue
    End Set
  End Property

  Public Property Action_Desc() As String
    Get
      Return _action_desc
    End Get
    Set(ByVal rStrValue As String)
      _action_desc = rStrValue
    End Set
  End Property

  Public Property Action_Remarks() As String
    Get
      Return _action_remarks
    End Get
    Set(ByVal rStrValue As String)
      _action_remarks = rStrValue
    End Set
  End Property
#End Region

#Region "Public Properties (Import)"

  Public Property UAM_Instance() As String
    Get
      Return _uam_instance.ToUpper
    End Get
    Set(ByVal rStrValue As String)
      _uam_instance = rStrValue
    End Set
  End Property


  Public Property ReportingToName_Excel() As String
    Get
      Return _reportingto_name_excel
    End Get
    Set(ByVal rStrValue As String)
      _reportingto_name_excel = rStrValue
    End Set
  End Property


  Public Property HODName_Excel() As String
    Get
      Return _hod_name_excel
    End Get
    Set(ByVal rStrValue As String)
      _hod_name_excel = rStrValue
    End Set
  End Property
#End Region

#Region "Public Properties (supporting)"

  Public Property Section_ID() As String
    Get
      Return _section_id
    End Get
    Set(ByVal rStrValue As String)
      _section_id = rStrValue
    End Set
  End Property

  Public Property Action() As String
    Get
      Return _action
    End Get

    Set(ByVal rStrValue As String)
      _action = rStrValue
    End Set
  End Property

  Public Property EmailCount() As Long
    Get
      Return _email_count
    End Get

    Set(ByVal rStrValue As Long)
      _email_count = rStrValue
    End Set
  End Property
#End Region

#Region "Public Properties (Linked tables)"
    Public Property EmployeeBankList As List(Of Employee_Bank)
        Get
            Return _employee_bank
        End Get
        Set(value As List(Of Employee_Bank))
            _employee_bank = value
        End Set
    End Property
    Public Property EmployeeEmailList As List(Of EmployeeEmails)
        Get
            Return _employee_emaillist
        End Get
        Set(value As List(Of EmployeeEmails))
            _employee_emaillist = value
        End Set
    End Property

#End Region

#Region "Internal Classes"
    <Serializable> Class Employee_Bank
    Private _bank_code As String = String.Empty
    Private _branch_code As String = String.Empty
    Private _achbank_code As String = String.Empty
    Private _achbranch_code As String = String.Empty
    Private _bank_shortname As String = String.Empty
    Private _bank_name As String = String.Empty
    Private _branch_name As String = String.Empty
    Private _swift_code As String = String.Empty
    Private _bankbranch_status As String = String.Empty
    Private _bankbranch_statusdesc As String = String.Empty
    Private _bankbranch_new As String = String.Empty

    Public Property Branch_Code() As String
      Get
        Return _branch_code
      End Get
      Set(ByVal rStrValue As String)
        _branch_code = rStrValue
      End Set
    End Property

    Public Property Bank_Code() As String
      Get
        Return _bank_code
      End Get
      Set(ByVal rStrValue As String)
        _bank_code = rStrValue
      End Set
    End Property

    Public Property ACHBank_Code() As String
      Get
        Return _achbank_code
      End Get
      Set(ByVal rStrValue As String)
        _achbank_code = rStrValue
      End Set
    End Property

    Public Property ACHBranch_Code() As String
      Get
        Return _achbranch_code
      End Get
      Set(ByVal rStrValue As String)
        _achbranch_code = rStrValue
      End Set
    End Property

    Public Property Bank_ShortName() As String
      Get
        Return _bank_shortname
      End Get
      Set(ByVal rStrValue As String)
        _bank_shortname = rStrValue
      End Set
    End Property


    Public Property Bank_Name() As String
      Get
        Return _bank_name
      End Get
      Set(ByVal rStrValue As String)
        _bank_name = rStrValue
      End Set
    End Property

    Public Property Branch_Name() As String
      Get
        Return _branch_name
      End Get
      Set(ByVal rStrValue As String)
        _branch_name = rStrValue
      End Set
    End Property


    Public Property Swift_Code() As String
      Get
        Return _swift_code
      End Get
      Set(ByVal rStrValue As String)
        _swift_code = rStrValue
      End Set
    End Property

    Public Property BankBranch_Status() As String
      Get
        Return _bankbranch_status
      End Get
      Set(ByVal rStrValue As String)
        _bankbranch_status = rStrValue
      End Set
    End Property


    Public Property BankBranch_StatusDesc() As String
      Get
        Return _bankbranch_statusdesc
      End Get
      Set(ByVal rStrValue As String)
        _bankbranch_statusdesc = rStrValue
      End Set
    End Property

    Public Property BankBranch_New() As String
      Get
        Return _bankbranch_new
      End Get
      Set(ByVal rStrValue As String)
        _bankbranch_new = rStrValue
      End Set
    End Property

  End Class



    <Serializable> Class Employee_Emails
        Private _Email As String = String.Empty
        Private _Primary As Boolean = False

        Public Property Email() As String
            Get
                Return _Email
            End Get
            Set(ByVal rStrValue As String)
                _Email = rStrValue
            End Set
        End Property

        Public Property Primary() As Boolean
            Get
                Return _Primary
            End Get
            Set(ByVal rStrValue As Boolean)
                _Primary = rStrValue
            End Set
        End Property

    End Class

#End Region




End Class
<Serializable> Public Class EmployeeEmails
    Public Property Email As String
    Public Property Primary As Boolean
End Class



Public Class OnboardingEmployeeModel
    <Required(ErrorMessage:="Employee_ID is required")>
    <StringLength(12, ErrorMessage:="Employee_ID cannot be longer than 12 characters.")>
    Public Property Employee_ID As String
    <Required(ErrorMessage:="Employee_Name is required")>
    <StringLength(200, ErrorMessage:="Employee_Name cannot be longer than 200 characters.")>
    Public Property Employee_Name As String
    <Required(ErrorMessage:="Joined_Dt is required")>
    <StringLength(10, ErrorMessage:="Joined_Dt cannot be longer than 10 characters.")>
    Public Property Joined_Dt As String
    <Required(ErrorMessage:="Company is required")>
    <StringLength(100, ErrorMessage:="Company cannot be longer than 100 characters.")>
    Public Property Company As String
    <Required(ErrorMessage:="Department is required")>
    <StringLength(50, ErrorMessage:="Department cannot be longer than 50 characters.")>
    Public Property Department As String
    <Required(ErrorMessage:="UAM_Access is required")>
    <StringLength(20, ErrorMessage:="UAM_Access cannot be longer than 20 characters.")>
    Public Property UAM_Access As String
    <Required(ErrorMessage:="Designationis required")>
    <StringLength(200, ErrorMessage:="Designation cannot be longer than 200 characters.")>
    Public Property Designation As String
    <Required(ErrorMessage:="Supervisor_ID is required")>
    <StringLength(12, ErrorMessage:="Supervisor_ID cannot be longer than 12 characters.")>
    Public Property Supervisor_ID As String
    <Required(ErrorMessage:="HOD_ID is required")>
    <StringLength(12, ErrorMessage:="HOD_ID cannot be longer than 12 characters.")>
    Public Property HOD_ID As String

    <StringLength(40, ErrorMessage:="Ext_Number cannot be longer than 40 characters.")>
    Public Property Ext_Number As String
    <StringLength(40, ErrorMessage:="DID_Number cannot be longer than 40 characters.")>
    Public Property DID_Number As String
    <StringLength(20, ErrorMessage:="Mobile cannot be longer than 20 characters.")>
    Public Property Mobile As String
    Public Property Location As String
    <Required(ErrorMessage:="AD_Account is required")>
    <StringLength(50, ErrorMessage:="AD_Account cannot be longer than 50 characters.")>
    Public Property AD_Account As String
    <Required(ErrorMessage:="Email is required")>
    Public Property Email As String

    Public Property Official_Last_Dt As String
    Public Property Physical_Last_Dt As String

End Class

Public Class ExitClearanceEmployeeModel
    <Required(ErrorMessage:="Employee_ID is required")>
    <StringLength(12, ErrorMessage:="Employee_ID cannot be longer than 12 characters.")>
    Public Property Employee_ID As String


    <StringLength(10, ErrorMessage:="Official_Last_Dt cannot be longer than 10 characters.")>
    Public Property Official_Last_Dt As String


    <StringLength(10, ErrorMessage:="Physical_Last_Dt cannot be longer than 10 characters.")>
    Public Property Physical_Last_Dt As String

End Class

Public Class HROneRetrievalModel
    Public Property Employee_ID As String
    Public Property dt_ExtractFrom As String
    Public Property dt_ExtractTo As String
    Public Property byLastRun As Boolean
    Public Property reProcess As Boolean

End Class

Public Class Response
    Public Property Success As Boolean
    Public Property Code As String
    Public Property Message As String

End Class


Public Class Employee_Import
    Public Emp_Id As String
    Public Conn As String
End Class

Public Class EmpProfileHistory
    Public Property Emp_Id As String
    Public Property Field As String
    Public Property FromValue As String
    Public Property ToValue As String
    Public Property FromJson As String
    Public Property ToJson As String
    Public Property ModifiedBy As String
    Public Property ModifiedDate As DateTime
    Public Property ModifiedType As String
End Class

Public Class ObjectCompare
    Public Property ObjProperty As String
    Public Property FromValue As Object
    Public Property ToValue As Object
End Class