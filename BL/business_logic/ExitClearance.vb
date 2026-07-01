Imports Microsoft.VisualBasic

Public Class ExitClearance

#Region "Constructors"

  Public Sub New()

  End Sub

#End Region

#Region "Private Variables (Exit Clearance Head)"

  Private _company_code As String = String.Empty

  Private _exitclearance_sysno As String = String.Empty
  Private _exitclearance_refno As String = String.Empty
  Private _employee_id As String = String.Empty
  Private _employee_name As String = String.Empty
  Private _reportingto_name As String = String.Empty
    Private _reportingto_id As String = String.Empty
    Private _reportingto_sec_name As String = String.Empty
    Private _reportingto_sec_id As String = String.Empty
    Private _hod_name As String = String.Empty
  Private _hod_id As String = String.Empty
  Private _lastphysicalday_date As String = String.Empty
    Private _lastofficialday_date As String = String.Empty
    Private _joined_date As String = String.Empty
    Private _designation As String = String.Empty


    Private _status As String = String.Empty
    Private _status_desc As String = String.Empty


    Private _corsec_status As String = String.Empty
  Private _it_status As String = String.Empty
  Private _admin_status As String = String.Empty
  Private _hr_status As String = String.Empty
  Private _supervisor_status As String = String.Empty
  Private _company_name As String = String.Empty
  Private _department As String = String.Empty

  Private _forwarded_email As String = String.Empty
  Private _forwarded_until As String = String.Empty
  Private _forwarded_from As String = String.Empty

  Private _it_forwarded_email As String = String.Empty
  Private _it_forwarded_until As String = String.Empty
  Private _it_forwarded_from As String = String.Empty

  Private _replacement_id As String = String.Empty

  Private _created_by As String = String.Empty
  Private _created_byname As String = String.Empty
  Private _creation_date As String = String.Empty

  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty
  Private _lastupdated_date As String = String.Empty

#End Region


#Region "Private Variables (Supporting)"

  Private _section_id As String = String.Empty
  Private _action As String = String.Empty

#End Region

#Region "Public Properties (Exit Clearance Head)"

  Public Property Company_Code() As String
    Get
      Return _company_code
    End Get
    Set(ByVal rStrValue As String)
      _company_code = rStrValue
    End Set
  End Property

  Public Property ExitClearance_SysNo() As String
    Get
      Return _exitclearance_sysno
    End Get
    Set(ByVal rStrValue As String)
      _exitclearance_sysno = rStrValue
    End Set
  End Property

  Public Property ExitClearance_RefNo() As String
    Get
      Return _exitclearance_refno
    End Get
    Set(ByVal rStrValue As String)
      _exitclearance_refno = rStrValue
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

  Public Property ReportingTo_Name() As String
    Get
      Return _reportingto_name
    End Get
    Set(ByVal rStrValue As String)
      _reportingto_name = rStrValue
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

    Public Property ReportingTo_Sec_Name() As String
        Get
            Return _reportingto_sec_name
        End Get
        Set(ByVal rStrValue As String)
            _reportingto_sec_name = rStrValue
        End Set
    End Property

    Public Property ReportingTo_Sec_ID() As String
        Get
            Return _reportingto_sec_id
        End Get
        Set(ByVal rStrValue As String)
            _reportingto_sec_id = rStrValue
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

  Public Property HOD_ID() As String
    Get
      Return _hod_id
    End Get
    Set(ByVal rStrValue As String)
      _hod_id = rStrValue
    End Set
  End Property
  Public Property LastPhysicalDay_Date() As String
    Get
      Return _lastphysicalday_date
    End Get
    Set(ByVal rStrValue As String)
      _lastphysicalday_date = rStrValue
    End Set
  End Property

    Public Property LastOfficialDay_Date() As String
        Get
            Return _lastofficialday_date
        End Get
        Set(ByVal rStrValue As String)
            _lastofficialday_date = rStrValue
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

    Public Property Designation() As String
        Get
            Return _designation
        End Get
        Set(ByVal rStrValue As String)
            _designation = rStrValue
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

  Public Property Status_Desc() As String
    Get
      Return _status_desc
    End Get
    Set(ByVal rStrValue As String)
      _status_desc = rStrValue
    End Set
  End Property

  Public Property Corsec_Status() As String
    Get
      Return _corsec_status
    End Get
    Set(ByVal rStrValue As String)
      _corsec_status = rStrValue
    End Set
  End Property

  Public Property IT_Status() As String
    Get
      Return _it_status
    End Get
    Set(ByVal rStrValue As String)
      _it_status = rStrValue
    End Set
  End Property

  Public Property Admin_Status() As String
    Get
      Return _admin_status
    End Get
    Set(ByVal rStrValue As String)
      _admin_status = rStrValue
    End Set
  End Property

  Public Property HR_Status() As String
    Get
      Return _hr_status
    End Get
    Set(ByVal rStrValue As String)
      _hr_status = rStrValue
    End Set
  End Property

  Public Property Supervisor_Status() As String
    Get
      Return _supervisor_status
    End Get
    Set(ByVal rStrValue As String)
      _supervisor_status = rStrValue
    End Set
  End Property

  Public Property Company_Name() As String
    Get
      Return _company_name
    End Get
    Set(ByVal rStrValue As String)
      _company_name = rStrValue
    End Set
  End Property

  Public Property Department() As String
    Get
      Return _department
    End Get
    Set(ByVal rStrValue As String)
      _department = rStrValue
    End Set
  End Property

  Public Property Forwarded_Email() As String
    Get
      Return _forwarded_email
    End Get
    Set(ByVal rStrValue As String)
      _forwarded_email = rStrValue
    End Set
  End Property

  Public Property Forwarded_Until() As String
    Get
      Return _forwarded_until
    End Get
    Set(ByVal rStrValue As String)
      _forwarded_until = rStrValue
    End Set
  End Property

  Public Property Forwarded_From() As String
    Get
      Return _forwarded_from
    End Get
    Set(ByVal rStrValue As String)
      _forwarded_from = rStrValue
    End Set
  End Property


  Public Property IT_Forwarded_Email() As String
    Get
      Return _it_forwarded_email
    End Get
    Set(ByVal rStrValue As String)
      _it_forwarded_email = rStrValue
    End Set
  End Property

  Public Property IT_Forwarded_Until() As String
    Get
      Return _it_forwarded_until
    End Get
    Set(ByVal rStrValue As String)
      _it_forwarded_until = rStrValue
    End Set
  End Property

  Public Property IT_Forwarded_From() As String
    Get
      Return _forwarded_from
    End Get
    Set(ByVal rStrValue As String)
      _forwarded_from = rStrValue
    End Set
  End Property

  Public Property Replacement_ID() As String
    Get
      Return _replacement_id
    End Get
    Set(ByVal rStrValue As String)
      _replacement_id = rStrValue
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

  Public Property Created_ByName() As String
    Get
      Return _created_byname
    End Get
    Set(ByVal rStrValue As String)
      _created_byname = rStrValue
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

  Public Property LastUpdated_By_Name() As String
    Get
      Return _lastupdated_by_name
    End Get
    Set(ByVal rStrValue As String)
      _lastupdated_by_name = rStrValue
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

#End Region


#Region "Public Properties (Supporting)"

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
