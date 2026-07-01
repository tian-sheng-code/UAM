Imports Microsoft.VisualBasic

<Serializable()> Public Class OrgStruct

#Region "Constructors"

  Public Sub New()
  End Sub

  Public Sub New(ByVal rStrCode As String)
    Me._orgstruct_code = rStrCode
  End Sub

#End Region

#Region "Private Variables (standard)"

  Private _company_code As String = String.Empty
  Private _orgstruct_code As String = String.Empty
  Private _orgstruct_level_code As Integer = 0
  Private _short_name As String = String.Empty
  Private _orgstruct_desc As String = String.Empty
  Private _status As String = String.Empty
  Private _parent_orgstruct_code As String = String.Empty
  Private _email_notification As String = String.Empty
  Private _employee_company As String = String.Empty
  Private _banktoken_company As String = String.Empty
  Private _localoperation_company As String = String.Empty
  Private _allow_employee_creation As String = String.Empty
  Private _proccust_code As String = String.Empty
    Private _uen As String = String.Empty
    Private _defaultLocationID As Integer = 0

    Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty
  Private _lastupdated_by As String = String.Empty
  Private _lastupdated_date As String = String.Empty

  Private _status_desc As String = String.Empty
  Private _created_by_name As String = String.Empty
  Private _lastupdated_by_name As String = String.Empty

#End Region

#Region "Private Variables (Department)"

  Private _department_code As String = String.Empty
  Private _department_desc As String = String.Empty

#End Region

#Region "Private Variables (Default System)"

  Private _default_system_code As String = String.Empty
  Private _default_system_desc As String = String.Empty

#End Region

#Region "Private Variables (Dept Email Notification)"

  Private _emp_id As String = String.Empty
  Private _emp_name As String = String.Empty
  Private _emp_email As String = String.Empty

#End Region

#Region "Private Variables (supporting)"
  Private _section_id As String = String.Empty
  Private _action As String = String.Empty

  Private _exist_flag As Boolean = False
  Private _css_type As String = String.Empty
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

    Public Property defaultLocationID() As Integer
        Get
            Return _defaultLocationID
        End Get
        Set(ByVal rIntValue As Integer)
            _defaultLocationID = rIntValue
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

  Public Property OrgStruct_Level_Code() As Integer
    Get
      Return _orgstruct_level_code
    End Get

    Set(ByVal rIntValue As Integer)
      _orgstruct_level_code = rIntValue
    End Set
  End Property

  Public Property Short_Name() As String
    Get
      Return _short_name
    End Get

    Set(ByVal rStrValue As String)
      _short_name = rStrValue
    End Set
  End Property

  Public Property OrgStruct_Desc() As String
    Get
      Return _orgstruct_desc
    End Get
    Set(ByVal rStrValue As String)
      _orgstruct_desc = rStrValue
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

  Public Property Email_Notification() As String
    Get
      Return _email_notification
    End Get

    Set(ByVal rStrValue As String)
      _email_notification = rStrValue
    End Set
  End Property


  Public Property Employee_Company() As String
    Get
      Return _employee_company
    End Get

    Set(ByVal rStrValue As String)
      _employee_company = rStrValue
    End Set
  End Property


  Public Property BankToken_Company() As String
    Get
      Return _banktoken_company
    End Get

    Set(ByVal rStrValue As String)
      _banktoken_company = rStrValue
    End Set
  End Property

  Public Property LocalOperation_Company() As String
    Get
      Return _localoperation_company
    End Get

    Set(ByVal rStrValue As String)
      _localoperation_company = rStrValue
    End Set
  End Property

  Public Property AllowEmployeeCreation() As String
    Get
      Return _allow_employee_creation
    End Get

    Set(ByVal rStrValue As String)
      _allow_employee_creation = rStrValue
    End Set
  End Property
  Public Property Parent_OrgStruct_Code() As String
    Get
      Return _parent_orgstruct_code
    End Get

    Set(ByVal rStrValue As String)
      _parent_orgstruct_code = rStrValue
    End Set
  End Property

  Public Property ProcCust_Code() As String
    Get
      Return _proccust_code
    End Get

    Set(ByVal rStrValue As String)
      _proccust_code = rStrValue
    End Set
  End Property

  Public Property UEN() As String
    Get
      Return _uen
    End Get

    Set(ByVal rStrValue As String)
      _uen = rStrValue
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

#Region "Public Variables (Department)"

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

#End Region

#Region "Public Variables (Default System)"

  Public Property Default_System_Code() As String
    Get
      Return _default_system_code
    End Get
    Set(ByVal rStrValue As String)
      _default_system_code = rStrValue
    End Set
  End Property

  Public Property Default_System_Desc() As String
    Get
      Return _default_system_desc
    End Get
    Set(ByVal rStrValue As String)
      _default_system_desc = rStrValue
    End Set
  End Property

#End Region

#Region "Public Variables (Dept Email Notification)"

  Public Property Emp_ID() As String
    Get
      Return _emp_id
    End Get
    Set(ByVal rStrValue As String)
      _emp_id = rStrValue
    End Set
  End Property

  Public Property Emp_Name() As String
    Get
      Return _emp_name
    End Get
    Set(ByVal rStrValue As String)
      _emp_name = rStrValue
    End Set
  End Property


  Public Property Emp_Email() As String
    Get
      Return _emp_email
    End Get
    Set(ByVal rStrValue As String)
      _emp_email = rStrValue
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

  Public Property Exist_Flag() As Boolean
    Get
      Return _exist_flag
    End Get
    Set(ByVal rValue As Boolean)
      _exist_flag = rValue
    End Set
  End Property

  Public Property CSS_Type() As String
    Get
      Return _css_type
    End Get
    Set(ByVal rStrValue As String)
      _css_type = rStrValue
    End Set
  End Property

#End Region
End Class
