Imports Microsoft.VisualBasic
Imports System.Collections.Generic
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
    Me._hod_name = objEmployeeTransferHistory.HOD_Name
    Me._location = objEmployeeTransferHistory.Location 
  End Sub
#End Region

#Region "Private Variables (standard)"

  Private _company_code As String = String.Empty
  Private _employee_id As String = String.Empty

  Private _employee_name As String = String.Empty
  Private _alias_name As String = String.Empty
  Private _bank_account_name As String = String.Empty


  Private _pseudo_id As String = String.Empty
  Private _orgstruct_code As String = String.Empty
  Private _orgstruct_short_name As String = String.Empty
  Private _department_code As String = String.Empty
  Private _department_desc As String = String.Empty

  Private _positiontype_code As String = String.Empty
  Private _positiontype_desc As String = String.Empty
  Private _designation As String = String.Empty
  Private _reportingto_id As String = String.Empty
  Private _reportingto_name As String = String.Empty
  Private _reportingto_email As String = String.Empty
  Private _hod_id As String = String.Empty
  Private _hod_name As String = String.Empty
  Private _hod_email As String = String.Empty
  Private _ext_number As String = String.Empty
  Private _did_number As String = String.Empty
  Private _location As String = String.Empty
  Private _ad_account As String = String.Empty
  Private _remarks As String = String.Empty

  Private _status As String = String.Empty
  Private _it_status As String = String.Empty
  Private _admin_status As String = String.Empty
  Private _joined_date As String = String.Empty
  Private _officiallast_date As String = String.Empty
  Private _physicallast_date As String = String.Empty
  Private _commencement_date As String = String.Empty
  Private _physicallast_reminder As String = String.Empty
  Private _enable_resignation_email As String = String.Empty
  Private _uam_instance As String = String.Empty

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

#Region "Private Variables (supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
  Private _email_count As Long = 0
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


  Public Property Enable_Resignation_Email() As String
    Get
      Return _enable_resignation_email
    End Get
    Set(ByVal rStrValue As String)
      _enable_resignation_email = rStrValue
    End Set
  End Property
  Public Property UAM_Instance() As String
    Get
      Return _uam_instance.ToUpper
    End Get
    Set(ByVal rStrValue As String)
      _uam_instance = rStrValue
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
End Class
