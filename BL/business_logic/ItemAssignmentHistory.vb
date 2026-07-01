<Serializable()> Public Class ItemAssignmentHistory

#Region "Constructors"

  Public Sub New()
    _section_id = "ITEM_ASSIGNMENT_HISTORY"
  End Sub

#End Region

#Region "Private Variables (standard)"

  Private _company_code As String = String.Empty
  Private _sys_no As Integer
  Private _item_type As String = String.Empty
  Private _employee_id As String = String.Empty
  Private _asset_id As String = String.Empty
  Private _serial_no As String = String.Empty
  Private _item_status As String = String.Empty

  Private _created_by As String = String.Empty
  Private _creation_date As String = String.Empty

  Private _item_status_desc As String = String.Empty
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
  Public Property SysNo() As String
    Get
      Return _sys_no
    End Get
    Set(ByVal rStrValue As String)
      _sys_no = rStrValue
    End Set
  End Property
  Public Property Item_Type() As String
    Get
      Return _item_type
    End Get
    Set(ByVal rStrValue As String)
      _item_type = rStrValue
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
  Public Property Asset_ID() As String
    Get
      Return _asset_id
    End Get
    Set(ByVal rStrValue As String)
      _asset_id = rStrValue
    End Set
  End Property
  Public Property Serial_No() As String
    Get
      Return _serial_no
    End Get
    Set(ByVal rValue As String)
      _serial_no = rValue
    End Set
  End Property
  Public Property Item_Status() As String
    Get
      Return _item_status
    End Get
    Set(ByVal rStrValue As String)
      _item_status = rStrValue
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

  Public Property Status_Desc() As String
    Get
      Return _item_status_desc
    End Get
    Set(ByVal rStrValue As String)
      _item_status_desc = rStrValue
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
