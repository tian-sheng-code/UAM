Imports Microsoft.VisualBasic

<Serializable()> Public Class EmployeeTransferHistory

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Private Variables (standard)"

  Private _company_code As String = String.Empty
  Private _employee_id As String = String.Empty
  Private _sequence As Integer = 0
  Private _commencement_date As String = String.Empty
  Private _orgstruct_code As String = String.Empty
  Private _department_code As String = String.Empty
  Private _department_desc As String = String.Empty
  Private _positiontype_code As String = String.Empty
  Private _positiontype_desc As String = String.Empty
  Private _designation As String = String.Empty
  Private _reportingto_id As String = String.Empty
    Private _reportingto_name As String = String.Empty
    Private _reportingtoSec_id As String = String.Empty
    Private _reportingtoSec_name As String = String.Empty
    Private _hod_id As String = String.Empty
  Private _hod_name As String = String.Empty
  Private _ext_number As String = String.Empty
  Private _did_number As String = String.Empty
    Private _location As String = String.Empty
    Private _Location_Code As String = String.Empty
    Private _status As String = String.Empty

  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _status_desc As String = String.Empty

  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty

#End Region

#Region "Private Variables (supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty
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

  Public Property Sequence() As Integer
    Get
      Return _sequence
    End Get
    Set(ByVal rIntValue As Integer)
      _sequence = rIntValue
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

  Public Property OrgStruct_Code() As String
    Get
      Return _orgstruct_code
    End Get
    Set(ByVal rStrValue As String)
      _orgstruct_code = rStrValue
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

    Public Property Location_Code() As String
        Get
            Return _Location_Code
        End Get
        Set(ByVal rStrValue As String)
            _Location_Code = rStrValue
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

#End Region
End Class
